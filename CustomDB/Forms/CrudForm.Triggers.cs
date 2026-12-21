using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using CustomDB.Data;

namespace CustomDB.Forms
{
    public sealed partial class CrudForm
    {
        /* ------------------------------ Trigger paneli ------------------------------ */

        private Control BuildTriggerPanel()
        {
            TriggerDefinition trigger = _def.Trigger;
            GroupBox group = new GroupBox
            {
                Text = "⚡ Trigger İşlemleri (ekstra butonlar, alanlar ve log DataGridView'leri)",
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(255, 251, 235),
                Padding = new Padding(8),
                Margin = new Padding(0, 8, 0, 0)
            };
            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 0,
                BackColor = Color.Transparent,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            Label info = new Label
            {
                Text = trigger.InfoText,
                Dock = DockStyle.Fill,
                AutoSize = false,
                ForeColor = Color.FromArgb(120, 53, 15),
                Font = new Font("Segoe UI Emoji", 8.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(2, 0, 2, 2)
            };
            AddRow(layout, info, SizeType.Absolute, 36F);

            if (trigger.Kind == TriggerUiKind.Items)
            {
                /* Fiyat trigger satiri */
                FlowLayoutPanel priceOps = MakeFlowPanel();
                priceOps.Controls.Add(MakeFieldLabel("💰 Yeni Fiyat (TL):"));
                _numTriggerPrice = new NumericUpDown
                {
                    Minimum = 0m,
                    Maximum = 999999999m,
                    DecimalPlaces = 2,
                    Width = 110,
                    TextAlign = HorizontalAlignment.Right,
                    Margin = new Padding(0, 4, 8, 4)
                };
                priceOps.Controls.Add(_numTriggerPrice);
                Button btnPrice = MakeButton("💾 Fiyatı Güncelle (Trigger)", Color.FromArgb(180, 83, 9), 228, 32);
                btnPrice.Click += TriggerPriceButton_Click;
                priceOps.Controls.Add(btnPrice);
                Button btnRefreshLogs = MakeButton("🔄 Logları Yenile", Color.FromArgb(71, 85, 105), 150, 32);
                btnRefreshLogs.Click += TriggerRefreshLogsButton_Click;
                priceOps.Controls.Add(btnRefreshLogs);
                AddRow(layout, priceOps, SizeType.AutoSize, 0F);

                /* Ad trigger satiri */
                FlowLayoutPanel nameOps = MakeFlowPanel();
                nameOps.Controls.Add(MakeFieldLabel("🏷️ Yeni Ürün Adı:"));
                _txtTriggerName = new TextBox
                {
                    Width = 330,
                    MaxLength = 120,
                    Margin = new Padding(0, 5, 8, 4)
                };
                nameOps.Controls.Add(_txtTriggerName);
                Button btnName = MakeButton("🏷️ Ürün Adını Güncelle (Trigger)", Color.FromArgb(180, 83, 9), 255, 32);
                btnName.Click += TriggerNameButton_Click;
                nameOps.Controls.Add(btnName);
                AddRow(layout, nameOps, SizeType.AutoSize, 0F);

                /* Log sekmeleri (her biri DataGridView) */
                _logTabs = new TabControl
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(0, 4, 0, 0),
                    Font = new Font("Segoe UI Emoji", 9F)
                };
                _dgvPriceLog = CreateGrid(false);
                _dgvNameLog = CreateGrid(false);
                _dgvSupplierLog = CreateGrid(false);
                _logTabs.TabPages.Add(MakeTab("💰 Fiyat Logları (ITEMS_PRICE_LOG)", _dgvPriceLog));
                _logTabs.TabPages.Add(MakeTab("🏷️ Ad Logları (ITEMS_NAME_LOG)", _dgvNameLog));
                _logTabs.TabPages.Add(MakeTab("🏭 Tedarikçi Adı Logları (SUPPLIERS_NAME_LOG)", _dgvSupplierLog));
                AddRow(layout, _logTabs, SizeType.Percent, 100F);
            }
            else if (trigger.Kind == TriggerUiKind.Suppliers)
            {
                FlowLayoutPanel ops = MakeFlowPanel();
                ops.Controls.Add(MakeFieldLabel("🏭 Yeni Tedarikçi Adı:"));
                _txtTriggerSupplierName = new TextBox
                {
                    Width = 330,
                    MaxLength = 50,
                    Margin = new Padding(0, 5, 8, 4)
                };
                ops.Controls.Add(_txtTriggerSupplierName);
                Button btnSupplier = MakeButton("🏭 Tedarikçi Adını Güncelle (Trigger)", Color.FromArgb(180, 83, 9), 278, 32);
                btnSupplier.Click += TriggerSupplierNameButton_Click;
                ops.Controls.Add(btnSupplier);
                Button btnRefreshLogs = MakeButton("🔄 Logları Yenile", Color.FromArgb(71, 85, 105), 150, 32);
                btnRefreshLogs.Click += TriggerRefreshLogsButton_Click;
                ops.Controls.Add(btnRefreshLogs);
                AddRow(layout, ops, SizeType.AutoSize, 0F);

                _dgvSupplierLogOnly = CreateGrid(false);
                AddRow(layout, _dgvSupplierLogOnly, SizeType.Percent, 100F);
            }

            group.Controls.Add(layout);
            return group;
        }

