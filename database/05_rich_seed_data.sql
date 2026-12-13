/*
================================================================================
  Proje      : Kostum Magazasi E-Ticaret Web Uygulamasi
  Dosya      : database/05_rich_seed_data.sql
  Veritabani : SQL Server (T-SQL)
  Aciklama   : Mevcut 40 ITEMS kaydini koruyarak +85 yeni urun (toplam 125),
               120 gercekci Turk musteri, 250 coklu adres ve 250 matematiksel
               olarak tutarli siparis / odeme / fatura verisi olusturur.
================================================================================
*/

USE CostumeStoreDB;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET NOCOUNT ON;
GO

/* ============================================================================
   1. ITEMS TABLOSUNU ZENGINLESTIRME (+85 YENI URUN -> TOPLAM 125 URUN)
      Mevcut ID 1..40 kesinlikle korunur!
   ============================================================================ */

INSERT INTO dbo.ITEMS (ITEMCODE, ITEMNAME, UNITPRICE, STOCK, CATEGORY1, CATEGORY2, CATEGORY3, CATEGORY4, BRAND)
VALUES
    /* --- KAFA & YUZ (+18) --- */
    ('KST-KY-011', 'Elm Sokağı Freddy Krueger Yanık Efektli Lateks Maske',        589.90, 20, 'Kafa & Yüz', 'Maskeler', 'Korku & Slasher',   'Freddy Krueger',     'Trick or Treat Studios'),
    ('KST-KY-012', 'IT Pennywise Kırmızı Saçlı Palyaço Tam Kafa Maskesi',         679.00, 15, 'Kafa & Yüz', 'Maskeler', 'Korku & Slasher',   'Pennywise',          'Rubies'),
    ('KST-KY-013', 'Testere (Saw) Jigsaw Billy Kukla Yüz Maskesi',                329.90, 38, 'Kafa & Yüz', 'Maskeler', 'Korku & Slasher',   'Jigsaw',             'Fun World'),
    ('KST-KY-014', 'Star Wars Darth Vader Ses Modüllü Tam Kask Maskesi',         1499.00, 11, 'Kafa & Yüz', 'Maskeler', 'Bilim Kurgu',       'Darth Vader',        'Hasbro'),
    ('KST-KY-015', 'Star Wars Stormtrooper Beyaz Galaktik Kask',                 1249.00, 13, 'Kafa & Yüz', 'Maskeler', 'Bilim Kurgu',       'Stormtrooper',       'Disguise'),
    ('KST-KY-016', 'Jujutsu Kaisen Gojo Satoru Beyaz Dikenli Peruk + Göz Bandı',  459.00, 29, 'Kafa & Yüz', 'Peruklar', 'Anime & Manga',     'Gojo Satoru',        'AnimeWear'),
    ('KST-KY-017', 'Demon Slayer Tanjiro Kamado Bordo Dalgalı Cosplay Peruğu',    439.90, 24, 'Kafa & Yüz', 'Peruklar', 'Anime & Manga',     'Tanjiro Kamado',     'AnimeWear'),
    ('KST-KY-018', 'Daenerys Targaryen Gümüş Sarısı Örgülü Uzun Peruk',           599.00, 17, 'Kafa & Yüz', 'Peruklar', 'Büyü & Fantastik',  'Daenerys Targaryen', 'FantasyWear'),
    ('KST-KY-019', 'Maleficent Kıvrık Boynuzlu Siyah Başlık ve Peruk',            549.90, 21, 'Kafa & Yüz', 'Peruklar', 'Büyü & Fantastik',  'Maleficent',         'Nocturne'),
    ('KST-KY-020', 'Klasik Yeşil Kıvırcık Joker Cosplay Peruğu',                   389.00, 31, 'Kafa & Yüz', 'Peruklar', 'Süper Kahraman',    'Joker',              'StageFX'),
    ('KST-KY-021', 'Yüzüklerin Efendisi Gandalf Gri Sivri Büyücü Şapkası',        479.00, 26, 'Kafa & Yüz', 'Şapkalar', 'Büyü & Fantastik',  'Gandalf',            'WizardingProp'),
    ('KST-KY-022', 'One Piece Monkey D. Luffy Kırmızı Kurdeleli Hasır Şapka',     249.90, 54, 'Kafa & Yüz', 'Şapkalar', 'Anime & Manga',     'Monkey D. Luffy',    'AnimeWear'),
    ('KST-KY-023', 'Sherlock Holmes Ekose Çift Siperli Dedektif Şapkası',         369.00, 22, 'Kafa & Yüz', 'Şapkalar', 'Tarihsel & Korsan', 'Sherlock Holmes',    'AtölyeKos'),
    ('KST-KY-024', 'Klasik Siyah Kadife Kıvrık Uçlu Cadı Şapkası',                229.90, 48, 'Kafa & Yüz', 'Şapkalar', 'Korku & Gotik',     'Cadı & Büyücü',      'Nocturne'),
    ('KST-KY-025', 'Kont Drakula Takma Vampir Dişi ve Sahne Kanı Seti',           159.90, 70, 'Kafa & Yüz', 'Makyaj',   'Korku & Gotik',     'Kont Drakula',       'StageFX'),
    ('KST-KY-026', 'İskelet & Kafatası Siyah-Beyaz Profesyonel Yüz Boya Paleti',  219.90, 44, 'Kafa & Yüz', 'Makyaj',   'Korku & Slasher',   'Kafatası & İskelet', 'StageFX'),
    ('KST-KY-027', 'Elf & Peri Sivri Silikon Kulak Çifti + Işıltılı Sim Seti',    179.90, 58, 'Kafa & Yüz', 'Makyaj',   'Büyü & Fantastik',  'Elf & Peri',         'StageFX'),
    ('KST-KY-028', 'Zombi Lateks Yara İzi Protezi ve Özel Efekt Makyaj Kiti',     289.00, 36, 'Kafa & Yüz', 'Makyaj',   'Korku & Slasher',   'Zombi',              'StageFX'),

    /* --- UST VUCUT (+17) --- */
    ('KST-UV-009', 'The Witcher Geralt Kurt Okulu Çivili Deri Üst Zırh',         1999.00, 10, 'Üst Vücut', 'Zırhlar',   'Oyun Evreni',       'Geralt of Rivia',    'AtölyeKos'),
    ('KST-UV-010', 'God of War Kratos Omuzluklu Spartalı Savaş Zırhı',           1749.00, 12, 'Üst Vücut', 'Zırhlar',   'Oyun Evreni',       'Kratos',             'CosplayTR'),
    ('KST-UV-011', 'Halo Master Chief Yeşil Mjolnir Göğüs Zırhı',                2199.00,  8, 'Üst Vücut', 'Zırhlar',   'Bilim Kurgu',       'Master Chief',       'Disguise'),
    ('KST-UV-012', '300 Spartalı Bronz Görünümlü Kaslı Göğüs Zırhı',             1349.00, 15, 'Üst Vücut', 'Zırhlar',   'Tarihsel & Korsan', 'Spartalı Savaşçı',   'AtölyeKos'),
    ('KST-UV-013', 'Kaptan Amerika Taktiksel Zırhlı Üst Yelek',                  1149.00, 19, 'Üst Vücut', 'Zırhlar',   'Süper Kahraman',    'Kaptan Amerika',     'Marvel Legends'),
    ('KST-UV-014', 'Doctor Strange İşlemeli Kırmızı Levitation Pelerini',        1299.90, 16, 'Üst Vücut', 'Pelerinler','Süper Kahraman',    'Doctor Strange',     'Marvel Legends'),
    ('KST-UV-015', 'Batman Ağır Saten Yırtmaçlı Kara Şövalye Pelerini',           549.00, 28, 'Üst Vücut', 'Pelerinler','Süper Kahraman',    'Batman',             'FantasyWear'),
    ('KST-UV-016', 'Harry Potter Gryffindor Armalı Büyücü Okul Cübbesi',          799.90, 34, 'Üst Vücut', 'Pelerinler','Büyü & Fantastik',  'Harry Potter',       'WizardingProp'),
    ('KST-UV-017', 'Kral Arthur Kürklü Yakalı Kraliyet Omuz Pelerini',            899.00, 14, 'Üst Vücut', 'Pelerinler','Orta Çağ',          'Kral Arthur',        'AtölyeKos'),
    ('KST-UV-018', 'Resident Evil 4 Leon Kennedy Kürklü Kahverengi Pilot Ceket', 1849.00, 11, 'Üst Vücut', 'Ceketler',  'Oyun Evreni',       'Leon Kennedy',       'CosplayTR'),
    ('KST-UV-019', 'Harley Quinn Kırmızı-Mavi Parlak Saten Bomber Ceket',        1099.00, 20, 'Üst Vücut', 'Ceketler',  'Süper Kahraman',    'Harley Quinn',       'FantasyWear'),
    ('KST-UV-020', 'Cyberpunk 2077 V LED Yakalı Fütüristik Samurai Ceketi',      2299.00,  9, 'Üst Vücut', 'Ceketler',  'Bilim Kurgu',       'Cyberpunk V',        'CosplayTR'),
    ('KST-UV-021', 'Korsan Kaptanı Altın Düğmeli Bordo Kadife Redingot Ceket',    1449.00, 13, 'Üst Vücut', 'Ceketler',  'Tarihsel & Korsan', 'Korsan Kaptanı',     'AtölyeKos'),
    ('KST-UV-022', 'Dragon Ball Goku Turuncu-Mavi Sembollü Antrenman Üstü',       429.90, 35, 'Üst Vücut', 'Tişörtler', 'Anime & Manga',     'Son Goku',           'AnimeWear'),
    ('KST-UV-023', 'The Flash Şimşek Logolu Kırmızı Kompresyon Üst Tişört',       419.00, 32, 'Üst Vücut', 'Tişörtler', 'Süper Kahraman',    'The Flash',          'FantasyWear'),
    ('KST-UV-024', 'Süpermen Klasik S Armalı Kas Baskılı Uzun Kollu Tişört',      449.90, 37, 'Üst Vücut', 'Tişörtler', 'Süper Kahraman',    'Süpermen',           'FantasyWear'),
    ('KST-UV-025', 'Deadpool Zırh Desenli Kırmızı-Siyah Baskılı Üst Tişört',      439.00, 29, 'Üst Vücut', 'Tişörtler', 'Süper Kahraman',    'Deadpool',           'Marvel Legends'),

    /* --- ALT VUCUT (+13) --- */
    ('KST-AV-007', 'Osmanlı Yeniçeri Kırmızı Geniş Kesim Dönem Şalvarı',          749.00, 18, 'Alt Vücut', 'Pantolonlar', 'Tarihsel & Korsan', 'Osmanlı Yeniçeri',  'AtölyeKos'),
    ('KST-AV-008', 'Geralt of Rivia Dikişli Avcı Suni Deri Pantolonu',            949.00, 16, 'Alt Vücut', 'Pantolonlar', 'Oyun Evreni',       'Geralt of Rivia',   'CosplayTR'),
    ('KST-AV-009', 'Naruto Uzumaki Kunai Kılıflı Turuncu Ninja Pantolonu',        599.90, 24, 'Alt Vücut', 'Pantolonlar', 'Anime & Manga',     'Naruto Uzumaki',    'AnimeWear'),
    ('KST-AV-010', 'Batman Taktiksel Dizlikli Siyah Kostüm Pantolonu',            789.00, 20, 'Alt Vücut', 'Pantolonlar', 'Süper Kahraman',    'Batman',            'FantasyWear'),
    ('KST-AV-011', 'Jedi Şövalyesi Krem Keten Galaktik Pantolon',                 629.00, 22, 'Alt Vücut', 'Pantolonlar', 'Bilim Kurgu',       'Jedi Şövalyesi',    'Disguise'),
    ('KST-AV-012', 'Sailor Moon Lacivert Çift Şeritli Pileli Cosplay Eteği',      499.90, 30, 'Alt Vücut', 'Etekler',     'Anime & Manga',     'Sailor Moon',       'AnimeWear'),
    ('KST-AV-013', 'Kleopatra Altın Kemerli Piliseli Antik Mısır Eteği',          689.00, 15, 'Alt Vücut', 'Etekler',     'Tarihsel & Korsan', 'Kleopatra',         'AtölyeKos'),
    ('KST-AV-014', 'İskoç Savaşçı Ekose Kırmızı-Siyah Geleneksel Kilt Etek',      649.00, 19, 'Alt Vücut', 'Etekler',     'Orta Çağ',          'İskoç Savaşçı',     'AtölyeKos'),
    ('KST-AV-015', 'Cadı & Büyücü Yıldız Desenli Çok Katlı Tül Etek',             479.90, 27, 'Alt Vücut', 'Etekler',     'Korku & Gotik',     'Cadı & Büyücü',     'Nocturne'),
    ('KST-AV-016', 'Orta Çağ Şövalyesi Tokalı Kahverengi Uzun Çizme',            1399.00, 12, 'Alt Vücut', 'Çizmeler',    'Orta Çağ',          'Orta Çağ Şövalyesi','AtölyeKos'),
    ('KST-AV-017', 'Spider-Man Esnek Kumaş Tabanlı Kostüm Çizmesi',               899.00, 18, 'Alt Vücut', 'Çizmeler',    'Süper Kahraman',    'Örümcek Adam',      'CosplayTR'),
    ('KST-AV-018', 'Catwoman Diz Üstü Parlak Siyah Cosplay Çizmesi',             1349.00, 11, 'Alt Vücut', 'Çizmeler',    'Süper Kahraman',    'Catwoman',          'Nocturne'),
    ('KST-AV-019', 'Vahşi Batı Şerif Mahmuzlu Kahverengi Kovboy Çizmesi',        1299.00, 14, 'Alt Vücut', 'Çizmeler',    'Tarihsel & Korsan', 'Kovboy & Şerif',    'AtölyeKos'),

    /* --- TAM BOY KOSTUMLER (+15) --- */
    ('KST-TB-007', 'Wolverine Sarı-Lacivert X-Men Tam Boy Kostüm Tulumu',        1449.00, 17, 'Tam Boy Kostümler', 'Tulumlar',        'Süper Kahraman',   'Wolverine',          'Marvel Legends'),
    ('KST-TB-008', 'The Mandalorian Beskar Zırh Baskılı Tam Boy Tulum',          1599.00, 15, 'Tam Boy Kostümler', 'Tulumlar',        'Bilim Kurgu',      'The Mandalorian',    'Disguise'),
    ('KST-TB-009', 'The Flash Altın Şimşek Detaylı Tam Boy Likralı Tulum',       1349.90, 21, 'Tam Boy Kostümler', 'Tulumlar',        'Süper Kahraman',   'The Flash',          'FantasyWear'),
    ('KST-TB-010', 'Power Rangers Kırmızı Ranger Tam Boy Tulum ve Kask Seti',    1499.00, 13, 'Tam Boy Kostümler', 'Tulumlar',        'Dizi & Sinema',    'Power Rangers',      'Hasbro'),
    ('KST-TB-011', 'NASA Armalı Beyaz Yetişkin Astronot Uzay Tulumu',            1199.00, 23, 'Tam Boy Kostümler', 'Tulumlar',        'Bilim Kurgu',      'Astronot',           'PartyFun'),
    ('KST-TB-012', 'Maleficent Siyah Tüllü Uzun Kraliçe Kostüm Elbisesi',        1549.00, 14, 'Tam Boy Kostümler', 'Elbiseler',       'Büyü & Fantastik', 'Maleficent',         'Nocturne'),
    ('KST-TB-013', 'Kleopatra Altın Yaka ve Pelerinli Antik Mısır Elbisesi',     1249.00, 18, 'Tam Boy Kostümler', 'Elbiseler',       'Tarihsel & Korsan', 'Kleopatra',         'FantasyWear'),
    ('KST-TB-014', 'Barbie Pembe Payetli Disko Dönemi Kostüm Elbisesi',           999.90, 25, 'Tam Boy Kostümler', 'Elbiseler',       'Dizi & Sinema',    'Barbie',             'PartyFun'),
    ('KST-TB-015', 'Pamuk Prenses Sarı-Lacivert Kadife Masal Prensesi Elbisesi', 1099.00, 19, 'Tam Boy Kostümler', 'Elbiseler',       'Büyü & Fantastik', 'Pamuk Prenses',      'FantasyWear'),
    ('KST-TB-016', 'Vampir Kontes Bordo Kadife Dantelli Balo Kostüm Elbisesi',   1399.00, 12, 'Tam Boy Kostümler', 'Elbiseler',       'Korku & Gotik',    'Vampir Kontes',      'Nocturne'),
    ('KST-TB-017', 'Pokemon Pikachu Fanlı Yetişkin Şişme Kostüm',                1349.00, 16, 'Tam Boy Kostümler', 'Şişme Kostümler', 'Anime & Manga',    'Pikachu',            'PartyFun'),
    ('KST-TB-018', 'Kuşaklı Sumo Güreşçisi Şişme Parti Kostümü',                 1099.00, 22, 'Tam Boy Kostümler', 'Şişme Kostümler', 'Parti & Komedi',   'Sumo Güreşçisi',     'PartyFun'),
    ('KST-TB-019', 'Gökkuşağı Unicorn Binici Efektli Şişme Kostüm',              1199.00, 18, 'Tam Boy Kostümler', 'Şişme Kostümler', 'Parti & Komedi',   'Unicorn',            'PartyFun'),
    ('KST-TB-020', 'Deve Sırtında Taşınan Kovboy Komik Şişme Kostüm',            1279.00, 14, 'Tam Boy Kostümler', 'Şişme Kostümler', 'Parti & Komedi',   'Kovboy & Deve',      'PartyFun'),
    ('KST-TB-021', 'Uzay Yürüyüşü Dev Astronot Fanlı Şişme Kostüm',              1449.00, 11, 'Tam Boy Kostümler', 'Şişme Kostümler', 'Bilim Kurgu',      'Astronot',           'PartyFun'),

    /* --- AKSESUAR & SILAHLAR (+14) --- */
    ('KST-AK-007', 'One Piece Roronoa Zoro Enma Mor Kınlı Katana Kılıcı',        799.00, 24, 'Aksesuar & Silahlar', 'Kılıçlar',   'Anime & Manga',     'Roronoa Zoro',       'AnimeWear'),
    ('KST-AK-008', 'The Witcher Geralt Gümüş Kurt Başlı LARP Kılıcı',            849.90, 19, 'Aksesuar & Silahlar', 'Kılıçlar',   'Oyun Evreni',       'Geralt of Rivia',    'AtölyeKos'),
    ('KST-AK-009', 'Korsan Kaptanı El Siperli Kıvrımlı Pala Kılıç',              349.90, 38, 'Aksesuar & Silahlar', 'Kılıçlar',   'Tarihsel & Korsan', 'Korsan Kaptanı',     'AtölyeKos'),
    ('KST-AK-010', 'Demon Slayer Tanjiro Siyah Nichirin Cosplay Kılıcı',         749.00, 26, 'Aksesuar & Silahlar', 'Kılıçlar',   'Anime & Manga',     'Tanjiro Kamado',     'AnimeWear'),
    ('KST-AK-011', 'Ak Gandalf LED Işıklı Beyaz Büyücü Asası (165 cm)',          949.00, 15, 'Aksesuar & Silahlar', 'Asalar',     'Büyü & Fantastik',  'Gandalf',            'WizardingProp'),
    ('KST-AK-012', 'Hermione Granger Sarmaşık Oymalı Reçine Büyü Asası',         369.00, 42, 'Aksesuar & Silahlar', 'Asalar',     'Büyü & Fantastik',  'Hermione Granger',   'WizardingProp'),
    ('KST-AK-013', 'Sailor Moon Ay Hilalli Işıklı ve Sesli Prenses Asası',       459.90, 28, 'Aksesuar & Silahlar', 'Asalar',     'Anime & Manga',     'Sailor Moon',        'AnimeWear'),
    ('KST-AK-014', 'Legolas Orman Elfleri Altın İşlemeli Hafif Kalkan',          799.00, 13, 'Aksesuar & Silahlar', 'Kalkanlar',  'Büyü & Fantastik',  'Legolas',            'AtölyeKos'),
    ('KST-AK-015', '300 Spartalı Lambda Desenli Bronz Yuvarlak Kalkan',          899.00, 16, 'Aksesuar & Silahlar', 'Kalkanlar',  'Tarihsel & Korsan', 'Spartalı Savaşçı',   'AtölyeKos'),
    ('KST-AK-016', 'Zelda Link Hylian Armalı Kahraman Kalkanı (LARP)',           849.00, 14, 'Aksesuar & Silahlar', 'Kalkanlar',  'Oyun Evreni',       'Link',               'CosplayTR'),
    ('KST-AK-017', 'Wolverine 3 Bıçaklı Köpük Pençe Eldiven Çifti',              429.90, 31, 'Aksesuar & Silahlar', 'Eldivenler', 'Süper Kahraman',    'Wolverine',          'Marvel Legends'),
    ('KST-AK-018', 'Iron Man LED Işıklı Repulsor Avuç Eldiveni',                 649.00, 22, 'Aksesuar & Silahlar', 'Eldivenler', 'Süper Kahraman',    'Iron Man',           'Hasbro'),
    ('KST-AK-019', 'Batman Tırtıklı Kolçaklı Siyah Deri Görünümlü Eldiven',      399.00, 29, 'Aksesuar & Silahlar', 'Eldivenler', 'Süper Kahraman',    'Batman',             'FantasyWear'),
    ('KST-AK-020', 'Darth Vader Uzun Suni Deri İmparatorluk Eldiveni',           479.00, 25, 'Aksesuar & Silahlar', 'Eldivenler', 'Bilim Kurgu',       'Darth Vader',        'Disguise'),

    /* --- EVCIL HAYVAN KOSTUMLERI (+8) --- */
    ('KST-EH-005', 'Spider-Man Kapüşonlu Kırmızı-Mavi Köpek Kostümü',            379.90, 33, 'Evcil Hayvan Kostümleri', 'Köpek Kostümleri', 'Süper Kahraman',    'Örümcek Adam',   'PetCosplay'),
    ('KST-EH-006', 'Star Wars Darth Vader Pelerinli Köpek Kostümü',              419.00, 26, 'Evcil Hayvan Kostümleri', 'Köpek Kostümleri', 'Bilim Kurgu',       'Darth Vader',    'PetCosplay'),
    ('KST-EH-007', 'Korsan Kaptanı Şapkalı ve Kancalı Köpek Kıyafeti',           429.90, 24, 'Evcil Hayvan Kostümleri', 'Köpek Kostümleri', 'Tarihsel & Korsan', 'Korsan Kaptanı', 'PetCosplay'),
    ('KST-EH-008', 'Süpermen Kırmızı Pelerinli Köpek Üst Kostümü',               349.90, 39, 'Evcil Hayvan Kostümleri', 'Köpek Kostümleri', 'Süper Kahraman',    'Süpermen',       'PetCosplay'),
    ('KST-EH-009', 'Harry Potter Gryffindor Atkılı ve Gözlüklü Kedi Kostümü',    319.00, 31, 'Evcil Hayvan Kostümleri', 'Kedi Kostümleri',  'Büyü & Fantastik',  'Harry Potter',   'PetCosplay'),
    ('KST-EH-010', 'Altın Taçlı Kraliyet Pelerinli Kedi Kostümü',                269.90, 40, 'Evcil Hayvan Kostümleri', 'Kedi Kostümleri',  'Orta Çağ',          'Kral Arthur',    'PetCosplay'),
    ('KST-EH-011', 'Cadılar Bayramı Balkabağı Kapüşonlu Turuncu Kedi Kıyafeti',  259.90, 44, 'Evcil Hayvan Kostümleri', 'Kedi Kostümleri',  'Parti & Komedi',    'Balkabağı',      'PetCosplay'),
    ('KST-EH-012', 'Yeşil Sırt Dikenli Dinozor Kapüşonlu Kedi Kostümü',          289.90, 35, 'Evcil Hayvan Kostümleri', 'Kedi Kostümleri',  'Parti & Komedi',    'T-Rex Dinozor',  'PetCosplay');
