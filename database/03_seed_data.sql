/*
================================================================================
  Proje      : Kostum Magazasi E-Ticaret Web Uygulamasi
  Dosya      : database/03_seed_data.sql
  Veritabani : SQL Server (T-SQL)
  Aciklama   : 6 ana kategori ve 20 urun tipi altinda 40 adet gercekci kostum
               ve cosplay urunu (CATEGORY1..4 + STOCK) ile ornek siparis akisi.
================================================================================
*/

USE CostumeStoreDB;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* ============================================================================
   1. COGRAFI KONUM TABLOLARI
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
   2. KULLANICILAR VE ADRESLER
   ============================================================================ */

INSERT INTO dbo.USERS (USERNAME_, PASSWORD_, NAMESURNAME, EMAIL, GENDER, BIRTHDATE, CREATEDDATE, TELNR1, TELNR2)
VALUES
    ('D_KARAHAN', 'kstm2026!', 'Defne KARAHAN', 'D_KARAHAN@costumestore.com', 'K', '1997-04-12', '2026-01-10 11:20:00', '(532)4182290', '(555)3194481'),
    ('K_DEMIRCI', 'drk9842',   'Kerem DEMİRCİ', 'K_DEMIRCI@costumestore.com', 'E', '1994-09-03', '2026-01-14 15:42:10', '(542)6128834', '(533)7041955'),
    ('S_AYDIN',   'sydn441',   'Selin AYDIN',   'S_AYDIN@costumestore.com',   'K', '2000-11-18', '2026-02-02 09:15:30', '(505)8234711', '(535)9120477'),
    ('B_YALCIN',  'bylc773',   'Burak YALÇIN',  'B_YALCIN@costumestore.com',  'E', '1991-06-25', '2026-02-08 19:05:45', '(536)2945510', '(544)5812209');
GO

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
   3. ITEMS: 40 ADET ZENGIN KOSTUM VE COSPLAY URUNU (CATEGORY1..4 + STOCK)
   ============================================================================ */

