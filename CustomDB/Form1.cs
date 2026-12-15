using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using CustomDB.Data;
using CustomDB.Forms;

namespace CustomDB
{
    public partial class Form1 : Form
    {
        private readonly List<Label> _sectionLabels = new List<Label>();

        public Form1()
        {
            InitializeComponent();
            BuildTableButtons();
            tablesFlowPanel.Resize += delegate { ResizeSectionLabels(); };
            Shown += delegate { CheckConnection(); };
        }

        /// <summary>
        /// CostumeStoreDB'deki her tablo icin bir buton olusturur. Butona tiklaninca
        /// o tabloya bagli yeni bir CRUD formu (CrudForm) acilir.
        /// </summary>
        private void BuildTableButtons()
        {
            tablesFlowPanel.SuspendLayout();
            tablesFlowPanel.Controls.Clear();
            _sectionLabels.Clear();

            Label intro = new Label
            {
                Text = "Bir tablonun CRUD formunu açmak için aşağıdaki butonlardan birine tıklayın. Açılan formda Ekle / Güncelle / Sil / Listele işlemleri stored procedure'ler ile yapılır.",
                AutoSize = false,
                Height = 26,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(51, 65, 85),
                Margin = new Padding(0, 0, 0, 4),
                TextAlign = ContentAlignment.MiddleLeft
            };
            tablesFlowPanel.Controls.Add(intro);
            _sectionLabels.Add(intro);

            AddSectionHeader("MAĞAZA TABLOLARI");
            foreach (TableDefinition definition in DatabaseCatalog.All)
            {
                if (!definition.TableName.EndsWith("_LOG", StringComparison.OrdinalIgnoreCase))
                {
                    tablesFlowPanel.Controls.Add(CreateTableButton(definition));
                }
            }

            AddSectionHeader("TRIGGER LOG TABLOLARI");
            foreach (TableDefinition definition in DatabaseCatalog.All)
            {
                if (definition.TableName.EndsWith("_LOG", StringComparison.OrdinalIgnoreCase))
                {
                    tablesFlowPanel.Controls.Add(CreateTableButton(definition));
                }
            }

            ResizeSectionLabels();
            tablesFlowPanel.ResumeLayout(true);
        }

        private void AddSectionHeader(string text)
        {
            Label label = new Label
            {
                Text = text,
                AutoSize = false,
                Height = 30,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 95),
                Margin = new Padding(0, 10, 0, 6),
                TextAlign = ContentAlignment.BottomLeft
            };
            _sectionLabels.Add(label);
            tablesFlowPanel.Controls.Add(label);
        }

        private void ResizeSectionLabels()
        {
            int width = Math.Max(240, tablesFlowPanel.ClientSize.Width - 66);
            foreach (Label label in _sectionLabels)
            {
                label.Width = width;
            }
        }

        private Button CreateTableButton(TableDefinition definition)
        {
            Button button = new Button
            {
                Name = "btn_" + definition.TableName,
                Text = definition.TableName + Environment.NewLine + definition.Title,
                Tag = definition,
                Size = new Size(240, 68),
                Margin = new Padding(0, 0, 12, 12),
                FlatStyle = FlatStyle.Flat,
                BackColor = ButtonBackColor(definition),
                ForeColor = Color.FromArgb(15, 23, 42),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            button.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(219, 234, 254);
            button.Click += TableButton_Click;
            return button;
        }

        private static Color ButtonBackColor(TableDefinition definition)
        {
            if (definition.Trigger != null)
            {
                return Color.FromArgb(255, 247, 214); // trigger'li tablolar (ITEMS, SUPPLIERS)
            }
            if (definition.TableName.EndsWith("_LOG", StringComparison.OrdinalIgnoreCase))
            {
                return Color.FromArgb(237, 233, 254); // trigger log tablolari
            }
            return Color.White;
        }

        private void TableButton_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            TableDefinition definition = button != null ? button.Tag as TableDefinition : null;
            if (definition == null) return;

            CrudForm form = new CrudForm(definition);
            form.Show(this);
        }

        private void CheckConnection()
        {
            try
            {
                string info = DbHelper.GetConnectionInfo();
                footerLabel.ForeColor = Color.FromArgb(21, 128, 61);
                footerLabel.Text = "Bağlantı: BAĞLI  •  " + info +
                                   "     |     CRUD işlemleri Stored Procedure ile yapılır.     |     Sarı: Trigger'lı tablolar   •   Mor: Trigger log tabloları";
            }
            catch (Exception ex)
            {
                footerLabel.ForeColor = Color.FromArgb(185, 28, 28);
                footerLabel.Text = "Bağlantı hatası: " + ex.Message;
            }
        }
    }
}
