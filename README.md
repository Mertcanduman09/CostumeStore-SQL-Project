# Kostüm Mağazası E-Ticaret Web Uygulaması

SQL Server (T-SQL) veritabanı mimarisi ve C# ASP.NET Core uygulama katmanı üzerine kurgulanan **Kostüm Mağazası E-Ticaret** projesidir. Müşteri yönetimi, hiyerarşik adres sistemi, kategori bazlı kostüm kataloğu, sipariş, ödeme ve faturalandırma süreçlerini uçtan uca yönetir.

## Proje Mimarisi ve Teknolojiler

- **Veritabanı:** Microsoft SQL Server (T-SQL) — `CostumeStoreDB` (`Turkish_CI_AS` sıralama, 12 ilişkisel tablo, birincil anahtarlar ve `ADDRESS.USERID` üzerinde `IX1` indeksi)
- **Backend & Frontend:** C# (ASP.NET Core)

## Geliştirme Planı ve Durumu

- [x] **1. Aşama — Veritabanı Şeması (`database/01_schema.sql`):** Kullanıcı, adres, ürün, sipariş, ödeme ve fatura tablolarının oluşturulması.
- [x] **2. Aşama — Başlangıç Verileri (`database/02_seed_data.sql`):** Kostüm mağazası kataloğu, kullanıcılar, adresler ve örnek sipariş akışı için başlangıç verilerinin eklenmesi.
- [ ] **3. Aşama — İleri Veritabanı Nesneleri:** Raporlama View'ları, Stored Procedure'ler ve Trigger yapılarının eklenmesi.
- [ ] **4. Aşama — Web Uygulaması:** C# ASP.NET Core arayüzünün ve veritabanı bağlantısının geliştirilmesi.

## Veritabanı Tasarımı (`CostumeStoreDB`)

Veritabanı 12 temel tablo üzerinden e-ticaret iş akışını modeller:

| Modül | Tablo | Açıklama |
| :--- | :--- | :--- |
| **Konum & Adres** | `COUNTRIES` | Ülke tanımları |
| | `CITIES` | Ülkelere bağlı il kayıtları |
| | `TOWNS` | İllere bağlı ilçe kayıtları (`ID` alanı manuel atanır) |
| | `DISTRICTS` | İlçelere bağlı mahalle/semt kayıtları |
| | `ADDRESS` | Kullanıcılara ait teslimat adresleri (`IX1` indeksi `USERID` üzerindedir) |
| **Kullanıcılar** | `USERS` | Müşteri hesap bilgileri, cinsiyet, doğum tarihi ve iletişim numaraları |
| **Ürün Kataloğu** | `ITEMS` | Kostüm ve aksesuar ürünleri (`ITEMCODE`, fiyat, 4 seviyeli kategori ve marka) |
| **Sipariş** | `ORDERS` | Sipariş başlık bilgileri, teslimat adresi, toplam tutar ve durum |
| | `ORDERDETAILS` | Sipariş kalemleri (`AMOUNT`, `UNITPRICE`, `LINETOTAL`) |
| **Ödeme & Fatura** | `PAYMENTS` | Ödeme tipi, onay durumu (`ISOK`), onay kodu ve ödeme tutarı |
| | `INVOICES` | Kargo fiş numaralı (`CARGOFICHENO`) fatura üst bilgileri |
| | `INVOICEDETAILS` | Sipariş kalemleriyle eşleşen fatura detay satırları |

## Başlangıç Verileri (`database/02_seed_data.sql`)

Sistemi test etmek ve temel iş akışlarını doğrulamak için eklenen başlangıç kayıtları:
- **Konum:** 1 ülke (`TÜRKİYE`), 3 şehir (`İSTANBUL`, `ANKARA`, `İZMİR`), 4 ilçe ve 4 mahalle
- **Kullanıcı & Adres:** 4 kullanıcı ve her kullanıcı için 2'şer adet teslimat adresi (toplam 8 adres)
- **Ürünler:** 6 adet kostüm ve aksesuar ürünü (`COSPLAYTR`, `FANTASYWEAR`, `NOCTURNE`, `ATOLYEKOS` markaları altında)
- **Sipariş, Ödeme & Fatura:** 4 sipariş, 8 sipariş detayı, 4 onaylı ödeme, 4 fatura ve 8 fatura detayı

## Kurulum

1. Veritabanını ve tabloları oluşturmak için şema dosyasını çalıştırın:
   ```powershell
   sqlcmd -S localhost -E -C -b -f 65001 -i database/01_schema.sql
   ```
2. Örnek başlangıç verilerini yüklemek için seed dosyasını çalıştırın:
   ```powershell
   sqlcmd -S localhost -E -C -b -f 65001 -i database/02_seed_data.sql
   ```