GO

/* ============================================================================
   2. 120 ADET GERCEKCI TURK MUSTERI (USERS)
   ============================================================================ */

DECLARE @FirstNames TABLE (Idx INT IDENTITY(1,1), FirstName VARCHAR(40), Gender CHAR(1));
INSERT INTO @FirstNames (FirstName, Gender) VALUES
('Defne','K'),('Elif','K'),('Zeynep','K'),('İrem','K'),('Büşra','K'),('Selin','K'),
('Melis','K'),('Ece','K'),('Aslı','K'),('Ceren','K'),('Dilara','K'),('Yağmur','K'),
('Gamze','K'),('Hande','K'),('Gizem','K'),('Pınar','K'),('Damla','K'),('Merve','K'),
('Sude','K'),('Nisa','K'),
('Kerem','E'),('Burak','E'),('Emre','E'),('Mert','E'),('Kaan','E'),('Can','E'),
('Arda','E'),('Eren','E'),('Tolga','E'),('Onur','E'),('Barış','E'),('Serkan','E'),
('Umut','E'),('Berkay','E'),('Yiğit','E'),('Oğuzhan','E'),('Alper','E'),('Furkan','E'),
('Batuhan','E'),('Sinan','E');

DECLARE @LastNames TABLE (Idx INT IDENTITY(1,1), LastName VARCHAR(40));
INSERT INTO @LastNames (LastName) VALUES
('Karahan'),('Demirci'),('Aydın'),('Yalçın'),('Korkmaz'),('Arslan'),('Çetin'),('Koçak'),
('Şahin'),('Yıldırım'),('Öztürk'),('Erdoğan'),('Aksoy'),('Güneş'),('Taşçı'),('Bulut'),
('Özdemir'),('Kılıç'),('Polat'),('Sarı'),('Avcı'),('Keskin'),('Tekin'),('Duman'),
('Tuncer'),('Bozkurt'),('Bayrak'),('Erol'),('Aslan'),('Aktaş');

