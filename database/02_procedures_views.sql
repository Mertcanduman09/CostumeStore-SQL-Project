/*
================================================================================
  Proje      : Kostum Magazasi E-Ticaret Web Uygulamasi
  Dosya      : database/02_procedures_views.sql
  Veritabani : SQL Server (T-SQL)
  Aciklama   : ITEMS tablosu uzerindeki 4 seviyeli kategori hiyerarsisi icin
               View ve parametreli Stored Procedure (CRUD) yapilari.
================================================================================
*/

USE CostumeStoreDB;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* ============================================================================
   1. VIEW: Urunleri 4 seviyeli kategori ve stok bilgileriyle listeler.
   ============================================================================ */
CREATE OR ALTER VIEW dbo.vw_Items_Kategorili
AS
SELECT
    i.ID        AS UrunID,
    i.ITEMCODE  AS UrunKodu,
    i.ITEMNAME  AS UrunAdi,
    i.UNITPRICE AS BirimFiyat,
    i.STOCK     AS StokMiktari,
    i.BRAND     AS Marka,
    i.CATEGORY1 AS AnaKategori,
    i.CATEGORY2 AS UrunTipi,
    i.CATEGORY3 AS Konsept,
    i.CATEGORY4 AS KarakterModel
FROM dbo.ITEMS AS i;
GO

/* ============================================================================
   2. STORED PROCEDURE: Parametreli Urun Ekleme (sp_Items_Ekle)
   ============================================================================ */
CREATE OR ALTER PROCEDURE dbo.sp_Items_Ekle
    @ItemCode  VARCHAR(50),
    @ItemName  VARCHAR(120),
    @UnitPrice FLOAT,
    @Stock     INT,
    @Category1 VARCHAR(50),
    @Category2 VARCHAR(50),
    @Category3 VARCHAR(50),
    @Category4 VARCHAR(50),
    @Brand     VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.ITEMS
        (ITEMCODE, ITEMNAME, UNITPRICE, STOCK, CATEGORY1, CATEGORY2, CATEGORY3, CATEGORY4, BRAND)
    VALUES
        (@ItemCode, @ItemName, @UnitPrice, @Stock, @Category1, @Category2, @Category3, @Category4, @Brand);
END
GO

/* ============================================================================
   3. STORED PROCEDURE: Parametreli Urun Listeleme (sp_Items_Listele)
   ============================================================================ */
CREATE OR ALTER PROCEDURE dbo.sp_Items_Listele
    @Category1 VARCHAR(50) = NULL,
    @Category2 VARCHAR(50) = NULL,
    @Category3 VARCHAR(50) = NULL,
    @Category4 VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        UrunID,
        UrunKodu,
        UrunAdi,
        BirimFiyat,
        StokMiktari,
        Marka,
        AnaKategori,
        UrunTipi,
        Konsept,
        KarakterModel
    FROM dbo.vw_Items_Kategorili
    WHERE (@Category1 IS NULL OR AnaKategori   = @Category1)
      AND (@Category2 IS NULL OR UrunTipi      = @Category2)
      AND (@Category3 IS NULL OR Konsept       = @Category3)
      AND (@Category4 IS NULL OR KarakterModel = @Category4)
    ORDER BY AnaKategori, UrunTipi, UrunID;
END
GO

/* ============================================================================
   4. STORED PROCEDURE: Parametreli Urun Guncelleme (sp_Items_Guncelle)
   ============================================================================ */
CREATE OR ALTER PROCEDURE dbo.sp_Items_Guncelle
    @ID        INT,
    @ItemCode  VARCHAR(50),
    @ItemName  VARCHAR(120),
    @UnitPrice FLOAT,
    @Stock     INT,
    @Category1 VARCHAR(50),
    @Category2 VARCHAR(50),
    @Category3 VARCHAR(50),
    @Category4 VARCHAR(50),
    @Brand     VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.ITEMS
    SET ITEMCODE  = @ItemCode,
        ITEMNAME  = @ItemName,
        UNITPRICE = @UnitPrice,
        STOCK     = @Stock,
        CATEGORY1 = @Category1,
        CATEGORY2 = @Category2,
        CATEGORY3 = @Category3,
        CATEGORY4 = @Category4,
        BRAND     = @Brand
    WHERE ID = @ID;
END
GO

/* ============================================================================
   5. STORED PROCEDURE: Parametreli Urun Silme (sp_Items_Sil)
   ============================================================================ */
CREATE OR ALTER PROCEDURE dbo.sp_Items_Sil
    @ID INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.ITEMS
    WHERE ID = @ID;
END
GO
