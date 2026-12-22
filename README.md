# Kostüm Mağazası E-Ticaret Projesi — CostumeStoreDB + WinForms Yönetim Paneli (`CustomDB`)

SQL Server (T-SQL) veritabanı mimarisi ve C# WinForms yönetim uygulaması üzerine kurgulanan **Kostüm Mağazası E-Ticaret** projesidir. **21 ülkeye** yayılan hiyerarşik adres sistemi (161 şehir, 1.117 ilçe, 53.465 mahalle), 4 katmanlı kostüm/cosplay kataloğu, stok takibi, çoklu müşteri adresleri, sipariş, ödeme ve KDV hesaplamalı faturalandırma süreçlerini uçtan uca yönetir.

Bu sürümde projeye dört büyük katman eklendi:

1. **Veritabanı katmanı:** `SUPPLIERS` tablosu ve `ITEMS.SUPPLIERID` ilişkisi, üç adet trigger log tablosu (`ITEMS_PRICE_LOG`, `ITEMS_NAME_LOG`, `SUPPLIERS_NAME_LOG`) ve bu log tablolarını ana tablolara bağlayan `ON DELETE CASCADE` yabancı anahtarları, fiyat / ürün adı / tedarikçi adı değişikliklerini loglayan üç `AFTER UPDATE` trigger'ı, `ITEMS` tablosunda silmeyi engelleyen bir `INSTEAD OF DELETE` trigger'ı ve **tüm 16 tablo için** stored procedure tabanlı CRUD işlemleri.
2. **WinForms yönetim uygulaması (`CustomDB`):** Ana formda veritabanındaki her tablo için ikonlu bir buton; butona basıldığında o tabloya bağlı yeni bir CRUD formu açılır. Formlarda Ekle / Güncelle / Sil / Listele işlemleri yalnızca **stored procedure** çağrılarıyla yapılır. Trigger uygulanan tablolarda (`ITEMS`, `SUPPLIERS`) ekstra butonlar, `TextBox` / `NumericUpDown` alanları ve `DataGridView` log görüntüleyicileri bulunur.
3. **🛍️ Mağaza (satın alma) ekranı (`StoreForm`):** Müşterilerin ürün kartlarını inceleyip (arama, kategori, sıralama, stok filtresi) sepete ekleyebildiği, müşteri/adres/ödeme tipi seçip tek transaction'da satın alma yapabildiği ekran. Satın alma `sp_MAGAZA_SatinAl` prosedürü ile `ORDERS`, `ORDERDETAILS`, `PAYMENTS`, `INVOICES`, `INVOICEDETAILS` kayıtlarını oluşturur ve `ITEMS.STOCK` değerlerini düşürür; ekranda anlık makbuz/fatura özeti gösterilir.
4. **🌍 Çok ülke genişletmesi ve diyagram:** `COUNTRIES` **21 ülkeye** genişletildi (Türkiye + 20 ülke); yeni ülkeler için 80 şehir, 160 ilçe, 320 mahalle, 40 uluslararası müşteri, 80 adres ve 40 sipariş (detay/ödeme/fatura dahil) üretildi. Ayrıca SSMS Database Diagram olarak hazırlanan **`Diagram_0`** (16 tablo, 22 FK) `database/09_diagram.sql` ile depoya eklendi.

> Bu README, projenin tüm aşamalarını adım adım plan olarak listeler; tamamlanan her adım `[x]` ile işaretlidir.

### 📸 Ekran Görüntüleri

| 🛍️ Mağaza — ürün kataloğu ve dolu sepet | 🧾 Satın alma sonrası makbuz |
| :---: | :---: |
| ![Mağaza ekranı](docs/screenshots/ui_store.png) | ![Satın alma sonrası makbuz](docs/screenshots/ui_store_receipt.png) |

| 🎛️ Yönetim panosu (`Form1`) | 🎭 Ürünler + trigger paneli (`ITEMS`) |
| :---: | :---: |
| ![Yönetim paneli](docs/screenshots/ui_form1.png) | ![ITEMS formu](docs/screenshots/ui_items.png) |

| 🏭 Tedarikçiler + log (`SUPPLIERS`) | 🏠 Adresler (`ADDRESS`) |
| :---: | :---: |
| ![SUPPLIERS formu](docs/screenshots/ui_suppliers.png) | ![ADDRESS formu](docs/screenshots/ui_address.png) |

---

## 1. Proje Mimarisi ve Teknolojiler

| Katman | Teknoloji | Ayrıntı |
| :--- | :--- | :--- |
| **Veritabanı** | Microsoft SQL Server (T-SQL) | `CostumeStoreDB`, `Turkish_CI_AS` sıralama |
| **Tablo yapısı** | 16 uygulama tablosu, 22 Foreign Key | 12 mağaza tablosu + `SUPPLIERS` + 3 trigger log tablosu; **her tablo en az bir FK ile ilişkilidir** (SSMS diyagramını saklayan `dbo.sysdiagrams` destek tablosu hariç) |
| **Programatik nesneler** | 4 trigger, 70 uygulama stored procedure, 1 view, 13 nonclustered index | `vw_Items_Kategorili` korunur; ek olarak 7 SSMS diyagram destek prosedürü + `dbo.fn_diagramobjects` ve `Diagram_0` diyagramı |
| **Uygulama** | C# WinForms (.NET Framework 4.7.2) | `CustomDB` projesi, klasik (eski usul) `.csproj`, C# 7.3 uyumlu; ikonlu yönetim paneli + `CrudForm` + `StoreForm` |
| **Veri erişimi** | ADO.NET (`System.Data.SqlClient`) | Tüm CRUD işlemleri stored procedure ile; parametre adları `DbHelper` içinde eşlenir |
| **Yapılandırma** | `App.config` → `connectionStrings["CostumeStoreDB"]` | Varsayılan: `Data Source=localhost;Initial Catalog=CostumeStoreDB;Integrated Security=True;TrustServerCertificate=True;` |

---

## 2. Depo Yapısı

```text
.
├── README.md                              # Bu doküman
├── .gitignore                             # bin/obj/.vs çıktıları hariç tutulur
├── CustomDB.slnx                          # Visual Studio çözüm dosyası
├── database/                              # SQL Server kurulum ve değişiklik script'leri
│   ├── 01_schema.sql                      # 12 tablolu temel şema + FK'ler (DB'yi sıfırdan kurar)
│   ├── 02_procedures_views.sql            # vw_Items_Kategorili + ITEMS temel CRUD proc'ları
│   ├── 03_seed_data.sql                   # 21 ülke + ilk şehir/ilçe/mahalle, örnek kullanıcı/adres/ürün/sipariş verileri
│   ├── 04_schema_upgrade_and_geo.sql      # ADDRESSTITLE, KDV hesaplamaları, FK/indeksler (coğrafi tabloları temizler)
│   ├── 04b_geography_seed.sql             # ★ 21 ülke coğrafi veri seti: 21 ülke, 161 şehir, 1.117 ilçe, 53.465 mahalle
│   ├── 05_rich_seed_data.sql              # 125 ürün, 160 müşteri (120 TR + 40 uluslararası), 330 adres, 290 sipariş/ödeme/fatura (04b'den sonra çalışır)
│   ├── 06_triggers_and_tables.sql         # ★ SUPPLIERS, log tabloları + FK'leri, 4 trigger, ITEMS/trigger proc'ları
│   ├── 07_crud_stored_procedures.sql      # ★ Tüm tablolar için Listele/Ekle/Güncelle/Sil proc'ları
│   ├── 08_store_procedures.sql            # ★ Mağaza satın alma prosedürü (sp_MAGAZA_SatinAl)
│   └── 09_diagram.sql                     # ★ SSMS Database Diagram 'Diagram_0' (16 tablo, 22 FK) + sysdiagrams destek nesneleri
├── docs/
│   └── screenshots/                       # README'de kullanılan uygulama ekran görüntüleri (PNG)
└── CustomDB/                              # WinForms yönetim uygulaması
    ├── App.config                         # CostumeStoreDB bağlantı dizesi
    ├── CustomDB.csproj                    # .NET Framework 4.7.2 WinForms projesi
    ├── Program.cs                         # Giriş noktası → Form1
    ├── Form1.cs                           # İkonlu tablo butonlarını üreten ana yönetim paneli + "Mağazayı Aç"
    ├── Form1.Designer.cs                  # Ana panel tasarımı (gradient header, mağaza butonu, FlowLayoutPanel, footer)
    ├── Data/
    │   ├── DbHelper.cs                    # ADO.NET yardımcıları + parametre adı eşleme + bağlantı bilgisi
    │   ├── TableDefinition.cs             # Tablo/kolon/lookup/trigger metadata sınıfları
    │   ├── DatabaseCatalog.cs             # 16 tablonun tüm metadata'sı
    │   └── UiIcons.cs                     # ★ Tablo ve ürün kategorisi → ikon eşlemesi
    ├── Forms/
    │   ├── CrudForm.cs                    # Genel CRUD formu (alanlar, olaylar, mesajlar)
    │   ├── CrudForm.Layout.cs             # Yerleşim, ikonlu butonlar, editör fabrikası, grid stil
    │   ├── CrudForm.Data.cs               # Lookup yükleme, cascade, otomatik dolum, kayıt→editör
    │   ├── CrudForm.Crud.cs               # Ekle / Güncelle / Sil / Listele + doğrulama
    │   ├── CrudForm.Triggers.cs           # Trigger paneli, trigger butonları, log grid'leri
    │   └── StoreForm.cs                   # ★ Mağaza: ürün kartları, filtreler, sepet, ödeme, makbuz
    └── Properties/                        # Visual Studio şablon dosyaları (AssemblyInfo, Resources, Settings)
```

---

## 3. Geliştirme Planı ve Durumu (Adım Adım)

### Aşama 1 — Veritabanı Şeması (`database/01_schema.sql`)
- [x] `CostumeStoreDB` veritabanının `Turkish_CI_AS` sıralamasıyla oluşturulması
- [x] Konum (`COUNTRIES`, `CITIES`, `TOWNS`, `DISTRICTS`), kullanıcı/adres (`USERS`, `ADDRESS`), ürün (`ITEMS`), sipariş/ödeme/fatura (`ORDERS`, `ORDERDETAILS`, `PAYMENTS`, `INVOICES`, `INVOICEDETAILS`) tablolarının kurulması
- [x] `ITEMS` içinde 4 katmanlı kategori (`CATEGORY1..4`), `STOCK`, `ITEMCODE`, `UNITPRICE`, `BRAND` sütunları ve 18 Foreign Key ilişkisinin tanımlanması
- [x] `TOWNS.ID` alanının identity olmaması, `INVOICES.NETTOTAL` / `VATAMOUNT` alanlarının hesaplanmış (computed) sütun olması gibi özel durumların belirlenmesi

### Aşama 2 — View ve ITEMS Stored Procedure'leri (`database/02_procedures_views.sql`)
- [x] `vw_Items_Kategorili` görünümünün oluşturulması
- [x] `sp_Items_Listele`, `sp_Items_Ekle`, `sp_Items_Guncelle`, `sp_Items_Sil` prosedürlerinin yazılması (bu prosedürler sonraki aşamada bozulmadan korunmuştur)