DECLARE @u INT = 1;
WHILE @u <= 120
BEGIN
    DECLARE @fnIdx INT = ((@u - 1) % 40) + 1;
    DECLARE @lnIdx INT = (((@u - 1) * 7 + (@u / 40) * 3) % 30) + 1;
    DECLARE @fn VARCHAR(40), @g CHAR(1), @ln VARCHAR(40);

    SELECT @fn = FirstName, @g = Gender FROM @FirstNames WHERE Idx = @fnIdx;
    SELECT @ln = LastName FROM @LastNames WHERE Idx = @lnIdx;

    DECLARE @rawUser VARCHAR(50) =
        UPPER(LEFT(@fn, 1) + '_' + @ln + '_' + CAST(@u AS VARCHAR(4)));
    /* Turkce karakterleri kullanici adi ve e-postada ASCII'ye cevir */
    SET @rawUser = REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(
                   REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(@rawUser,
                   'Ç','C'),'Ğ','G'),'İ','I'),'Ö','O'),'Ş','S'),'Ü','U'),
                   'ç','c'),'ğ','g'),'ı','i'),'ö','o'),'ş','s'),'ü','u');

    DECLARE @domain VARCHAR(30) = CASE (@u % 4)
        WHEN 0 THEN '@costumestore.com'
        WHEN 1 THEN '@gmail.com'
        WHEN 2 THEN '@outlook.com'
        ELSE '@hotmail.com'
    END;

    DECLARE @bdate DATE = DATEADD(DAY, ((@u * 137) % 10500), CAST('1976-01-01' AS DATE));
    DECLARE @cdate DATETIME = DATEADD(MINUTE, (@u * 3421), CAST('2025-02-01 09:00:00' AS DATETIME));
    DECLARE @p1 VARCHAR(15) = '(5' + RIGHT('00' + CAST(30 + (@u % 25) AS VARCHAR(2)), 2) + ')'
                            + RIGHT('0000000' + CAST(1245780 + (@u * 61731) % 8500000 AS VARCHAR(7)), 7);
    DECLARE @p2 VARCHAR(15) = '(5' + RIGHT('00' + CAST(40 + (@u % 19) AS VARCHAR(2)), 2) + ')'
                            + RIGHT('0000000' + CAST(2198340 + (@u * 49123) % 7500000 AS VARCHAR(7)), 7);

    INSERT INTO dbo.USERS (USERNAME_, PASSWORD_, NAMESURNAME, EMAIL, GENDER, BIRTHDATE, CREATEDDATE, TELNR1, TELNR2)
    VALUES (
        @rawUser,
        'Kstm!' + RIGHT('000' + CAST((@u * 79 + 113) % 1000 AS VARCHAR(3)), 3) + '#',
        @fn + ' ' + UPPER(@ln),
        LOWER(@rawUser) + @domain,
        @g,
        @bdate,
        @cdate,
        @p1,
        @p2
    );

    SET @u += 1;
