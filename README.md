# Kostüm Mağazası E-Ticaret Web Uygulaması

SQL Server (T-SQL) veritabanı mimarisi ve C# ASP.NET Core uygulama katmanı üzerine kurgulanan **Kostüm Mağazası E-Ticaret** projesidir. Türkiye genelinde hiyerarşik adres sistemi, 4 katmanlı kostüm/cosplay kataloğu, stok takibi, çoklu müşteri adresleri, sipariş, ödeme ve KDV hesaplamalı faturalandırma süreçlerini uçtan uca yönetir.

## Proje Mimarisi ve Teknolojiler

- **Veritabanı:** Microsoft SQL Server (T-SQL) — `CostumeStoreDB` (`Turkish_CI_AS` sıralama, 12 ilişkisel tablo, 18 Foreign Key kısıtlaması, indeksler, View ve Stored Procedure yapıları)
- **Backend & Frontend:** C# (ASP.NET Core)

## Geliştirme Planı ve Durumu

- [x] **1. Aşama — Veritabanı Şeması (`database/01_schema.sql`):** Konum, kullanıcı, çoklu adres (`ADDRESSTITLE`), 4 seviyeli kategori + stok sütunlarına sahip `ITEMS`, sipariş, ödeme ve KDV hesaplamalı (`VATRATE`, `NETTOTAL`, `VATAMOUNT`) fatura tablolarının ve 18 Foreign Key ilişkisinin oluşturulması.
- [x] **2. Aşama — Stored Procedure & View (`database/02_procedures_views.sql`):** `ITEMS` üzerinde parametreli CRUD prosedürleri (`sp_Items_Ekle`, `sp_Items_Listele`, `sp_Items_Guncelle`, `sp_Items_Sil`) ve `vw_Items_Kategorili` görünümü.
- [x] **3. Aşama — Zengin Veri Seti (`database/03_seed_data.sql`, `database/04_schema_upgrade_and_geo.sql`, `database/05_rich_seed_data.sql`):**
  - Türkiye coğrafi hiyerarşisi (`1` ülke, `81` il, `957` ilçe, `53.145` mahalle)
  - 6 ana kategori ve 20 alt kategori altında `125` kostüm/cosplay ürünü
  - `120` müşteri (`USERS`) ve `250` çoklu adres (`ADDRESS`)
  - `250` sipariş (`ORDERS`), `583` sipariş detayı (`ORDERDETAILS`), `250` ödeme (`PAYMENTS`), `250` fatura (`INVOICES`) ve `583` fatura detayı (`INVOICEDETAILS`)
- [ ] **4. Aşama — Web Uygulaması:** C# ASP.NET Core arayüzünün ve veritabanı bağlantısının geliştirilmesi.

## Veritabanı Tasarımı (`CostumeStoreDB`)

| Modül | Tablo | Kayıt Sayısı | Açıklama |
| :--- | :--- | :---: | :--- |
| **Konum** | `COUNTRIES` | 1 | Türkiye kaydı |
| | `CITIES` | 81 | Türkiye'nin 81 ili |
| | `TOWNS` | 957 | Tüm ilçeler (`ID` manuel atanır) |
| | `DISTRICTS` | 53.145 | Mahalle ve semtler |
| **Müşteri & Adres** | `USERS` | 120 | Müşteri profili, iletişim, cinsiyet ve doğum tarihi |
| | `ADDRESS` | 250 | Müşteri başına 1–3 adet adres (`Ev Adresi`, `İş Adresi`, `Yazlık`, `Diğer`) |
| **Ürün Kataloğu** | `ITEMS` | 125 | 4 katmanlı kategori (`CATEGORY1..4`), `ITEMCODE`, `UNITPRICE`, `STOCK`, `BRAND` |
| **Sipariş & Ödeme & Fatura** | `ORDERS` | 250 | Sipariş üst bilgileri ve toplam tutar |
| | `ORDERDETAILS` | 583 | Sipariş kalemleri (`AMOUNT * UNITPRICE = LINETOTAL`) |
| | `PAYMENTS` | 250 | Ödeme tipi, onay kodu ve toplam tutar |
| | `INVOICES` | 250 | Kargo fiş numarası, KDV oranı (`%20`), `NETTOTAL` ve `VATAMOUNT` |
| | `INVOICEDETAILS` | 583 | Sipariş kalemleriyle eşleşen fatura satırları |