INSERT INTO dbo.ITEMS (ITEMCODE, ITEMNAME, UNITPRICE, STOCK, CATEGORY1, CATEGORY2, CATEGORY3, CATEGORY4, BRAND)
VALUES
    /* --- 1. KAFA & YUZ (10 Urun) --- */
    ('KST-KY-001', 'Halloween Michael Myers Lateks Tam Kafa Maskesi',          649.90, 18, 'Kafa & Yüz', 'Maskeler', 'Korku & Slasher',    'Michael Myers',    'Trick or Treat Studios'),
    ('KST-KY-002', 'Çığlık (Scream) Ghostface Klasik Kukuletalı Maske',        349.90, 42, 'Kafa & Yüz', 'Maskeler', 'Korku & Slasher',    'Ghostface',        'Fun World'),
    ('KST-KY-003', '13. Cuma Jason Voorhees Eskitme Hokey Maskesi',            299.90, 35, 'Kafa & Yüz', 'Maskeler', 'Korku & Slasher',    'Jason Voorhees',   'Rubies'),
    ('KST-KY-004', 'Spider-Man Hareketli Gözlü Tam Yüz Kumaş Maske',           579.00, 27, 'Kafa & Yüz', 'Maskeler', 'Süper Kahraman',     'Örümcek Adam',     'Marvel Legends'),
    ('KST-KY-005', 'La Casa de Papel Salvador Dali Plastik Maske',             149.90, 65, 'Kafa & Yüz', 'Maskeler', 'Dizi & Sinema',      'Profesör & Ekip',  'CosplayTR'),
    ('KST-KY-006', 'Naruto Uzumaki Sarı Dikenli Cosplay Peruğu',               429.00, 22, 'Kafa & Yüz', 'Peruklar', 'Anime & Manga',      'Naruto Uzumaki',   'AnimeWear'),
    ('KST-KY-007', 'Harley Quinn Mavi-Pembe İkili At Kuyruğu Peruk',           489.90, 19, 'Kafa & Yüz', 'Peruklar', 'Süper Kahraman',     'Harley Quinn',     'FantasyWear'),
    ('KST-KY-008', 'Harry Potter Hogwarts Seçmen Şapka Kadife Model',          549.00, 24, 'Kafa & Yüz', 'Şapkalar', 'Büyü & Fantastik',   'Harry Potter',     'WizardingProp'),
    ('KST-KY-009', 'Karayip Korsanları Jack Sparrow Deri Görünümlü Şapka',     459.90, 30, 'Kafa & Yüz', 'Şapkalar', 'Tarihsel & Korsan',  'Korsan Kaptanı',   'AtölyeKos'),
    ('KST-KY-010', 'Joker Yüz Boyama ve Yara İzi Özel Efekt Makyaj Seti',      279.90, 50, 'Kafa & Yüz', 'Makyaj',   'Süper Kahraman',     'Joker',            'StageFX'),

    /* --- 2. UST VUCUT (8 Urun) --- */
    ('KST-UV-001', 'Orta Çağ Tapınak Şövalyesi Çelik Görünümlü Göğüs Zırhı',  1549.00,  9, 'Üst Vücut', 'Zırhlar',   'Orta Çağ',           'Orta Çağ Şövalyesi', 'AtölyeKos'),
    ('KST-UV-002', 'Iron Man Mark 85 LED Işıklı Göğüs Zırh Modülü',           1899.00,  7, 'Üst Vücut', 'Zırhlar',   'Süper Kahraman',     'Iron Man',           'Marvel Legends'),
    ('KST-UV-003', 'Star Wars Darth Vader Göğüs Panelli Siyah Pelerin',       1199.90, 14, 'Üst Vücut', 'Pelerinler','Bilim Kurgu',        'Darth Vader',        'Disguise'),
    ('KST-UV-004', 'Drakula Çift Taraflı Saten Vampir Yaka Pelerin',           449.90, 33, 'Üst Vücut', 'Pelerinler','Korku & Gotik',      'Kont Drakula',       'Nocturne'),
    ('KST-UV-005', 'Attack on Titan Keşif Birliği Kısa Cosplay Ceketi',        849.00, 16, 'Üst Vücut', 'Ceketler',  'Anime & Manga',      'Levi Ackerman',      'AnimeWear'),
    ('KST-UV-006', 'Star-Lord Bordo Suni Deri Galaksi Ceketi',                1699.00, 11, 'Üst Vücut', 'Ceketler',  'Bilim Kurgu',        'Star-Lord',          'CosplayTR'),
    ('KST-UV-007', 'Batman Kas Görünümlü Sıkı Baskılı Üst Tişört',             399.90, 40, 'Üst Vücut', 'Tişörtler', 'Süper Kahraman',     'Batman',             'FantasyWear'),
    ('KST-UV-008', 'Akatsuki Kırmızı Bulut Baskılı Uzun Kollu Üst',            469.00, 28, 'Üst Vücut', 'Tişörtler', 'Anime & Manga',      'Itachi Uchiha',      'AnimeWear'),

    /* --- 3. ALT VUCUT (6 Urun) --- */
    ('KST-AV-001', 'Orta Çağ Bağcıklı Keten Viking & Şövalye Pantolonu',       699.00, 21, 'Alt Vücut', 'Pantolonlar', 'Orta Çağ',          'Viking Savaşçısı', 'AtölyeKos'),
    ('KST-AV-002', 'Korsan Kaptanı Çizgili Geniş Paça Dönem Pantolonu',        649.00, 17, 'Alt Vücut', 'Pantolonlar', 'Tarihsel & Korsan', 'Korsan Kaptanı',   'AtölyeKos'),
    ('KST-AV-003', 'Gryffindor Pileli Okul Üniforması Eteği',                  529.90, 26, 'Alt Vücut', 'Etekler',     'Büyü & Fantastik',  'Hermione Granger', 'WizardingProp'),
    ('KST-AV-004', 'Viktorya Dönemi Gotik Dantelli Uzun Kabarık Etek',         899.00, 12, 'Alt Vücut', 'Etekler',     'Korku & Gotik',     'Vampir Kontes',    'Nocturne'),
    ('KST-AV-005', 'Korsan & Silahşor Katlanır Konçlu Suni Deri Çizme',       1249.00, 15, 'Alt Vücut', 'Çizmeler',    'Tarihsel & Korsan', 'Korsan Kaptanı',   'CosplayTR'),
    ('KST-AV-006', 'Darth Vader Parlak Diz Üstü İmparatorluk Çizmesi',        1499.00,  8, 'Alt Vücut', 'Çizmeler',    'Bilim Kurgu',       'Darth Vader',      'Disguise'),

    /* --- 4. TAM BOY KOSTUMLER (6 Urun) --- */
    ('KST-TB-001', 'Spider-Man Yetişkin Tam Boy Likralı Kostüm Tulumu',       1299.90, 25, 'Tam Boy Kostümler', 'Tulumlar',        'Süper Kahraman',   'Örümcek Adam',     'CosplayTR'),
    ('KST-TB-002', 'Deadpool Kemer ve Kılıflı Tam Boy Tulum Kostüm',          1499.00, 14, 'Tam Boy Kostümler', 'Tulumlar',        'Süper Kahraman',   'Deadpool',         'FantasyWear'),
    ('KST-TB-003', 'Wednesday Addams Siyah Yakalı Gotik Elbise Kostümü',       949.90, 29, 'Tam Boy Kostümler', 'Elbiseler',       'Dizi & Sinema',    'Wednesday Addams', 'Nocturne'),
    ('KST-TB-004', 'Elsa Karlar Ülkesi Işıltılı Pelerinli Uzun Elbise',       1149.00, 20, 'Tam Boy Kostümler', 'Elbiseler',       'Büyü & Fantastik', 'Kraliçe Elsa',     'FantasyWear'),
    ('KST-TB-005', 'T-Rex Dinozor Fanlı Yetişkin Şişme Kostüm',               1399.00, 13, 'Tam Boy Kostümler', 'Şişme Kostümler', 'Parti & Komedi',   'T-Rex Dinozor',    'PartyFun'),
    ('KST-TB-006', 'Uzaylı Sırtında Taşınan Yetişkin Şişme Kostüm',           1249.00, 16, 'Tam Boy Kostümler', 'Şişme Kostümler', 'Bilim Kurgu',      'Uzaylı İstilası',  'PartyFun'),

    /* --- 5. AKSESUAR & SILAHLAR (6 Urun) --- */
    ('KST-AK-001', 'Star Wars Işın Kılıcı Ses ve RGB Işık Efektli',           1599.00, 18, 'Aksesuar & Silahlar', 'Kılıçlar',   'Bilim Kurgu',      'Darth Vader',        'Hasbro'),
    ('KST-AK-002', 'Orta Çağ Çift Elli Köpük Şövalye Kılıcı (LARP)',           499.90, 32, 'Aksesuar & Silahlar', 'Kılıçlar',   'Orta Çağ',         'Orta Çağ Şövalyesi', 'AtölyeKos'),
    ('KST-AK-003', 'Harry Potter Mürver Asa Özel Kutusunda Reçine Model',      389.00, 45, 'Aksesuar & Silahlar', 'Asalar',     'Büyü & Fantastik', 'Harry Potter',       'WizardingProp'),
    ('KST-AK-004', 'Kaptan Amerika Vibranyum Metalik Boyalı Kalkan (60 cm)',   999.00, 12, 'Aksesuar & Silahlar', 'Kalkanlar',  'Süper Kahraman',   'Kaptan Amerika',     'Marvel Legends'),
    ('KST-AK-005', 'Viking Ejderha Desenli Ahşap Görünümlü Kalkan',            749.00, 10, 'Aksesuar & Silahlar', 'Kalkanlar',  'Orta Çağ',         'Viking Savaşçısı',   'AtölyeKos'),
    ('KST-AK-006', 'Thanos Sonsuzluk Eldiveni 6 Taşlı LED Işıklı',            1099.00, 14, 'Aksesuar & Silahlar', 'Eldivenler', 'Süper Kahraman',   'Thanos',             'Marvel Legends'),

    /* --- 6. EVCIL HAYVAN KOSTUMLERI (4 Urun) --- */
    ('KST-EH-001', 'Chucky Bıçaklı Köpek Kostümü (Ön Ayaklı Komik Model)',     449.90, 27, 'Evcil Hayvan Kostümleri', 'Köpek Kostümleri', 'Korku & Slasher', 'Chucky',       'PetCosplay'),
    ('KST-EH-002', 'Batman Pelerinli ve Kulaklı Köpek Kostümü',                399.90, 34, 'Evcil Hayvan Kostümleri', 'Köpek Kostümleri', 'Süper Kahraman',  'Batman',       'PetCosplay'),
    ('KST-EH-003', 'Aslan Yelesi Kulaklı Kedi Başlığı Kostümü',                249.90, 48, 'Evcil Hayvan Kostümleri', 'Kedi Kostümleri',  'Parti & Komedi',  'Mini Aslan',   'PetCosplay'),
    ('KST-EH-004', 'Vampir Pelerinli Yaka Kedi Kostümü',                       279.90, 36, 'Evcil Hayvan Kostümleri', 'Kedi Kostümleri',  'Korku & Gotik',   'Kont Drakula', 'PetCosplay');