END
GO

/* ============================================================================
   3. 250 ADET COKLU ADRES (ADDRESS) - Cografi Tablolar ile %100 Eslesmeli
      1..40 arasi kullanicilara 1 adres (40)
      41..70 arasi kullanicilara 2 adres (60)
      71..120 arasi kullanicilara 3 adres (150) => Toplam 250 Adres!
   ============================================================================ */

/* Gercek il/ilce/mahalle havuzu (Turkiye genelinden dengeli orneklem) */
DECLARE @GeoPool TABLE
(
    RowNum     INT IDENTITY(1,1),
    CountryID  TINYINT,
    CityID     SMALLINT,
    TownID     INT,
    DistrictID INT,
    CityName   VARCHAR(50),
    TownName   VARCHAR(50),
    DistName   VARCHAR(50)
);

INSERT INTO @GeoPool (CountryID, CityID, TownID, DistrictID, CityName, TownName, DistName)
SELECT TOP 300
    co.ID, c.ID, t.ID, d.ID, c.CITY, t.TOWN, d.DISTRICT
FROM dbo.DISTRICTS d
INNER JOIN dbo.TOWNS t      ON d.TOWNID = t.ID
INNER JOIN dbo.CITIES c     ON t.CITYID = c.ID
INNER JOIN dbo.COUNTRIES co ON c.COUNTRYID = co.ID
WHERE c.CITY IN ('İSTANBUL','ANKARA','İZMİR','BURSA','ANTALYA','ADANA','KONYA','ESKİŞEHİR','KOCAELİ','MUĞLA','TRABZON','GAZİANTEP','MERSİN','KAYSERİ','SAMSUN')
ORDER BY ABS(CHECKSUM(d.ID * 37));