        private bool HasSelectedRecord()
        {
            return _selectedKey != null && _grid.CurrentRow != null;
        }

        private void PrefillTriggerInputs(DataGridViewRow row)
        {
            if (_def.Trigger == null || row == null) return;

            if (_def.Trigger.Kind == TriggerUiKind.Items)
            {
                if (_numTriggerPrice != null && row.Cells["UNITPRICE"].Value != DBNull.Value)
                {
                    decimal price = Convert.ToDecimal(row.Cells["UNITPRICE"].Value, CultureInfo.InvariantCulture);
                    _numTriggerPrice.Value = Clamp(price, _numTriggerPrice.Minimum, _numTriggerPrice.Maximum);
                }
                if (_txtTriggerName != null && row.Cells["ITEMNAME"].Value != DBNull.Value)
                {
                    _txtTriggerName.Text = Convert.ToString(row.Cells["ITEMNAME"].Value, CultureInfo.InvariantCulture);
                }
            }
            else if (_def.Trigger.Kind == TriggerUiKind.Suppliers)
            {
                if (_txtTriggerSupplierName != null && row.Cells["SUPPLIERNAME"].Value != DBNull.Value)
                {
                    _txtTriggerSupplierName.Text = Convert.ToString(row.Cells["SUPPLIERNAME"].Value, CultureInfo.InvariantCulture);
                }
            }
        }

        /* ------------------------------ Trigger log grid'leri ------------------------------ */

        private void LoadTriggerLogs()
        {
            if (_def.Trigger == null) return;
            try
            {
                if (_def.Trigger.Kind == TriggerUiKind.Items)
                {
                    BindGrid(_dgvPriceLog, _def.Trigger.PriceLogProc, DatabaseCatalog.Get("ITEMS_PRICE_LOG"));
                    BindGrid(_dgvNameLog, _def.Trigger.NameLogProc, DatabaseCatalog.Get("ITEMS_NAME_LOG"));
                    BindGrid(_dgvSupplierLog, _def.Trigger.SupplierLogProc, DatabaseCatalog.Get("SUPPLIERS_NAME_LOG"));
                }
                else if (_def.Trigger.Kind == TriggerUiKind.Suppliers)
                {
                    BindGrid(_dgvSupplierLogOnly, _def.Trigger.SupplierLogProc, DatabaseCatalog.Get("SUPPLIERS_NAME_LOG"));
                }
            }
            catch (Exception ex)
            {
                SetStatus("Trigger logları yüklenemedi: " + ex.Message, true, false);
            }
        }

        private static void BindGrid(DataGridView grid, string procedureName, TableDefinition definition)
        {
            if (grid == null) return;
            DataTable data = DbHelper.ExecuteDataTable(procedureName);
            grid.DataSource = data;
            StyleGrid(grid, definition);
        }

        private void SelectLogTab(int index)
        {
            if (_logTabs != null && index >= 0 && index < _logTabs.TabPages.Count)
            {
                _logTabs.SelectedIndex = index;
            }
        }

        /* ------------------------------ Trigger buton click'leri ------------------------------ */

        private void TriggerRefreshLogsButton_Click(object sender, EventArgs e)
        {
            LoadTriggerLogs();
            SetStatus("Trigger logları yenilendi.", false, false);
        }