GO

/* ============================================================================
   4. SIPARISLER, ODEMELER VE FATURALAR
   ============================================================================ */

INSERT INTO dbo.ORDERS (USERID, DATE_, TOTALPRICE, STATUS_, ADDRESSID)
VALUES
    (1, '2026-03-01 20:15:10', 1349.7000, 2, 1),
    (2, '2026-03-04 14:30:22', 1778.9000, 2, 3),
    (3, '2026-03-07 18:45:05', 2077.9000, 2, 5),
    (4, '2026-03-10 11:10:40', 2048.9000, 2, 7);
GO

INSERT INTO dbo.ORDERDETAILS (ORDERID, ITEMID, AMOUNT, UNITPRICE, LINETOTAL)
VALUES
    (1,  1, 1,  649.9000,  649.9000),
    (1,  2, 2,  349.9000,  699.8000),
    (2,  4, 1,  579.0000,  579.0000),
    (2, 13, 1, 1199.9000, 1199.9000),
    (3, 25, 1, 1299.9000, 1299.9000),
    (3, 33, 2,  389.0000,  778.0000),
    (4, 31, 1, 1599.0000, 1599.0000),
    (4, 37, 1,  449.9000,  449.9000);
GO

INSERT INTO dbo.PAYMENTS (ORDERID, PAYMENTTYPE, DATE_, ISOK, APPROVECODE, PAYMENTTOTAL)
VALUES
    (1, 1, '2026-03-01 20:15:12', 1, 'APPRV0000000001', 1349.7000),
    (2, 2, '2026-03-04 14:30:24', 1, 'APPRV0000000002', 1778.9000),
    (3, 1, '2026-03-07 18:45:07', 1, 'APPRV0000000003', 2077.9000),
    (4, 2, '2026-03-10 11:10:42', 1, 'APPRV0000000004', 2048.9000);
