/*
================================================================================
  Proje      : Kostum Magazasi E-Ticaret Web Uygulamasi
  Dosya      : database/02_seed_data.sql
  Veritabani : SQL Server (T-SQL)
  Aciklama   : Kostum Magazasi e-ticaret sistemi icin baslangic ornek verileri.
================================================================================
*/

USE CostumeStoreDB;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* ============================================================================
   1. COGRAFI KONUM TABLOLARI (COUNTRIES, CITIES, TOWNS, DISTRICTS)
   ============================================================================ */

INSERT INTO dbo.COUNTRIES (COUNTRY)
VALUES ('TÜRKİYE');
GO

INSERT INTO dbo.CITIES (COUNTRYID, CITY)
VALUES
    (1, 'İSTANBUL'),
    (1, 'ANKARA'),
    (1, 'İZMİR');
GO

/* Not: TOWNS.ID IDENTITY degildir; ilce ID degerleri acikca verilir. */
INSERT INTO dbo.TOWNS (ID, CITYID, TOWN)
VALUES
    (1, 1, 'KADIKÖY'),
    (2, 1, 'BEŞİKTAŞ'),
    (3, 2, 'ÇANKAYA'),
    (4, 3, 'BORNOVA');
GO

INSERT INTO dbo.DISTRICTS (TOWNID, DISTRICT)
VALUES
    (1, 'CAFERAĞA MAH.'),
    (2, 'LEVENT MAH.'),
    (3, 'BAHÇELİEVLER MAH.'),
    (4, 'ERZENE MAH.');
GO

/* ============================================================================
   2. KULLANICILAR (USERS)
   ============================================================================ */

INSERT INTO dbo.USERS (USERNAME_, PASSWORD_, NAMESURNAME, EMAIL, GENDER, BIRTHDATE, CREATEDDATE, TELNR1, TELNR2)
VALUES
    ('D_KARAHAN', 'kstm2026!', 'Defne KARAHAN', 'D_KARAHAN@costumestore.com', 'K', '1997-04-12', '2026-01-10 11:20:00', '(532)4182290', '(555)3194481'),
    ('K_DEMIRCI', 'drk9842',   'Kerem DEMİRCİ', 'K_DEMIRCI@costumestore.com', 'E', '1994-09-03', '2026-01-14 15:42:10', '(542)6128834', '(533)7041955'),
    ('S_AYDIN',   'sydn441',   'Selin AYDIN',   'S_AYDIN@costumestore.com',   'K', '2000-11-18', '2026-02-02 09:15:30', '(505)8234711', '(535)9120477'),
    ('B_YALCIN',  'bylc773',   'Burak YALÇIN',  'B_YALCIN@costumestore.com',  'E', '1991-06-25', '2026-02-08 19:05:45', '(536)2945510', '(544)5812209');
GO

/* ============================================================================
   3. ADRESLER (ADDRESS)
   ============================================================================ */

INSERT INTO dbo.ADDRESS (USERID, COUNTRYID, CITYID, TOWNID, DISTRICTID, POSTALCODE, ADDRESSTEXT)
VALUES
    (1, 1, 1, 1, 1, '34710', 'CAFERAĞA MAH. MODA CAD. NO:24 34710 KADIKÖY/İSTANBUL'),
    (1, 1, 2, 3, 3, '06490', 'BAHÇELİEVLER MAH. 7. CAD. NO:12 06490 ÇANKAYA/ANKARA'),
    (2, 1, 1, 2, 2, '34330', 'LEVENT MAH. ÇARŞI SOKAK NO:8 34330 BEŞİKTAŞ/İSTANBUL'),
    (2, 1, 1, 1, 1, '34710', 'CAFERAĞA MAH. BAHARİYE CAD. NO:55 34710 KADIKÖY/İSTANBUL'),
    (3, 1, 2, 3, 3, '06490', 'BAHÇELİEVLER MAH. 54. SOKAK NO:19 06490 ÇANKAYA/ANKARA'),
    (3, 1, 3, 4, 4, '35040', 'ERZENE MAH. GENÇLİK CAD. NO:31 35040 BORNOVA/İZMİR'),
    (4, 1, 3, 4, 4, '35040', 'ERZENE MAH. 114. SOKAK NO:5 35040 BORNOVA/İZMİR'),
    (4, 1, 1, 2, 2, '34330', 'LEVENT MAH. KARANFİL SOKAK NO:14 34330 BEŞİKTAŞ/İSTANBUL');
GO

/* ============================================================================
   4. KOSTUM VE AKSESUAR URUNLERI (ITEMS)
   ============================================================================ */

