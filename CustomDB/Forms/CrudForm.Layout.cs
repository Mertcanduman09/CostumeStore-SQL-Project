using System;
using System.Drawing;
using System.Windows.Forms;
using CustomDB.Data;

namespace CustomDB.Forms
{
    public sealed partial class CrudForm
    {
        /* ------------------------------ Genel yerlesim ------------------------------ */

        private void BuildLayout()
        {
            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = FormBackColor,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));

            /* Baslik */
            Panel header = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = HeaderColor,
                Padding = new Padding(18, 8, 18, 8),
                Margin = new Padding(0)
            };
            Label title = new Label
            {
                Text = UiIcons.ForTable(_def.TableName) + "  " + _def.Title + "  (" + _def.TableName + ")",
                ForeColor = Color.White,
                Font = new Font("Segoe UI Emoji", 15F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(18, 7)
            };
            Label subtitle = new Label
            {
                Text = "🛠️ CRUD (Stored Procedure): 📖 Listele = " + _def.ReadProc + "  |  ➕ Ekle = " + _def.CreateProc +
                       "  |  ✏️ Güncelle = " + _def.UpdateProc + "  |  🗑️ Sil = " + _def.DeleteProc,
                ForeColor = Color.FromArgb(205, 222, 245),
                Font = new Font("Segoe UI Emoji", 8.25F),
                AutoSize = false,
                Location = new Point(21, 43),
                Size = new Size(1000, 18),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                AutoEllipsis = true
            };
            header.Controls.Add(title);
            header.Controls.Add(subtitle);
            root.Controls.Add(header, 0, 0);

            /* Icerik: sol alanlar, sag grid + butonlar + trigger paneli */
            TableLayoutPanel content = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(10),
                BackColor = FormBackColor,
                Margin = new Padding(0)
            };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 430F));
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            GroupBox grpFields = new GroupBox
            {
                Text = "📝 Kayıt Bilgileri",
                Dock = DockStyle.Fill,
                BackColor = PanelBackColor,
                Padding = new Padding(8),
                Margin = new Padding(0, 0, 10, 0)
            };
            Panel fieldsScroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = PanelBackColor
            };
            TableLayoutPanel fieldsLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2,
                RowCount = 0,
                Padding = new Padding(2),
                BackColor = PanelBackColor
            };
            fieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            fieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            foreach (ColumnDefinition col in _def.EditableColumns)
            {
                int row = fieldsLayout.RowCount;
                fieldsLayout.RowCount = row + 1;
                fieldsLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

                Label label = new Label
                {
                    Text = col.Label + ":",
                    TextAlign = ContentAlignment.MiddleRight,
                    AutoSize = false,
                    Dock = DockStyle.Fill,
                    Height = 28,
                    Margin = new Padding(3, 4, 6, 4),
                    ForeColor = Color.FromArgb(55, 65, 81)
                };
                Control editor = CreateEditor(col);
                editor.Margin = new Padding(3, 4, 3, 4);
                if (!(editor is CheckBox))
                {
                    editor.Dock = DockStyle.Fill;
                }

                fieldsLayout.Controls.Add(label, 0, row);
                fieldsLayout.Controls.Add(editor, 1, row);
                _editors[col.DbName] = editor;
            }
            fieldsScroll.Controls.Add(fieldsLayout);
            grpFields.Controls.Add(fieldsScroll);

            TableLayoutPanel right = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 0,
                BackColor = FormBackColor,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            right.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            /* CRUD butonlari */
            FlowLayoutPanel crudButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true,
                BackColor = FormBackColor,
                Margin = new Padding(0),
                Padding = new Padding(0, 0, 0, 4)
            };

            Button btnClear = MakeButton("🧹 Yeni / Temizle", Color.FromArgb(100, 116, 139), 158, 36);
            btnClear.Click += ClearButton_Click;
            Button btnAdd = MakeButton("➕ Ekle (Create)", Color.FromArgb(22, 130, 93), 158, 36);
            btnAdd.Click += AddButton_Click;
            Button btnUpdate = MakeButton("✏️ Güncelle (Update)", Color.FromArgb(37, 99, 235), 172, 36);
            btnUpdate.Click += UpdateButton_Click;
            Button btnDelete = MakeButton("🗑️ Sil (Delete)", Color.FromArgb(200, 50, 50), 146, 36);
            btnDelete.Click += DeleteButton_Click;
            Button btnRefresh = MakeButton("🔄 Listele / Yenile", Color.FromArgb(71, 85, 105), 168, 36);
            btnRefresh.Click += RefreshButton_Click;

            crudButtons.Controls.Add(btnClear);
            crudButtons.Controls.Add(btnAdd);
            crudButtons.Controls.Add(btnUpdate);
            crudButtons.Controls.Add(btnDelete);
            crudButtons.Controls.Add(btnRefresh);

            /* Kayit listesi */
            GroupBox grpGrid = new GroupBox
            {
                Text = "📊 Kayıt Listesi (DataGridView) - bir satıra tıklayınca alanlar dolar",
                Dock = DockStyle.Fill,
                BackColor = PanelBackColor,
                Padding = new Padding(8),
                Margin = new Padding(0)
            };
            TableLayoutPanel gridLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0)
            };
            gridLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            gridLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            gridLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Panel gridInfo = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) };
            _lblCount = new Label
            {
                Text = "📦 Kayıt sayısı: -",
                AutoSize = true,
                Location = new Point(0, 3),
                ForeColor = Color.FromArgb(55, 65, 81)
            };
            _lblMode = new Label
            {
                Text = "🆕 Yeni kayıt modu",
                AutoSize = true,
                Location = new Point(300, 3),
                ForeColor = AccentColor,
                Font = new Font("Segoe UI Emoji", 9F, FontStyle.Bold)
            };
            gridInfo.Controls.Add(_lblCount);
            gridInfo.Controls.Add(_lblMode);
            gridInfo.Resize += delegate { PositionModeLabel(); };

            _grid = CreateGrid(true);
            gridLayout.Controls.Add(gridInfo, 0, 0);
            gridLayout.Controls.Add(_grid, 0, 1);
            grpGrid.Controls.Add(gridLayout);

            AddRow(right, crudButtons, SizeType.AutoSize, 0F);
            AddRow(right, grpGrid, SizeType.Percent, 100F);
            if (_def.Trigger != null)
            {
                AddRow(right, BuildTriggerPanel(), SizeType.Absolute, 335F);
            }

            content.Controls.Add(grpFields, 0, 0);
            content.Controls.Add(right, 1, 0);
            root.Controls.Add(content, 0, 1);

            /* Durum cubugu */
            Panel footer = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(14, 0, 14, 0),
                Margin = new Padding(0)
            };
            _lblStatus = new Label
            {
                Text = "✅ Hazır.",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(71, 85, 105),
                AutoEllipsis = true
            };
            footer.Controls.Add(_lblStatus);
            root.Controls.Add(footer, 0, 2);

            Controls.Add(root);
        }

        private static void AddRow(TableLayoutPanel layout, Control control, SizeType sizeType, float height)
        {
            int row = layout.RowCount;
            layout.RowCount = row + 1;
            layout.RowStyles.Add(new RowStyle(sizeType, height));
            control.Dock = DockStyle.Fill;
            layout.Controls.Add(control, 0, row);
        }

        /* ------------------------------ Editor fabrikasi ------------------------------ */

        private Control CreateEditor(ColumnDefinition col)
        {
            if (col.Kind == ColumnKind.Lookup)
            {
                ComboBox combo = new ComboBox
                {
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    FormattingEnabled = true,
                    IntegralHeight = false,
                    MaxDropDownItems = 20,
                    Dock = DockStyle.Fill
                };
                combo.Tag = col;
                combo.SelectedIndexChanged += Lookup_SelectedIndexChanged;
                return combo;
            }

            if (col.Kind == ColumnKind.Integer || col.Kind == ColumnKind.Decimal || col.Kind == ColumnKind.Float)
            {
                NumericUpDown numeric = new NumericUpDown
                {
                    Minimum = col.NumericMin,
                    Maximum = col.NumericMax,
                    DecimalPlaces = col.DecimalPlaces,
                    ThousandsSeparator = false,
                    Dock = DockStyle.Fill,
                    TextAlign = HorizontalAlignment.Right
                };
                if ((col.IsKey && col.IsIdentity) || col.IsReadOnly)
                {
                    numeric.ReadOnly = true;
                    numeric.BackColor = ReadOnlyBackColor;
                    numeric.TabStop = false;
                }
                return numeric;
            }

            if (col.Kind == ColumnKind.Date || col.Kind == ColumnKind.DateTime)
            {
                return new DateTimePicker
                {
                    Dock = DockStyle.Fill,
                    Format = DateTimePickerFormat.Custom,
                    CustomFormat = col.Kind == ColumnKind.Date ? "dd.MM.yyyy" : "dd.MM.yyyy HH:mm:ss",
                    ShowCheckBox = col.IsNullable,
                    Checked = true
                };
            }

            if (col.Kind == ColumnKind.Bool)
            {
                return new CheckBox
                {
                    Text = "✔️ Evet / True",
                    Font = new Font("Segoe UI Emoji", 9F),
                    AutoSize = true,
                    Checked = false,
                    Margin = new Padding(3, 6, 3, 4)
                };
            }

            TextBox textBox = new TextBox
            {
                Dock = DockStyle.Fill,
                MaxLength = col.MaxLength > 0 && col.MaxLength <= 32767 ? col.MaxLength : 32767
            };
            if (col.IsKey || col.IsReadOnly)
            {
                textBox.ReadOnly = true;
                textBox.BackColor = ReadOnlyBackColor;
                textBox.TabStop = false;
            }
            return textBox;
        }

        private DataGridView CreateGrid(bool interactive)
        {
            DataGridView grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 32,
                EnableHeadersVisualStyles = false,
                GridColor = Color.FromArgb(226, 232, 240),
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                Margin = new Padding(0)
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 58, 95);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(191, 219, 254);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            grid.RowTemplate.Height = 26;

            if (interactive)
            {
                grid.SelectionChanged += Grid_SelectionChanged;
                grid.CurrentCellChanged += Grid_SelectionChanged;
            }
            return grid;
        }

        private static void StyleGrid(DataGridView grid, TableDefinition definition)
        {
            if (grid == null) return;
            foreach (DataGridViewColumn column in grid.Columns)
            {
                if (definition != null)
                {
                    column.HeaderText = definition.GetLabel(column.DataPropertyName);
                }
                column.ReadOnly = true;
                column.SortMode = DataGridViewColumnSortMode.Automatic;
            }
        }

        /* ------------------------------ Kucuk yardimcilar ------------------------------ */

        private static Button MakeButton(string text, Color backColor, int width, int height)
        {
            Button button = new Button
            {
                Text = text,
                Size = new Size(width, height),
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Emoji", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 8, 4),
                UseVisualStyleBackColor = false
            };
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(backColor);
            button.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(backColor);
            return button;
        }

        private static FlowLayoutPanel MakeFlowPanel()
        {
            return new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true,
                BackColor = Color.Transparent,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
        }

        private static Label MakeFieldLabel(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Margin = new Padding(0, 7, 4, 0),
                ForeColor = Color.FromArgb(80, 50, 10),
                Font = new Font("Segoe UI Emoji", 9F, FontStyle.Bold)
            };
        }

        private static TabPage MakeTab(string title, Control content)
        {
            TabPage page = new TabPage(title)
            {
                BackColor = Color.White,
                Padding = new Padding(3)
            };
            content.Dock = DockStyle.Fill;
            page.Controls.Add(content);
            return page;
        }

        private void SetMode(string text)
        {
            if (_lblMode == null) return;
            _lblMode.Text = text;
            PositionModeLabel();
        }

        private void PositionModeLabel()
        {
            if (_lblMode == null || _lblMode.Parent == null) return;
            _lblMode.Left = Math.Max(0, _lblMode.Parent.ClientSize.Width - _lblMode.Width);
        }

        private void SetKeyEditorReadOnly(bool hasSelectedRecord)
        {
            ColumnDefinition key = _def.Key;
            if (key.IsIdentity) return;

            Control editor;
            if (!_editors.TryGetValue(key.DbName, out editor)) return;

            NumericUpDown numeric = editor as NumericUpDown;
            if (numeric != null)
            {
                numeric.ReadOnly = hasSelectedRecord;
                numeric.TabStop = !hasSelectedRecord;
                return;
            }
            TextBox textBox = editor as TextBox;
            if (textBox != null)
            {
                textBox.ReadOnly = hasSelectedRecord;
                textBox.TabStop = !hasSelectedRecord;
            }
        }
    }
}
