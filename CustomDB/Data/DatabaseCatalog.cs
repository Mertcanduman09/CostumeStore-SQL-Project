using System;
using System.Collections.Generic;

namespace CustomDB.Data
{
    /// <summary>
    /// CostumeStoreDB'deki butun tablolarin form/CRUD/trigger metadata'si.
    /// Her tablo icin bir TableDefinition uretilir; Form1 bu listeden buton olusturur,
    /// CrudForm ise bu tanima gore alanlari, butonlari ve trigger panellerini kurar.
    /// </summary>
    public static class DatabaseCatalog
    {
        private static readonly List<TableDefinition> _all = new List<TableDefinition>();
        private static readonly Dictionary<string, TableDefinition> _byName =
            new Dictionary<string, TableDefinition>(StringComparer.OrdinalIgnoreCase);

        public static IList<TableDefinition> All
        {
            get { return _all; }
        }

        static DatabaseCatalog()
        {
            Build();
        }

        public static TableDefinition Get(string tableName)
        {
            TableDefinition definition;
            return _byName.TryGetValue(tableName, out definition) ? definition : null;
        }

        /* ------------------------- Yardimci fabrikalar ------------------------- */

        private static ColumnDefinition KeyId(string name, string label, string size = "int", bool identity = true)
        {
            decimal max = 2147483647m;
            if (size == "tinyint") max = 255m;
            else if (size == "smallint") max = 32767m;

            return new ColumnDefinition
            {
                DbName = name,
                Label = label,
                Kind = ColumnKind.Integer,
                IsKey = true,
                IsIdentity = identity,
                IsNullable = false,
                NumericMin = identity ? 0m : 1m,
                NumericMax = max,
                DecimalPlaces = 0
            };
        }

        private static ColumnDefinition Int(string name, string label, string size = "int", bool nullable = true, string defaultValue = null)
        {
            decimal max = 2147483647m;
            if (size == "tinyint") max = 255m;
            else if (size == "smallint") max = 32767m;

            return new ColumnDefinition
            {
                DbName = name,
                Label = label,
                Kind = ColumnKind.Integer,
                IsNullable = nullable,
                NumericMin = 0m,
                NumericMax = max,
                DecimalPlaces = 0,
                DefaultValue = defaultValue
            };
        }

        private static ColumnDefinition Text(string name, string label, int maxLength, bool nullable = true, string defaultValue = null)
        {
            return new ColumnDefinition
            {
                DbName = name,
                Label = label,
                Kind = ColumnKind.Text,
                IsNullable = nullable,
                MaxLength = maxLength,
                DefaultValue = defaultValue
            };
        }

        private static ColumnDefinition Dec(string name, string label, int decimals, decimal max, bool nullable = true, string defaultValue = null)
        {
            return new ColumnDefinition
            {
                DbName = name,
                Label = label,
                Kind = ColumnKind.Decimal,
                IsNullable = nullable,
                NumericMin = 0m,
                NumericMax = max,
                DecimalPlaces = decimals,
                DefaultValue = defaultValue
            };
        }

        private static ColumnDefinition Float(string name, string label, bool nullable = false, string defaultValue = null)
        {
            return new ColumnDefinition
            {
                DbName = name,
                Label = label,
                Kind = ColumnKind.Float,
                IsNullable = nullable,
                NumericMin = 0m,
                NumericMax = 999999999m,
                DecimalPlaces = 2,
                DefaultValue = defaultValue
            };
        }

        private static ColumnDefinition Date(string name, string label, bool nullable = true, bool dateOnly = true)
        {
            return new ColumnDefinition
            {
                DbName = name,
                Label = label,
                Kind = dateOnly ? ColumnKind.Date : ColumnKind.DateTime,
                IsNullable = nullable
            };
        }

        private static ColumnDefinition Bool(string name, string label, bool nullable = true)
        {
            return new ColumnDefinition
            {
                DbName = name,
                Label = label,
                Kind = ColumnKind.Bool,
                IsNullable = nullable
            };
        }

        private static ColumnDefinition Lookup(string name, string label, LookupDefinition lookup, bool nullable = true)
        {
            return new ColumnDefinition
            {
                DbName = name,
                Label = label,
                Kind = ColumnKind.Lookup,
                IsNullable = nullable,
                Lookup = lookup
            };
        }