INSERT INTO dbo.ITEMS (ITEMCODE, ITEMNAME, UNITPRICE, CATEGORY1, CATEGORY2, CATEGORY3, CATEGORY4, BRAND)
VALUES
    ('KST-101', 'ORUMCEK ADAM YETISKIN KOSTUMU (M)',  1299.90, 'KOSTUM',   'SUPER KAHRAMAN',  'MARVEL',    'YETISKIN M',  'COSPLAYTR'),
    ('KST-102', 'BATMAN PELERINLI KOSTUM SETI (L)',   1599.50, 'KOSTUM',   'SUPER KAHRAMAN',  'DC COMICS', 'YETISKIN L',  'FANTASYWEAR'),
    ('KST-201', 'VAMPIR KONTES ELBISE KOSTUMU (S)',   1149.00, 'KOSTUM',   'CADILAR BAYRAMI', 'KORKU',     'KADIN S',     'NOCTURNE'),
    ('KST-202', 'ORTACAG SOVALYE ZIRH KOSTUMU (XL)',  1849.00, 'KOSTUM',   'TARIHI',          'ORTACAG',   'ERKEK XL',    'ATOLYEKOS'),
    ('KST-301', 'SAMURAY SAVASCI KOSTUMU (M)',        1450.00, 'KOSTUM',   'ANIME VE OYUN',   'UZAKDOGU',  'UNISEX M',    'COSPLAYTR'),
    ('AKS-401', 'CADILAR BAYRAMI LED MASKE',           299.90, 'AKSESUAR', 'CADILAR BAYRAMI', 'MASKE',     'STANDART',    'NOCTURNE');
GO

/* ============================================================================
   5. SIPARISLER VE SIPARIS DETAYLARI (ORDERS & ORDERDETAILS)
   ============================================================================ */

INSERT INTO dbo.ORDERS (USERID, DATE_, TOTALPRICE, STATUS_, ADDRESSID)
VALUES
    (1, '2026-03-01 20:15:10', 1899.7000, 2, 1),
    (2, '2026-03-04 14:30:22', 3049.5000, 2, 3),
    (3, '2026-03-07 18:45:05', 2597.9000, 2, 5),
    (4, '2026-03-10 11:10:40', 3148.9000, 2, 7);
GO

INSERT INTO dbo.ORDERDETAILS (ORDERID, ITEMID, AMOUNT, UNITPRICE, LINETOTAL)
VALUES
    (1, 1, 1, 1299.9000, 1299.9000),
    (1, 6, 2,  299.9000,  599.8000),
    (2, 2, 1, 1599.5000, 1599.5000),
    (2, 5, 1, 1450.0000, 1450.0000),
    (3, 3, 2, 1149.0000, 2298.0000),
    (3, 6, 1,  299.9000,  299.9000),
    (4, 4, 1, 1849.0000, 1849.0000),
    (4, 1, 1, 1299.9000, 1299.9000);
GO

/* ============================================================================
   6. ODEMELER (PAYMENTS) - %50 PaymentType 1 / %50 PaymentType 2
   ============================================================================ */

INSERT INTO dbo.PAYMENTS (ORDERID, PAYMENTTYPE, DATE_, ISOK, APPROVECODE, PAYMENTTOTAL)
VALUES
    (1, 1, '2026-03-01 20:15:12', 1, 'APPRV0000000001', 1899.7000),
    (2, 2, '2026-03-04 14:30:24', 1, 'APPRV0000000002', 3049.5000),
    (3, 1, '2026-03-07 18:45:07', 1, 'APPRV0000000003', 2597.9000),
    (4, 2, '2026-03-10 11:10:42', 1, 'APPRV0000000004', 3148.9000);
GO

/* ============================================================================
   7. FATURALAR VE FATURA DETAYLARI (INVOICES & INVOICEDETAILS)
   ============================================================================ */

INSERT INTO dbo.INVOICES (ORDERID, DATE_, ADDRESSID, CARGOFICHENO, TOTALPRICE)
VALUES
    (1, '2026-03-02 09:30:00', 1, 'CRGF0000000001', 1899.7000),
    (2, '2026-03-05 10:15:00', 3, 'CRGF0000000002', 3049.5000),
    (3, '2026-03-08 09:45:00', 5, 'CRGF0000000003', 2597.9000),
    (4, '2026-03-11 10:00:00', 7, 'CRGF0000000004', 3148.9000);
GO

INSERT INTO dbo.INVOICEDETAILS (INVOICEID, ORDERDETAILID, ITEMID, AMOUNT, UNITPRICE, LINETOTAL)
VALUES
    (1, 1, 1, 1, 1299.9000, 1299.9000),
    (1, 2, 6, 2,  299.9000,  599.8000),
    (2, 3, 2, 1, 1599.5000, 1599.5000),
    (2, 4, 5, 1, 1450.0000, 1450.0000),
    (3, 5, 3, 2, 1149.0000, 2298.0000),
    (3, 6, 6, 1,  299.9000,  299.9000),
    (4, 7, 4, 1, 1849.0000, 1849.0000),
    (4, 8, 1, 1, 1299.9000, 1299.9000);
GO
