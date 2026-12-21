/* =====================================================================
   CostumeStoreDB - Mağaza (Storefront) Stored Procedure'leri
   Dosya: database/08_store_procedures.sql
   ---------------------------------------------------------------------
   sp_MAGAZA_SatinAl:
     Mağaza formundaki sepeti tek bir transaction icinde siparise,
     siparis detaylarina, odemeye, faturaya ve fatura detaylarina donusturur
     ve ürün stoklarini dusurur. Sepet icerigi JSON olarak gonderilir:
       [{"itemId":1,"quantity":2}, {"itemId":5,"quantity":1}]
   ===================================================================== */
USE [CostumeStoreDB];
GO

SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MAGAZA_SatinAl
    @USERID      INT,
    @ADDRESSID   INT,
    @PAYMENTTYPE TINYINT,
    @SepetJson   NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /* ------------------------- Temel dogrulamalar ------------------------- */
    IF @SepetJson IS NULL
       OR LTRIM(RTRIM(@SepetJson)) = N''
       OR ISJSON(@SepetJson) = 0
        THROW 50010, N'Sepet boş veya geçersiz.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.USERS WHERE ID = @USERID)
        THROW 50011, N'Müşteri bulunamadı.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.ADDRESS WHERE ID = @ADDRESSID AND USERID = @USERID)
        THROW 50012, N'Teslimat adresi seçilen müşteriye ait değil.', 1;

    IF @PAYMENTTYPE NOT IN (1, 2)
        THROW 50013, N'Geçersiz ödeme tipi. (1 = Kredi Kartı, 2 = Banka/Havale)', 1;

    /* ------------------------- Sepeti cozumle ------------------------- */
    DECLARE @Cart TABLE
    (
        ItemID   INT NOT NULL PRIMARY KEY,
        Quantity INT NOT NULL
    );

    INSERT INTO @Cart (ItemID, Quantity)
    SELECT itemId, SUM(quantity)
    FROM OPENJSON(@SepetJson)
         WITH (
             itemId   INT '$.itemId',
             quantity INT '$.quantity'
         )
    GROUP BY itemId;

    IF NOT EXISTS (SELECT 1 FROM @Cart)
        THROW 50010, N'Sepet boş veya geçersiz.', 1;

    IF EXISTS (SELECT 1 FROM @Cart WHERE ItemID IS NULL OR Quantity IS NULL OR Quantity <= 0)
        THROW 50014, N'Sepetteki ürün adedi geçersiz.', 1;

    DECLARE @Lines TABLE
    (
        ItemID    INT NOT NULL PRIMARY KEY,
        ItemName  VARCHAR(120) NOT NULL,
        Quantity  INT NOT NULL,
        UnitPrice DECIMAL(18,4) NOT NULL,
        LineTotal DECIMAL(18,4) NOT NULL
    );

    INSERT INTO @Lines (ItemID, ItemName, Quantity, UnitPrice, LineTotal)
    SELECT
        c.ItemID,
        i.ITEMNAME,
        c.Quantity,
        CAST(ROUND(i.UNITPRICE, 2) AS DECIMAL(18,4)),
        CAST(c.Quantity * CAST(ROUND(i.UNITPRICE, 2) AS DECIMAL(18,4)) AS DECIMAL(18,4))
    FROM @Cart AS c
    INNER JOIN dbo.ITEMS AS i ON i.ID = c.ItemID;

    IF (SELECT COUNT(*) FROM @Lines) <> (SELECT COUNT(*) FROM @Cart)
        THROW 50015, N'Sepette veritabanında bulunmayan ürün var.', 1;

    /* ------------------------- Stok kontrolu ------------------------- */
    IF EXISTS (SELECT 1
               FROM @Lines AS l
               INNER JOIN dbo.ITEMS AS i ON i.ID = l.ItemID
               WHERE i.STOCK < l.Quantity)
    BEGIN
        DECLARE @StockMessage NVARCHAR(2048);

        SELECT TOP 1 @StockMessage =
            N'Yetersiz stok: ' + i.ITEMNAME +
            N' (mevcut: ' + CAST(i.STOCK AS NVARCHAR(20)) +
            N', istenen: ' + CAST(l.Quantity AS NVARCHAR(20)) + N')'
        FROM @Lines AS l
        INNER JOIN dbo.ITEMS AS i ON i.ID = l.ItemID
        WHERE i.STOCK < l.Quantity
        ORDER BY i.ID;

        THROW 50016, @StockMessage, 1;
    END

    DECLARE @Total     DECIMAL(18,4) = (SELECT SUM(LineTotal) FROM @Lines);
    DECLARE @TotalQty  INT           = (SELECT SUM(Quantity)  FROM @Lines);
    DECLARE @LineCount INT           = (SELECT COUNT(*)       FROM @Lines);
    DECLARE @Now       DATETIME      = GETDATE();
    DECLARE @OrderID   INT;
    DECLARE @InvoiceID INT;
    DECLARE @ApproveCode VARCHAR(100);
    DECLARE @CargoFiche  VARCHAR(20);

    BEGIN TRANSACTION;
    BEGIN TRY
        /* 1) Siparis */
        INSERT INTO dbo.ORDERS (USERID, DATE_, TOTALPRICE, STATUS_, ADDRESSID)
        VALUES (@USERID, @Now, @Total, 2, @ADDRESSID);

        SET @OrderID = CAST(SCOPE_IDENTITY() AS INT);

        /* 2) Siparis detaylari */
        INSERT INTO dbo.ORDERDETAILS (ORDERID, ITEMID, AMOUNT, UNITPRICE, LINETOTAL)
        SELECT @OrderID, ItemID, Quantity, UnitPrice, LineTotal
        FROM @Lines
        ORDER BY ItemID;

        /* 3) Odeme */
        SET @ApproveCode = 'APPRV' + RIGHT('0000000000' + CAST(@OrderID AS VARCHAR(10)), 10);

        INSERT INTO dbo.PAYMENTS (ORDERID, PAYMENTTYPE, DATE_, ISOK, APPROVECODE, PAYMENTTOTAL)
        VALUES (@OrderID, @PAYMENTTYPE, DATEADD(SECOND, 3, @Now), 1, @ApproveCode, @Total);

        /* 4) Fatura (KDV %20; NETTOTAL / VATAMOUNT hesaplanmis sutunlardir) */
        SET @CargoFiche = 'CRGF' + RIGHT('0000000000' + CAST(@OrderID AS VARCHAR(10)), 10);

        INSERT INTO dbo.INVOICES (ORDERID, DATE_, ADDRESSID, CARGOFICHENO, TOTALPRICE, VATRATE)
        VALUES (@OrderID, DATEADD(HOUR, 11, @Now), @ADDRESSID, @CargoFiche, @Total, 20.00);

        SET @InvoiceID = CAST(SCOPE_IDENTITY() AS INT);

        /* 5) Fatura detaylari */
        INSERT INTO dbo.INVOICEDETAILS (INVOICEID, ORDERDETAILID, ITEMID, AMOUNT, UNITPRICE, LINETOTAL)
        SELECT @InvoiceID, od.ID, od.ITEMID, od.AMOUNT, od.UNITPRICE, od.LINETOTAL
        FROM dbo.ORDERDETAILS AS od
        WHERE od.ORDERID = @OrderID
        ORDER BY od.ID;

        /* 6) Stok dusurme */
        UPDATE i
        SET i.STOCK = i.STOCK - l.Quantity
        FROM dbo.ITEMS AS i
        INNER JOIN @Lines AS l ON l.ItemID = i.ID;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH

    /* ------------------------- Fis / ozet sonucu ------------------------- */
    SELECT
        @OrderID       AS OrderID,
        @InvoiceID     AS InvoiceID,
        @CargoFiche    AS CargoFicheNo,
        @ApproveCode   AS ApproveCode,
        @Total         AS TotalPrice,
        CAST(@Total / 1.20 AS DECIMAL(18,4))                  AS NetTotal,
        CAST(@Total - (@Total / 1.20) AS DECIMAL(18,4))       AS VatAmount,
        @LineCount     AS LineCount,
        @TotalQty      AS TotalQuantity,
        @PAYMENTTYPE   AS PaymentType;
END
GO