### Aşama 3 — Zengin Veri Seti (`database/03_seed_data.sql`, `04_schema_upgrade_and_geo.sql`, `05_rich_seed_data.sql`)
- [x] Çok ülkeli coğrafi hiyerarşinin veritabanına aktarılmış olması: `21` ülke, `161` şehir, `1.117` ilçe, `53.465` mahalle (Türkiye'nin 81 ili + 20 yeni ülkenin 80 şehri) — bu veriler artık `database/04b_geography_seed.sql` ile depodan yüklenebilir (bkz. Bölüm 6.2)
- [x] 6 ana kategori ve 20 alt kategori altında `125` kostüm/cosplay ürünü
- [x] `160` müşteri (`USERS`: 120 Türk + 40 uluslararası) ve `330` çoklu adres (`ADDRESS`)
- [x] `290` sipariş (`ORDERS`), `683` sipariş detayı (`ORDERDETAILS`), `290` ödeme (`PAYMENTS`), `290` fatura (`INVOICES`), `683` fatura detayı (`INVOICEDETAILS`)

### Aşama 4 — Trigger'lar, Log Tabloları ve Tedarikçi Yönetimi (`database/06_triggers_and_tables.sql`)
- [x] Değişiklik öncesi veritabanı yedeğinin alınması (`CostumeStoreDB_before_changes.bak`)
- [x] `SUPPLIERS` tablosunun (`SUPPLIERID` identity PK, `SUPPLIERNAME` unique) oluşturulması
- [x] `ITEMS.BRAND` alanındaki 15 farklı markanın tedarikçi olarak `SUPPLIERS` tablosuna aktarılması
- [x] `ITEMS.SUPPLIERID` sütununun eklenmesi, mevcut 125 ürünün tedarikçilerle eşleştirilmesi, `NOT NULL` yapılması ve `FK_ITEMS_SUPPLIERS` yabancı anahtarının eklenmesi
- [x] `ITEMS_PRICE_LOG`, `ITEMS_NAME_LOG`, `SUPPLIERS_NAME_LOG` log tablolarının ve `ITEMID` / `SUPPLIERID` indekslerinin oluşturulması
- [x] Log tablolarının ana tablolara `ON DELETE CASCADE` yabancı anahtarlarla bağlanması (`FK_ITEMS_PRICE_LOG_ITEMS`, `FK_ITEMS_NAME_LOG_ITEMS`, `FK_SUPPLIERS_NAME_LOG_SUPPLIERS`) — böylece **16 tablonun tamamı** FK ile ilişkili hale gelir
- [x] `trg_ITEMS_ProductPrice_Log` (AFTER UPDATE → `ITEMS_PRICE_LOG`) trigger'ının yazılması
- [x] `trg_ITEMS_ProductName_Log` (AFTER UPDATE → `ITEMS_NAME_LOG`) trigger'ının yazılması
- [x] `trg_SUPPLIERS_SupplierName_Log` (AFTER UPDATE → `SUPPLIERS_NAME_LOG` + `ITEMS.BRAND` senkronizasyonu) trigger'ının yazılması
- [x] `trg_ITEMS_InsteadOf_Delete` (INSTEAD OF DELETE → `THROW 50001`) trigger'ının yazılması
- [x] `sp_Items_Ekle` ve `sp_Items_Guncelle` prosedürlerinin `@SupplierId` desteği ve `BRAND` otomatik yazımıyla güncellenmesi
- [x] Yeni `sp_Items_TumunuListele` (ITEMS + SUPPLIERS join, `SUPPLIERNAME` dahil) prosedürünün eklenmesi
- [x] Trigger testleri için `sp_ITEMS_FiyatGuncelle`, `sp_ITEMS_AdGuncelle`, `sp_SUPPLIERS_AdGuncelle` prosedürlerinin eklenmesi
- [x] Script'in idempotent (`IF OBJECT_ID`, `COL_LENGTH`, `CREATE OR ALTER`) yazılması ve `sqlcmd -f 65001` ile çalıştırılması
- [x] Transaction + `ROLLBACK` testi: fiyat/ad/tedarikçi log kayıtlarının oluştuğu, `ITEMS` silme denemesinin `50001` hatasıyla engellendiği ve rollback sonrası verinin bozulmadığı doğrulandı

### Aşama 5 — Tüm Tablolar İçin CRUD Stored Procedure'leri (`database/07_crud_stored_procedures.sql`)
- [x] `COUNTRIES`, `CITIES`, `TOWNS`, `DISTRICTS`, `USERS`, `ADDRESS`, `SUPPLIERS`, `ORDERS`, `ORDERDETAILS`, `PAYMENTS`, `INVOICES`, `INVOICEDETAILS` tabloları için `sp_<TABLO>_Listele / _Ekle / _Guncelle / _Sil` prosedürlerinin yazılması
- [x] Log tabloları (`ITEMS_PRICE_LOG`, `ITEMS_NAME_LOG`, `SUPPLIERS_NAME_LOG`) için CRUD prosedürlerinin eklenmesi
- [x] `sp_TOWNS_Ekle` prosedürünün identity olmayan `ID` için `@ID` alıp aynı değeri döndürmesi; diğer `Ekle` prosedürlerinin `SCOPE_IDENTITY()` ile yeni ID döndürmesi
- [x] Log listeleme prosedürlerinin üst tabloyla `LEFT JOIN` yapıp `ITEMCODE` / `ITEMNAME` / `SUPPLIERNAME` ek sütunlarını `LOGID DESC` sırasıyla döndürmesi
- [x] Bağlı ComboBox'lar için `sp_DISTRICTS_TownAra @TOWNID` prosedürünün eklenmesi
- [x] `INVOICES` hesaplanmış sütunlarının (`NETTOTAL`, `VATAMOUNT`) CRUD prosedürlerine dahil edilmemesi (veritabanı hesaplar)
- [x] Script'in `sqlcmd -f 65001` ile çalıştırılması ve veritabanında **4 trigger / 16 tablo / 69 kullanıcı prosedürü** doğrulaması (bu aşamadaki sayı; `08_store_procedures.sql` ile güncel toplam **70**)

### Aşama 6 — WinForms Veri Katmanı
- [x] `App.config` dosyasına `CostumeStoreDB` bağlantı dizesinin eklenmesi
- [x] `CustomDB.csproj` dosyasına `System.Configuration` referansının ve yeni dosyaların eklenmesi
- [x] `Data/DbHelper.cs`: `ExecuteDataTable`, `ExecuteNonQuery`, `ExecuteScalar`, `Param`, `GetConnectionInfo` yardımcıları; bağlantı dizesinin `App.config`'ten okunması (yoksa varsayılan)
- [x] `DbHelper` içinde stored procedure parametre adlarının `sys.parameters` üzerinden birebir eşlenmesi (ör. `@UNITPRICE` → `@UnitPrice`, `@YeniFiyat`) ve sonuçların önbelleğe alınması
- [x] `Data/TableDefinition.cs`: `ColumnKind`, `TriggerUiKind`, `LookupItem`, `LookupDefinition`, `ColumnDefinition`, `TriggerDefinition`, `TableDefinition` sınıfları
- [x] `Data/DatabaseCatalog.cs`: 16 tablonun tamamı için tablo/prosedür/kolon/etiket/tip/lookup/trigger metadata'sının tanımlanması

### Aşama 7 — Genel CRUD Formu (`CustomDB/Forms/CrudForm.*.cs`)
- [x] `CrudForm.Layout.cs`: başlık, sol tarafta kaydırmalı "Kayıt Bilgileri" alanları, sağ tarafta CRUD butonları + kayıt grid'i + trigger paneli, alt durum çubuğu
- [x] Kolon tipine göre editör üretimi: `TextBox`, `NumericUpDown`, `DateTimePicker` (nullable için onay kutusu), `CheckBox`, `ComboBox` (lookup)
- [x] `CrudForm.Data.cs`: lookup'ların stored procedure ile doldurulması, `TOWNID → DISTRICTID` gibi bağımlı (cascade) ComboBox'lar, `SUPPLIERID → BRAND` otomatik dolumu
- [x] Grid seçimi → alanların doldurulması (`SelectionChanged` + `CurrentCellChanged` senkronu, `_loadingRecord` / `_suppressEvents` bayraklarıyla döngü engelleme)
- [x] `CrudForm.Crud.cs`: Ekle / Güncelle / Sil / Listele / Yeni-Temizle butonları; yalnızca stored procedure çağrıları; zorunlu alan, uzunluk ve sayısal aralık doğrulamaları
- [x] Identity olmayan anahtar (`TOWNS.ID`) için yeni kayıtta sonraki ID'nin önerilmesi, kayıt seçilince anahtar alanının kilitlenmesi
- [x] Silme onayı ve `SqlException.Number == 50001` yakalanınca "INSTEAD OF DELETE Trigger" başlıklı özel uyarı mesajı
- [x] Ekle/Güncelle/Sil sonrası listenin ve (varsa) trigger log'larının yenilenmesi, seçili kaydın korunması (`_preferredKey`)

### Aşama 8 — Trigger Paneli (`CustomDB/Forms/CrudForm.Triggers.cs`)
- [x] `ITEMS` formunda trigger paneli: "Yeni Fiyat (TL)" `NumericUpDown` + "Fiyatı Güncelle (Trigger)" butonu, "Yeni Ürün Adı" `TextBox` + "Ürün Adını Güncelle (Trigger)" butonu, "Logları Yenile" butonu
- [x] `ITEMS` formunda 3 sekmeli log görüntüleyici: `ITEMS_PRICE_LOG`, `ITEMS_NAME_LOG`, `SUPPLIERS_NAME_LOG` DataGridView'leri
- [x] `SUPPLIERS` formunda "Yeni Tedarikçi Adı" `TextBox` + "Tedarikçi Adını Güncelle (Trigger)" butonu, "Logları Yenile" butonu ve `SUPPLIERS_NAME_LOG` DataGridView'i
- [x] Trigger butonlarının `sp_ITEMS_FiyatGuncelle`, `sp_ITEMS_AdGuncelle`, `sp_SUPPLIERS_AdGuncelle` prosedürlerini çağırması; işlem sonrası ilgili log sekmesinin seçilmesi
- [x] Log grid başlıklarının ilgili log tablosunun metadata'sından (`TableDefinition.GetLabel`) Türkçe olarak çözülmesi

### Aşama 9 — Ana Yönetim Paneli (`Form1`)
- [x] `Form1.Designer.cs`: koyu lacivert başlık, `FlowLayoutPanel`, bağlantı durumu footer'ı
- [x] `Form1.cs`: `DatabaseCatalog.All` üzerinden 16 tablo için buton üretimi ("MAĞAZA TABLOLARI" ve "TRIGGER LOG TABLOLARI" bölümleri)
- [x] Trigger'lı tabloların (ITEMS, SUPPLIERS) sarı, log tablolarının mor renkle işaretlenmesi
- [x] Butona basınca ilgili `TableDefinition` ile yeni bir `CrudForm` açılması
- [x] Açılışta `DbHelper.GetConnectionInfo()` ile bağlantı durumunun footer'da gösterilmesi ("Bağlantı: BAĞLI • SUNUCU / CostumeStoreDB")

### Aşama 10 — Derleme, Test ve Doğrulama
- [x] Tüm `.cs` ve `.config` dosyalarının UTF-8 BOM ile kaydedilmesi (Türkçe karakterlerin doğru görünmesi için)
- [x] `MSBuild` ile `CustomDB.csproj` derlemesinin hatasız tamamlanması (`CustomDB\bin\Debug\CustomDB.exe`)
- [x] Bağlantı ve 17 formun yüklenmesini kapsayan smoke testi (12 mağaza tablosu + `SUPPLIERS` + 3 log tablosu + ilgili formlar)
- [x] Otomatik test paketi ile **19 senaryonun tamamının** geçmesi (CRUD'lar, bağlı ComboBox, BRAND otomatik dolum, trigger'lar, INSTEAD OF DELETE engeli, log formları, Form1 ikon/buton kontrolü, mağaza satın alma akışı, mağaza hata kontrolleri)
- [x] `Form1`, `ITEMS`, `SUPPLIERS`, `ADDRESS` ve `StoreForm` (sepet dolu + satın alma sonrası makbuz) formlarının görsel yerleşim kontrolü
- [x] `database/01 → 09` script'lerinin sıfırdan kurulumda uçtan uca çalıştırılması ve sonuç veritabanının doğrulanması (16 uygulama tablosu + `sysdiagrams`, 70 uygulama prosedürü + 7 diyagram destek prosedürü, 4 trigger, 22 FK, 13 nonclustered index, `Diagram_0`)
- [x] Uygulamanın başlatılıp ana pencerenin açıldığının doğrulanması
- [x] Test sonrası veritabanının `CostumeStoreDB_clean_v4.bak` temiz yedeğinden geri yüklenmesi (125 ürün, 15 tedarikçi, tüm trigger'lar etkin); örnek trigger log kayıtları (`6/4/4`) stored procedure'lerle yeniden üretildi

### Aşama 11 — Dokümantasyon ve GitHub
- [x] Veritabanı script'lerinin depo düzenine uygun adlandırılması (`database/06_triggers_and_tables.sql`, `database/07_crud_stored_procedures.sql`)
- [x] Kapsamlı `README.md` dosyasının hazırlanması (plan, veritabanı değişiklikleri, WinForms mimarisi, kurulum, testler)
- [x] `.gitignore` dosyasının eklenmesi (`bin/`, `obj/`, `.vs/` hariç tutulur)
- [x] Tüm proje dosyalarının `CostumeStore-SQL-Project` deposuna commit ve push edilmesi

### Aşama 12 — Log FK'leri, Coğrafi Veri Script'i, Mağaza ve Görsel İyileştirmeler
- [x] Log tablolarına `ON DELETE CASCADE` yabancı anahtarların eklenmesi (`database/06_triggers_and_tables.sql` içinde idempotent olarak) — ana ürün/tedarikçi silindiğinde log kayıtları da temizlenir, tedarikçi silme log varken FK hatası vermez
- [x] `database/04b_geography_seed.sql` dosyasının oluşturulması: `COUNTRIES` (21 ülke; ilk sürümde 1), `CITIES` (161; ilk sürümde 81), `TOWNS` (1.117; ilk sürümde 957, manuel ID'ler `IDENTITY_INSERT` olmadan), `DISTRICTS` (53.465; ilk sürümde 53.145, `IDENTITY_INSERT ON` + `RESEED`) — 04 ile 05 arasındaki coğrafi veri boşluğu kapatıldı; 22 Aralık 2026'da 21 ülkeye genişletildi
- [x] `database/08_store_procedures.sql`: `sp_MAGAZA_SatinAl @USERID, @ADDRESSID, @PAYMENTTYPE, @SepetJson` — JSON sepeti `OPENJSON` ile çözer, müşteri/adres/ödeme/stok doğrulamalarını yapar, tek transaction içinde `ORDERS` → `ORDERDETAILS` → `PAYMENTS` → `INVOICES` → `INVOICEDETAILS` kayıtlarını oluşturur, `ITEMS.STOCK` değerlerini düşürür ve makbuz özetini döndürür; hata durumunda `ROLLBACK`
- [x] `Forms/StoreForm.cs`: ürün kartları (kategori ikonu, ad, marka, fiyat, stok), arama / kategori / sıralama / "sadece stokta olanlar" filtreleri, sepet (artır / azalt / çıkar / temizle, toplam), müşteriye göre filtrelenen adres listesi, ödeme tipi seçimi, satın al butonu ve makbuz paneli
- [x] `Data/UiIcons.cs` ve tüm formlarda (`Form1`, `CrudForm`, `StoreForm`) ikonlu başlık, buton, grup kutusu ve durum mesajları; ikonların her makinede görünmesi için `Segoe UI Emoji` yazı tipi
- [x] `Form1` başlığına "🛍️ Mağazayı Aç" butonu ve gradient başlık; `Form1` tablo butonlarına tabloya özel ikonlar
- [x] Ekran görüntülerinin `docs/screenshots/` altına eklenmesi ve README'de gösterilmesi
- [x] Commit geçmişinin düzenlenmesi: **7 commit** — 9 Aralık 2026 (2 commit: şema + seed/README), 13 Aralık 2026, 15 Aralık 2026, 21 Aralık 2026 (mağaza, log FK'leri, coğrafi seed, ikonlu arayüz, README) ve 22 Aralık 2026 (2 commit: SQL yorumlarının temizlenmesi + 21 ülke genişletmesi ve diyagram)

### Aşama 13 — Çok Ülkeli Coğrafya Genişletmesi ve Veritabanı Diyagramı (`03`, `04b`, `05`, `09`)
- [x] `COUNTRIES` tablosunun **21 ülkeye** genişletilmesi: Türkiye (`ID = 1`) + 20 yeni ülke (`ID = 2–21`): ALMANYA, AMERİKA BİRLEŞİK DEVLETLERİ, BİRLEŞİK KRALLIK, FRANSA, İTALYA, İSPANYA, HOLLANDA, BELÇİKA, İSVİÇRE, AVUSTURYA, İSVEÇ, NORVEÇ, DANİMARKA, FİNLANDİYA, POLONYA, ÇEK CUMHURİYETİ, YUNANİSTAN, JAPONYA, KANADA, AVUSTRALYA
- [x] `database/03_seed_data.sql`: ilk seed'deki `COUNTRIES` bloğunun 21 ülke ile (`IDENTITY_INSERT dbo.COUNTRIES ON`, `ID` 1–21, `RESEED 21`) güncellenmesi
- [x] `database/04b_geography_seed.sql`: yeni ülkelere 4'er şehir (`CITIES` `ID` 82–161, +80), şehir başına 2 ilçe (`TOWNS` `ID` 1008–1167, +160, identity değil), ilçe başına 2 mahalle (`DISTRICTS` `ID` 53146–53465, +320, `IDENTITY_INSERT ON` + `RESEED 53465`) eklenmesi; toplam **161 şehir / 1.117 ilçe / 53.465 mahalle**
- [x] `database/05_rich_seed_data.sql`: her yeni ülkeden 2'şer uluslararası müşteri (`USERS` `ID` 121–160, +40; ASCII kullanıcı adı/e-posta, ülke telefon kodları), her müşteriye 2 adres (`ADDRESS` `ID` 251–330, +80; biri "Ev Adresi" biri "İş Adresi", kendi ülkesinin şehir → ilçe → mahalle hiyerarşisinde, ülkeye özgü cadde adı ve 5 haneli posta kodu) ve her müşteriye 1 sipariş (`ORDERS` 251–290 + `ORDERDETAILS`, `PAYMENTS`, `INVOICES`, `INVOICEDETAILS`; +40 sipariş, +100 detay) eklenmesi — toplam **160 müşteri / 330 adres / 290 sipariş / 683 sipariş detayı**
- [x] Mevcut 120 Türk müşteri, 250 adres, 250 sipariş ve 583 detayın korunması; uluslararası blokların yalnızca yeni ID aralıklarına yazması
- [x] `database/09_diagram.sql`: SSMS Database Diagram olarak hazırlanan `Diagram_0` tanımının (16 tablo, 22 FK, `varbinary(max)` 91.652 bayt) 0x hex literal olarak depoya alınması; `dbo.sysdiagrams` tablosu ve 7 diyagram destek prosedürü + `dbo.fn_diagramobjects` idempotent (`CREATE OR ALTER`) kurulup tanımın `sp_creatediagram` / `sp_alterdiagram` ile eklenmesi/güncellenmesi
- [x] `01 → 09` sıfırdan kurulumun, FK tutarlılık kontrollerinin (adres → ülke/şehir/ilçe/mahalle, sipariş → detay/ödeme/fatura, yetim kayıt) ve 19 senaryoluk otomatik test paketinin yeni veri setiyle doğrulanması
- [x] README'nin yeni sayılar, `04b` / `09_diagram.sql`, diyagram bölümü ve kapsam notuyla güncellenmesi

### Gelecek / Yol Haritası (Henüz Yapılmadı)
- [ ] C# ASP.NET Core web arayüzünün geliştirilmesi
- [ ] Kullanıcı girişi / yetkilendirme (rol tabanlı erişim)
- [ ] Raporlama ve özet panoları (log analizi, stok/fiyat değişim raporları)
- [ ] Log tabloları için arşivleme / temizleme prosedürü

---

## 4. Veritabanı Tasarımı (`CostumeStoreDB`)

### 4.1 Tablolar ve Kayıt Sayıları

| Modül | Tablo | Kayıt Sayısı | Açıklama |
| :--- | :--- | :---: | :--- |
| **Konum** | `COUNTRIES` | 21 | Türkiye (`ID = 1`) + 20 ülke (`ID = 2–21`) |
| | `CITIES` | 161 | Türkiye'nin 81 ili (`ID = 1–81`) + yeni ülkelerin 80 şehri (`ID = 82–161`, her ülkede 4) |
| | `TOWNS` | 1.117 | Türkiye'nin 957 ilçesi (`ID = 1–1007`) + yeni ülkelerin 160 ilçesi (`ID = 1008–1167`, şehir başına 2); `ID` manuel atanır, identity değildir |
| | `DISTRICTS` | 53.465 | Türkiye'nin 53.145 mahallesi + yeni ülkelerin 320 mahallesi (`ID = 53146–53465`, ilçe başına 2) |
| **Müşteri & Adres** | `USERS` | 160 | 120 Türk müşteri (`ID = 1–120`) + 20 yeni ülkenin her birinden 2'şer uluslararası müşteri (`ID = 121–160`); profil, iletişim, cinsiyet ve doğum tarihi |
| | `ADDRESS` | 330 | 250 Türk adresi (`ID = 1–250`) + uluslararası müşterilere 2'şer adres (`ID = 251–330`, 1 Ev + 1 İş); müşteri başına 1–3 adres (`ADDRESSTITLE`) |
| **Ürün Kataloğu** | `ITEMS` | 125 | 4 katmanlı kategori (`CATEGORY1..4`), `ITEMCODE`, `UNITPRICE`, `STOCK`, `BRAND`, `SUPPLIERID` |
| **Tedarikçi** | `SUPPLIERS` | 15 | ★ Yeni: `SUPPLIERID`, `SUPPLIERNAME` |
| **Sipariş & Ödeme & Fatura** | `ORDERS` | 290 | Türkiye'deki 250 sipariş + uluslararası müşterilere 40 sipariş (`ID = 251–290`); sipariş üst bilgileri ve toplam tutar |
| | `ORDERDETAILS` | 683 | Türkiye'deki 583 kalem + uluslararası 40 siparişin 100 kalemi (`AMOUNT * UNITPRICE = LINETOTAL`) |
| | `PAYMENTS` | 290 | Türkiye'deki 250 ödeme + uluslararası 40 ödeme; ödeme tipi, onay kodu ve toplam tutar |
| | `INVOICES` | 290 | Türkiye'deki 250 fatura + uluslararası 40 fatura; kargo fiş no, KDV oranı (`%20`), hesaplanmış `NETTOTAL` / `VATAMOUNT` |
| | `INVOICEDETAILS` | 683 | Türkiye'deki 583 satır + uluslararası 100 satır; sipariş kalemleriyle eşleşen fatura satırları |
| **Trigger Log** | `ITEMS_PRICE_LOG` | 0 (başlangıçta) | ★ Yeni: ürün fiyat değişim log'u |
| | `ITEMS_NAME_LOG` | 0 (başlangıçta) | ★ Yeni: ürün adı değişim log'u |
| | `SUPPLIERS_NAME_LOG` | 0 (başlangıçta) | ★ Yeni: tedarikçi adı değişim log'u |

Ülke dağılımı: Türkiye 81 il / 120 müşteri / 250 adres / 250 sipariş; yeni 20 ülkenin her birinde 4 şehir, 8 ilçe, 16 mahalle, 2 müşteri, 4 adres ve 2 sipariş bulunur. Yeni ülkeler: ALMANYA, AMERİKA BİRLEŞİK DEVLETLERİ, BİRLEŞİK KRALLIK, FRANSA, İTALYA, İSPANYA, HOLLANDA, BELÇİKA, İSVİÇRE, AVUSTURYA, İSVEÇ, NORVEÇ, DANİMARKA, FİNLANDİYA, POLONYA, ÇEK CUMHURİYETİ, YUNANİSTAN, JAPONYA, KANADA, AVUSTRALYA.

Uluslararası veri üretimi (`database/05_rich_seed_data.sql`): Her yeni ülkeden 2 müşteri (ASCII ad/kullanıcı adı/e-posta, `E`/`K` cinsiyet, ülke telefon koduyla `TELNR1`/`TELNR2`), her müşteri için 1 "Ev Adresi" + 1 "İş Adresi" (biri kendi şehrinde, diğeri ülkesindeki başka bir şehirde; ülkeye özgü cadde adı, 5 haneli posta kodu, `NO`/`D` kapı/bina numarası) ve her müşteri için 1 sipariş (2–3 kalem, ödeme `ISOK = 1`, `%20` KDV'li fatura ve birebir `INVOICEDETAILS` satırları) üretilir. Temiz kurulumda trigger log tabloları boştur; canlı çalışma veritabanındaki `6/4/4` örnek log kaydı `sp_ITEMS_FiyatGuncelle`, `sp_ITEMS_AdGuncelle` ve `sp_SUPPLIERS_AdGuncelle` çağrılarıyla oluşturulmuştur.

### 4.2 Yeni Tablolar (`database/06_triggers_and_tables.sql`)

| Tablo | Sütunlar | Kısıtlar / İndeksler |
| :--- | :--- | :--- |
| `SUPPLIERS` | `SUPPLIERID int IDENTITY(1,1)`, `SUPPLIERNAME varchar(50) NOT NULL` | `PK_SUPPLIERS`, `UQ_SUPPLIERS_SUPPLIERNAME` |
| `ITEMS_PRICE_LOG` | `LOGID int IDENTITY(1,1)`, `ITEMID int NOT NULL`, `OLD_PRICE float NULL`, `NEW_PRICE float NULL`, `CHANGE_DATE datetime2(7) NOT NULL` | `PK_ITEMS_PRICE_LOG`, `DF_ITEMS_PRICE_LOG_CHANGE_DATE DEFAULT SYSDATETIME()`, `IX_ITEMS_PRICE_LOG_ITEMID` |
| `ITEMS_NAME_LOG` | `LOGID int IDENTITY(1,1)`, `ITEMID int NOT NULL`, `OLD_NAME varchar(120) NULL`, `NEW_NAME varchar(120) NULL`, `CHANGE_DATE datetime2(7) NOT NULL` | `PK_ITEMS_NAME_LOG`, `DF_ITEMS_NAME_LOG_CHANGE_DATE DEFAULT SYSDATETIME()`, `IX_ITEMS_NAME_LOG_ITEMID` |
| `SUPPLIERS_NAME_LOG` | `LOGID int IDENTITY(1,1)`, `SUPPLIERID int NOT NULL`, `OLD_SUPPLIER_NAME varchar(50) NULL`, `NEW_SUPPLIER_NAME varchar(50) NULL`, `CHANGE_DATE datetime2(7) NOT NULL` | `PK_SUPPLIERS_NAME_LOG`, `DF_SUPPLIERS_NAME_LOG_CHANGE_DATE DEFAULT SYSDATETIME()`, `IX_SUPPLIERS_NAME_LOG_SUPPLIERID` |

Log tablolarının yabancı anahtarları (`database/06_triggers_and_tables.sql`, idempotent eklenir):

| Yabancı Anahtar | İlişki | Silme Davranışı | Açıklama |
| :--- | :--- | :--- | :--- |
| `FK_ITEMS_PRICE_LOG_ITEMS` | `ITEMS_PRICE_LOG(ITEMID) → ITEMS(ID)` | `ON DELETE CASCADE` | Ürün silinirse fiyat log'ları da silinir |
| `FK_ITEMS_NAME_LOG_ITEMS` | `ITEMS_NAME_LOG(ITEMID) → ITEMS(ID)` | `ON DELETE CASCADE` | Ürün silinirse ad log'ları da silinir |
| `FK_SUPPLIERS_NAME_LOG_SUPPLIERS` | `SUPPLIERS_NAME_LOG(SUPPLIERID) → SUPPLIERS(SUPPLIERID)` | `ON DELETE CASCADE` | Tedarikçi silinirse ad log'ları da silinir; `sp_SUPPLIERS_Sil` log varken FK hatası vermez |

Bu üç FK ile birlikte veritabanındaki **22 yabancı anahtarın tamamı** 16 tabloyu birbirine bağlar; FK'si olmayan tablo kalmamıştır.

Aynı script içinde `ITEMS` tablosuna eklenenler:

- `SUPPLIERID int NOT NULL` sütunu (önce nullable eklenir, `BRAND` → `SUPPLIERS` eşlemesiyle doldurulur, sonra `NOT NULL` yapılır).
- `FK_ITEMS_SUPPLIERS` yabancı anahtarı: `ITEMS(SUPPLIERID) → SUPPLIERS(SUPPLIERID)`.
- 15 farklı `ITEMS.BRAND` değeri `SUPPLIERS.SUPPLIERNAME` olarak aktarılır ve mevcut 125 ürünün tamamı ilgili tedarikçiyle eşleştirilir.

### 4.3 Trigger'lar

| Trigger | Tablo | Zamanlama | Davranış |
| :--- | :--- | :--- | :--- |
| `trg_ITEMS_ProductPrice_Log` | `ITEMS` | `AFTER UPDATE` | `inserted` / `deleted` üzerinden `UNITPRICE` değeri **değişen** satırlar için `ITEMS_PRICE_LOG`'a `ITEMID`, eski fiyat (`OLD_PRICE`), yeni fiyat (`NEW_PRICE`) ve `SYSDATETIME()` yazar. |
| `trg_ITEMS_ProductName_Log` | `ITEMS` | `AFTER UPDATE` | `ITEMNAME` değeri **değişen** satırlar için `ITEMS_NAME_LOG`'a `ITEMID`, eski ad (`OLD_NAME`), yeni ad (`NEW_NAME`) ve `SYSDATETIME()` yazar. |
| `trg_SUPPLIERS_SupplierName_Log` | `SUPPLIERS` | `AFTER UPDATE` | `SUPPLIERNAME` değeri **değişen** satırlar için `SUPPLIERS_NAME_LOG`'a eski/yeni adı yazar; ayrıca ilgili tedarikçiye bağlı tüm `ITEMS.BRAND` değerlerini yeni tedarikçi adıyla **senkronlar**. |
| `trg_ITEMS_InsteadOf_Delete` | `ITEMS` | `INSTEAD OF DELETE` | `deleted` tablosu doluysa `THROW 50001, N'Bu tabloda silme işlemi yapılamaz! (INSTEAD OF DELETE trigger)', 1;` çalıştırır; silme işlemi gerçekleşmez. |

Notlar:

- Log trigger'ları `WHERE d.<kolon> <> i.<kolon>` koşuluyla yalnızca gerçekten değişen satırları loglar; aynı değerle yapılan güncellemeler log kaydı oluşturmaz.
- `trg_SUPPLIERS_SupplierName_Log` içindeki `ITEMS.BRAND` güncellemesi `ITEMS.UNITPRICE` / `ITEMS.ITEMNAME` alanlarına dokunmadığı için ek fiyat/ad log'u üretmez.
- `ITEMS` silme engeli kasıtlıdır: hem `sp_Items_Sil` hem de doğrudan `DELETE FROM dbo.ITEMS ...` denemeleri trigger tarafından engellenir. Test verisi temizliği gerektiğinde trigger geçici olarak devre dışı bırakılabilir:
  ```sql
  DISABLE TRIGGER dbo.trg_ITEMS_InsteadOf_Delete ON dbo.ITEMS;
  DELETE FROM dbo.ITEMS WHERE ...;
  ENABLE TRIGGER dbo.trg_ITEMS_InsteadOf_Delete ON dbo.ITEMS;
  ```

### 4.4 Stored Procedure'ler

#### `database/06_triggers_and_tables.sql` içindekiler

| Prosedür | Açıklama |
| :--- | :--- |
| `sp_Items_Ekle` (güncellendi) | `@ItemCode, @ItemName, @UnitPrice, @Stock, @Category1..4, @Brand, @SupplierId = NULL`. `@SupplierId` verilmişse tedarikçinin **güncel** `SUPPLIERNAME` değeri `BRAND`'a yazılır; verilmemişse `@Brand` üzerinden tedarikçi bulunur. Geçersiz tedarikçide `THROW 50002`. Yeni `ID` döndürür (`SCOPE_IDENTITY()`). |
| `sp_Items_Guncelle` (güncellendi) | `@ID` + aynı alanlar. Kayıt yoksa veya tedarikçi geçersizse `THROW 50002`; `BRAND` yine tedarikçi adından yazılır. Fiyat/ad değişimi ilgili trigger log'larını tetikler. |
| `sp_Items_TumunuListele` (yeni) | `ITEMS` + `SUPPLIERS LEFT JOIN`; `SUPPLIERNAME` sütunu dahil tüm ürün alanlarını `ID` sırasıyla döndürür. `CrudForm` ITEMS listesi ve ürün lookup'ları bu prosedürü kullanır. |
| `sp_Items_Sil` (02'den korunur) | `DELETE FROM dbo.ITEMS WHERE ID = @ID` — `trg_ITEMS_InsteadOf_Delete` nedeniyle her zaman `50001` hatası verir. |
| `sp_Items_Listele` (02'den korunur) | `vw_Items_Kategorili` üzerinden eski listeleme davranışı korunur. |
| `sp_ITEMS_FiyatGuncelle` | Trigger testi için: `@ID, @YeniFiyat`; kayıt yoksa veya fiyat ≤ 0 ise `THROW 50002`; yalnızca `UNITPRICE` günceller. |
| `sp_ITEMS_AdGuncelle` | Trigger testi için: `@ID, @YeniAd`; boş ad engellenir, `LTRIM/RTRIM` uygular; yalnızca `ITEMNAME` günceller. |
| `sp_SUPPLIERS_AdGuncelle` | Trigger testi için: `@SUPPLIERID, @YeniAd`; boş ad engellenir; yalnızca `SUPPLIERS.SUPPLIERNAME` günceller (trigger `ITEMS.BRAND` senkronunu yapar). |

#### `database/07_crud_stored_procedures.sql` içindekiler

Her tablo için dört standart prosedür üretilmiştir:

| Tablo | Listele | Ekle | Güncelle | Sil | Özel Not |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `COUNTRIES` | `sp_COUNTRIES_Listele` | `sp_COUNTRIES_Ekle` | `sp_COUNTRIES_Guncelle` | `sp_COUNTRIES_Sil` | `ID` `tinyint` identity |
| `CITIES` | `sp_CITIES_Listele` | `sp_CITIES_Ekle` | `sp_CITIES_Guncelle` | `sp_CITIES_Sil` | `ID` `smallint` identity |
| `TOWNS` | `sp_TOWNS_Listele` | `sp_TOWNS_Ekle` | `sp_TOWNS_Guncelle` | `sp_TOWNS_Sil` | `ID` identity değildir; `Ekle` `@ID` alır ve `@ID` döndürür |
| `DISTRICTS` | `sp_DISTRICTS_Listele` | `sp_DISTRICTS_Ekle` | `sp_DISTRICTS_Guncelle` | `sp_DISTRICTS_Sil` | Ek olarak `sp_DISTRICTS_TownAra @TOWNID` (bağlı ComboBox) |
| `USERS` | `sp_USERS_Listele` | `sp_USERS_Ekle` | `sp_USERS_Guncelle` | `sp_USERS_Sil` | Tüm profil alanları |
| `ADDRESS` | `sp_ADDRESS_Listele` | `sp_ADDRESS_Ekle` | `sp_ADDRESS_Guncelle` | `sp_ADDRESS_Sil` | `ADDRESSTITLE` dahil |
| `SUPPLIERS` | `sp_SUPPLIERS_Listele` | `sp_SUPPLIERS_Ekle` | `sp_SUPPLIERS_Guncelle` | `sp_SUPPLIERS_Sil` | Güncelleme trigger'ı tetikler |
| `ORDERS` | `sp_ORDERS_Listele` | `sp_ORDERS_Ekle` | `sp_ORDERS_Guncelle` | `sp_ORDERS_Sil` | — |
| `ORDERDETAILS` | `sp_ORDERDETAILS_Listele` | `sp_ORDERDETAILS_Ekle` | `sp_ORDERDETAILS_Guncelle` | `sp_ORDERDETAILS_Sil` | — |
| `PAYMENTS` | `sp_PAYMENTS_Listele` | `sp_PAYMENTS_Ekle` | `sp_PAYMENTS_Guncelle` | `sp_PAYMENTS_Sil` | — |
| `INVOICES` | `sp_INVOICES_Listele` | `sp_INVOICES_Ekle` | `sp_INVOICES_Guncelle` | `sp_INVOICES_Sil` | `NETTOTAL` / `VATAMOUNT` hesaplanmış sütunlar olduğundan parametrelerde yoktur |
| `INVOICEDETAILS` | `sp_INVOICEDETAILS_Listele` | `sp_INVOICEDETAILS_Ekle` | `sp_INVOICEDETAILS_Guncelle` | `sp_INVOICEDETAILS_Sil` | — |
| `ITEMS_PRICE_LOG` | `sp_ITEMS_PRICE_LOG_Listele` | `sp_ITEMS_PRICE_LOG_Ekle` | `sp_ITEMS_PRICE_LOG_Guncelle` | `sp_ITEMS_PRICE_LOG_Sil` | `Listele`: `ITEMS` join → `ITEMCODE`, `ITEMNAME`; `LOGID DESC` |
| `ITEMS_NAME_LOG` | `sp_ITEMS_NAME_LOG_Listele` | `sp_ITEMS_NAME_LOG_Ekle` | `sp_ITEMS_NAME_LOG_Guncelle` | `sp_ITEMS_NAME_LOG_Sil` | `Listele`: `ITEMS` join → `ITEMCODE`, `ITEMNAME`; `LOGID DESC` |
| `SUPPLIERS_NAME_LOG` | `sp_SUPPLIERS_NAME_LOG_Listele` | `sp_SUPPLIERS_NAME_LOG_Ekle` | `sp_SUPPLIERS_NAME_LOG_Guncelle` | `sp_SUPPLIERS_NAME_LOG_Sil` | `Listele`: `SUPPLIERS` join → `SUPPLIERNAME`; `LOGID DESC` |

Genel kurallar:

- `Ekle` prosedürleri yeni kaydın anahtarını `YeniID` sütunu olarak döndürür (`SCOPE_IDENTITY()`; `TOWNS` için `@ID`).
- `Guncelle` prosedürlerinde ilk parametre daima birincil anahtardır (`@ID`, `@LOGID`, `@SUPPLIERID`).
- Log tablolarının `Ekle` prosedürleri `@CHANGE_DATE` verilmezse `SYSDATETIME()` kullanır.
- Toplam kullanıcı prosedürü sayısı: **70** (`02`'den 4 ITEMS proc'u + `06`'dan 4 yeni/güncel ITEMS proc'u + 3 trigger test proc'u + `07`'den 15×4 = 60 CRUD proc'u + 1 `sp_DISTRICTS_TownAra` + `08`'den 1 mağaza satın alma proc'u).

#### `database/08_store_procedures.sql` içindekiler

| Prosedür | Parametreler | Açıklama |
| :--- | :--- | :--- |
| `sp_MAGAZA_SatinAl` | `@USERID INT`, `@ADDRESSID INT`, `@PAYMENTTYPE TINYINT`, `@SepetJson NVARCHAR(MAX)` | Mağaza sepetini tek transaction'da siparişe, sipariş detaylarına, ödemeye, faturaya ve fatura detaylarına dönüştürür; ürün stoklarını düşürür ve `OrderID`, `InvoiceID`, `CargoFicheNo`, `ApproveCode`, `TotalPrice`, `NetTotal`, `VatAmount`, `LineCount`, `TotalQuantity`, `PaymentType` sütunlarından oluşan makbuz özetini döndürür. |

`sp_MAGAZA_SatinAl` çalışma adımları ve doğrulamaları:

1. **Girdi doğrulaması:** `@SepetJson` boş veya geçersiz JSON ise `THROW 50010`; müşteri yoksa `50011`; adres seçilen müşteriye ait değilse `50012`; ödeme tipi `1` (Kredi Kartı) veya `2` (Havale/EFT) değilse `50013`.
2. **Sepetin çözümlenmesi:** `OPENJSON(@SepetJson) WITH (itemId INT '$.itemId', quantity INT '$.quantity')` ile aynı ürünlerin adetleri toplanır (`@Cart`); boş sepet `50010`, geçersiz adet `50014`, veritabanında bulunmayan ürün `50015` hatası verir.
3. **Stok kontrolü:** Herhangi bir ürünün stoğu istenen adetten azsa, ürün adı / mevcut stok / istenen adedi içeren `50016` hatası fırlatılır (transaction başlamadan önce).
4. **Transaction (`SET XACT_ABORT ON`):**
   - `ORDERS` (`STATUS_ = 2`, toplam tutar `TOTALPRICE`) → `ORDERDETAILS` (satır bazında `AMOUNT`, `UNITPRICE = ROUND(ITEMS.UNITPRICE, 2)`, `LINETOTAL`)
   - `PAYMENTS` (`ISOK = 1`, `APPROVECODE = 'APPRV' + sıfır dolgulu sipariş no`, `DATE_ = sipariş + 3 sn`)
   - `INVOICES` (`VATRATE = 20`, `CARGOFICHENO = 'CRGF' + sıfır dolgulu sipariş no`, `DATE_ = sipariş + 11 saat`; `NETTOTAL` / `VATAMOUNT` hesaplanmış sütunlar otomatik oluşur)
   - `INVOICEDETAILS` (sipariş detaylarından birebir kopya)
   - `ITEMS.STOCK = STOCK - adet`
5. **Hata yönetimi:** `CATCH` bloğunda `XACT_STATE() <> 0` ise `ROLLBACK TRANSACTION` yapılır ve hata yeniden fırlatılır; yarım kalmış sipariş/fatura/stok değişikliği oluşmaz.

### 4.5 Script'lerin Çalıştırılması

Script'ler `GO` ayraçları ve `USE CostumeStoreDB` ifadeleri içerir; Türkçe karakterler için `sqlcmd` **`-f 65001`** (UTF-8) ile çalıştırılmalıdır.

Mevcut bir `CostumeStoreDB` üzerine trigger/log/CRUD, mağaza ve diyagram değişikliklerini uygulamak için (sıfırdan kurulumun tam sırası için bkz. Bölüm 6.2):

```powershell
sqlcmd -S localhost -E -C -d CostumeStoreDB -f 65001 -b -i database\06_triggers_and_tables.sql
sqlcmd -S localhost -E -C -d CostumeStoreDB -f 65001 -b -i database\07_crud_stored_procedures.sql
sqlcmd -S localhost -E -C -d CostumeStoreDB -f 65001 -b -i database\08_store_procedures.sql
sqlcmd -S localhost -E -C -d CostumeStoreDB -f 65001 -b -i database\09_diagram.sql
```

> `06_triggers_and_tables.sql`, `07_crud_stored_procedures.sql`, `08_store_procedures.sql` ve `09_diagram.sql` idempotent yazılmıştır (`IF OBJECT_ID`, `COL_LENGTH`, `IF NOT EXISTS`, `CREATE OR ALTER`, `sp_creatediagram` / `sp_alterdiagram`); güvenle tekrar çalıştırılabilir. Mevcut veritabanı eski tek ülkeli veri setiyle kurulduysa 21 ülkelik veri için `04` → `04b` → `05` → `06` → `07` → `08` → `09` sırasıyla veri katmanı yeniden yüklenmelidir (`04_schema_upgrade_and_geo.sql` coğrafya, kullanıcı, adres ve sipariş verilerini temizler).

### 4.6 Veritabanı Diyagramı (ER) — `Diagram_0`

SSMS **Database Diagrams** ile hazırlanan ilişki diyagramı `CostumeStoreDB` içinde `dbo.sysdiagrams` tablosunda saklanır:

| Özellik | Değer |
| :--- | :--- |
| Diyagram adı | `Diagram_0` |
| `diagram_id` / `principal_id` / `version` | `1` / `1` (`dbo`) / `1` |
| `definition` boyutu | `91.652` bayt (`varbinary(max)`) |
| Kapsam | 16 uygulama tablosunun tamamı + 22 yabancı anahtar ilişkisi |
| Tablolar | `ADDRESS`, `CITIES`, `COUNTRIES`, `DISTRICTS`, `INVOICEDETAILS`, `INVOICES`, `ITEMS`, `ITEMS_NAME_LOG`, `ITEMS_PRICE_LOG`, `ORDERDETAILS`, `ORDERS`, `PAYMENTS`, `SUPPLIERS`, `SUPPLIERS_NAME_LOG`, `TOWNS`, `USERS` |
| Depo dosyası | `database/09_diagram.sql` |

`database/09_diagram.sql` şunları idempotent biçimde yapar:

1. `dbo.sysdiagrams` tablosu yoksa oluşturur (`PK_sysdiagrams`, `UK_principal_name`).
2. SSMS diyagram destek nesnelerini `CREATE OR ALTER` ile kurar/günceller: `dbo.fn_diagramobjects`, `sp_helpdiagrams`, `sp_helpdiagramdefinition`, `sp_creatediagram`, `sp_alterdiagram`, `sp_renamediagram`, `sp_dropdiagram`, `sp_upgraddiagrams`.
3. `Diagram_0` tanımını 0x hex literalden `VARBINARY(MAX)` değişkene yükler; diyagram yoksa `sp_creatediagram`, varsa `sp_alterdiagram` ile yazar.

Diyagramı SSMS'de görüntülemek için `CostumeStoreDB` → **Database Diagrams** → `Diagram_0` açılır. Tanımı SQL ile doğrulamak için:

```sql
EXEC dbo.sp_helpdiagramdefinition @diagramname = N'Diagram_0', @owner_id = 1;
-- veya:
SELECT diagram_id, name, principal_id, version, DATALENGTH(definition) AS Boyut
FROM dbo.sysdiagrams;
```

> **Not:** `dbo.sysdiagrams` bir SQL Server / SSMS destek tablosudur (`is_ms_shipped = 0` döndüğü için `sys.tables` sayımına dahil olur); uygulama tablosu sayısı **16**'dır. `09_diagram.sql` ile getirilen 7 prosedür + 1 fonksiyon diyagram destek nesneleridir; uygulama stored procedure sayısı **70** olarak kalır. `09_diagram.sql` her çalıştırıldığında aynı tanımı yazdığı için diyagram SHA-256 özeti değişmez.

---

## 5. WinForms Yönetim Uygulaması (`CustomDB`)

### 5.1 Genel Çalışma Akışı

```text
Form1 (yönetim paneli — gradient başlık, ikonlu butonlar)
  ├─ 16 tablo butonu  ──►  CrudForm(TableDefinition)
  │                           ├─ Listele  : sp_<TABLO>_Listele  → DataGridView + ComboBox lookup'lar
  │                           ├─ Ekle     : sp_<TABLO>_Ekle     → yeni kayıt + seçim
  │                           ├─ Güncelle : sp_<TABLO>_Guncelle → seçili kaydı güncelle
  │                           ├─ Sil      : sp_<TABLO>_Sil      → onay + hata yönetimi (50001)
  │                           └─ Trigger  : yalnızca ITEMS ve SUPPLIERS formlarında ekstra panel
  └─ 🛍️ Mağazayı Aç  ──►  StoreForm
                              ├─ Katalog  : sp_Items_TumunuListele → ürün kartları + filtreler
                              ├─ Müşteri  : sp_USERS_Listele       → müşteri ComboBox'ı
                              ├─ Adres    : sp_ADDRESS_Listele     → seçili müşterinin adresleri
                              └─ Satın Al : sp_MAGAZA_SatinAl      → sipariş + ödeme + fatura + stok + makbuz
```

### 5.2 Dosya Bazlı Açıklamalar

| Dosya | Görev |
| :--- | :--- |
| `Data/DbHelper.cs` | Bağlantı dizesi (`App.config` → `CostumeStoreDB`, yoksa varsayılan), `ExecuteDataTable`, `ExecuteNonQuery`, `ExecuteScalar`, `Param`, `GetConnectionInfo`. Stored procedure parametre adlarını `sys.parameters` üzerinden birebir eşler ve önbelleğe alır (ör. editör `@UNITPRICE` gönderirken prosedür `@UnitPrice` bekliyorsa otomatik düzeltir). |
| `Data/TableDefinition.cs` | `ColumnKind` (Text, Integer, Decimal, Float, Date, DateTime, Bool, Lookup), `TriggerUiKind` (None, Items, Suppliers), `LookupItem`, `LookupDefinition` (bağımlı lookup için `ParentColumn` / `ParentParameter`), `ColumnDefinition` (`IsKey`, `IsIdentity`, `IsComputed`, `IsReadOnly`, `IsNullable`, `MaxLength`, sayısal aralık, `DefaultValue`, `AutoFillFromColumn`), `TriggerDefinition`, `TableDefinition` (`KeyColumn`, `EditableColumns`, `GetLabel`). |
| `Data/DatabaseCatalog.cs` | 16 tablonun statik kataloğu: tablo adı, Türkçe başlık, 4 CRUD prosedürü, kolonlar/etiketler/tipler, lookup prosedürleri, ek sütun başlıkları ve trigger tanımları. `Form1` butonları ve `CrudForm` alanları bu katalogdan üretilir. |
| `Data/UiIcons.cs` | Tablo adı → ikon (`ForTable`) ve ürün kategorisi (`CATEGORY1`) → ikon (`ForCategory`) eşlemeleri; `Form1` ve `StoreForm` tarafından kullanılır. |
| `Form1.cs` / `Form1.Designer.cs` | Ana panel: gradient başlık, "🛍️ Mağazayı Aç" ve "🔄 Bağlantı" butonları, "🎭 MAĞAZA TABLOLARI" (13 buton) ve "📝 TRIGGER LOG TABLOLARI" (3 buton) bölümleri; her tablo butonunda tabloya özel ikon; sarı = trigger'lı tablo, mor = log tablosu; tıklanınca `new CrudForm(def).Show(this)`; footer'da canlı bağlantı bilgisi. |
| `Forms/StoreForm.cs` | Mağaza ekranı: ürün kartları (kategori ikonu, ad, marka, fiyat, stok), arama/kategori/sıralama/stok filtreleri, sepet tablosu, müşteri → adres bağımlı seçimi, ödeme tipi, `sp_MAGAZA_SatinAl` çağrısı ve makbuz paneli. |
| `Forms/CrudForm.cs` | Ortak alanlar (`_editors`, `_selectedKey`, `_preferredKey`, `_loadingRecord`, `_suppressEvents`), CRUD buton olayları, `SetStatus`, `Warn`, `ShowDbError`. |
| `Forms/CrudForm.Layout.cs` | 3 satırlı kök yerleşim (başlık / içerik / durum çubuğu); sol tarafta kaydırmalı alan paneli; sağ tarafta CRUD butonları, kayıt grid'i ve trigger paneli; kolon tipine göre editör üretimi; grid stili ve başlık çözümlemesi. |
| `Forms/CrudForm.Data.cs` | Lookup'ların doldurulması, bağımlı lookup'ların (İlçe → Mahalle) yenilenmesi, `AutoFillFromColumn` ile otomatik doldurma, `LoadData`, grid seçiminden editörlere veri aktarımı, "Yeni kayıt" modu için sıfırlama. |
| `Forms/CrudForm.Crud.cs` | `ExecuteCreate`, `ExecuteUpdate`, `ExecuteDelete`, parametre üretimi (`BuildParameters`), doğrulama (`ValidationException`), `SqlException.Number == 50001` için özel mesaj. |
| `Forms/CrudForm.Triggers.cs` | `BuildTriggerPanel`, `PrefillTriggerInputs`, `LoadTriggerLogs`, `BindGrid`, `SelectLogTab`, trigger buton tıklamaları (`TriggerPriceButton_Click`, `TriggerNameButton_Click`, `TriggerSupplierNameButton_Click`, `TriggerRefreshLogsButton_Click`). |

### 5.3 `Form1` — Ana Yönetim Paneli

- Lacivert → indigo **gradient başlık**: "🎭 CostumeStoreDB Yönetim Paneli" ve alt açıklama; sağda **"🛍️ Mağazayı Aç"** ve **"🔄 Bağlantı"** butonları.
- **13 mağaza tablosu butonu:** `COUNTRIES`, `CITIES`, `TOWNS`, `DISTRICTS`, `USERS`, `ADDRESS`, `ITEMS`, `SUPPLIERS`, `ORDERS`, `ORDERDETAILS`, `PAYMENTS`, `INVOICES`, `INVOICEDETAILS`.
- **3 trigger log tablosu butonu:** `ITEMS_PRICE_LOG`, `ITEMS_NAME_LOG`, `SUPPLIERS_NAME_LOG`.
- Butonlar iki satırlı etiket gösterir: tabloya özel ikon + tablo adı + Türkçe başlık (ör. `🎭 ITEMS` / `Ürünler`) ve `Tag` olarak ilgili `TableDefinition`'ı taşır.
- Alt bilgi çubuğu: `Bağlantı: BAĞLI • SUNUCU / CostumeStoreDB` ve renk açıklaması.

### 5.4 `CrudForm` — Tablo Bazlı CRUD Formu

Her formda ortak olarak bulunur:

- **Butonlar (ikonlu):** `🧹 Yeni / Temizle`, `➕ Ekle (Create)`, `✏️ Güncelle (Update)`, `🗑️ Sil (Delete)`, `🔄 Listele / Yenile`.
- **Kayıt listesi:** Salt okunur `DataGridView` (tam satır seçimi, tek seçim, zebra satırlar); seçili satırın anahtarı ve "Yeni kayıt modu" bilgisi üstte gösterilir.
- **Alanlar:** Sol tarafta etiket + editör; zorunlu alanlar, maksimum uzunluklar, sayısal aralıklar ve `UNITPRICE > 0` kontrolü `Ekle` / `Güncelle` öncesi doğrulanır.
- **Lookup ComboBox'lar:** Değerler ilgili `sp_<TABLO>_Listele` (veya `sp_DISTRICTS_TownAra`) prosedürüyle doldurulur; nullable alanlarda başa "(Seçiniz)" eklenir; açılır liste genişliği içeriğe göre ayarlanır.
- **Bağlı ComboBox:** `ADDRESS` formunda `TOWNID` değişince `DISTRICTID` listesi `sp_DISTRICTS_TownAra @TOWNID` ile yeniden doldurulur; kayıt yüklenirken önce üst ComboBox seçilir, sonra alt ComboBox değeri seçilir.
- **Otomatik dolum:** `ITEMS` formunda `SUPPLIERID` seçimi `BRAND` alanına tedarikçi adını yazar; `BRAND` salt okunurdur.
- **Özel anahtarlar:** `TOWNS.ID` identity olmadığı için yeni kayıtta mevcut en büyük ID + 1 önerilir; kayıt seçiliyken anahtar alanı kilitlenir.
- **Hesaplanmış sütunlar:** `INVOICES.NETTOTAL` ve `VATAMOUNT` grid'de görünür, ancak form editörlerinde ve prosedür parametrelerinde yer almaz (`VATRATE` varsayılan `20`).
- **İşlem sonrası:** Ekle/Güncelle/Sil sonrası liste ve (varsa) trigger log'ları yeniden yüklenir; eklenen/güncellenen kayıt seçili kalır.
- **Silme:** Onay kutusu sorulur. `ITEMS` tablosunda `INSTEAD OF DELETE` trigger'ı `50001` hatası fırlattığında "INSTEAD OF DELETE Trigger" başlıklı özel uyarı gösterilir ve satır listede kalmaya devam eder. Diğer veritabanı hataları "Kayıt eklenemedi / güncellenemedi / silinemedi" başlıklarıyla iletilir.

Tablo bazlı özet:

| Tablo | Birincil Anahtar | Form / Trigger Notu |
| :--- | :--- | :--- |
| `COUNTRIES` | `ID` (`tinyint`, identity) | Tek metin alanı: Ülke Adı |
| `CITIES` | `ID` (`smallint`, identity) | `COUNTRYID` lookup |
| `TOWNS` | `ID` (`int`, **identity değil**) | `CITYID` lookup; yeni kayıtta sonraki ID önerilir |
| `DISTRICTS` | `ID` (`int`, identity) | `TOWNID` lookup; 53.465 kayıt nedeniyle liste yüklemesi birkaç saniye sürebilir |
| `USERS` | `ID` | Tarih alanları `DateTimePicker`; `GENDER` 1 karakter |
| `ADDRESS` | `ID` | 5 lookup alanı; `TOWNID → DISTRICTID` bağlı seçim; varsayılan başlık "Ev Adresi" |
| `ITEMS` | `ID` | `SUPPLIERID` lookup + salt okunur `BRAND`; **trigger paneli**; silme engelli |
| `SUPPLIERS` | `SUPPLIERID` | **trigger paneli** (tedarikçi adı) |
| `ORDERS` | `ID` | `USERID` / `ADDRESSID` lookup; `TOTALPRICE` 4 ondalık |
| `ORDERDETAILS` | `ID` | `ORDERID` / `ITEMID` lookup |
| `PAYMENTS` | `ID` | `ORDERID` lookup; `ISOK` onay kutusu |
| `INVOICES` | `ID` | `ORDERID` / `ADDRESSID` lookup; `VATRATE` varsayılan 20; `NETTOTAL` / `VATAMOUNT` hesaplanmış |
| `INVOICEDETAILS` | `ID` | `INVOICEID` / `ORDERDETAILID` / `ITEMID` lookup |
| `ITEMS_PRICE_LOG` | `LOGID` | `ITEMID` lookup; grid'de `ITEMCODE`, `ITEMNAME` ek sütunları |
| `ITEMS_NAME_LOG` | `LOGID` | `ITEMID` lookup; grid'de `ITEMCODE`, `ITEMNAME` ek sütunları |
| `SUPPLIERS_NAME_LOG` | `LOGID` | `SUPPLIERID` lookup; grid'de güncel `SUPPLIERNAME` sütunu |

### 5.5 Trigger Panelleri

**`ITEMS` formundaki trigger paneli (sarı zeminli grup):**

- Bilgi metni: `trg_ITEMS_ProductPrice_Log`, `trg_ITEMS_ProductName_Log`, `trg_ITEMS_InsteadOf_Delete` açıklamaları.
- **Yeni Fiyat (TL):** `NumericUpDown` (2 ondalık) + **"💾 Fiyatı Güncelle (Trigger)"** butonu → `sp_ITEMS_FiyatGuncelle @ID, @YeniFiyat` çağrılır; `trg_ITEMS_ProductPrice_Log` çalışır; liste, fiyat alanı ve `ITEMS_PRICE_LOG` grid'i yenilenir, "Fiyat Logları" sekmesi seçilir.
- **Yeni Ürün Adı:** `TextBox` + **"🏷️ Ürün Adını Güncelle (Trigger)"** butonu → `sp_ITEMS_AdGuncelle @ID, @YeniAd` çağrılır; `trg_ITEMS_ProductName_Log` çalışır; "Ad Logları" sekmesi seçilir.
- **"🔄 Logları Yenile"** butonu: üç log grid'ini de prosedürlerinden yeniden doldurur.
- **Log sekmeleri (`TabControl` içinde 3 `DataGridView`):**
  1. `Fiyat Logları (ITEMS_PRICE_LOG)` → `sp_ITEMS_PRICE_LOG_Listele`
  2. `Ad Logları (ITEMS_NAME_LOG)` → `sp_ITEMS_NAME_LOG_Listele`
  3. `Tedarikçi Adı Logları (SUPPLIERS_NAME_LOG)` → `sp_SUPPLIERS_NAME_LOG_Listele`
- Seçili kaydın mevcut fiyatı ve adı trigger alanlarına otomatik yazılır; değer değişmediyse buton log oluşturmadan bilgi mesajı verir.

**`SUPPLIERS` formundaki trigger paneli:**

- Bilgi metni: `trg_SUPPLIERS_SupplierName_Log` açıklaması.
- **Yeni Tedarikçi Adı:** `TextBox` + **"🏭 Tedarikçi Adını Güncelle (Trigger)"** butonu → `sp_SUPPLIERS_AdGuncelle @SUPPLIERID, @YeniAd`; trigger hem log yazar hem `ITEMS.BRAND` alanını senkronlar.
- **"🔄 Logları Yenile"** butonu ve `SUPPLIERS_NAME_LOG` (`sp_SUPPLIERS_NAME_LOG_Listele`) `DataGridView`'i (tek grid).

### 5.6 `StoreForm` — Mağaza (Satın Alma) Ekranı

`Form1` başlığındaki **"🛍️ Mağazayı Aç"** butonu ile açılır. Tamamen programatik olarak (`CustomDB/Forms/StoreForm.cs`) oluşturulur ve üç ana bölgeden meydana gelir:

| Bölge | İçerik |
| :--- | :--- |
| **Üst filtre çubuğu** | Arama kutusu (ad / marka / ürün kodu), kategori ComboBox'ı (`CATEGORY1`), sıralama ComboBox'ı (fiyat artan/azalan, ad, stok), **"✔️ Sadece stokta olanlar"** onay kutusu ve bulunan ürün sayısı rozeti. |
| **Ürün kartları (sol/orta)** | Kaydırmalı `FlowLayoutPanel` içinde 125 ürün için kart: kategori ikonu (`UiIcons.ForCategory`), ürün adı, marka, fiyat (`₺`), stok bilgisi ve **"🛒 Sepete Ekle"** butonu; stok 0 ise buton **"🚫 Stokta Yok"** olur ve pasifleşir. |
| **Sepet, ödeme ve makbuz (sağ)** | **"🛒 Sepetim"** grubu: sepet `DataGridView`'i (ürün, adet, birim fiyat, tutar), **"➕ Artır / ➖ Azalt / 🗑️ Çıkar"** butonları ve canlı toplam. **"💳 Ödeme ve Teslimat"** grubu: müşteri ComboBox'ı (`sp_USERS_Listele`), seçilen müşteriye göre filtrelenen adres ComboBox'ı (`sp_ADDRESS_Listele`), ödeme tipi RadioButton'ları (**💳 Kredi Kartı** = 1, **🏦 Havale / EFT** = 2), **"✅ Satın Al"** ve **"🧹 Sepeti Temizle"** butonları. En altta **"🧾 Son Fatura / Makbuz"** paneli. |

Satın alma akışı:

1. Kullanıcı ürünleri sepete ekler (aynı ürün tekrar eklenirse adet artar), gerekirse adet ayarlar.
2. Müşteri, o müşteriye ait bir adres ve ödeme tipi seçilir.
3. **"✅ Satın Al"** → sepet `[{"itemId":..,"quantity":..}, ...]` JSON'ına çevrilir ve `sp_MAGAZA_SatinAl @USERID, @ADDRESSID, @PAYMENTTYPE, @SepetJson` çağrılır.
4. Prosedür başarılı olursa sipariş/fatura/kargo/onay kodu ve tutarlar makbuz panelinde gösterilir, MessageBox ile özet verilir; sepet temizlenir ve katalog stokları yeniden yüklenir.
5. Prosedür hata fırlatırsa (`50010`–`50016`: boş sepet, yetersiz stok, yanlış adres, geçersiz ödeme tipi vb.) "Satın Alma Hatası" başlıklı mesajla hata metni gösterilir; hiçbir kayıt değişmez.

> Test edilebilirlik için `StoreForm` şu genel (public) üyeleri sunar: `AddProductToCart`, `CompletePurchase(out string)`, `SelectCustomer`, `SelectAddress`, `SetPaymentMethod`, `ReloadCatalog`, `CartCount`, `CartTotal`.

### 5.7 Teknik Notlar

- Proje **.NET Framework 4.7.2** ve klasik `.csproj` yapısındadır; C# 7.3 sözdizimi kullanılır (C# 8+ özellikleri kullanılmaz).
- Türkçe karakter içeren `.cs`, `.sql` ve `.config` dosyaları **UTF-8 BOM** ile kaydedilmiştir.
- `CrudForm`, `TableDefinition` metadata'sıyla generic çalışır; yeni bir tablo ekleneceğinde yalnızca `DatabaseCatalog`'a tanım eklenmesi yeterlidir (form kodu değişmez).
- Tüm veri erişimi parametreli `SqlParameter` nesneleriyle yapılır; kullanıcı girdisi SQL metnine eklenmez.
- `DbHelper` parametre adı eşlemesi sayesinde `ITEMS` prosedürlerindeki `@UnitPrice`, `@ItemCode`, `@SupplierId` gibi camelCase parametre adları ile metadata'daki `@UNITPRICE` gibi adlar sorunsuz eşleşir.

---

## 6. Kurulum ve Çalıştırma

### 6.1 Gereksinimler

- Microsoft SQL Server (yerel örnek; varsayılan `localhost`) ve Windows Kimlik Doğrulaması (`Integrated Security=True`) ile erişim yetkisi
- Visual Studio (`.NET Framework 4.7.2` geliştirme araçlarıyla) veya MSBuild + .NET Framework 4.7.2 Developer Pack
- `sqlcmd` (SQL Server komut satırı araçları)

### 6.2 Veritabanının Kurulması

**Mevcut `CostumeStoreDB` üzerine yeni değişiklikleri uygulama (önerilen):** Şema, veri ve coğrafya güncel kurulu olan mevcut veritabanı üzerine trigger/log/CRUD, mağaza ve diyagram değişikliklerini uygulamak için son dört komutu çalıştırmak yeterlidir (dördü de idempotenttir):

```powershell
sqlcmd -S localhost -E -C -d CostumeStoreDB -f 65001 -b -i database\06_triggers_and_tables.sql
sqlcmd -S localhost -E -C -d CostumeStoreDB -f 65001 -b -i database\07_crud_stored_procedures.sql
sqlcmd -S localhost -E -C -d CostumeStoreDB -f 65001 -b -i database\08_store_procedures.sql
sqlcmd -S localhost -E -C -d CostumeStoreDB -f 65001 -b -i database\09_diagram.sql
```

**Sıfırdan kurulum** (dikkat: `01_schema.sql` aynı adlı `CostumeStoreDB` veritabanını silip yeniden oluşturur). Script'ler aşağıdaki sırayla çalıştırılmalıdır; `04b_geography_seed.sql`, `04` ile `05` arasındaki coğrafi veri boşluğunu doldurur:

```powershell
sqlcmd -S localhost -E -C -f 65001 -b -i database\01_schema.sql
sqlcmd -S localhost -E -C -f 65001 -b -i database\02_procedures_views.sql
sqlcmd -S localhost -E -C -f 65001 -b -i database\03_seed_data.sql
sqlcmd -S localhost -E -C -f 65001 -b -i database\04_schema_upgrade_and_geo.sql
sqlcmd -S localhost -E -C -f 65001 -b -i database\04b_geography_seed.sql   # 21 ülke, 161 şehir, 1.117 ilçe, 53.465 mahalle
sqlcmd -S localhost -E -C -f 65001 -b -i database\05_rich_seed_data.sql     # 125 ürün, 160 müşteri, 330 adres, 290 sipariş
sqlcmd -S localhost -E -C -d CostumeStoreDB -f 65001 -b -i database\06_triggers_and_tables.sql
sqlcmd -S localhost -E -C -d CostumeStoreDB -f 65001 -b -i database\07_crud_stored_procedures.sql
sqlcmd -S localhost -E -C -d CostumeStoreDB -f 65001 -b -i database\08_store_procedures.sql
sqlcmd -S localhost -E -C -d CostumeStoreDB -f 65001 -b -i database\09_diagram.sql  # Diagram_0 + sysdiagrams destek nesneleri
```

> **Not (coğrafi veri ve diyagram):** `04_schema_upgrade_and_geo.sql` coğrafi tabloları temizleyip yalnızca şema/FK/indeks değişikliklerini uygular. Çok ülkeli coğrafi veriler (21 ülke, 161 şehir, 1.117 ilçe, 53.465 mahalle) depodaki **`04b_geography_seed.sql`** dosyasından yüklenir; `05_rich_seed_data.sql` adres üretiminde bu tabloların dolu olmasını beklediği için `04b` mutlaka `05`'ten önce çalıştırılmalıdır. `09_diagram.sql` ise SSMS diyagram destek nesnelerini ve `Diagram_0` diyagramını ekler. Bu `01 → 09` sırası sıfırdan kurulumda uçtan uca test edilmiştir.

Kurulum sonrası hızlı doğrulama:

```sql
SELECT COUNT(*) AS TriggerSayisi FROM sys.triggers WHERE parent_class = 1;               -- 4
SELECT COUNT(*) AS UygulamaTablosu FROM sys.tables
 WHERE is_ms_shipped = 0 AND name <> 'sysdiagrams';                                     -- 16
SELECT COUNT(*) AS UygulamaProseduru FROM sys.procedures
 WHERE is_ms_shipped = 0 AND name NOT LIKE 'sp[_]%diagram%';                            -- 70
SELECT COUNT(*) AS YabanciAnahtar FROM sys.foreign_keys;                                 -- 22
SELECT COUNT(*) AS NonclusteredIndex FROM sys.indexes
 WHERE type_desc = 'NONCLUSTERED' AND is_unique_constraint = 0 AND is_primary_key = 0
   AND OBJECTPROPERTY(object_id, 'IsUserTable') = 1 AND name IS NOT NULL;               -- 13
SELECT diagram_id, name, principal_id, version, DATALENGTH(definition) AS Boyut
 FROM dbo.sysdiagrams;                                                                  -- 1 | Diagram_0 | 1 | 1 | 91652
SELECT (SELECT COUNT(*) FROM dbo.COUNTRIES) AS Ulke,
       (SELECT COUNT(*) FROM dbo.CITIES) AS Sehir,
       (SELECT COUNT(*) FROM dbo.TOWNS) AS Ilce,
       (SELECT COUNT(*) FROM dbo.DISTRICTS) AS Mahalle,
       (SELECT COUNT(*) FROM dbo.USERS) AS Musteri,
       (SELECT COUNT(*) FROM dbo.ADDRESS) AS Adres,
       (SELECT COUNT(*) FROM dbo.ORDERS) AS Siparis;                                    -- 21 | 161 | 1117 | 53465 | 160 | 330 | 290
```

### 6.3 Bağlantı Ayarı

`CustomDB\App.config` içindeki bağlantı dizesi:

```xml
<connectionStrings>
  <add name="CostumeStoreDB"
       connectionString="Data Source=localhost;Initial Catalog=CostumeStoreDB;Integrated Security=True;TrustServerCertificate=True;"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

SQL Server örneğiniz farklıysa `Data Source` değerini (ör. `localhost\SQLEXPRESS`) güncelleyin. `App.config` okunamazsa `DbHelper` aynı varsayılan bağlantı dizesini kullanır.

### 6.4 Derleme ve Çalıştırma

- **Visual Studio:** `CustomDB.slnx` dosyasını açın, `CustomDB` projesini başlangıç projesi yapın ve `F5` ile çalıştırın.
- **Komut satırı (MSBuild):**

  ```powershell
  & "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" `
      CustomDB\CustomDB.csproj /t:Rebuild /p:Configuration=Debug /v:minimal /nologo
  ```

- **Çalıştırma:** `CustomDB\bin\Debug\CustomDB.exe`

---

## 7. Test ve Doğrulama Sonuçları

Otomatik test paketi (STA thread üzerinde WinForms formlarını gerçekten açıp butonlara basarak) ve ek kontroller sonucunda:

| # | Test Senaryosu | Sonuç |
| :-: | :--- | :---: |
| 1 | `COUNTRIES` CRUD (Ekle / Güncelle / Sil) | ✅ |
| 2 | `TOWNS` CRUD — identity olmayan PK, sonraki ID önerisi, ID kilitleme | ✅ |
| 3 | `CITIES` CRUD | ✅ |
| 4 | `DISTRICTS` CRUD + `TOWNID` doğru kayıt | ✅ |
| 5 | `USERS` CRUD | ✅ |
| 6 | `ADDRESS` CRUD + bağlı `TOWNID → DISTRICTID` ComboBox | ✅ |
| 7 | `ORDERS` CRUD | ✅ |
| 8 | `ORDERDETAILS` CRUD | ✅ |
| 9 | `PAYMENTS` CRUD (`ISOK` onay kutusu dahil) | ✅ |
| 10 | `INVOICES` CRUD + `NETTOTAL` / `VATAMOUNT` hesaplanmış sütun kontrolü | ✅ |
| 11 | `INVOICEDETAILS` CRUD | ✅ |
| 12 | `ITEMS` trigger testleri: fiyat butonu → `ITEMS_PRICE_LOG`, ad butonu → `ITEMS_NAME_LOG`, genel Güncelle → log, Sil → `INSTEAD OF DELETE` engeli ve özel mesaj | ✅ |
| 13 | `ITEMS` form CRUD: `SUPPLIERID` seçimi → `BRAND` otomatik dolum, Ekle, Güncelle (fiyat + ad log'u), Sil engeli | ✅ |
| 14 | `SUPPLIERS` trigger testi: tedarikçi adı butonu → `SUPPLIERS_NAME_LOG` + `ITEMS.BRAND` senkronu, genel Güncelle → log | ✅ |
| 15 | `SUPPLIERS` form CRUD (Ekle log üretmez, Güncelle log üretir, Sil) | ✅ |
| 16 | Trigger log formları (`ITEMS_PRICE_LOG`, `ITEMS_NAME_LOG`, `SUPPLIERS_NAME_LOG`) listeleme ve seçim | ✅ |
| 17 | `Form1` ikonları, **"🛍️ Mağazayı Aç"** butonu ve 16 tablo butonunun (ikon + `TableDefinition` etiketi) doğrulanması | ✅ |
| 18 | Mağaza satın alma akışı: `StoreForm` katalog yükleme (125 ürün) → sepete ürün ekleme → müşteri/adres/ödeme seçimi → `sp_MAGAZA_SatinAl` → `ORDERS` (STATUS = 2), `ORDERDETAILS`, `PAYMENTS`, `INVOICES`, `INVOICEDETAILS` kayıtlarının oluşması, `ITEMS.STOCK` düşümü, makbuz metni ve sepetin temizlenmesi | ✅ |
| 19 | Mağaza hata kontrolleri: stok yetersizliği (`50016`), müşteriye ait olmayan adres (`50012`), boş sepet → kullanıcıya hata mesajı, hiçbir tabloda değişiklik olmaması | ✅ |

**Sonuç: 19 / 19 senaryo geçti.**

Ek doğrulamalar:

- [x] Veritabanı: 4 trigger (`is_instead_of_trigger`: yalnızca `trg_ITEMS_InsteadOf_Delete` = 1, hepsi etkin), 16 uygulama tablosu (+ `sysdiagrams`), 70 uygulama prosedürü (+ 7 diyagram destek prosedürü), 22 yabancı anahtar (FK'siz tablo yok), 13 nonclustered kullanıcı indeksi, `Diagram_0` (16 tablo, 22 FK, 91.652 bayt).
- [x] Transaction + `ROLLBACK` testi: log kayıtları oluştu, `ITEMS` silme `ERROR_NUMBER() = 50001` ile engellendi, rollback sonrası log sayıları 0'a döndü.
- [x] Log FK'leri: ürün/tedarikçi güncellemeleriyle oluşan log kayıtları, ana kayıt silindiğinde `ON DELETE CASCADE` ile temizlenir; `sp_SUPPLIERS_Sil` log varken FK hatası vermez.
- [x] 17 formun tamamı (12 mağaza tablosu + `SUPPLIERS` + 3 log tablosu + ana panel) hatasız açıldı; `ADDRESS` formunda `TOWNID` ve bağlı `DISTRICTID` doğru seçildi.
- [x] `Form1`, `ITEMS`, `SUPPLIERS`, `ADDRESS` ve `StoreForm` (sepet dolu + satın alma sonrası makbuz) formlarının görsel yerleşimi kontrol edildi.
- [x] `01 → 09` sıfırdan kurulum: `COUNTRIES` 21, `CITIES` 161, `TOWNS` 1.117, `DISTRICTS` 53.465, `USERS` 160, `ADDRESS` 330, `ITEMS` 125, `SUPPLIERS` 15, `ORDERS` 290, `ORDERDETAILS` 683, `PAYMENTS` 290, `INVOICES` 290, `INVOICEDETAILS` 683, log tabloları 0, `Diagram_0` 1 kayıt — beklenen değerlerle birebir aynı.
- [x] FK tutarlılık kontrolleri: adres → ülke/şehir/ilçe/mahalle uyuşmazlığı 0, yetim ilçe 0, adresi/siparişi olmayan müşteri 0, sipariş toplamı ≠ detay toplamı / ödeme / fatura 0, fatura satırı sayısı uyuşmazlığı 0, uluslararası kullanıcılarda `İ`/`ı` karakteri 0, mükerrer e-posta/kullanıcı adı 0.
- [x] Diyagram: `Diagram_0` (`diagram_id = 1`, `principal_id = 1`, `version = 1`, 91.652 bayt) 16 tablo ve 22 ilişki içerir; `09_diagram.sql` tekrar çalıştırıldığında tanım aynı kalır (SHA-256: `5BE3A6408921D9C4530FDA4398E32660A2DB6B1C2559B639535A613542C62171`).
- [x] Otomatik test paketi (19 senaryo) 21 ülke / 160 müşteri / 330 adres / 290 sipariş içeren veri seti üzerinde çalıştırıldı: **19 / 19 geçti**.
- [x] Test sonrası veritabanı `CostumeStoreDB_clean_v4.bak` temiz yedeğinden geri yüklendi; ardından `sp_ITEMS_FiyatGuncelle`, `sp_ITEMS_AdGuncelle`, `sp_SUPPLIERS_AdGuncelle` ile örnek trigger log kayıtları (`ITEMS_PRICE_LOG` 6, `ITEMS_NAME_LOG` 4, `SUPPLIERS_NAME_LOG` 4) oluşturuldu ve ürün/tedarikçi değerleri orijinaline döndü (`ITEMS` 125, `SUPPLIERS` 15, test kayıtları silindi).

---

## 8. Notlar ve Bilinen Durumlar

- **Yedek:** Bu çalışma öncesinde yerel makinede `CostumeStoreDB_before_changes.bak` yedeği alınmıştır (`C:\Program Files\Microsoft SQL Server\MSSQL17.MSSQLSERVER\MSSQL\Backup\`). Ayrıca 22 Aralık 2026'da 21 ülke + `Diagram_0` içeren temiz kurulum `CostumeStoreDB_clean_v4.bak` olarak yedeklenmiştir. Yedek dosyaları depoya dahil değildir.
- **`ITEMS` silme engeli:** `trg_ITEMS_InsteadOf_Delete` nedeniyle `ITEMS` tablosundan hiçbir kayıt silinemez (`sp_Items_Sil` dahil). Bu davranış gereksinim gereğidir; formda kullanıcıya özel uyarı gösterilir.
- **Test verisi temizliği:** `ITEMS` üzerinde test kaydı silmek gerekirse trigger geçici olarak devre dışı bırakılmalıdır (bkz. Bölüm 4.3).
- **`DISTRICTS` performansı:** 53.465 mahalle kaydı nedeniyle `DISTRICTS` formunun açılışı ve her yenileme işlemi diğer tablolara göre daha uzun sürebilir.
- **Türkçe karakterler:** Konsolda `sqlcmd` çıktısı bozuk görünebilir; bu konsol kod sayfasından kaynaklanır, veritabanı ve uygulama değerleri doğrudur. Script'leri çalıştırırken `-f 65001` kullanın.
- **`01_schema.sql` uyarısı:** Bu script `CostumeStoreDB` veritabanını silip yeniden oluşturur; mevcut verileri kaybetmemek için yalnızca sıfırdan kurulumda çalıştırın.
- **Sıfırdan kurulum sırası:** `04_schema_upgrade_and_geo.sql` coğrafi tabloları temizler; coğrafi veriler (`COUNTRIES`, `CITIES`, `TOWNS`, `DISTRICTS`) `04b_geography_seed.sql` ile yeniden yüklenir. `05_rich_seed_data.sql` bu tabloların dolu olmasını beklediği için doğru sıra `01 → 02 → 03 → 04 → 04b → 05 → 06 → 07 → 08 → 09` şeklindedir (bkz. Bölüm 6.2).
- **Çok uluslu veri seti:** `COUNTRIES` 21 ülkedir; `CITIES` 161, `TOWNS` 1.117, `DISTRICTS` 53.465 kayıt içerir. Uluslararası müşterilerde kullanıcı adı/e-posta/telefon ASCII karakterlerle üretilir; ülke adları ve coğrafi adlar Türkçe karakter içerir (`sqlcmd -f 65001`). `TOWNS.ID` identity olmadığından yeni ilçeler `1008–1167` aralığında manuel ID ile eklenir; `sp_TOWNS_Ekle` en büyük ID + 1 mantığıyla çalışmaya devam eder.
- **Mağaza satın alma (`sp_MAGAZA_SatinAl`):** Yalnızca SQL Server 2016+ ile gelen `OPENJSON` kullanır; sepet JSON'ı parametre olarak geçirilir (SQL enjeksiyonuna kapalıdır). Satın alma öncesi stok/adres/ödeme doğrulamaları yapılır, işlem tek transaction'da tamamlanır; hata halinde hiçbir kayıt oluşmaz.
- **Kapsam notu:** VTYS final gereksinimlerinden **madde 3 (ER diyagramı)** kapsamında SSMS Database Diagram olarak hazırlanan **`Diagram_0`** (16 tablo, 22 FK) `database/09_diagram.sql` olarak depoya eklenmiş ve Bölüm 4.6'da belgelenmiştir. **Madde 6 (özel sorgu prosedürleri: en pahalı ürün, en çok ürün satın alan müşteri vb.)** bu sürümün kapsamı dışında bırakılmıştır; bu maddeye yönelik ek prosedür yazılmamıştır. İlişkiler tablo tanımlarındaki 22 yabancı anahtar ve `Diagram_0` diyagramı üzerinden kurulmuştur.