DECLARE @GeoCount INT = (SELECT COUNT(*) FROM @GeoPool);

DECLARE @Streets TABLE (Idx INT IDENTITY(1,1), StreetName VARCHAR(60));
INSERT INTO @Streets (StreetName) VALUES
('Atatürk Bulvarı'),('Cumhuriyet Caddesi'),('İstiklal Caddesi'),('Bağdat Caddesi'),
('Barbaros Bulvarı'),('Gazi Mustafa Kemal Bulvarı'),('Mithatpaşa Caddesi'),('Fevzi Çakmak Sokak'),
('Karanfil Sokak'),('Ihlamur Sokak'),('Papatya Sokak'),('Menekşe Sokak'),
('Çınar Caddesi'),('Meşrutiyet Caddesi'),('Bahariye Caddesi'),('Tunalı Hilmi Caddesi');

DECLARE @uid INT = 1;
WHILE @uid <= 120
BEGIN
    DECLARE @addrTarget INT = CASE
        WHEN @uid <= 40 THEN 1
        WHEN @uid <= 70 THEN 2
        ELSE 3
    END;

    DECLARE @a INT = 1;
    WHILE @a <= @addrTarget
    BEGIN
        DECLARE @gIdx INT = (((@uid * 13 + @a * 29) - 1) % @GeoCount) + 1;
        DECLARE @sIdx INT = (((@uid * 5 + @a * 3) - 1) % 16) + 1;
        DECLARE @title VARCHAR(50) = CASE @a
            WHEN 1 THEN 'Ev Adresi'
            WHEN 2 THEN 'İş Adresi'
            ELSE CASE WHEN @uid % 2 = 0 THEN 'Yazlık' ELSE 'Diğer' END
        END;

        DECLARE @coID TINYINT, @ciID SMALLINT, @toID INT, @diID INT;
        DECLARE @ciName VARCHAR(50), @toName VARCHAR(50), @diName VARCHAR(50), @stName VARCHAR(60);

        SELECT @coID = CountryID, @ciID = CityID, @toID = TownID, @diID = DistrictID,
               @ciName = CityName, @toName = TownName, @diName = DistName
        FROM @GeoPool WHERE RowNum = @gIdx;

        SELECT @stName = StreetName FROM @Streets WHERE Idx = @sIdx;

        DECLARE @postal VARCHAR(10) = RIGHT('00' + CAST(@ciID AS VARCHAR(2)), 2) + RIGHT('000' + CAST(100 + ((@uid * 17 + @a * 41) % 850) AS VARCHAR(3)), 3);
        DECLARE @doorNo VARCHAR(10) = CAST(1 + ((@uid * 7 + @a * 11) % 140) AS VARCHAR(4));
        DECLARE @flatNo VARCHAR(10) = CAST(1 + ((@uid + @a * 3) % 16) AS VARCHAR(3));

        INSERT INTO dbo.ADDRESS (USERID, COUNTRYID, CITYID, TOWNID, DISTRICTID, POSTALCODE, ADDRESSTEXT, ADDRESSTITLE)
        VALUES (
            @uid, @coID, @ciID, @toID, @diID, @postal,
            @diName + ' ' + UPPER(@stName) + ' NO:' + @doorNo + ' D:' + @flatNo + ' ' + @postal + ' ' + @toName + '/' + @ciName,
            @title
        );

        SET @a += 1;
    END

    SET @uid += 1;
