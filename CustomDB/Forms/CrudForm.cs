using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using CustomDB.Data;

namespace CustomDB.Forms
{
    /// <summary>
    /// Bir tablo icin Listele / Ekle / Guncelle / Sil islemlerini stored procedure'lerle yapan
    /// genel CRUD formu. Trigger'li tablolarda (ITEMS, SUPPLIERS) ekstra trigger butonlari,
    /// alanlari ve log DataGridView'leri otomatik olarak eklenir.
    /// </summary>
    public sealed partial class CrudForm : Form
    {
        private static readonly Color HeaderColor = Color.FromArgb(24, 48, 88);
        private static readonly Color AccentColor = Color.FromArgb(33, 97, 160);
        private static readonly Color FormBackColor = Color.FromArgb(244, 246, 250);
        private static readonly Color PanelBackColor = Color.White;
        private static readonly Color ReadOnlyBackColor = Color.FromArgb(236, 240, 245);

        private readonly TableDefinition _def;
        private readonly Dictionary<string, Control> _editors =
            new Dictionary<string, Control>(StringComparer.OrdinalIgnoreCase);

        private DataGridView _grid;
        private Label _lblStatus;
        private Label _lblCount;
        private Label _lblMode;

        private DataTable _currentTable;
        private object _selectedKey;
        private object _preferredKey;
        private bool _loadingRecord;
        private bool _suppressEvents;

        // Trigger kontrolleri (yalnizca trigger'li tablolarda olusturulur)
        private TabControl _logTabs;
        private DataGridView _dgvPriceLog;
        private DataGridView _dgvNameLog;
        private DataGridView _dgvSupplierLog;
        private DataGridView _dgvSupplierLogOnly;
        private TextBox _txtTriggerName;
        private TextBox _txtTriggerSupplierName;
        private NumericUpDown _numTriggerPrice;

        public CrudForm(TableDefinition definition)
        {
            if (definition == null) throw new ArgumentNullException("definition");
            _def = definition;

            Font = new Font("Segoe UI Emoji", 9.5F);
            Text = UiIcons.ForTable(_def.TableName) + "  " + _def.Title + "  -  " + _def.TableName + "  (CRUD + Stored Procedure)";
            ClientSize = new Size(1420, 880);
            MinimumSize = new Size(1120, 720);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = FormBackColor;

            BuildLayout();
            LoadTriggerLogs();
            LoadData();
        }

        /* --------------------------- CRUD butonlari --------------------------- */

        private void ClearButton_Click(object sender, EventArgs e)
        {
            ResetEditorsForNew();
            SetStatus("Yeni kayıt modu: alanları doldurup 'Ekle' butonuna basın.", false, false);
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            ExecuteCreate();
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            ExecuteUpdate();
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            ExecuteDelete();
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            _preferredKey = _selectedKey;
            LoadData();
            LoadTriggerLogs();
            SetStatus("Liste ve (varsa) trigger logları yenilendi.", false, false);
        }

        /* ------------------------------ Mesajlar ------------------------------ */

        private void SetStatus(string message, bool error, bool success)
        {
            if (_lblStatus == null) return;
            _lblStatus.Text = (error ? "❌ " : (success ? "✅ " : "ℹ️ ")) + message;
            _lblStatus.ForeColor = error
                ? Color.FromArgb(185, 28, 28)
                : (success ? Color.FromArgb(21, 128, 61) : Color.FromArgb(71, 85, 105));
        }

        private void Warn(string message)
        {
            SetStatus(message, true, false);
            MessageBox.Show(this, message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ShowDbError(string title, Exception ex)
        {
            string message = ex is SqlException ? ex.Message : ex.Message;
            SetStatus(title + ": " + message, true, false);
            MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
