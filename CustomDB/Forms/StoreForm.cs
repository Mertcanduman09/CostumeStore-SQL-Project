using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using CustomDB.Data;

namespace CustomDB.Forms
{
    /// <summary>
    /// Musterilerin urunleri inceleyip sepete ekleyerek satin alabildigi magaza ekrani.
    /// Katalog, musteri ve adres bilgileri stored procedure'lerden okunur; satin alma
    /// islemi tek bir transaction icinde dbo.sp_MAGAZA_SatinAl ile gerceklestirilir.
    /// </summary>
    public sealed class StoreForm : Form
    {
        private static readonly Color HeaderStart = Color.FromArgb(49, 16, 84);
        private static readonly Color HeaderEnd = Color.FromArgb(131, 24, 67);
        private static readonly Color FormBack = Color.FromArgb(246, 245, 250);
        private static readonly Color Accent = Color.FromArgb(147, 51, 234);
        private static readonly Color CardBorder = Color.FromArgb(221, 214, 254);
        private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

        private sealed class CartLine
        {
            public int ItemId;
            public string ItemCode;
            public string ItemName;
            public string Category;
            public decimal UnitPrice;
            public int Quantity;
            public int Stock;

            public decimal LineTotal
            {
                get { return UnitPrice * Quantity; }
            }
        }

        private sealed class ComboItem
        {
            public int Id;
            public string Text;

            public override string ToString()
            {
                return Text;
            }
        }

        private DataTable _itemsTable;
        private DataTable _usersTable;
        private DataTable _addressTable;
        private readonly List<CartLine> _cart = new List<CartLine>();
        private bool _loadingFilters;

        /* Kontroller */
        private Panel _headerPanel;
        private Label _lblHeaderBadge;
        private FlowLayoutPanel _flowProducts;
        private TextBox _txtSearch;
        private ComboBox _cmbCategory;
        private ComboBox _cmbSort;
        private CheckBox _chkInStock;
        private Label _lblProductCount;
        private Button _btnRefreshCatalog;
        private DataGridView _gridCart;
        private Label _lblCartTitle;
        private Label _lblTotal;
        private ComboBox _cmbCustomer;
        private ComboBox _cmbAddress;
        private RadioButton _rdoCredit;
        private RadioButton _rdoTransfer;
        private Button _btnBuy;
        private Button _btnClearCart;
        private Button _btnCartPlus;
        private Button _btnCartMinus;
        private Button _btnCartRemove;
        private TextBox _txtReceipt;
        private Label _lblStatus;

        /* Test ve diger formlar icin salt okunur ozet */
        public int CartCount
        {
            get
            {
                int count = 0;
                foreach (CartLine line in _cart) count += line.Quantity;
                return count;
            }
        }

        public decimal CartTotal
        {
            get
            {
                decimal total = 0m;
                foreach (CartLine line in _cart) total += line.LineTotal;
                return total;
            }
        }

        public StoreForm()
        {
            Font = new Font("Segoe UI Emoji", 9.5F);
            Text = "🎭 CostumeStore Mağazası - Ürün Kataloğu ve Satın Alma";
            ClientSize = new Size(1440, 900);
            MinimumSize = new Size(1180, 760);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = FormBack;

            BuildLayout();
            LoadReferenceData();
            ReloadCatalog();
            RefreshCartView();
            SetStatus("Mağazaya hoş geldiniz! Ürünleri inceleyip sepete ekleyebilirsiniz.", false);
        }

        /* ============================== YERLESIM ============================== */

        private void BuildLayout()
        {
            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = FormBack,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));

