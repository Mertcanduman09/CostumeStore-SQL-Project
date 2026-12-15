/* =====================================================================
   CostumeStoreDB - Tablo CRUD Stored Procedure'leri
   Dosya: database/07_crud_stored_procedures.sql
   ---------------------------------------------------------------------
   Her tablo icin: Listele (Read), Ekle (Create), Guncelle (Update), Sil (Delete)
   Not: ITEMS tablosunun procedure'leri database/06_triggers_and_tables.sql icindedir.
   ===================================================================== */
USE [CostumeStoreDB];
GO

SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

/* =====================================================================
   COUNTRIES
   ===================================================================== */
CREATE OR ALTER PROCEDURE dbo.sp_COUNTRIES_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ID, COUNTRY FROM dbo.COUNTRIES ORDER BY ID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_COUNTRIES_Ekle
    @COUNTRY varchar(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.COUNTRIES (COUNTRY) VALUES (@COUNTRY);
    SELECT CAST(SCOPE_IDENTITY() AS int) AS YeniID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_COUNTRIES_Guncelle
    @ID      tinyint,
    @COUNTRY varchar(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.COUNTRIES SET COUNTRY = @COUNTRY WHERE ID = @ID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_COUNTRIES_Sil
    @ID tinyint
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.COUNTRIES WHERE ID = @ID;
END
GO

/* =====================================================================
   CITIES
   ===================================================================== */
CREATE OR ALTER PROCEDURE dbo.sp_CITIES_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ID, COUNTRYID, CITY FROM dbo.CITIES ORDER BY ID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_CITIES_Ekle
    @COUNTRYID tinyint = NULL,
    @CITY      varchar(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.CITIES (COUNTRYID, CITY) VALUES (@COUNTRYID, @CITY);
    SELECT CAST(SCOPE_IDENTITY() AS int) AS YeniID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_CITIES_Guncelle
    @ID        smallint,
    @COUNTRYID tinyint = NULL,
    @CITY      varchar(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.CITIES SET COUNTRYID = @COUNTRYID, CITY = @CITY WHERE ID = @ID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_CITIES_Sil
    @ID smallint
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.CITIES WHERE ID = @ID;
END
GO

/* =====================================================================
   TOWNS (ID kolonu IDENTITY degildir, ekleme sirasinda elle verilir)
   ===================================================================== */
CREATE OR ALTER PROCEDURE dbo.sp_TOWNS_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ID, CITYID, TOWN FROM dbo.TOWNS ORDER BY ID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_TOWNS_Ekle
    @ID     int,
    @CITYID smallint = NULL,
    @TOWN   varchar(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.TOWNS (ID, CITYID, TOWN) VALUES (@ID, @CITYID, @TOWN);
    SELECT @ID AS YeniID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_TOWNS_Guncelle
    @ID     int,
    @CITYID smallint = NULL,
    @TOWN   varchar(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.TOWNS SET CITYID = @CITYID, TOWN = @TOWN WHERE ID = @ID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_TOWNS_Sil
    @ID int
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.TOWNS WHERE ID = @ID;
END
GO

/* =====================================================================
   DISTRICTS
   ===================================================================== */
CREATE OR ALTER PROCEDURE dbo.sp_DISTRICTS_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ID, TOWNID, DISTRICT FROM dbo.DISTRICTS ORDER BY ID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_DISTRICTS_TownAra
    @TOWNID int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ID, DISTRICT FROM dbo.DISTRICTS WHERE TOWNID = @TOWNID ORDER BY DISTRICT;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_DISTRICTS_Ekle
    @TOWNID   int = NULL,
    @DISTRICT varchar(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.DISTRICTS (TOWNID, DISTRICT) VALUES (@TOWNID, @DISTRICT);
    SELECT CAST(SCOPE_IDENTITY() AS int) AS YeniID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_DISTRICTS_Guncelle
    @ID       int,
    @TOWNID   int = NULL,
    @DISTRICT varchar(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.DISTRICTS SET TOWNID = @TOWNID, DISTRICT = @DISTRICT WHERE ID = @ID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_DISTRICTS_Sil
    @ID int
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.DISTRICTS WHERE ID = @ID;
END
GO

/* =====================================================================
   USERS
   ===================================================================== */
CREATE OR ALTER PROCEDURE dbo.sp_USERS_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ID, USERNAME_, PASSWORD_, NAMESURNAME, EMAIL, GENDER, BIRTHDATE, CREATEDDATE, TELNR1, TELNR2
    FROM dbo.USERS
    ORDER BY ID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_USERS_Ekle
    @USERNAME_   varchar(50) = NULL,
    @PASSWORD_   varchar(50) = NULL,
    @NAMESURNAME varchar(100) = NULL,
    @EMAIL       varchar(100) = NULL,
    @GENDER      varchar(1) = NULL,
    @BIRTHDATE   date = NULL,
    @CREATEDDATE datetime = NULL,
    @TELNR1      varchar(15) = NULL,
    @TELNR2      varchar(15) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.USERS (USERNAME_, PASSWORD_, NAMESURNAME, EMAIL, GENDER, BIRTHDATE, CREATEDDATE, TELNR1, TELNR2)
    VALUES (@USERNAME_, @PASSWORD_, @NAMESURNAME, @EMAIL, @GENDER, @BIRTHDATE, @CREATEDDATE, @TELNR1, @TELNR2);
    SELECT CAST(SCOPE_IDENTITY() AS int) AS YeniID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_USERS_Guncelle
    @ID          int,
    @USERNAME_   varchar(50) = NULL,
    @PASSWORD_   varchar(50) = NULL,
    @NAMESURNAME varchar(100) = NULL,
    @EMAIL       varchar(100) = NULL,
    @GENDER      varchar(1) = NULL,
    @BIRTHDATE   date = NULL,
    @CREATEDDATE datetime = NULL,
    @TELNR1      varchar(15) = NULL,
    @TELNR2      varchar(15) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.USERS
    SET USERNAME_   = @USERNAME_,
        PASSWORD_   = @PASSWORD_,
        NAMESURNAME = @NAMESURNAME,
        EMAIL       = @EMAIL,
        GENDER      = @GENDER,
        BIRTHDATE   = @BIRTHDATE,
        CREATEDDATE = @CREATEDDATE,
        TELNR1      = @TELNR1,
        TELNR2      = @TELNR2
    WHERE ID = @ID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_USERS_Sil
    @ID int
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.USERS WHERE ID = @ID;
END
GO

/* =====================================================================
   ADDRESS
   ===================================================================== */
CREATE OR ALTER PROCEDURE dbo.sp_ADDRESS_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ID, USERID, COUNTRYID, CITYID, TOWNID, DISTRICTID, POSTALCODE, ADDRESSTEXT, ADDRESSTITLE
    FROM dbo.ADDRESS
    ORDER BY ID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_ADDRESS_Ekle
    @USERID      int = NULL,
    @COUNTRYID   tinyint = NULL,
    @CITYID      smallint = NULL,
    @TOWNID      int = NULL,
    @DISTRICTID  int = NULL,
    @POSTALCODE  varchar(10) = NULL,
    @ADDRESSTEXT varchar(500) = NULL,
    @ADDRESSTITLE varchar(50)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.ADDRESS (USERID, COUNTRYID, CITYID, TOWNID, DISTRICTID, POSTALCODE, ADDRESSTEXT, ADDRESSTITLE)
    VALUES (@USERID, @COUNTRYID, @CITYID, @TOWNID, @DISTRICTID, @POSTALCODE, @ADDRESSTEXT, @ADDRESSTITLE);
    SELECT CAST(SCOPE_IDENTITY() AS int) AS YeniID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_ADDRESS_Guncelle
    @ID          int,
    @USERID      int = NULL,
    @COUNTRYID   tinyint = NULL,
    @CITYID      smallint = NULL,
    @TOWNID      int = NULL,
    @DISTRICTID  int = NULL,
    @POSTALCODE  varchar(10) = NULL,
    @ADDRESSTEXT varchar(500) = NULL,
    @ADDRESSTITLE varchar(50)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.ADDRESS
    SET USERID      = @USERID,
        COUNTRYID   = @COUNTRYID,
        CITYID      = @CITYID,
        TOWNID      = @TOWNID,
        DISTRICTID  = @DISTRICTID,
        POSTALCODE  = @POSTALCODE,
        ADDRESSTEXT = @ADDRESSTEXT,
        ADDRESSTITLE = @ADDRESSTITLE
    WHERE ID = @ID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_ADDRESS_Sil
    @ID int
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.ADDRESS WHERE ID = @ID;
END
GO

/* =====================================================================
   SUPPLIERS
   ===================================================================== */
CREATE OR ALTER PROCEDURE dbo.sp_SUPPLIERS_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT SUPPLIERID, SUPPLIERNAME FROM dbo.SUPPLIERS ORDER BY SUPPLIERID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SUPPLIERS_Ekle
    @SUPPLIERNAME varchar(50)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.SUPPLIERS (SUPPLIERNAME) VALUES (@SUPPLIERNAME);
    SELECT CAST(SCOPE_IDENTITY() AS int) AS YeniID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SUPPLIERS_Guncelle
    @SUPPLIERID   int,
    @SUPPLIERNAME varchar(50)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.SUPPLIERS SET SUPPLIERNAME = @SUPPLIERNAME WHERE SUPPLIERID = @SUPPLIERID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SUPPLIERS_Sil
    @SUPPLIERID int
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.SUPPLIERS WHERE SUPPLIERID = @SUPPLIERID;
END
GO

/* =====================================================================
   ORDERS
   ===================================================================== */
CREATE OR ALTER PROCEDURE dbo.sp_ORDERS_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ID, USERID, DATE_, TOTALPRICE, STATUS_, ADDRESSID FROM dbo.ORDERS ORDER BY ID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_ORDERS_Ekle
    @USERID     int = NULL,
    @DATE_      datetime = NULL,
    @TOTALPRICE decimal(18,4) = NULL,
    @STATUS_    tinyint = NULL,
    @ADDRESSID  int = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.ORDERS (USERID, DATE_, TOTALPRICE, STATUS_, ADDRESSID)
    VALUES (@USERID, @DATE_, @TOTALPRICE, @STATUS_, @ADDRESSID);
    SELECT CAST(SCOPE_IDENTITY() AS int) AS YeniID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_ORDERS_Guncelle
    @ID         int,
    @USERID     int = NULL,
    @DATE_      datetime = NULL,
    @TOTALPRICE decimal(18,4) = NULL,
    @STATUS_    tinyint = NULL,
    @ADDRESSID  int = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.ORDERS
    SET USERID     = @USERID,
        DATE_      = @DATE_,
        TOTALPRICE = @TOTALPRICE,
        STATUS_    = @STATUS_,
        ADDRESSID  = @ADDRESSID
    WHERE ID = @ID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_ORDERS_Sil
    @ID int
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.ORDERS WHERE ID = @ID;
END
GO

/* =====================================================================
   ORDERDETAILS
   ===================================================================== */
CREATE OR ALTER PROCEDURE dbo.sp_ORDERDETAILS_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ID, ORDERID, ITEMID, AMOUNT, UNITPRICE, LINETOTAL FROM dbo.ORDERDETAILS ORDER BY ID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_ORDERDETAILS_Ekle
    @ORDERID   int = NULL,
    @ITEMID    int = NULL,
    @AMOUNT    int = NULL,
    @UNITPRICE decimal(18,4) = NULL,
    @LINETOTAL decimal(18,4) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.ORDERDETAILS (ORDERID, ITEMID, AMOUNT, UNITPRICE, LINETOTAL)
    VALUES (@ORDERID, @ITEMID, @AMOUNT, @UNITPRICE, @LINETOTAL);
    SELECT CAST(SCOPE_IDENTITY() AS int) AS YeniID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_ORDERDETAILS_Guncelle
    @ID        int,
    @ORDERID   int = NULL,
    @ITEMID    int = NULL,
    @AMOUNT    int = NULL,
    @UNITPRICE decimal(18,4) = NULL,
    @LINETOTAL decimal(18,4) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.ORDERDETAILS
    SET ORDERID   = @ORDERID,
        ITEMID    = @ITEMID,
        AMOUNT    = @AMOUNT,
        UNITPRICE = @UNITPRICE,
        LINETOTAL = @LINETOTAL
    WHERE ID = @ID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_ORDERDETAILS_Sil
    @ID int
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.ORDERDETAILS WHERE ID = @ID;
END
GO

/* =====================================================================
   PAYMENTS
   ===================================================================== */
CREATE OR ALTER PROCEDURE dbo.sp_PAYMENTS_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ID, ORDERID, PAYMENTTYPE, DATE_, ISOK, APPROVECODE, PAYMENTTOTAL FROM dbo.PAYMENTS ORDER BY ID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_PAYMENTS_Ekle
    @ORDERID      int = NULL,
    @PAYMENTTYPE  tinyint = NULL,
    @DATE_        datetime = NULL,
    @ISOK         bit = NULL,
    @APPROVECODE  varchar(100) = NULL,
    @PAYMENTTOTAL decimal(18,4) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.PAYMENTS (ORDERID, PAYMENTTYPE, DATE_, ISOK, APPROVECODE, PAYMENTTOTAL)
    VALUES (@ORDERID, @PAYMENTTYPE, @DATE_, @ISOK, @APPROVECODE, @PAYMENTTOTAL);
    SELECT CAST(SCOPE_IDENTITY() AS int) AS YeniID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_PAYMENTS_Guncelle
    @ID           int,
    @ORDERID      int = NULL,
    @PAYMENTTYPE  tinyint = NULL,
    @DATE_        datetime = NULL,
    @ISOK         bit = NULL,
    @APPROVECODE  varchar(100) = NULL,
    @PAYMENTTOTAL decimal(18,4) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.PAYMENTS
    SET ORDERID      = @ORDERID,
        PAYMENTTYPE  = @PAYMENTTYPE,
        DATE_        = @DATE_,
        ISOK         = @ISOK,
        APPROVECODE  = @APPROVECODE,
        PAYMENTTOTAL = @PAYMENTTOTAL
    WHERE ID = @ID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_PAYMENTS_Sil
    @ID int
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.PAYMENTS WHERE ID = @ID;
END
GO

/* =====================================================================
   INVOICES (NETTOTAL ve VATAMOUNT hesaplanmis sutunlardir)
   ===================================================================== */
CREATE OR ALTER PROCEDURE dbo.sp_INVOICES_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ID, ORDERID, DATE_, ADDRESSID, CARGOFICHENO, TOTALPRICE, VATRATE, NETTOTAL, VATAMOUNT
    FROM dbo.INVOICES
    ORDER BY ID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_INVOICES_Ekle
    @ORDERID     int = NULL,
    @DATE_       datetime = NULL,
    @ADDRESSID   int = NULL,
    @CARGOFICHENO varchar(20) = NULL,
    @TOTALPRICE  decimal(18,4) = NULL,
    @VATRATE     decimal(5,2)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.INVOICES (ORDERID, DATE_, ADDRESSID, CARGOFICHENO, TOTALPRICE, VATRATE)
    VALUES (@ORDERID, @DATE_, @ADDRESSID, @CARGOFICHENO, @TOTALPRICE, @VATRATE);
    SELECT CAST(SCOPE_IDENTITY() AS int) AS YeniID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_INVOICES_Guncelle
    @ID          int,
    @ORDERID     int = NULL,
    @DATE_       datetime = NULL,
    @ADDRESSID   int = NULL,
    @CARGOFICHENO varchar(20) = NULL,
    @TOTALPRICE  decimal(18,4) = NULL,
    @VATRATE     decimal(5,2)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.INVOICES
    SET ORDERID      = @ORDERID,
        DATE_        = @DATE_,
        ADDRESSID    = @ADDRESSID,
        CARGOFICHENO = @CARGOFICHENO,
        TOTALPRICE   = @TOTALPRICE,
        VATRATE      = @VATRATE
    WHERE ID = @ID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_INVOICES_Sil
    @ID int
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.INVOICES WHERE ID = @ID;
END
GO

/* =====================================================================
   INVOICEDETAILS
   ===================================================================== */
CREATE OR ALTER PROCEDURE dbo.sp_INVOICEDETAILS_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ID, INVOICEID, ORDERDETAILID, ITEMID, AMOUNT, UNITPRICE, LINETOTAL FROM dbo.INVOICEDETAILS ORDER BY ID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_INVOICEDETAILS_Ekle
    @INVOICEID     int = NULL,
    @ORDERDETAILID int = NULL,
    @ITEMID        int = NULL,
    @AMOUNT        int = NULL,
    @UNITPRICE     decimal(18,4) = NULL,
    @LINETOTAL     decimal(18,4) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.INVOICEDETAILS (INVOICEID, ORDERDETAILID, ITEMID, AMOUNT, UNITPRICE, LINETOTAL)
    VALUES (@INVOICEID, @ORDERDETAILID, @ITEMID, @AMOUNT, @UNITPRICE, @LINETOTAL);
    SELECT CAST(SCOPE_IDENTITY() AS int) AS YeniID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_INVOICEDETAILS_Guncelle
    @ID            int,
    @INVOICEID     int = NULL,
    @ORDERDETAILID int = NULL,
    @ITEMID        int = NULL,
    @AMOUNT        int = NULL,
    @UNITPRICE     decimal(18,4) = NULL,
    @LINETOTAL     decimal(18,4) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.INVOICEDETAILS
    SET INVOICEID     = @INVOICEID,
        ORDERDETAILID = @ORDERDETAILID,
        ITEMID        = @ITEMID,
        AMOUNT        = @AMOUNT,
        UNITPRICE     = @UNITPRICE,
        LINETOTAL     = @LINETOTAL
    WHERE ID = @ID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_INVOICEDETAILS_Sil
    @ID int
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.INVOICEDETAILS WHERE ID = @ID;
END
GO

/* =====================================================================
   ITEMS_PRICE_LOG (trigger log tablosu)
   ===================================================================== */
CREATE OR ALTER PROCEDURE dbo.sp_ITEMS_PRICE_LOG_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT l.LOGID, l.ITEMID, i.ITEMCODE, i.ITEMNAME, l.OLD_PRICE, l.NEW_PRICE, l.CHANGE_DATE
    FROM dbo.ITEMS_PRICE_LOG AS l
    LEFT JOIN dbo.ITEMS AS i ON i.ID = l.ITEMID
    ORDER BY l.LOGID DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_ITEMS_PRICE_LOG_Ekle
    @ITEMID      int,
    @OLD_PRICE   float = NULL,
    @NEW_PRICE   float = NULL,
    @CHANGE_DATE datetime2(7) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.ITEMS_PRICE_LOG (ITEMID, OLD_PRICE, NEW_PRICE, CHANGE_DATE)
    VALUES (@ITEMID, @OLD_PRICE, @NEW_PRICE, ISNULL(@CHANGE_DATE, SYSDATETIME()));
    SELECT CAST(SCOPE_IDENTITY() AS int) AS YeniID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_ITEMS_PRICE_LOG_Guncelle
    @LOGID       int,
    @ITEMID      int,
    @OLD_PRICE   float = NULL,
    @NEW_PRICE   float = NULL,
    @CHANGE_DATE datetime2(7)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.ITEMS_PRICE_LOG
    SET ITEMID      = @ITEMID,
        OLD_PRICE   = @OLD_PRICE,
        NEW_PRICE   = @NEW_PRICE,
        CHANGE_DATE = @CHANGE_DATE
    WHERE LOGID = @LOGID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_ITEMS_PRICE_LOG_Sil
    @LOGID int
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.ITEMS_PRICE_LOG WHERE LOGID = @LOGID;
END
GO

/* =====================================================================
   ITEMS_NAME_LOG (trigger log tablosu)
   ===================================================================== */
CREATE OR ALTER PROCEDURE dbo.sp_ITEMS_NAME_LOG_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT l.LOGID, l.ITEMID, i.ITEMCODE, i.ITEMNAME, l.OLD_NAME, l.NEW_NAME, l.CHANGE_DATE
    FROM dbo.ITEMS_NAME_LOG AS l
    LEFT JOIN dbo.ITEMS AS i ON i.ID = l.ITEMID
    ORDER BY l.LOGID DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_ITEMS_NAME_LOG_Ekle
    @ITEMID      int,
    @OLD_NAME    varchar(120) = NULL,
    @NEW_NAME    varchar(120) = NULL,
    @CHANGE_DATE datetime2(7) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.ITEMS_NAME_LOG (ITEMID, OLD_NAME, NEW_NAME, CHANGE_DATE)
    VALUES (@ITEMID, @OLD_NAME, @NEW_NAME, ISNULL(@CHANGE_DATE, SYSDATETIME()));
    SELECT CAST(SCOPE_IDENTITY() AS int) AS YeniID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_ITEMS_NAME_LOG_Guncelle
    @LOGID       int,
    @ITEMID      int,
    @OLD_NAME    varchar(120) = NULL,
    @NEW_NAME    varchar(120) = NULL,
    @CHANGE_DATE datetime2(7)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.ITEMS_NAME_LOG
    SET ITEMID      = @ITEMID,
        OLD_NAME    = @OLD_NAME,
        NEW_NAME    = @NEW_NAME,
        CHANGE_DATE = @CHANGE_DATE
    WHERE LOGID = @LOGID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_ITEMS_NAME_LOG_Sil
    @LOGID int
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.ITEMS_NAME_LOG WHERE LOGID = @LOGID;
END
GO

/* =====================================================================
   SUPPLIERS_NAME_LOG (trigger log tablosu)
   ===================================================================== */
CREATE OR ALTER PROCEDURE dbo.sp_SUPPLIERS_NAME_LOG_Listele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT l.LOGID, l.SUPPLIERID, s.SUPPLIERNAME, l.OLD_SUPPLIER_NAME, l.NEW_SUPPLIER_NAME, l.CHANGE_DATE
    FROM dbo.SUPPLIERS_NAME_LOG AS l
    LEFT JOIN dbo.SUPPLIERS AS s ON s.SUPPLIERID = l.SUPPLIERID
    ORDER BY l.LOGID DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SUPPLIERS_NAME_LOG_Ekle
    @SUPPLIERID          int,
    @OLD_SUPPLIER_NAME   varchar(50) = NULL,
    @NEW_SUPPLIER_NAME   varchar(50) = NULL,
    @CHANGE_DATE         datetime2(7) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.SUPPLIERS_NAME_LOG (SUPPLIERID, OLD_SUPPLIER_NAME, NEW_SUPPLIER_NAME, CHANGE_DATE)
    VALUES (@SUPPLIERID, @OLD_SUPPLIER_NAME, @NEW_SUPPLIER_NAME, ISNULL(@CHANGE_DATE, SYSDATETIME()));
    SELECT CAST(SCOPE_IDENTITY() AS int) AS YeniID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SUPPLIERS_NAME_LOG_Guncelle
    @LOGID               int,
    @SUPPLIERID          int,
    @OLD_SUPPLIER_NAME   varchar(50) = NULL,
    @NEW_SUPPLIER_NAME   varchar(50) = NULL,
    @CHANGE_DATE         datetime2(7)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.SUPPLIERS_NAME_LOG
    SET SUPPLIERID        = @SUPPLIERID,
        OLD_SUPPLIER_NAME = @OLD_SUPPLIER_NAME,
        NEW_SUPPLIER_NAME = @NEW_SUPPLIER_NAME,
        CHANGE_DATE       = @CHANGE_DATE
    WHERE LOGID = @LOGID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SUPPLIERS_NAME_LOG_Sil
    @LOGID int
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.SUPPLIERS_NAME_LOG WHERE LOGID = @LOGID;
END
GO