        private void TriggerPriceButton_Click(object sender, EventArgs e)
        {
            if (!HasSelectedRecord())
            {
                Warn("Önce listeden bir ürün seçin.");
                return;
            }

            DataGridViewRow row = _grid.CurrentRow;
            decimal currentPrice = Convert.ToDecimal(row.Cells["UNITPRICE"].Value, CultureInfo.InvariantCulture);
            decimal newPrice = _numTriggerPrice.Value;
            if (currentPrice == newPrice)
            {
                SetStatus("Fiyat değişmedi; trigger log kaydı oluşmadı.", false, false);
                return;
            }

            object key = _selectedKey;
            try
            {
                int id = Convert.ToInt32(key, CultureInfo.InvariantCulture);
                DbHelper.ExecuteNonQuery(
                    _def.Trigger.PriceUpdateProc,
                    DbHelper.Param("@ID", id),
                    DbHelper.Param("@YeniFiyat", Convert.ToDouble(newPrice, CultureInfo.InvariantCulture)));

                _preferredKey = key;
                LoadData();
                LoadTriggerLogs();
                SelectLogTab(0);
                SetStatus("Fiyat güncellendi (" + _def.Trigger.PriceUpdateProc +
                          "). trg_ITEMS_ProductPrice_Log çalıştı; loglar yenilendi.", false, true);
            }
            catch (Exception ex)
            {
                ShowDbError("Fiyat güncellenemedi", ex);
            }
        }

        private void TriggerNameButton_Click(object sender, EventArgs e)
        {
            if (!HasSelectedRecord())
            {
                Warn("Önce listeden bir ürün seçin.");
                return;
            }

            string newName = _txtTriggerName.Text.Trim();
            if (newName.Length == 0)
            {
                Warn("Yeni ürün adı boş olamaz.");
                return;
            }

            string currentName = Convert.ToString(_grid.CurrentRow.Cells["ITEMNAME"].Value, CultureInfo.InvariantCulture);
            if (string.Equals(currentName, newName, StringComparison.Ordinal))
            {
                SetStatus("Ürün adı değişmedi; trigger log kaydı oluşmadı.", false, false);
                return;
            }

            object key = _selectedKey;
            try
            {
                int id = Convert.ToInt32(key, CultureInfo.InvariantCulture);
                DbHelper.ExecuteNonQuery(
                    _def.Trigger.NameUpdateProc,
                    DbHelper.Param("@ID", id),
                    DbHelper.Param("@YeniAd", newName));

                _preferredKey = key;
                LoadData();
                LoadTriggerLogs();
                SelectLogTab(1);
                SetStatus("Ürün adı güncellendi (" + _def.Trigger.NameUpdateProc +
                          "). trg_ITEMS_ProductName_Log çalıştı; loglar yenilendi.", false, true);
            }
            catch (Exception ex)
            {
                ShowDbError("Ürün adı güncellenemedi", ex);
            }
        }

        private void TriggerSupplierNameButton_Click(object sender, EventArgs e)
        {
            if (!HasSelectedRecord())
            {
                Warn("Önce listeden bir tedarikçi seçin.");
                return;
            }

            string newName = _txtTriggerSupplierName.Text.Trim();
            if (newName.Length == 0)
            {
                Warn("Yeni tedarikçi adı boş olamaz.");
                return;
            }

            string currentName = Convert.ToString(_grid.CurrentRow.Cells["SUPPLIERNAME"].Value, CultureInfo.InvariantCulture);
            if (string.Equals(currentName, newName, StringComparison.Ordinal))
            {
                SetStatus("Tedarikçi adı değişmedi; trigger log kaydı oluşmadı.", false, false);
                return;
            }

            object key = _selectedKey;
            try
            {
                int supplierId = Convert.ToInt32(key, CultureInfo.InvariantCulture);
                DbHelper.ExecuteNonQuery(
                    _def.Trigger.SupplierNameUpdateProc,
                    DbHelper.Param("@SUPPLIERID", supplierId),
                    DbHelper.Param("@YeniAd", newName));

                _preferredKey = key;
                LoadData();
                LoadTriggerLogs();
                SetStatus("Tedarikçi adı güncellendi (" + _def.Trigger.SupplierNameUpdateProc +
                          "). trg_SUPPLIERS_SupplierName_Log çalıştı; loglar yenilendi.", false, true);
            }
            catch (Exception ex)
            {
                ShowDbError("Tedarikçi adı güncellenemedi", ex);
            }
        }
    }
}
