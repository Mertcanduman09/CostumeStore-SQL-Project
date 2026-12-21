/* =====================================================================
   CostumeStoreDB - Trigger'lar, Trigger Log Tablolari ve Yardimci Procs
   Dosya: database/06_triggers_and_tables.sql
   ---------------------------------------------------------------------
   Yeni_YBS2B ornegi baz alinarak hazirlanmistir:
     * Product_price  -> ITEMS.UNITPRICE   degisimi  -> ITEMS_PRICE_LOG
     * Product_name   -> ITEMS.ITEMNAME    degisimi  -> ITEMS_NAME_LOG
     * Supplier_name  -> SUPPLIERS.SUPPLIERNAME degisimi -> SUPPLIERS_NAME_LOG
     * INSTEAD OF DELETE -> ITEMS tablosunda silmeyi engeller
   ===================================================================== */
USE [CostumeStoreDB];
GO

SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

/* =====================================================================
   1) SUPPLIERS tablosu ve ITEMS.SUPPLIERID iliskisi
   ===================================================================== */
IF OBJECT_ID(N'dbo.SUPPLIERS', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SUPPLIERS
    (
        SUPPLIERID   int IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_SUPPLIERS PRIMARY KEY,
        SUPPLIERNAME varchar(50) NOT NULL
            CONSTRAINT UQ_SUPPLIERS_SUPPLIERNAME UNIQUE
    );
END
GO

IF COL_LENGTH(N'dbo.ITEMS', N'SUPPLIERID') IS NULL
BEGIN
    ALTER TABLE dbo.ITEMS ADD SUPPLIERID int NULL;
END
GO

/* ITEMS.BRAND alanindaki mevcut markalari tedarikci olarak aktar */
INSERT INTO dbo.SUPPLIERS (SUPPLIERNAME)
SELECT DISTINCT i.BRAND
FROM dbo.ITEMS i
WHERE i.BRAND IS NOT NULL
  AND NOT EXISTS (SELECT 1 FROM dbo.SUPPLIERS s WHERE s.SUPPLIERNAME = i.BRAND);
GO

UPDATE i
SET i.SUPPLIERID = s.SUPPLIERID
FROM dbo.ITEMS i
INNER JOIN dbo.SUPPLIERS s ON s.SUPPLIERNAME = i.BRAND
WHERE i.SUPPLIERID IS NULL;
GO

IF EXISTS (SELECT 1
           FROM sys.columns
           WHERE object_id = OBJECT_ID(N'dbo.ITEMS')
             AND name = N'SUPPLIERID'
             AND is_nullable = 1)
BEGIN
    ALTER TABLE dbo.ITEMS ALTER COLUMN SUPPLIERID int NOT NULL;
END
GO

IF NOT EXISTS (SELECT 1
               FROM sys.foreign_keys
               WHERE name = N'FK_ITEMS_SUPPLIERS'
                 AND parent_object_id = OBJECT_ID(N'dbo.ITEMS'))
BEGIN
    ALTER TABLE dbo.ITEMS
        ADD CONSTRAINT FK_ITEMS_SUPPLIERS
        FOREIGN KEY (SUPPLIERID) REFERENCES dbo.SUPPLIERS(SUPPLIERID);
END
GO

/* =====================================================================
   2) Trigger log tablolari
   ===================================================================== */
IF OBJECT_ID(N'dbo.ITEMS_PRICE_LOG', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ITEMS_PRICE_LOG
    (
        LOGID       int IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_ITEMS_PRICE_LOG PRIMARY KEY,
        ITEMID      int NOT NULL,
        OLD_PRICE   float NULL,
        NEW_PRICE   float NULL,
        CHANGE_DATE datetime2(7) NOT NULL
            CONSTRAINT DF_ITEMS_PRICE_LOG_CHANGE_DATE DEFAULT (SYSDATETIME())
    );
    CREATE NONCLUSTERED INDEX IX_ITEMS_PRICE_LOG_ITEMID ON dbo.ITEMS_PRICE_LOG(ITEMID);
END
GO

IF OBJECT_ID(N'dbo.ITEMS_NAME_LOG', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ITEMS_NAME_LOG
    (
        LOGID       int IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_ITEMS_NAME_LOG PRIMARY KEY,
        ITEMID      int NOT NULL,
        OLD_NAME    varchar(120) NULL,
        NEW_NAME    varchar(120) NULL,
        CHANGE_DATE datetime2(7) NOT NULL
            CONSTRAINT DF_ITEMS_NAME_LOG_CHANGE_DATE DEFAULT (SYSDATETIME())
    );
    CREATE NONCLUSTERED INDEX IX_ITEMS_NAME_LOG_ITEMID ON dbo.ITEMS_NAME_LOG(ITEMID);
END
GO

IF OBJECT_ID(N'dbo.SUPPLIERS_NAME_LOG', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SUPPLIERS_NAME_LOG
    (
        LOGID               int IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_SUPPLIERS_NAME_LOG PRIMARY KEY,
        SUPPLIERID          int NOT NULL,
        OLD_SUPPLIER_NAME   varchar(50) NULL,
        NEW_SUPPLIER_NAME   varchar(50) NULL,
        CHANGE_DATE         datetime2(7) NOT NULL
            CONSTRAINT DF_SUPPLIERS_NAME_LOG_CHANGE_DATE DEFAULT (SYSDATETIME())
    );
    CREATE NONCLUSTERED INDEX IX_SUPPLIERS_NAME_LOG_SUPPLIERID ON dbo.SUPPLIERS_NAME_LOG(SUPPLIERID);
END
GO

/* =====================================================================
   2.1) Log tablolarinin ana tablolarla Foreign Key iliskileri
        (Yer alan tum tablolar birbiriyle iliskili olacak sarti icin)
   ===================================================================== */
IF NOT EXISTS (SELECT 1
               FROM sys.foreign_keys
               WHERE name = N'FK_ITEMS_PRICE_LOG_ITEMS'
                 AND parent_object_id = OBJECT_ID(N'dbo.ITEMS_PRICE_LOG'))
BEGIN
    ALTER TABLE dbo.ITEMS_PRICE_LOG WITH CHECK
        ADD CONSTRAINT FK_ITEMS_PRICE_LOG_ITEMS
        FOREIGN KEY (ITEMID) REFERENCES dbo.ITEMS(ID) ON DELETE CASCADE;
END
GO

IF NOT EXISTS (SELECT 1
               FROM sys.foreign_keys
               WHERE name = N'FK_ITEMS_NAME_LOG_ITEMS'
                 AND parent_object_id = OBJECT_ID(N'dbo.ITEMS_NAME_LOG'))
BEGIN
    ALTER TABLE dbo.ITEMS_NAME_LOG WITH CHECK
        ADD CONSTRAINT FK_ITEMS_NAME_LOG_ITEMS
        FOREIGN KEY (ITEMID) REFERENCES dbo.ITEMS(ID) ON DELETE CASCADE;
END
GO

IF NOT EXISTS (SELECT 1
               FROM sys.foreign_keys
               WHERE name = N'FK_SUPPLIERS_NAME_LOG_SUPPLIERS'
                 AND parent_object_id = OBJECT_ID(N'dbo.SUPPLIERS_NAME_LOG'))
BEGIN
    ALTER TABLE dbo.SUPPLIERS_NAME_LOG WITH CHECK
        ADD CONSTRAINT FK_SUPPLIERS_NAME_LOG_SUPPLIERS
        FOREIGN KEY (SUPPLIERID) REFERENCES dbo.SUPPLIERS(SUPPLIERID) ON DELETE CASCADE;
END
GO

/* =====================================================================
   3) TRIGGER'LAR
   ===================================================================== */

/* 3.1 Product_price (ITEMS.UNITPRICE) degisim logu */
CREATE OR ALTER TRIGGER dbo.trg_ITEMS_ProductPrice_Log
ON dbo.ITEMS
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.ITEMS_PRICE_LOG (ITEMID, OLD_PRICE, NEW_PRICE, CHANGE_DATE)
    SELECT i.ID, d.UNITPRICE, i.UNITPRICE, SYSDATETIME()
    FROM inserted AS i
    INNER JOIN deleted AS d ON d.ID = i.ID
    WHERE d.UNITPRICE <> i.UNITPRICE;
END
GO

/* 3.2 Product_name (ITEMS.ITEMNAME) degisim logu */
CREATE OR ALTER TRIGGER dbo.trg_ITEMS_ProductName_Log
ON dbo.ITEMS
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.ITEMS_NAME_LOG (ITEMID, OLD_NAME, NEW_NAME, CHANGE_DATE)
    SELECT i.ID, d.ITEMNAME, i.ITEMNAME, SYSDATETIME()
    FROM inserted AS i
    INNER JOIN deleted AS d ON d.ID = i.ID
    WHERE d.ITEMNAME <> i.ITEMNAME;
END
GO

/* 3.3 Supplier_name (SUPPLIERS.SUPPLIERNAME) degisim logu
       Ayrica ITEMS.BRAND alani tedarikcinin yeni adiyla senkronlanir. */
CREATE OR ALTER TRIGGER dbo.trg_SUPPLIERS_SupplierName_Log
ON dbo.SUPPLIERS
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.SUPPLIERS_NAME_LOG (SUPPLIERID, OLD_SUPPLIER_NAME, NEW_SUPPLIER_NAME, CHANGE_DATE)
    SELECT i.SUPPLIERID, d.SUPPLIERNAME, i.SUPPLIERNAME, SYSDATETIME()
    FROM inserted AS i
    INNER JOIN deleted AS d ON d.SUPPLIERID = i.SUPPLIERID
    WHERE d.SUPPLIERNAME <> i.SUPPLIERNAME;

    UPDATE it
    SET it.BRAND = i.SUPPLIERNAME
    FROM dbo.ITEMS AS it
    INNER JOIN inserted AS i ON i.SUPPLIERID = it.SUPPLIERID
    INNER JOIN deleted AS d ON d.SUPPLIERID = i.SUPPLIERID
    WHERE d.SUPPLIERNAME <> i.SUPPLIERNAME;
END
GO

/* 3.4 INSTEAD OF DELETE trigger'i: ITEMS tablosunda silme islemini engeller */
CREATE OR ALTER TRIGGER dbo.trg_ITEMS_InsteadOf_Delete
ON dbo.ITEMS
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM deleted)
    BEGIN
        ;THROW 50001, N'Bu tabloda silme işlemi yapılamaz! (INSTEAD OF DELETE trigger)', 1;
    END
END
GO

/* =====================================================================
   4) ITEMS tablosu mevcut stored procedure'leri (SUPPLIERID destekli)
   ===================================================================== */
CREATE OR ALTER PROCEDURE dbo.sp_Items_Ekle
    @ItemCode   VARCHAR(50),
    @ItemName   VARCHAR(120),
    @UnitPrice  FLOAT,
    @Stock      INT,
    @Category1  VARCHAR(50),
    @Category2  VARCHAR(50),
    @Category3  VARCHAR(50),
    @Category4  VARCHAR(50),
    @Brand      VARCHAR(50),
    @SupplierId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @SupId INT = @SupplierId;

    IF @SupId IS NULL
        SELECT @SupId = SUPPLIERID FROM dbo.SUPPLIERS WHERE SUPPLIERNAME = @Brand;

    IF @SupId IS NULL
        THROW 50002, N'Geçerli bir tedarikçi seçilmelidir.', 1;

    DECLARE @SupplierName VARCHAR(50) =
        (SELECT SUPPLIERNAME FROM dbo.SUPPLIERS WHERE SUPPLIERID = @SupId);

    IF @SupplierName IS NULL
        THROW 50002, N'Seçilen tedarikçi bulunamadı.', 1;

    INSERT INTO dbo.ITEMS
        (ITEMCODE, ITEMNAME, UNITPRICE, STOCK, CATEGORY1, CATEGORY2, CATEGORY3, CATEGORY4, BRAND, SUPPLIERID)
    VALUES
        (@ItemCode, @ItemName, @UnitPrice, @Stock, @Category1, @Category2, @Category3, @Category4, @SupplierName, @SupId);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Items_Guncelle
    @ID         INT,
    @ItemCode   VARCHAR(50),
    @ItemName   VARCHAR(120),
    @UnitPrice  FLOAT,
    @Stock      INT,
    @Category1  VARCHAR(50),
    @Category2  VARCHAR(50),
    @Category3  VARCHAR(50),
    @Category4  VARCHAR(50),
    @Brand      VARCHAR(50),
    @SupplierId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.ITEMS WHERE ID = @ID)
        THROW 50002, N'Güncellenecek ürün bulunamadı.', 1;

    DECLARE @SupId INT = @SupplierId;

    IF @SupId IS NULL
        SELECT @SupId = SUPPLIERID FROM dbo.SUPPLIERS WHERE SUPPLIERNAME = @Brand;

    IF @SupId IS NULL
        THROW 50002, N'Geçerli bir tedarikçi seçilmelidir.', 1;

    DECLARE @SupplierName VARCHAR(50) =
        (SELECT SUPPLIERNAME FROM dbo.SUPPLIERS WHERE SUPPLIERID = @SupId);

    IF @SupplierName IS NULL
        THROW 50002, N'Seçilen tedarikçi bulunamadı.', 1;

    UPDATE dbo.ITEMS
    SET ITEMCODE   = @ItemCode,
        ITEMNAME   = @ItemName,
        UNITPRICE  = @UnitPrice,
        STOCK      = @Stock,
        CATEGORY1  = @Category1,
        CATEGORY2  = @Category2,
        CATEGORY3  = @Category3,
        CATEGORY4  = @Category4,
        BRAND      = @SupplierName,
        SUPPLIERID = @SupId
    WHERE ID = @ID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Items_TumunuListele
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        i.ID,
        i.ITEMCODE,
        i.ITEMNAME,
        i.UNITPRICE,
        i.STOCK,
        i.CATEGORY1,
        i.CATEGORY2,
        i.CATEGORY3,
        i.CATEGORY4,
        i.BRAND,
        i.SUPPLIERID,
        s.SUPPLIERNAME
    FROM dbo.ITEMS AS i
    LEFT JOIN dbo.SUPPLIERS AS s ON s.SUPPLIERID = i.SUPPLIERID
    ORDER BY i.ID;
END
GO

/* =====================================================================
   5) Trigger testleri icin ozel guncelleme procedure'leri
   ===================================================================== */
CREATE OR ALTER PROCEDURE dbo.sp_ITEMS_FiyatGuncelle
    @ID        INT,
    @YeniFiyat FLOAT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.ITEMS WHERE ID = @ID)
        THROW 50002, N'Fiyatı güncellenecek ürün bulunamadı.', 1;

    IF @YeniFiyat IS NULL OR @YeniFiyat <= 0
        THROW 50002, N'Yeni fiyat sıfırdan büyük olmalıdır.', 1;

    UPDATE dbo.ITEMS SET UNITPRICE = @YeniFiyat WHERE ID = @ID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_ITEMS_AdGuncelle
    @ID     INT,
    @YeniAd VARCHAR(120)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.ITEMS WHERE ID = @ID)
        THROW 50002, N'Adı güncellenecek ürün bulunamadı.', 1;

    IF @YeniAd IS NULL OR LTRIM(RTRIM(@YeniAd)) = ''
        THROW 50002, N'Yeni ürün adı boş olamaz.', 1;

    UPDATE dbo.ITEMS SET ITEMNAME = LTRIM(RTRIM(@YeniAd)) WHERE ID = @ID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SUPPLIERS_AdGuncelle
    @SUPPLIERID INT,
    @YeniAd     VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.SUPPLIERS WHERE SUPPLIERID = @SUPPLIERID)
        THROW 50002, N'Adı güncellenecek tedarikçi bulunamadı.', 1;

    IF @YeniAd IS NULL OR LTRIM(RTRIM(@YeniAd)) = ''
        THROW 50002, N'Yeni tedarikçi adı boş olamaz.', 1;

    UPDATE dbo.SUPPLIERS SET SUPPLIERNAME = LTRIM(RTRIM(@YeniAd)) WHERE SUPPLIERID = @SUPPLIERID;
END
GO