        private static ColumnDefinition Computed(string name, string label, int decimals, decimal max)
        {
            return new ColumnDefinition
            {
                DbName = name,
                Label = label,
                Kind = ColumnKind.Decimal,
                IsComputed = true,
                IsNullable = true,
                NumericMax = max,
                DecimalPlaces = decimals
            };
        }

        private static LookupDefinition Lkp(string procedureName, string valueMember, string displayFormat, params string[] displayColumns)
        {
            return new LookupDefinition
            {
                ProcedureName = procedureName,
                ValueMember = valueMember,
                DisplayColumns = displayColumns,
                DisplayFormat = displayFormat
            };
        }

        private static LookupDefinition DistrictsByTown()
        {
            return new LookupDefinition
            {
                ProcedureName = "sp_DISTRICTS_TownAra",
                ValueMember = "ID",
                DisplayColumns = new[] { "DISTRICT" },
                DisplayFormat = "{0}",
                ParentColumn = "TOWNID",
                ParentParameter = "@TOWNID"
            };
        }

        private static void Add(TableDefinition definition)
        {
            _all.Add(definition);
            _byName[definition.TableName] = definition;
        }

        /* ------------------------------ Tablolar ------------------------------ */

        private static void Build()
        {
            LookupDefinition lkpCountries = Lkp("sp_COUNTRIES_Listele", "ID", "{0}", "COUNTRY");
            LookupDefinition lkpCities = Lkp("sp_CITIES_Listele", "ID", "{0}", "CITY");
            LookupDefinition lkpTowns = Lkp("sp_TOWNS_Listele", "ID", "{0}", "TOWN");
            LookupDefinition lkpDistricts = DistrictsByTown();
            LookupDefinition lkpUsers = Lkp("sp_USERS_Listele", "ID", "{0} - {1}", "ID", "NAMESURNAME");
            LookupDefinition lkpAddress = Lkp("sp_ADDRESS_Listele", "ID", "{0} - {1}", "ID", "ADDRESSTITLE");
            LookupDefinition lkpSuppliers = Lkp("sp_SUPPLIERS_Listele", "SUPPLIERID", "{0}", "SUPPLIERNAME");
            LookupDefinition lkpItems = Lkp("sp_Items_TumunuListele", "ID", "#{0} - {1} - {2}", "ID", "ITEMCODE", "ITEMNAME");
            LookupDefinition lkpOrders = Lkp("sp_ORDERS_Listele", "ID", "#{0} - {1:dd.MM.yyyy HH:mm} - {2:N2} TL", "ID", "DATE_", "TOTALPRICE");
            LookupDefinition lkpOrderDetails = Lkp("sp_ORDERDETAILS_Listele", "ID", "#{0} - Sipariş {1} - Ürün {2}", "ID", "ORDERID", "ITEMID");
            LookupDefinition lkpInvoices = Lkp("sp_INVOICES_Listele", "ID", "#{0} - {1}", "ID", "CARGOFICHENO");

            /* 1) COUNTRIES */
            TableDefinition countries = new TableDefinition
            {
                TableName = "COUNTRIES", Title = "Ülkeler",
                ReadProc = "sp_COUNTRIES_Listele", CreateProc = "sp_COUNTRIES_Ekle",
                UpdateProc = "sp_COUNTRIES_Guncelle", DeleteProc = "sp_COUNTRIES_Sil"
            };
            countries.Columns.Add(KeyId("ID", "Ülke ID", "tinyint"));
            countries.Columns.Add(Text("COUNTRY", "Ülke Adı", 50));
            Add(countries);

            /* 2) CITIES */
            TableDefinition cities = new TableDefinition
            {
                TableName = "CITIES", Title = "Şehirler",
                ReadProc = "sp_CITIES_Listele", CreateProc = "sp_CITIES_Ekle",
                UpdateProc = "sp_CITIES_Guncelle", DeleteProc = "sp_CITIES_Sil"
            };
            cities.Columns.Add(KeyId("ID", "Şehir ID", "smallint"));
            cities.Columns.Add(Lookup("COUNTRYID", "Ülke", lkpCountries));
            cities.Columns.Add(Text("CITY", "Şehir Adı", 50));
            Add(cities);

            /* 3) TOWNS (ID identity degil) */
            TableDefinition towns = new TableDefinition
            {
                TableName = "TOWNS", Title = "İlçeler",
                ReadProc = "sp_TOWNS_Listele", CreateProc = "sp_TOWNS_Ekle",
                UpdateProc = "sp_TOWNS_Guncelle", DeleteProc = "sp_TOWNS_Sil"
            };
            towns.Columns.Add(KeyId("ID", "İlçe ID", "int", false));
            towns.Columns.Add(Lookup("CITYID", "Şehir", lkpCities));
            towns.Columns.Add(Text("TOWN", "İlçe Adı", 50));
            Add(towns);

            /* 4) DISTRICTS */
            TableDefinition districts = new TableDefinition
            {
                TableName = "DISTRICTS", Title = "Mahalleler / Bölgeler",
                ReadProc = "sp_DISTRICTS_Listele", CreateProc = "sp_DISTRICTS_Ekle",
                UpdateProc = "sp_DISTRICTS_Guncelle", DeleteProc = "sp_DISTRICTS_Sil"
            };
            districts.Columns.Add(KeyId("ID", "Bölge ID"));
            districts.Columns.Add(Lookup("TOWNID", "İlçe", lkpTowns));
            districts.Columns.Add(Text("DISTRICT", "Mahalle / Bölge Adı", 50));
            Add(districts);

            /* 5) USERS */
            TableDefinition users = new TableDefinition
            {
                TableName = "USERS", Title = "Kullanıcılar",
                ReadProc = "sp_USERS_Listele", CreateProc = "sp_USERS_Ekle",
                UpdateProc = "sp_USERS_Guncelle", DeleteProc = "sp_USERS_Sil"
            };
            users.Columns.Add(KeyId("ID", "Kullanıcı ID"));
            users.Columns.Add(Text("USERNAME_", "Kullanıcı Adı", 50));
            users.Columns.Add(Text("PASSWORD_", "Şifre", 50));
            users.Columns.Add(Text("NAMESURNAME", "Ad Soyad", 100));
            users.Columns.Add(Text("EMAIL", "E-posta", 100));
            users.Columns.Add(Text("GENDER", "Cinsiyet (K/E)", 1));
            users.Columns.Add(Date("BIRTHDATE", "Doğum Tarihi", true, true));
            users.Columns.Add(Date("CREATEDDATE", "Kayıt Tarihi", true, false));
            users.Columns.Add(Text("TELNR1", "Telefon 1", 15));
            users.Columns.Add(Text("TELNR2", "Telefon 2", 15));
            Add(users);

            /* 6) ADDRESS */
            TableDefinition address = new TableDefinition
            {
                TableName = "ADDRESS", Title = "Adresler",
                ReadProc = "sp_ADDRESS_Listele", CreateProc = "sp_ADDRESS_Ekle",
                UpdateProc = "sp_ADDRESS_Guncelle", DeleteProc = "sp_ADDRESS_Sil"
            };
            address.Columns.Add(KeyId("ID", "Adres ID"));
            address.Columns.Add(Lookup("USERID", "Kullanıcı", lkpUsers));
            address.Columns.Add(Lookup("COUNTRYID", "Ülke", lkpCountries));
            address.Columns.Add(Lookup("CITYID", "Şehir", lkpCities));
            address.Columns.Add(Lookup("TOWNID", "İlçe", lkpTowns));
            address.Columns.Add(Lookup("DISTRICTID", "Mahalle / Bölge", lkpDistricts));
            address.Columns.Add(Text("POSTALCODE", "Posta Kodu", 10));
            address.Columns.Add(Text("ADDRESSTEXT", "Adres Metni", 500));
            address.Columns.Add(Text("ADDRESSTITLE", "Adres Başlığı", 50, false, "Ev Adresi"));
            Add(address);

            /* 7) ITEMS (Urunler) - trigger'li tablo */
            TableDefinition items = new TableDefinition
            {
                TableName = "ITEMS", Title = "Ürünler",
                ReadProc = "sp_Items_TumunuListele", CreateProc = "sp_Items_Ekle",
                UpdateProc = "sp_Items_Guncelle", DeleteProc = "sp_Items_Sil"
            };
            items.Columns.Add(KeyId("ID", "Ürün ID"));
            items.Columns.Add(Text("ITEMCODE", "Ürün Kodu", 50, false));
            items.Columns.Add(Text("ITEMNAME", "Ürün Adı", 120, false));
            items.Columns.Add(Float("UNITPRICE", "Birim Fiyat (TL)"));
            items.Columns.Add(Int("STOCK", "Stok", "int", false, "0"));
            items.Columns.Add(Text("CATEGORY1", "Kategori 1", 50, false));
            items.Columns.Add(Text("CATEGORY2", "Kategori 2", 50, false));
            items.Columns.Add(Text("CATEGORY3", "Kategori 3", 50, false));
            items.Columns.Add(Text("CATEGORY4", "Kategori 4", 50, false));
            ColumnDefinition brandColumn = Text("BRAND", "Marka (Tedarikçi Adı)", 50, false);
            brandColumn.IsReadOnly = true;
            brandColumn.AutoFillFromColumn = "SUPPLIERID";
            items.Columns.Add(brandColumn);
            items.Columns.Add(Lookup("SUPPLIERID", "Tedarikçi", lkpSuppliers, false));
            items.ExtraColumnLabels["SUPPLIERNAME"] = "Tedarikçi Adı";
            items.Trigger = new TriggerDefinition
            {
                Kind = TriggerUiKind.Items,
                InfoText = "Trigger'lar: trg_ITEMS_ProductPrice_Log (fiyat -> ITEMS_PRICE_LOG), trg_ITEMS_ProductName_Log (ad -> ITEMS_NAME_LOG), trg_ITEMS_InsteadOf_Delete (silme engellenir).",
                PriceUpdateProc = "sp_ITEMS_FiyatGuncelle",
                NameUpdateProc = "sp_ITEMS_AdGuncelle",
                PriceLogProc = "sp_ITEMS_PRICE_LOG_Listele",
                NameLogProc = "sp_ITEMS_NAME_LOG_Listele",
                SupplierLogProc = "sp_SUPPLIERS_NAME_LOG_Listele"
            };
            Add(items);

            /* 8) SUPPLIERS (Tedarikciler) - trigger'li tablo */
            TableDefinition suppliers = new TableDefinition
            {
                TableName = "SUPPLIERS", Title = "Tedarikçiler",
                ReadProc = "sp_SUPPLIERS_Listele", CreateProc = "sp_SUPPLIERS_Ekle",
                UpdateProc = "sp_SUPPLIERS_Guncelle", DeleteProc = "sp_SUPPLIERS_Sil"
            };
            suppliers.Columns.Add(KeyId("SUPPLIERID", "Tedarikçi ID"));
            suppliers.Columns.Add(Text("SUPPLIERNAME", "Tedarikçi Adı", 50, false));
            suppliers.Trigger = new TriggerDefinition
            {
                Kind = TriggerUiKind.Suppliers,
                InfoText = "Trigger: trg_SUPPLIERS_SupplierName_Log -> tedarikçi adı değişiklikleri SUPPLIERS_NAME_LOG tablosuna yazılır ve ITEMS.BRAND alanı güncellenir.",
                SupplierNameUpdateProc = "sp_SUPPLIERS_AdGuncelle",
                SupplierLogProc = "sp_SUPPLIERS_NAME_LOG_Listele",
                LogTableName = "SUPPLIERS_NAME_LOG"
            };
            Add(suppliers);

            /* 9) ORDERS */
            TableDefinition orders = new TableDefinition
            {
                TableName = "ORDERS", Title = "Siparişler",
                ReadProc = "sp_ORDERS_Listele", CreateProc = "sp_ORDERS_Ekle",
                UpdateProc = "sp_ORDERS_Guncelle", DeleteProc = "sp_ORDERS_Sil"
            };
            orders.Columns.Add(KeyId("ID", "Sipariş ID"));
            orders.Columns.Add(Lookup("USERID", "Kullanıcı", lkpUsers));
            orders.Columns.Add(Date("DATE_", "Sipariş Tarihi", true, false));
            orders.Columns.Add(Dec("TOTALPRICE", "Toplam Tutar", 4, 99999999999999.9999m));
            orders.Columns.Add(Int("STATUS_", "Durum (0-255)", "tinyint"));
            orders.Columns.Add(Lookup("ADDRESSID", "Adres", lkpAddress));
            Add(orders);

            /* 10) ORDERDETAILS */
            TableDefinition orderDetails = new TableDefinition
            {
                TableName = "ORDERDETAILS", Title = "Sipariş Detayları",
                ReadProc = "sp_ORDERDETAILS_Listele", CreateProc = "sp_ORDERDETAILS_Ekle",
                UpdateProc = "sp_ORDERDETAILS_Guncelle", DeleteProc = "sp_ORDERDETAILS_Sil"
            };
            orderDetails.Columns.Add(KeyId("ID", "Detay ID"));
            orderDetails.Columns.Add(Lookup("ORDERID", "Sipariş", lkpOrders));
            orderDetails.Columns.Add(Lookup("ITEMID", "Ürün", lkpItems));
            orderDetails.Columns.Add(Int("AMOUNT", "Adet", "int"));
            orderDetails.Columns.Add(Dec("UNITPRICE", "Birim Fiyat", 4, 99999999999999.9999m));
            orderDetails.Columns.Add(Dec("LINETOTAL", "Satır Toplamı", 4, 99999999999999.9999m));
            Add(orderDetails);

            /* 11) PAYMENTS */
            TableDefinition payments = new TableDefinition
            {
                TableName = "PAYMENTS", Title = "Ödemeler",
                ReadProc = "sp_PAYMENTS_Listele", CreateProc = "sp_PAYMENTS_Ekle",
                UpdateProc = "sp_PAYMENTS_Guncelle", DeleteProc = "sp_PAYMENTS_Sil"
            };
            payments.Columns.Add(KeyId("ID", "Ödeme ID"));
            payments.Columns.Add(Lookup("ORDERID", "Sipariş", lkpOrders));
            payments.Columns.Add(Int("PAYMENTTYPE", "Ödeme Türü (0-255)", "tinyint"));
            payments.Columns.Add(Date("DATE_", "Ödeme Tarihi", true, false));
            payments.Columns.Add(Bool("ISOK", "Onaylandı mı?"));
            payments.Columns.Add(Text("APPROVECODE", "Onay Kodu", 100));
            payments.Columns.Add(Dec("PAYMENTTOTAL", "Ödeme Tutarı", 4, 99999999999999.9999m));
            Add(payments);

            /* 12) INVOICES */
            TableDefinition invoices = new TableDefinition
            {
                TableName = "INVOICES", Title = "Faturalar",
                ReadProc = "sp_INVOICES_Listele", CreateProc = "sp_INVOICES_Ekle",
                UpdateProc = "sp_INVOICES_Guncelle", DeleteProc = "sp_INVOICES_Sil"
            };
            invoices.Columns.Add(KeyId("ID", "Fatura ID"));
            invoices.Columns.Add(Lookup("ORDERID", "Sipariş", lkpOrders));
            invoices.Columns.Add(Date("DATE_", "Fatura Tarihi", true, false));
            invoices.Columns.Add(Lookup("ADDRESSID", "Adres", lkpAddress));
            invoices.Columns.Add(Text("CARGOFICHENO", "Kargo Fiş No", 20));
            invoices.Columns.Add(Dec("TOTALPRICE", "Toplam Tutar", 4, 99999999999999.9999m));
            invoices.Columns.Add(Dec("VATRATE", "KDV Oranı (%)", 2, 999.99m, false, "20"));
            invoices.Columns.Add(Computed("NETTOTAL", "Net Toplam (Hesaplanan)", 4, 99999999999999.9999m));
            invoices.Columns.Add(Computed("VATAMOUNT", "KDV Tutarı (Hesaplanan)", 4, 99999999999999.9999m));
            Add(invoices);

            /* 13) INVOICEDETAILS */
            TableDefinition invoiceDetails = new TableDefinition
            {
                TableName = "INVOICEDETAILS", Title = "Fatura Detayları",
                ReadProc = "sp_INVOICEDETAILS_Listele", CreateProc = "sp_INVOICEDETAILS_Ekle",
                UpdateProc = "sp_INVOICEDETAILS_Guncelle", DeleteProc = "sp_INVOICEDETAILS_Sil"
            };
            invoiceDetails.Columns.Add(KeyId("ID", "Fatura Detay ID"));
            invoiceDetails.Columns.Add(Lookup("INVOICEID", "Fatura", lkpInvoices));
            invoiceDetails.Columns.Add(Lookup("ORDERDETAILID", "Sipariş Detayı", lkpOrderDetails));
            invoiceDetails.Columns.Add(Lookup("ITEMID", "Ürün", lkpItems));
            invoiceDetails.Columns.Add(Int("AMOUNT", "Adet", "int"));
            invoiceDetails.Columns.Add(Dec("UNITPRICE", "Birim Fiyat", 4, 99999999999999.9999m));
            invoiceDetails.Columns.Add(Dec("LINETOTAL", "Satır Toplamı", 4, 99999999999999.9999m));
            Add(invoiceDetails);

            /* 14) ITEMS_PRICE_LOG */
            TableDefinition priceLog = new TableDefinition
            {
                TableName = "ITEMS_PRICE_LOG", Title = "Ürün Fiyat Logları (Trigger)",
                ReadProc = "sp_ITEMS_PRICE_LOG_Listele", CreateProc = "sp_ITEMS_PRICE_LOG_Ekle",
                UpdateProc = "sp_ITEMS_PRICE_LOG_Guncelle", DeleteProc = "sp_ITEMS_PRICE_LOG_Sil"
            };
            priceLog.Columns.Add(KeyId("LOGID", "Log ID"));
            priceLog.Columns.Add(Lookup("ITEMID", "Ürün", lkpItems, false));
            priceLog.Columns.Add(Float("OLD_PRICE", "Eski Fiyat", true));
            priceLog.Columns.Add(Float("NEW_PRICE", "Yeni Fiyat", true));
            priceLog.Columns.Add(Date("CHANGE_DATE", "Değişim Tarihi", false, false));
            priceLog.ExtraColumnLabels["ITEMCODE"] = "Ürün Kodu";
            priceLog.ExtraColumnLabels["ITEMNAME"] = "Ürün Adı (Güncel)";
            Add(priceLog);

            /* 15) ITEMS_NAME_LOG */
            TableDefinition nameLog = new TableDefinition
            {
                TableName = "ITEMS_NAME_LOG", Title = "Ürün Adı Logları (Trigger)",
                ReadProc = "sp_ITEMS_NAME_LOG_Listele", CreateProc = "sp_ITEMS_NAME_LOG_Ekle",
                UpdateProc = "sp_ITEMS_NAME_LOG_Guncelle", DeleteProc = "sp_ITEMS_NAME_LOG_Sil"
            };
            nameLog.Columns.Add(KeyId("LOGID", "Log ID"));
            nameLog.Columns.Add(Lookup("ITEMID", "Ürün", lkpItems, false));
            nameLog.Columns.Add(Text("OLD_NAME", "Eski Ürün Adı", 120));
            nameLog.Columns.Add(Text("NEW_NAME", "Yeni Ürün Adı", 120));
            nameLog.Columns.Add(Date("CHANGE_DATE", "Değişim Tarihi", false, false));
            nameLog.ExtraColumnLabels["ITEMCODE"] = "Ürün Kodu";
            nameLog.ExtraColumnLabels["ITEMNAME"] = "Ürün Adı (Güncel)";
            Add(nameLog);

            /* 16) SUPPLIERS_NAME_LOG */
            TableDefinition supplierLog = new TableDefinition
            {
                TableName = "SUPPLIERS_NAME_LOG", Title = "Tedarikçi Adı Logları (Trigger)",
                ReadProc = "sp_SUPPLIERS_NAME_LOG_Listele", CreateProc = "sp_SUPPLIERS_NAME_LOG_Ekle",
                UpdateProc = "sp_SUPPLIERS_NAME_LOG_Guncelle", DeleteProc = "sp_SUPPLIERS_NAME_LOG_Sil"
            };
            supplierLog.Columns.Add(KeyId("LOGID", "Log ID"));
            supplierLog.Columns.Add(Lookup("SUPPLIERID", "Tedarikçi", lkpSuppliers, false));
            supplierLog.Columns.Add(Text("OLD_SUPPLIER_NAME", "Eski Tedarikçi Adı", 50));
            supplierLog.Columns.Add(Text("NEW_SUPPLIER_NAME", "Yeni Tedarikçi Adı", 50));
            supplierLog.Columns.Add(Date("CHANGE_DATE", "Değişim Tarihi", false, false));
            supplierLog.ExtraColumnLabels["SUPPLIERNAME"] = "Tedarikçi Adı (Güncel)";
            Add(supplierLog);
        }
    }
}