END
GO

/* ============================================================================
   4. 250 SIPARIS (ORDERS), COKLU KALEMLER (ORDERDETAILS),
      250 ODEME (PAYMENTS), 250 FATURA (INVOICES) VE FATURA DETAYLARI
      (Matematiksel olarak %100 tutarli; tum 120 musteri ve 125 urunu kapsar)
   ============================================================================ */

DECLARE @TotalItems INT = (SELECT COUNT(*) FROM dbo.ITEMS);
DECLARE @ord INT = 1;

WHILE @ord <= 250
BEGIN
    /* Tum 120 musterinin siparis vermesini garantile: ilk 120 siparis 1..120, sonrakiler dagilimli */
    DECLARE @oUserID INT = CASE WHEN @ord <= 120 THEN @ord ELSE ((@ord - 121) % 120) + 1 END;

    /* Musteriye ait gercek adreslerden birini sec */
    DECLARE @oAddrID INT = (
        SELECT TOP 1 ID
        FROM dbo.ADDRESS
        WHERE USERID = @oUserID
        ORDER BY ((ID + @ord) % 7), ID
    );

    DECLARE @oDate DATETIME = DATEADD(MINUTE, (@ord * 1953), CAST('2026-01-05 10:15:00' AS DATETIME));

    INSERT INTO dbo.ORDERS (USERID, DATE_, TOTALPRICE, STATUS_, ADDRESSID)
    VALUES (@oUserID, @oDate, 0.0000, 2, @oAddrID);

    DECLARE @newOrderID INT = SCOPE_IDENTITY();

    /* Siparis icinde 2 veya 3 farkli urun kalemi */
    DECLARE @lineCount INT = CASE WHEN @ord % 3 = 0 THEN 3 ELSE 2 END;
    DECLARE @l INT = 1;
    DECLARE @orderSum DECIMAL(18, 4) = 0.0000;

    WHILE @l <= @lineCount
    BEGIN
        /* Tum 125 urunun siparislerde yer almasi icin deterministik item secimi */
        DECLARE @pickedItemID INT = (((@ord - 1) * 2 + (@l - 1) * 41) % @TotalItems) + 1;
        /* Ayni sipariste ayni urunun tekrar etmemesini garantile */
        IF EXISTS (SELECT 1 FROM dbo.ORDERDETAILS WHERE ORDERID = @newOrderID AND ITEMID = @pickedItemID)
            SET @pickedItemID = (@pickedItemID % @TotalItems) + 1;

        DECLARE @qty INT = ((@ord + @l) % 3) + 1;
        DECLARE @uPrice DECIMAL(18, 4) = (
            SELECT CAST(ROUND(UNITPRICE, 2) AS DECIMAL(18, 4))
            FROM dbo.ITEMS WHERE ID = @pickedItemID
        );
        DECLARE @lTotal DECIMAL(18, 4) = CAST(@qty * @uPrice AS DECIMAL(18, 4));

        INSERT INTO dbo.ORDERDETAILS (ORDERID, ITEMID, AMOUNT, UNITPRICE, LINETOTAL)
        VALUES (@newOrderID, @pickedItemID, @qty, @uPrice, @lTotal);

        SET @orderSum += @lTotal;
        SET @l += 1;
    END

    /* ORDERS.TOTALPRICE guncelle */
    UPDATE dbo.ORDERS
    SET TOTALPRICE = @orderSum
    WHERE ID = @newOrderID;

    /* PAYMENTS: %50 Tip 1 (Kredi Karti), %50 Tip 2 (Banka/Havale), birebir toplam tutar */
    INSERT INTO dbo.PAYMENTS (ORDERID, PAYMENTTYPE, DATE_, ISOK, APPROVECODE, PAYMENTTOTAL)
    VALUES (
        @newOrderID,
        CASE WHEN @ord % 2 = 1 THEN 1 ELSE 2 END,
        DATEADD(SECOND, 3, @oDate),
        1,
        'APPRV' + RIGHT('0000000000' + CAST(@newOrderID AS VARCHAR(10)), 10),
        @orderSum
    );

    /* INVOICES: Ertesi gun fatura kesimi + KDV (%20) otomatik hesaplanan NETTOTAL/VATAMOUNT */
    INSERT INTO dbo.INVOICES (ORDERID, DATE_, ADDRESSID, CARGOFICHENO, TOTALPRICE, VATRATE)
    VALUES (
        @newOrderID,
        DATEADD(HOUR, 11, @oDate),
        @oAddrID,
        'CRGF' + RIGHT('0000000000' + CAST(@newOrderID AS VARCHAR(10)), 10),
        @orderSum,
        20.00
    );

    DECLARE @newInvoiceID INT = SCOPE_IDENTITY();

    /* INVOICEDETAILS: ORDERDETAILS satirlariyla birebir eslesir */
    INSERT INTO dbo.INVOICEDETAILS (INVOICEID, ORDERDETAILID, ITEMID, AMOUNT, UNITPRICE, LINETOTAL)
    SELECT @newInvoiceID, ID, ITEMID, AMOUNT, UNITPRICE, LINETOTAL
    FROM dbo.ORDERDETAILS
    WHERE ORDERID = @newOrderID
    ORDER BY ID;

    SET @ord += 1;
END
GO