GO

INSERT INTO dbo.INVOICES (ORDERID, DATE_, ADDRESSID, CARGOFICHENO, TOTALPRICE)
VALUES
    (1, '2026-03-02 09:30:00', 1, 'CRGF0000000001', 1349.7000),
    (2, '2026-03-05 10:15:00', 3, 'CRGF0000000002', 1778.9000),
    (3, '2026-03-08 09:45:00', 5, 'CRGF0000000003', 2077.9000),
    (4, '2026-03-11 10:00:00', 7, 'CRGF0000000004', 2048.9000);
GO

INSERT INTO dbo.INVOICEDETAILS (INVOICEID, ORDERDETAILID, ITEMID, AMOUNT, UNITPRICE, LINETOTAL)
VALUES
    (1, 1,  1, 1,  649.9000,  649.9000),
    (1, 2,  2, 2,  349.9000,  699.8000),
    (2, 3,  4, 1,  579.0000,  579.0000),
    (2, 4, 13, 1, 1199.9000, 1199.9000),
    (3, 5, 25, 1, 1299.9000, 1299.9000),
    (3, 6, 33, 2,  389.0000,  778.0000),
    (4, 7, 31, 1, 1599.0000, 1599.0000),
    (4, 8, 37, 1,  449.9000,  449.9000);
GO