            root.Controls.Add(BuildHeader(), 0, 0);
            root.Controls.Add(BuildFilterBar(), 0, 1);
            root.Controls.Add(BuildContent(), 0, 2);
            root.Controls.Add(BuildFooter(), 0, 3);
            Controls.Add(root);
        }

        private Control BuildHeader()
        {
            _headerPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            _headerPanel.Paint += delegate(object sender, PaintEventArgs e)
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    _headerPanel.ClientRectangle, HeaderStart, HeaderEnd, LinearGradientMode.Horizontal))
                {
                    e.Graphics.FillRectangle(brush, _headerPanel.ClientRectangle);
                }
            };

            Label icon = new Label
            {
                Text = "🛍️",
                Font = new Font("Segoe UI Emoji", 28F),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(16, 12)
            };
            Label title = new Label
            {
                Text = "CostumeStore Mağazası",
                Font = new Font("Segoe UI Emoji", 18F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(84, 10)
            };
            Label subtitle = new Label
            {
                Text = "🎭 Kostüm, maske ve aksesuarları sepete ekleyin  •  💳 Ödeme ve faturalandırma tek işlemde (sp_MAGAZA_SatinAl)  •  📦 Stoklar anında güncellenir",
                Font = new Font("Segoe UI Emoji", 8.5F),
                ForeColor = Color.FromArgb(243, 232, 255),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(87, 46)
            };
            _lblHeaderBadge = new Label
            {
                Name = "lblStoreCartBadge",
                Text = "🛒 Sepet: 0 ürün  •  0,00 ₺",
                Font = new Font("Segoe UI Emoji", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(69, 26, 3),
                BackColor = Color.FromArgb(253, 224, 71),
                AutoSize = false,
                Size = new Size(280, 42),
                TextAlign = ContentAlignment.MiddleCenter,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(1140, 18)
            };

            _headerPanel.Controls.Add(icon);
            _headerPanel.Controls.Add(title);
            _headerPanel.Controls.Add(subtitle);
            _headerPanel.Controls.Add(_lblHeaderBadge);
            _headerPanel.Resize += delegate
            {
                _lblHeaderBadge.Left = Math.Max(600, _headerPanel.ClientSize.Width - _lblHeaderBadge.Width - 20);
            };
            return _headerPanel;
        }

        private Control BuildFilterBar()
        {
            Panel bar = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            Label lblSearch = MakeBarLabel("🔍 Ara:", 16);
            _txtSearch = new TextBox
            {
                Name = "txtStoreSearch",
                Location = new Point(76, 14),
                Size = new Size(260, 26),
                Font = new Font("Segoe UI Emoji", 10F),
                MaxLength = 100
            };
            _txtSearch.TextChanged += delegate { RenderProducts(); };

            Label lblCategory = MakeBarLabel("🗂️ Kategori:", 352);
            _cmbCategory = new ComboBox
            {
                Name = "cmbStoreCategory",
                Location = new Point(452, 13),
                Size = new Size(220, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI Emoji", 9.5F)
            };
            _cmbCategory.SelectedIndexChanged += delegate { if (!_loadingFilters) RenderProducts(); };

            Label lblSort = MakeBarLabel("↕️ Sırala:", 688);
            _cmbSort = new ComboBox
            {
                Name = "cmbStoreSort",
                Location = new Point(764, 13),
                Size = new Size(180, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI Emoji", 9.5F)
            };
            _cmbSort.Items.AddRange(new object[]
            {
                "Varsayılan", "💰 Fiyat: Artan", "💎 Fiyat: Azalan", "🔤 İsim: A-Z", "📦 Stok: Çoktan Aza"
            });
            _cmbSort.SelectedIndex = 0;
            _cmbSort.SelectedIndexChanged += delegate { if (!_loadingFilters) RenderProducts(); };

            _chkInStock = new CheckBox
            {
                Name = "chkStoreInStock",
                Text = "✔️ Sadece stokta olanlar",
                AutoSize = true,
                Location = new Point(958, 16),
                Font = new Font("Segoe UI Emoji", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81)
            };
            _chkInStock.CheckedChanged += delegate { RenderProducts(); };

            _btnRefreshCatalog = MakeFlatButton("🔄 Yenile", Color.FromArgb(100, 116, 139), new Size(110, 32));
            _btnRefreshCatalog.Name = "btnStoreRefresh";
            _btnRefreshCatalog.Location = new Point(1152, 10);
            _btnRefreshCatalog.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnRefreshCatalog.Click += delegate
            {
                LoadReferenceData();
                ReloadCatalog();
                SetStatus("Ürün kataloğu ve stoklar veritabanından yenilendi.", false);
            };

            _lblProductCount = new Label
            {
                Name = "lblStoreProductCount",
                Text = "Ürün bulunamadı",
                AutoSize = true,
                Font = new Font("Segoe UI Emoji", 9F, FontStyle.Bold),
                ForeColor = Accent,
                Location = new Point(1066, 17),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            bar.Controls.AddRange(new Control[]
            {
                lblSearch, _txtSearch, lblCategory, _cmbCategory, lblSort, _cmbSort,
                _chkInStock, _btnRefreshCatalog, _lblProductCount
            });
            bar.Resize += delegate
            {
                _btnRefreshCatalog.Left = bar.ClientSize.Width - _btnRefreshCatalog.Width - 14;
                _lblProductCount.Left = Math.Max(960, _btnRefreshCatalog.Left - _lblProductCount.Width - 12);
            };
            return bar;
        }

        private Control BuildContent()
        {
            TableLayoutPanel content = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = FormBack,
                Margin = new Padding(0),
                Padding = new Padding(10, 8, 10, 8)
            };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 430F));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            /* Sol: urun katalogu */
            GroupBox grpCatalog = new GroupBox
            {
                Text = "🎭 Ürün Kataloğu - beğendiğiniz ürünün altındaki 'Sepete Ekle' butonuna basın",
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Font = new Font("Segoe UI Emoji", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(49, 16, 84),
                Padding = new Padding(8),
                Margin = new Padding(0, 0, 10, 0)
            };
            _flowProducts = new FlowLayoutPanel
            {
                Name = "flowStoreProducts",
                Dock = DockStyle.Fill,
                AutoScroll = true,
                WrapContents = true,
                BackColor = Color.FromArgb(250, 249, 255),
                Padding = new Padding(6),
                Font = new Font("Segoe UI Emoji", 9F),
                ForeColor = Color.FromArgb(15, 23, 42)
            };
            grpCatalog.Controls.Add(_flowProducts);

            /* Sag: sepet, odeme ve makbuz */
            TableLayoutPanel right = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = FormBack,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            right.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            right.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 252F));
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 196F));

            right.Controls.Add(BuildCartPanel(), 0, 0);
            right.Controls.Add(BuildCheckoutPanel(), 0, 1);
            right.Controls.Add(BuildReceiptPanel(), 0, 2);

            content.Controls.Add(grpCatalog, 0, 0);
            content.Controls.Add(right, 1, 0);
            return content;
        }

        private Control BuildCartPanel()
        {
            GroupBox group = new GroupBox
            {
                Text = "🛒 Sepetim",
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Font = new Font("Segoe UI Emoji", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(49, 16, 84),
                Padding = new Padding(8),
                Margin = new Padding(0, 0, 0, 6)
            };
            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Margin = new Padding(0),
                Padding = new Padding(0),
                BackColor = Color.White
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));

            _lblCartTitle = new Label
            {
                Name = "lblStoreCartTitle",
                Text = "🛒 Sepetim (0 ürün)",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Emoji", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(88, 28, 135),
                TextAlign = ContentAlignment.MiddleLeft
            };

            _gridCart = new DataGridView
            {
                Name = "gridStoreCart",
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 30,
                EnableHeadersVisualStyles = false,
                GridColor = Color.FromArgb(226, 232, 240),
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                Margin = new Padding(0)
            };
            _gridCart.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(88, 28, 135);
            _gridCart.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _gridCart.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Emoji", 8.5F, FontStyle.Bold);
            _gridCart.DefaultCellStyle.Font = new Font("Segoe UI Emoji", 8.5F);
            _gridCart.DefaultCellStyle.SelectionBackColor = Color.FromArgb(233, 213, 255);
            _gridCart.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            _gridCart.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 245, 255);
            _gridCart.RowTemplate.Height = 26;

            AddCartColumn("Ürün", 46F, null);
            AddCartColumn("Adet", 13F, null);
            AddCartColumn("Birim Fiyat", 20F, null);
            AddCartColumn("Tutar", 21F, null);

            FlowLayoutPanel cartButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Margin = new Padding(0, 4, 0, 0),
                Padding = new Padding(0),
                BackColor = Color.White
            };
            _btnCartPlus = MakeFlatButton("➕ Artır", Color.FromArgb(22, 163, 74), new Size(92, 30));
            _btnCartPlus.Name = "btnStoreCartPlus";
            _btnCartPlus.Click += delegate { ChangeSelectedQuantity(1); };
            _btnCartMinus = MakeFlatButton("➖ Azalt", Color.FromArgb(217, 119, 6), new Size(92, 30));
            _btnCartMinus.Name = "btnStoreCartMinus";
            _btnCartMinus.Click += delegate { ChangeSelectedQuantity(-1); };
            _btnCartRemove = MakeFlatButton("🗑️ Çıkar", Color.FromArgb(220, 38, 38), new Size(96, 30));
            _btnCartRemove.Name = "btnStoreCartRemove";
            _btnCartRemove.Click += delegate { RemoveSelectedCartLine(); };
            cartButtons.Controls.Add(_btnCartPlus);
            cartButtons.Controls.Add(_btnCartMinus);
            cartButtons.Controls.Add(_btnCartRemove);

            _lblTotal = new Label
            {
                Name = "lblStoreTotal",
                Text = "🧮 Sepet Toplamı: 0,00 ₺",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Emoji", 11.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(88, 28, 135),
                TextAlign = ContentAlignment.MiddleRight
            };

            layout.Controls.Add(_lblCartTitle, 0, 0);
            layout.Controls.Add(_gridCart, 0, 1);
            layout.Controls.Add(cartButtons, 0, 2);
            layout.Controls.Add(_lblTotal, 0, 3);
            group.Controls.Add(layout);
            return group;
        }

        private void AddCartColumn(string header, float fillWeight, string format)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn
            {
                HeaderText = header,
                FillWeight = fillWeight,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                ReadOnly = true
            };
            if (format != null) column.DefaultCellStyle.Format = format;
            _gridCart.Columns.Add(column);
        }

        private Control BuildCheckoutPanel()
        {
            GroupBox group = new GroupBox
            {
                Text = "💳 Ödeme ve Teslimat",
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Font = new Font("Segoe UI Emoji", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(49, 16, 84),
                Padding = new Padding(8),
                Margin = new Padding(0, 0, 0, 6)
            };

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 5,
                Margin = new Padding(0),
                Padding = new Padding(0),
                BackColor = Color.White
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Label lblCustomer = MakeFormLabel("👤 Müşteri:");
            _cmbCustomer = new ComboBox
            {
                Name = "cmbStoreCustomer",
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI Emoji", 9F),
                Margin = new Padding(2, 6, 2, 4),
                MaxDropDownItems = 15
            };
            _cmbCustomer.SelectedIndexChanged += delegate { FillAddressesForSelectedCustomer(); };

            Label lblAddress = MakeFormLabel("🏠 Adres:");
            _cmbAddress = new ComboBox
            {
                Name = "cmbStoreAddress",
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI Emoji", 9F),
                Margin = new Padding(2, 6, 2, 4),
                MaxDropDownItems = 15
            };

            Label lblPayment = MakeFormLabel("💳 Ödeme:");
            FlowLayoutPanel paymentFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Margin = new Padding(0),
                Padding = new Padding(0),
                BackColor = Color.White
            };
            _rdoCredit = new RadioButton
            {
                Name = "rdoStoreCredit",
                Text = "💳 Kredi Kartı",
                AutoSize = true,
                Checked = true,
                Font = new Font("Segoe UI Emoji", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81),
                Margin = new Padding(2, 8, 10, 0)
            };
            _rdoTransfer = new RadioButton
            {
                Name = "rdoStoreTransfer",
                Text = "🏦 Havale / EFT",
                AutoSize = true,
                Font = new Font("Segoe UI Emoji", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81),
                Margin = new Padding(2, 8, 0, 0)
            };
            paymentFlow.Controls.Add(_rdoCredit);
            paymentFlow.Controls.Add(_rdoTransfer);

            FlowLayoutPanel actionFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Margin = new Padding(0, 2, 0, 0),
                Padding = new Padding(0),
                BackColor = Color.White
            };
            _btnBuy = MakeFlatButton("✅ Satın Al", Color.FromArgb(22, 163, 74), new Size(190, 38));
            _btnBuy.Name = "btnStoreBuy";
            _btnBuy.Font = new Font("Segoe UI Emoji", 10.5F, FontStyle.Bold);
            _btnBuy.Click += delegate { BuyButton_Click(); };
            _btnClearCart = MakeFlatButton("🧹 Sepeti Temizle", Color.FromArgb(100, 116, 139), new Size(150, 38));
            _btnClearCart.Name = "btnStoreClearCart";
            _btnClearCart.Font = new Font("Segoe UI Emoji", 9.5F, FontStyle.Bold);
            _btnClearCart.Click += delegate
            {
                _cart.Clear();
                RefreshCartView();
                SetStatus("Sepet temizlendi.", false);
            };
            actionFlow.Controls.Add(_btnBuy);
            actionFlow.Controls.Add(_btnClearCart);

            Label lblHint = new Label
            {
                Dock = DockStyle.Fill,
                Text = "ℹ️ Satın alma işlemi tek transaction'da sipariş, ödeme ve fatura oluşturur; ürün stokları düşer.",
                Font = new Font("Segoe UI Emoji", 8F),
                ForeColor = Color.FromArgb(100, 116, 139),
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(2, 0, 2, 0)
            };

            layout.Controls.Add(lblCustomer, 0, 0);
            layout.Controls.Add(_cmbCustomer, 1, 0);
            layout.Controls.Add(lblAddress, 0, 1);
            layout.Controls.Add(_cmbAddress, 1, 1);
            layout.Controls.Add(lblPayment, 0, 2);
            layout.Controls.Add(paymentFlow, 1, 2);
            layout.Controls.Add(actionFlow, 0, 3);
            layout.SetColumnSpan(actionFlow, 2);
            layout.Controls.Add(lblHint, 0, 4);
            layout.SetColumnSpan(lblHint, 2);

            group.Controls.Add(layout);
            return group;
        }

        private Control BuildReceiptPanel()
        {
            GroupBox group = new GroupBox
            {
                Text = "🧾 Son Fatura / Makbuz",
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(255, 251, 235),
                Font = new Font("Segoe UI Emoji", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(120, 53, 15),
                Padding = new Padding(8, 4, 8, 6),
                Margin = new Padding(0)
            };
            _txtReceipt = new TextBox
            {
                Name = "txtStoreReceipt",
                Dock = DockStyle.Fill,
                ReadOnly = true,
                Multiline = true,
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(255, 251, 235),
                Font = new Font("Consolas", 9F),
                ForeColor = Color.FromArgb(69, 26, 3),
                ScrollBars = ScrollBars.Vertical,
                WordWrap = true,
                Text = "Henüz bir satın alma yapılmadı. Sepetinizi doldurup 'Satın Al' butonuna bastığınızda sipariş özeti ve fatura bilgileri burada görünecek."
            };
            group.Controls.Add(_txtReceipt);
            return group;
        }

        private Control BuildFooter()
        {
            Panel footer = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(14, 0, 14, 0),
                Margin = new Padding(0)
            };
            _lblStatus = new Label
            {
                Name = "lblStoreStatus",
                Text = "Hazır.",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(71, 85, 105),
                AutoEllipsis = true
            };
            footer.Controls.Add(_lblStatus);
            return footer;
        }

        private static Label MakeBarLabel(string text, int left)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Location = new Point(left, 17),
                Font = new Font("Segoe UI Emoji", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85)
            };
        }

        private static Label MakeFormLabel(string text)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI Emoji", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81),
                Margin = new Padding(2, 0, 4, 0)
            };
        }

        private static Button MakeFlatButton(string text, Color backColor, Size size)
        {
            Button button = new Button
            {
                Text = text,
                Size = size,
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Emoji", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 8, 0),
                UseVisualStyleBackColor = false
            };
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(backColor);
            button.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(backColor);
            return button;
        }

        /* ============================== VERI YUKLEME ============================== */

        private void LoadReferenceData()
        {
            _itemsTable = DbHelper.ExecuteDataTable("sp_Items_TumunuListele");
            _usersTable = DbHelper.ExecuteDataTable("sp_USERS_Listele");
            _addressTable = DbHelper.ExecuteDataTable("sp_ADDRESS_Listele");

            _loadingFilters = true;
            try
            {
                string previousCategory = _cmbCategory.SelectedItem as string;

                List<string> categories = new List<string>();
                foreach (DataRow row in _itemsTable.Rows)
                {
                    string category = row["CATEGORY1"] == DBNull.Value ? string.Empty : Convert.ToString(row["CATEGORY1"]);
                    if (category.Length > 0 && !categories.Contains(category)) categories.Add(category);
                }
                categories.Sort(StringComparer.Create(Tr, true));

                _cmbCategory.Items.Clear();
                _cmbCategory.Items.Add("🗂️ Tüm Kategoriler");
                foreach (string category in categories)
                {
                    _cmbCategory.Items.Add(UiIcons.ForCategory(category) + " " + category);
                }
                int restoreIndex = 0;
                if (previousCategory != null)
                {
                    for (int i = 0; i < _cmbCategory.Items.Count; i++)
                    {
                        if (string.Equals(Convert.ToString(_cmbCategory.Items[i]), previousCategory, StringComparison.Ordinal))
                        {
                            restoreIndex = i;
                            break;
                        }
                    }
                }
                _cmbCategory.SelectedIndex = restoreIndex;

                int previousCustomer = SelectedCustomerId();
                _cmbCustomer.Items.Clear();
                foreach (DataRow row in _usersTable.Rows)
                {
                    int id = Convert.ToInt32(row["ID"], CultureInfo.InvariantCulture);
                    string name = row["NAMESURNAME"] == DBNull.Value ? "(İsimsiz)" : Convert.ToString(row["NAMESURNAME"]);
                    string userName = row["USERNAME_"] == DBNull.Value ? string.Empty : Convert.ToString(row["USERNAME_"]);
                    _cmbCustomer.Items.Add(new ComboItem
                    {
                        Id = id,
                        Text = "👤 " + name + (userName.Length > 0 ? "  (@" + userName + ")" : string.Empty)
                    });
                    if (id == previousCustomer) _cmbCustomer.SelectedIndex = _cmbCustomer.Items.Count - 1;
                }
                if (_cmbCustomer.SelectedIndex < 0 && _cmbCustomer.Items.Count > 0) _cmbCustomer.SelectedIndex = 0;
            }
            finally
            {
                _loadingFilters = false;
            }

            FillAddressesForSelectedCustomer();
        }

        private void FillAddressesForSelectedCustomer()
        {
            if (_loadingFilters) return;
            int userId = SelectedCustomerId();
            int previousAddress = SelectedAddressId();

            _cmbAddress.Items.Clear();
            if (userId <= 0 || _addressTable == null) return;

            foreach (DataRow row in _addressTable.Rows)
            {
                if (row["USERID"] == DBNull.Value) continue;
                if (Convert.ToInt32(row["USERID"], CultureInfo.InvariantCulture) != userId) continue;

                int id = Convert.ToInt32(row["ID"], CultureInfo.InvariantCulture);
                string title = row["ADDRESSTITLE"] == DBNull.Value ? "Adres" : Convert.ToString(row["ADDRESSTITLE"]);
                string text = row["ADDRESSTEXT"] == DBNull.Value ? string.Empty : Convert.ToString(row["ADDRESSTEXT"]);
                if (text.Length > 46) text = text.Substring(0, 46) + "…";
                _cmbAddress.Items.Add(new ComboItem
                {
                    Id = id,
                    Text = "🏠 #" + id + " • " + title + " — " + text
                });
                if (id == previousAddress) _cmbAddress.SelectedIndex = _cmbAddress.Items.Count - 1;
            }
            if (_cmbAddress.SelectedIndex < 0 && _cmbAddress.Items.Count > 0) _cmbAddress.SelectedIndex = 0;
        }

        private int SelectedCustomerId()
        {
            ComboItem item = _cmbCustomer != null ? _cmbCustomer.SelectedItem as ComboItem : null;
            return item != null ? item.Id : 0;
        }

        private int SelectedAddressId()
        {
            ComboItem item = _cmbAddress != null ? _cmbAddress.SelectedItem as ComboItem : null;
            return item != null ? item.Id : 0;
        }

        public void ReloadCatalog()
        {
            _itemsTable = DbHelper.ExecuteDataTable("sp_Items_TumunuListele");
            RenderProducts();
        }

        /* ============================== URUN KARTLARI ============================== */

        private void RenderProducts()
        {
            if (_itemsTable == null || _flowProducts == null) return;

            string search = _txtSearch != null ? _txtSearch.Text.Trim() : string.Empty;
            string category = _cmbCategory != null ? Convert.ToString(_cmbCategory.SelectedItem) : string.Empty;
            bool allCategories = string.IsNullOrEmpty(category) || category.StartsWith("🗂️ Tüm Kategoriler", StringComparison.Ordinal);
            string selectedCategory = allCategories ? string.Empty : StripCategoryPrefix(category);
            bool onlyInStock = _chkInStock != null && _chkInStock.Checked;
            int sortIndex = _cmbSort != null ? _cmbSort.SelectedIndex : 0;

            List<DataRow> rows = new List<DataRow>();
            foreach (DataRow row in _itemsTable.Rows)
            {
                string name = Convert.ToString(row["ITEMNAME"]);
                string code = Convert.ToString(row["ITEMCODE"]);
                string brand = Convert.ToString(row["BRAND"]);
                string rowCategory = Convert.ToString(row["CATEGORY1"]);
                int stock = Convert.ToInt32(row["STOCK"], CultureInfo.InvariantCulture);

                if (!allCategories && !string.Equals(rowCategory, selectedCategory, StringComparison.OrdinalIgnoreCase)) continue;
                if (onlyInStock && stock <= 0) continue;
                if (search.Length > 0)
                {
                    bool matches = name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0
                                   || code.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0
                                   || brand.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0
                                   || rowCategory.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
                    if (!matches) continue;
                }
                rows.Add(row);
            }

            rows.Sort(delegate(DataRow a, DataRow b)
            {
                int result;
                switch (sortIndex)
                {
                    case 1: result = Convert.ToDecimal(a["UNITPRICE"], CultureInfo.InvariantCulture)
                                         .CompareTo(Convert.ToDecimal(b["UNITPRICE"], CultureInfo.InvariantCulture)); break;
                    case 2: result = Convert.ToDecimal(b["UNITPRICE"], CultureInfo.InvariantCulture)
                                         .CompareTo(Convert.ToDecimal(a["UNITPRICE"], CultureInfo.InvariantCulture)); break;
                    case 3: result = StringComparer.Create(Tr, true).Compare(Convert.ToString(a["ITEMNAME"]), Convert.ToString(b["ITEMNAME"])); break;
                    case 4: result = Convert.ToInt32(b["STOCK"], CultureInfo.InvariantCulture)
                                         .CompareTo(Convert.ToInt32(a["STOCK"], CultureInfo.InvariantCulture)); break;
                    default: result = Convert.ToInt32(a["ID"], CultureInfo.InvariantCulture)
                                          .CompareTo(Convert.ToInt32(b["ID"], CultureInfo.InvariantCulture)); break;
                }
                if (result == 0)
                {
                    result = Convert.ToInt32(a["ID"], CultureInfo.InvariantCulture)
                        .CompareTo(Convert.ToInt32(b["ID"], CultureInfo.InvariantCulture));
                }
                return result;
            });

            _flowProducts.SuspendLayout();
            _flowProducts.Controls.Clear();
            foreach (DataRow row in rows)
            {
                _flowProducts.Controls.Add(CreateProductCard(row));
            }
            _flowProducts.ResumeLayout(true);

            int total = _itemsTable.Rows.Count;
            _lblProductCount.Text = "🎭 " + rows.Count + " / " + total + " ürün";
            if (rows.Count == 0)
            {
                Label empty = new Label
                {
                    Text = "🔍 Aramanıza uygun ürün bulunamadı.\nArama metnini temizleyip kategori filtresini değiştirmeyi deneyin.",
                    AutoSize = false,
                    Size = new Size(460, 70),
                    Font = new Font("Segoe UI Emoji", 10F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(100, 116, 139),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Margin = new Padding(20)
                };
                _flowProducts.Controls.Add(empty);
            }
        }

        private static string StripCategoryPrefix(string display)
        {
            int space = display.IndexOf(' ');
            if (space < 0 || space + 1 >= display.Length) return display;
            return display.Substring(space + 1).Trim();
        }

        private Control CreateProductCard(DataRow row)
        {
            int itemId = Convert.ToInt32(row["ID"], CultureInfo.InvariantCulture);
            string itemCode = Convert.ToString(row["ITEMCODE"]);
            string itemName = Convert.ToString(row["ITEMNAME"]);
            string category = Convert.ToString(row["CATEGORY1"]);
            string brand = Convert.ToString(row["BRAND"]);
            decimal price = Convert.ToDecimal(row["UNITPRICE"], CultureInfo.InvariantCulture);
            int stock = Convert.ToInt32(row["STOCK"], CultureInfo.InvariantCulture);
            bool available = stock > 0;

            Panel card = new Panel
            {
                Name = "card_" + itemId,
                Size = new Size(240, 172),
                BackColor = available ? Color.White : Color.FromArgb(241, 245, 249),
                Margin = new Padding(5, 5, 5, 5),
                Tag = itemId
            };
            card.Paint += delegate(object sender, PaintEventArgs e)
            {
                using (Pen pen = new Pen(available ? CardBorder : Color.FromArgb(203, 213, 225), 1.4F))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                }
                using (SolidBrush stripe = new SolidBrush(available ? Accent : Color.FromArgb(148, 163, 184)))
                {
                    e.Graphics.FillRectangle(stripe, 0, 0, card.Width, 4);
                }
            };

            Label icon = new Label
            {
                Text = UiIcons.ForCategory(category),
                Font = new Font("Segoe UI Emoji", 21F),
                ForeColor = Color.FromArgb(15, 23, 42),
                BackColor = Color.Transparent,
                AutoSize = false,
                Size = new Size(42, 42),
                Location = new Point(8, 8),
                TextAlign = ContentAlignment.MiddleCenter
            };
            Label name = new Label
            {
                Text = itemName,
                Font = new Font("Segoe UI Emoji", 9F, FontStyle.Bold),
                ForeColor = available ? Color.FromArgb(15, 23, 42) : Color.FromArgb(100, 116, 139),
                BackColor = Color.Transparent,
                AutoSize = false,
                Size = new Size(178, 42),
                Location = new Point(54, 10),
                AutoEllipsis = true
            };
            ToolTip tip = new ToolTip();
            tip.SetToolTip(name, itemName + "\nKod: " + itemCode);
            Label categoryLabel = new Label
            {
                Text = "🗂️ " + category + "  •  " + itemCode,
                Font = new Font("Segoe UI Emoji", 7.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(126, 34, 206),
                BackColor = Color.Transparent,
                AutoSize = false,
                Size = new Size(180, 16),
                Location = new Point(54, 52),
                AutoEllipsis = true
            };
            Label brandLabel = new Label
            {
                Text = "🏷️ " + brand,
                Font = new Font("Segoe UI Emoji", 8F),
                ForeColor = Color.FromArgb(100, 116, 139),
                BackColor = Color.Transparent,
                AutoSize = false,
                Size = new Size(222, 17),
                Location = new Point(10, 72),
                AutoEllipsis = true
            };
            Label priceLabel = new Label
            {
                Text = "💰 " + price.ToString("N2", Tr) + " ₺",
                Font = new Font("Segoe UI Emoji", 12F, FontStyle.Bold),
                ForeColor = available ? Color.FromArgb(22, 101, 52) : Color.FromArgb(148, 163, 184),
                BackColor = Color.Transparent,
                AutoSize = false,
                Size = new Size(150, 26),
                Location = new Point(10, 95)
            };
            Label stockLabel = new Label
            {
                Text = available ? "📦 Stok: " + stock : "🚫 Tükendi",
                Font = new Font("Segoe UI Emoji", 8F, FontStyle.Bold),
                ForeColor = available ? (stock <= 5 ? Color.FromArgb(194, 65, 12) : Color.FromArgb(71, 85, 105)) : Color.FromArgb(185, 28, 28),
                BackColor = Color.Transparent,
                AutoSize = false,
                Size = new Size(78, 20),
                Location = new Point(154, 99),
                TextAlign = ContentAlignment.MiddleRight
            };
            Button addButton = new Button
            {
                Name = "btnAdd_" + itemId,
                Text = available ? "🛒 Sepete Ekle" : "🚫 Stokta Yok",
                Tag = itemId,
                Location = new Point(10, 134),
                Size = new Size(220, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = available ? Color.FromArgb(124, 58, 237) : Color.FromArgb(203, 213, 225),
                ForeColor = available ? Color.White : Color.FromArgb(100, 116, 139),
                Font = new Font("Segoe UI Emoji", 9F, FontStyle.Bold),
                Cursor = available ? Cursors.Hand : Cursors.Default,
                Enabled = available,
                UseVisualStyleBackColor = false
            };
            addButton.FlatAppearance.BorderSize = 0;
            addButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(109, 40, 217);
            addButton.Click += AddToCartButton_Click;

            card.Controls.Add(icon);
            card.Controls.Add(name);
            card.Controls.Add(categoryLabel);
            card.Controls.Add(brandLabel);
            card.Controls.Add(priceLabel);
            card.Controls.Add(stockLabel);
            card.Controls.Add(addButton);
            return card;
        }

        private void AddToCartButton_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button == null) return;
            int itemId = Convert.ToInt32(button.Tag, CultureInfo.InvariantCulture);
            AddProductToCart(itemId, 1);
        }

        /* ============================== SEPET ISLEMLERI ============================== */

        public void AddProductToCart(int itemId, int quantity)
        {
            if (quantity <= 0) return;
            DataRow row = FindItem(itemId);
            if (row == null)
            {
                SetStatus("Ürün bulunamadı (ID = " + itemId + ").", true);
                return;
            }

            string name = Convert.ToString(row["ITEMNAME"]);
            int stock = Convert.ToInt32(row["STOCK"], CultureInfo.InvariantCulture);
            if (stock <= 0)
            {
                SetStatus("🚫 '" + name + "' şu anda stokta yok.", true);
                return;
            }

            CartLine line = _cart.Find(delegate(CartLine l) { return l.ItemId == itemId; });
            int newQuantity = (line != null ? line.Quantity : 0) + quantity;
            if (newQuantity > stock)
            {
                SetStatus("⚠️ '" + name + "' için stokta en fazla " + stock + " adet var.", true);
                return;
            }

            if (line == null)
            {
                line = new CartLine
                {
                    ItemId = itemId,
                    ItemCode = Convert.ToString(row["ITEMCODE"]),
                    ItemName = name,
                    Category = Convert.ToString(row["CATEGORY1"]),
                    UnitPrice = RoundPrice(Convert.ToDecimal(row["UNITPRICE"], CultureInfo.InvariantCulture)),
                    Quantity = quantity,
                    Stock = stock
                };
                _cart.Add(line);
            }
            else
            {
                line.Quantity = newQuantity;
                line.Stock = stock;
            }

            RefreshCartView();
            SetStatus("🛒 '" + name + "' sepete eklendi (" + line.Quantity + " adet).", false);
        }

        private static decimal RoundPrice(decimal price)
        {
            return Math.Round(price, 2, MidpointRounding.AwayFromZero);
        }

        private DataRow FindItem(int itemId)
        {
            if (_itemsTable == null) return null;
            foreach (DataRow row in _itemsTable.Rows)
            {
                if (Convert.ToInt32(row["ID"], CultureInfo.InvariantCulture) == itemId) return row;
            }
            return null;
        }

        private void ChangeSelectedQuantity(int delta)
        {
            if (_gridCart.CurrentRow == null || _gridCart.CurrentRow.Index < 0 || _gridCart.CurrentRow.Index >= _cart.Count)
            {
                SetStatus("Önce sepetten bir ürün satırı seçin.", true);
                return;
            }
            CartLine line = _cart[_gridCart.CurrentRow.Index];
            int target = line.Quantity + delta;
            if (target <= 0)
            {
                _cart.RemoveAt(_gridCart.CurrentRow.Index);
            }
            else
            {
                DataRow row = FindItem(line.ItemId);
                int stock = row != null ? Convert.ToInt32(row["STOCK"], CultureInfo.InvariantCulture) : line.Stock;
                if (target > stock)
                {
                    SetStatus("⚠️ '" + line.ItemName + "' için stokta en fazla " + stock + " adet var.", true);
                    return;
                }
                line.Quantity = target;
                line.Stock = stock;
            }
            RefreshCartView();
        }

        private void RemoveSelectedCartLine()
        {
            if (_gridCart.CurrentRow == null || _gridCart.CurrentRow.Index < 0 || _gridCart.CurrentRow.Index >= _cart.Count)
            {
                SetStatus("Önce sepetten çıkarılacak ürün satırını seçin.", true);
                return;
            }
            string removed = _cart[_gridCart.CurrentRow.Index].ItemName;
            _cart.RemoveAt(_gridCart.CurrentRow.Index);
            RefreshCartView();
            SetStatus("🗑️ '" + removed + "' sepetten çıkarıldı.", false);
        }

        private void RefreshCartView()
        {
            _gridCart.Rows.Clear();
            foreach (CartLine line in _cart)
            {
                _gridCart.Rows.Add(
                    line.ItemName,
                    line.Quantity.ToString(CultureInfo.InvariantCulture),
                    line.UnitPrice.ToString("N2", Tr) + " ₺",
                    line.LineTotal.ToString("N2", Tr) + " ₺");
            }

            int count = CartCount;
            decimal total = CartTotal;
            string totalText = total.ToString("N2", Tr) + " ₺";
            _lblCartTitle.Text = "🛒 Sepetim (" + count + " ürün / " + _cart.Count + " çeşit)";
            _lblTotal.Text = "🧮 Sepet Toplamı: " + totalText;
            _lblHeaderBadge.Text = "🛒 Sepet: " + count + " ürün  •  " + totalText;
            _btnBuy.Enabled = _cart.Count > 0;
            _btnBuy.BackColor = _cart.Count > 0 ? Color.FromArgb(22, 163, 74) : Color.FromArgb(148, 163, 184);
            _btnClearCart.Enabled = _cart.Count > 0;
            _lblHeaderBadge.Refresh();
        }

        /* ============================== SATIN ALMA ============================== */

        public void SelectCustomer(int userId)
        {
            for (int i = 0; i < _cmbCustomer.Items.Count; i++)
            {
                ComboItem item = _cmbCustomer.Items[i] as ComboItem;
                if (item != null && item.Id == userId)
                {
                    _cmbCustomer.SelectedIndex = i;
                    FillAddressesForSelectedCustomer();
                    return;
                }
            }
        }

        public void SelectAddress(int addressId)
        {
            for (int i = 0; i < _cmbAddress.Items.Count; i++)
            {
                ComboItem item = _cmbAddress.Items[i] as ComboItem;
                if (item != null && item.Id == addressId)
                {
                    _cmbAddress.SelectedIndex = i;
                    return;
                }
            }
        }

        public void SetPaymentMethod(int paymentType)
        {
            _rdoCredit.Checked = paymentType == 1;
            _rdoTransfer.Checked = paymentType == 2;
        }

        private void BuyButton_Click()
        {
            string error;
            CompletePurchase(out error);
        }

        /// <summary>
        /// Mevcut sepet ve secimlerle dbo.sp_MAGAZA_SatinAl prosedurunu calistirir.
        /// Basarili olursa sepeti bosaltir, katalogu ve makbuzu gunceller.
        /// </summary>
        public bool CompletePurchase(out string error)
        {
            error = null;
            if (_cart.Count == 0)
            {
                error = "Sepetiniz boş. Önce ürün ekleyin.";
                SetStatus(error, true);
                return false;
            }

            int customerId = SelectedCustomerId();
            if (customerId <= 0)
            {
                error = "Lütfen bir müşteri seçin.";
                SetStatus(error, true);
                return false;
            }

            int addressId = SelectedAddressId();
            if (addressId <= 0)
            {
                error = "Seçilen müşteriye ait bir teslimat adresi seçin.";
                SetStatus(error, true);
                return false;
            }

            byte paymentType = (byte)(_rdoTransfer.Checked ? 2 : 1);
            string customerName = Convert.ToString(_cmbCustomer.SelectedItem);
            string addressText = Convert.ToString(_cmbAddress.SelectedItem);
            string paymentName = paymentType == 1 ? "💳 Kredi Kartı" : "🏦 Havale / EFT";
            decimal expectedTotal = CartTotal;

            StringBuilder json = new StringBuilder();
            json.Append("[");
            for (int i = 0; i < _cart.Count; i++)
            {
                if (i > 0) json.Append(",");
                json.Append("{\"itemId\":");
                json.Append(_cart[i].ItemId.ToString(CultureInfo.InvariantCulture));
                json.Append(",\"quantity\":");
                json.Append(_cart[i].Quantity.ToString(CultureInfo.InvariantCulture));
                json.Append("}");
            }
            json.Append("]");

            try
            {
                DataTable result = DbHelper.ExecuteDataTable(
                    "sp_MAGAZA_SatinAl",
                    DbHelper.Param("@USERID", customerId),
                    DbHelper.Param("@ADDRESSID", addressId),
                    DbHelper.Param("@PAYMENTTYPE", paymentType),
                    DbHelper.Param("@SepetJson", json.ToString()));

                if (result == null || result.Rows.Count == 0)
                {
                    error = "Satın alma prosedürü sonuç döndürmedi.";
                    SetStatus("❌ " + error, true);
                    return false;
                }

                DataRow r = result.Rows[0];
                int orderId = Convert.ToInt32(r["OrderID"], CultureInfo.InvariantCulture);
                int invoiceId = Convert.ToInt32(r["InvoiceID"], CultureInfo.InvariantCulture);
                string cargoFiche = Convert.ToString(r["CargoFicheNo"]);
                string approveCode = Convert.ToString(r["ApproveCode"]);
                decimal total = Convert.ToDecimal(r["TotalPrice"], CultureInfo.InvariantCulture);
                decimal net = Convert.ToDecimal(r["NetTotal"], CultureInfo.InvariantCulture);
                decimal vat = Convert.ToDecimal(r["VatAmount"], CultureInfo.InvariantCulture);
                int lineCount = Convert.ToInt32(r["LineCount"], CultureInfo.InvariantCulture);
                int totalQty = Convert.ToInt32(r["TotalQuantity"], CultureInfo.InvariantCulture);

                StringBuilder receipt = new StringBuilder();
                receipt.AppendLine("*** SATIN ALMA BAŞARILI - SİPARİŞ ÖZETİ ***");
                receipt.AppendLine("--------------------------------------------");
                receipt.AppendLine("Sipariş No   : #" + orderId + "      Fatura No : #" + invoiceId);
                receipt.AppendLine("Kargo Fişi   : " + cargoFiche + "   Onay Kodu : " + approveCode);
                receipt.AppendLine("Müşteri      : " + StripLeadingEmoji(customerName));
                receipt.AppendLine("Teslimat     : " + StripLeadingEmoji(addressText));
                receipt.AppendLine("Ödeme Tipi   : " + StripLeadingEmoji(paymentName) + "   Ürün : " + totalQty + " adet (" + lineCount + " çeşit)");
                receipt.AppendLine("Ara Toplam   : " + net.ToString("N2", Tr) + " ₺");
                receipt.AppendLine("KDV (%20)    : " + vat.ToString("N2", Tr) + " ₺");
                receipt.AppendLine("GENEL TOPLAM : " + total.ToString("N2", Tr) + " ₺");
                receipt.AppendLine("--------------------------------------------");
                receipt.AppendLine("Sepetteki ürünler: " + BuildCartSummaryText());
                receipt.AppendLine("Tarih: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm", Tr));
                _txtReceipt.Text = receipt.ToString();

                int purchasedQty = CartCount;
                _cart.Clear();
                LoadReferenceData();
                ReloadCatalog();
                RefreshCartView();
                SetStatus("🎉 Satın alma tamamlandı! Sipariş #" + orderId + " oluşturuldu, " + purchasedQty +
                          " ürünün stoğu düşüldü. Genel toplam: " + total.ToString("N2", Tr) + " ₺.", false);

                MessageBox.Show(this,
                    "Satın alma işleminiz başarıyla tamamlandı!\n\n" +
                    "Sipariş No : #" + orderId + "\n" +
                    "Fatura No  : #" + invoiceId + "\n" +
                    "Kargo Fişi : " + cargoFiche + "\n" +
                    "Toplam     : " + total.ToString("N2", Tr) + " ₺\n\n" +
                    "Detaylı makbuz sağ alttaki 'Son Fatura / Makbuz' alanında görüntüleniyor.",
                    "Satın Alma Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                SetStatus("❌ Satın alma başarısız: " + ex.Message, true);
                MessageBox.Show(this,
                    "Satın alma işlemi tamamlanamadı:\n\n" + ex.Message,
                    "Satın Alma Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }
        }

        private string BuildCartSummaryText()
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < _cart.Count; i++)
            {
                if (i > 0) sb.Append(", ");
                sb.Append(_cart[i].ItemName).Append(" x").Append(_cart[i].Quantity);
            }
            return sb.ToString();
        }

        private static string StripLeadingEmoji(string value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            int space = value.IndexOf(' ');
            return space >= 0 && space + 1 < value.Length ? value.Substring(space + 1).Trim() : value;
        }

        private void SetStatus(string message, bool error)
        {
            _lblStatus.Text = (error ? "❌ " : "✅ ") + message;
            _lblStatus.ForeColor = error ? Color.FromArgb(185, 28, 28) : Color.FromArgb(21, 128, 61);
        }
    }
}
