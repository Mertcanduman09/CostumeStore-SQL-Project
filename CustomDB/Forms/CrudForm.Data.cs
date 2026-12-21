using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using CustomDB.Data;

namespace CustomDB.Forms
{
    public sealed partial class CrudForm
    {
        /* ------------------------------ Lookup islemleri ------------------------------ */

        private void LoadStaticLookups()
        {
            bool previousSuppress = _suppressEvents;
            _suppressEvents = true;
            try
            {
                foreach (ColumnDefinition col in _def.Columns)
                {
                    if (col.Kind != ColumnKind.Lookup || col.Lookup.IsDependent) continue;
                    bool isParent = IsParentOfDependent(col.DbName);
                    LoadLookupItems(col, null, !isParent);
                }
            }
            finally
            {
                _suppressEvents = previousSuppress;
            }
        }

        private bool IsParentOfDependent(string columnName)
        {
            foreach (ColumnDefinition col in _def.Columns)
            {
                if (col.Kind == ColumnKind.Lookup && col.Lookup.IsDependent &&
                    string.Equals(col.Lookup.ParentColumn, columnName, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        private void LoadLookupItems(ColumnDefinition col, object parentValue, bool preserveSelection)
        {
            Control editor;
            if (!_editors.TryGetValue(col.DbName, out editor)) return;
            ComboBox combo = editor as ComboBox;
            if (combo == null) return;

            bool previousSuppress = _suppressEvents;
            _suppressEvents = true;
            try
            {
                object previous = preserveSelection ? GetComboValue(combo) : null;
                List<LookupItem> items = new List<LookupItem>();
                if (col.IsNullable)
                {
                    items.Add(new LookupItem(null, "(Seçiniz)"));
                }

                bool canLoad = !col.Lookup.IsDependent || (parentValue != null && parentValue != DBNull.Value);
                if (canLoad)
                {
                    DataTable data = col.Lookup.IsDependent
                        ? DbHelper.ExecuteDataTable(col.Lookup.ProcedureName,
                            DbHelper.Param(col.Lookup.ParentParameter, parentValue))
                        : DbHelper.ExecuteDataTable(col.Lookup.ProcedureName);

                    foreach (DataRow row in data.Rows)
                    {
                        object value = row[col.Lookup.ValueMember];
                        if (value == DBNull.Value) continue;
                        items.Add(new LookupItem(value, col.Lookup.FormatRow(row)));
                    }
                }

                combo.BeginUpdate();
                try
                {
                    combo.Items.Clear();
                    combo.Items.AddRange(items.ToArray());
                    combo.SelectedIndex = (col.IsNullable && combo.Items.Count > 0) ? 0 : -1;
                    if (preserveSelection && previous != null)
                    {
                        SelectComboValue(combo, previous);
                    }
                }
                finally
                {
                    combo.EndUpdate();
                }

                int maxWidth = 0;
                foreach (LookupItem item in items)
                {
                    int width = TextRenderer.MeasureText(item.Display, combo.Font).Width;
                    if (width > maxWidth) maxWidth = width;
                }
                combo.DropDownWidth = Math.Min(Math.Max(maxWidth + 28, 180), 780);
            }
            finally
            {
                _suppressEvents = previousSuppress;
            }
        }

        private void Lookup_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            ComboBox combo = sender as ComboBox;
            if (combo == null) return;
            ColumnDefinition col = combo.Tag as ColumnDefinition;
            if (col == null) return;

            object selectedValue = GetComboValue(combo);

            // Bu kolona bagli alt lookup'lari yenile (ornek: TOWNID -> DISTRICTID)
            foreach (ColumnDefinition dependent in _def.Columns)
            {
                if (dependent.Kind == ColumnKind.Lookup && dependent.Lookup.IsDependent &&
                    string.Equals(dependent.Lookup.ParentColumn, col.DbName, StringComparison.OrdinalIgnoreCase))
                {
                    LoadLookupItems(dependent, selectedValue, false);
                }
            }

            // Bu kolondan otomatik doldurulacak alanlar (ornek: SUPPLIERID -> BRAND)
            foreach (ColumnDefinition auto in _def.Columns)
            {
                if (string.IsNullOrEmpty(auto.AutoFillFromColumn) ||
                    !string.Equals(auto.AutoFillFromColumn, col.DbName, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                Control target;
                if (_editors.TryGetValue(auto.DbName, out target))
                {
                    TextBox textBox = target as TextBox;
                    if (textBox != null)
                    {
                        textBox.Text = selectedValue == null ? string.Empty : combo.Text;
                    }
                }
            }
        }

        private static object GetComboValue(ComboBox combo)
        {
            LookupItem item = combo.SelectedItem as LookupItem;
            return item == null ? null : item.Value;
        }

        private static void SelectComboValue(ComboBox combo, object value)
        {
            if (value == null || value == DBNull.Value)
            {
                if (combo.Items.Count > 0 && ((LookupItem)combo.Items[0]).Value == null)
                {
                    combo.SelectedIndex = 0;
                }
                else
                {
                    combo.SelectedIndex = -1;
                }
                return;
            }

            for (int i = 0; i < combo.Items.Count; i++)
            {
                LookupItem item = (LookupItem)combo.Items[i];
                if (item.Value != null && KeysEqual(item.Value, value))
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
            combo.SelectedIndex = -1;
        }

        private static bool KeysEqual(object a, object b)
        {
            if (a == null || a == DBNull.Value) return b == null || b == DBNull.Value;
            if (b == null || b == DBNull.Value) return false;
            try
            {
                return Convert.ToDecimal(a, CultureInfo.InvariantCulture) ==
                       Convert.ToDecimal(b, CultureInfo.InvariantCulture);
            }
            catch (Exception)
            {
                return string.Equals(Convert.ToString(a), Convert.ToString(b), StringComparison.OrdinalIgnoreCase);
            }
        }

        /* ------------------------------ Veri yukleme ------------------------------ */

        private void LoadData()
        {
            try
            {
                object targetKey = _preferredKey ?? _selectedKey;
                _preferredKey = null;

                _loadingRecord = true;
                _grid.DataSource = null;
                DataTable table = DbHelper.ExecuteDataTable(_def.ReadProc);
                _currentTable = table;
                _grid.DataSource = table;
                StyleGrid(_grid, _def);
                _lblCount.Text = "📦 Kayıt sayısı: " + table.Rows.Count.ToString(CultureInfo.CurrentCulture);
                LoadStaticLookups();

                _selectedKey = null;
                _grid.ClearSelection();
                _grid.CurrentCell = null;

                if (table.Rows.Count > 0)
                {
                    int rowIndex = FindRowIndexByKey(table, _def.KeyColumn, targetKey);
                    if (rowIndex < 0) rowIndex = 0;
                    DataGridViewRow row = _grid.Rows[rowIndex];
                    _grid.CurrentCell = row.Cells[0];
                    row.Selected = true;
                    LoadRecordFromRow(row);
                    _loadingRecord = false;
                }
                else
                {
                    _loadingRecord = false;
                    ResetEditorsForNew();
                    SetStatus("Tabloda kayıt yok. 'Ekle' ile yeni kayıt oluşturabilirsiniz.", false, false);
                }
            }
            catch (Exception ex)
            {
                _loadingRecord = false;
                ShowDbError("Kayıtlar listelenemedi", ex);
            }
        }

        private void Grid_SelectionChanged(object sender, EventArgs e)
        {
            if (_loadingRecord || _suppressEvents) return;
            DataGridViewRow row = _grid.CurrentRow;
            if (row == null || row.Index < 0) return;
            object rowKey = row.Cells[_def.KeyColumn].Value;
            if (_selectedKey != null && KeysEqual(_selectedKey, rowKey)) return;
            LoadRecordFromRow(row);
        }

        private void LoadRecordFromRow(DataGridViewRow row)
        {
            if (row == null || row.DataGridView == null) return;

            bool previousLoading = _loadingRecord;
            _loadingRecord = true;
            try
            {
                object keyValue = row.Cells[_def.KeyColumn].Value;
                _selectedKey = keyValue;

                foreach (ColumnDefinition col in _def.EditableColumns)
                {
                    if (!_editors.ContainsKey(col.DbName)) continue;
                    // ADDRESS gibi tablolarda once TOWNID sonra DISTRICTID gelir; boylece bagli
                    // ComboBox once dolar, sonra degeri secilir.
                    object value = row.Cells[col.DbName].Value;
                    SetEditorValue(col, value);
                }

                SetKeyEditorReadOnly(true);
                SetMode("🎯 Seçili kayıt: " + _def.KeyColumn + " = " + FormatKey(keyValue));
                PrefillTriggerInputs(row);
            }
            finally
            {
                _loadingRecord = previousLoading;
            }
        }

        private static int FindRowIndexByKey(DataTable table, string keyColumn, object key)
        {
            if (key == null || key == DBNull.Value) return -1;
            for (int i = 0; i < table.Rows.Count; i++)
            {
                if (KeysEqual(table.Rows[i][keyColumn], key)) return i;
            }
            return -1;
        }

        /* ------------------------------ Editor degerleri ------------------------------ */

        private void SetEditorValue(ColumnDefinition col, object value)
        {
            Control editor;
            if (!_editors.TryGetValue(col.DbName, out editor)) return;
            bool isNull = value == null || value == DBNull.Value;

            if (col.Kind == ColumnKind.Lookup)
            {
                ComboBox combo = (ComboBox)editor;
                SelectComboValue(combo, isNull ? null : value);
                return;
            }

            if (col.Kind == ColumnKind.Integer || col.Kind == ColumnKind.Decimal || col.Kind == ColumnKind.Float)
            {
                NumericUpDown numeric = (NumericUpDown)editor;
                if (isNull)
                {
                    numeric.Value = Clamp(0m, numeric.Minimum, numeric.Maximum);
                }
                else
                {
                    decimal number = Convert.ToDecimal(value, CultureInfo.InvariantCulture);
                    numeric.Value = Clamp(number, numeric.Minimum, numeric.Maximum);
                }
                return;
            }

            if (col.Kind == ColumnKind.Date || col.Kind == ColumnKind.DateTime)
            {
                DateTimePicker picker = (DateTimePicker)editor;
                if (isNull)
                {
                    picker.Value = DateTime.Today;
                    picker.Checked = false;
                }
                else
                {
                    picker.Value = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
                    picker.Checked = true;
                }
                return;
            }

            if (col.Kind == ColumnKind.Bool)
            {
                ((CheckBox)editor).Checked = !isNull && Convert.ToBoolean(value, CultureInfo.InvariantCulture);
                return;
            }

            ((TextBox)editor).Text = isNull ? string.Empty : Convert.ToString(value, CultureInfo.InvariantCulture);
        }

        private void ResetEditorsForNew()
        {
            bool previousSuppress = _suppressEvents;
            bool previousLoading = _loadingRecord;
            _suppressEvents = true;
            _loadingRecord = true;
            try
            {
                _selectedKey = null;
                _grid.ClearSelection();
                _grid.CurrentCell = null;

                foreach (ColumnDefinition col in _def.EditableColumns)
                {
                    Control editor;
                    if (!_editors.TryGetValue(col.DbName, out editor)) continue;

                    if (col.IsKey)
                    {
                        if (col.IsIdentity)
                        {
                            TextBox keyBox = editor as TextBox;
                            if (keyBox != null) keyBox.Text = string.Empty;
                        }
                        else
                        {
                            // Identity olmayan anahtar (TOWNS.ID): yeni kayit icin sonraki ID'yi oner
                            decimal next = 1m;
                            if (_currentTable != null)
                            {
                                foreach (DataRow row in _currentTable.Rows)
                                {
                                    if (row[col.DbName] == DBNull.Value) continue;
                                    decimal current = Convert.ToDecimal(row[col.DbName], CultureInfo.InvariantCulture);
                                    if (current >= next) next = current + 1m;
                                }
                            }
                            NumericUpDown keyNumeric = (NumericUpDown)editor;
                            keyNumeric.Value = Clamp(next, keyNumeric.Minimum, keyNumeric.Maximum);
                        }
                        continue;
                    }

                    if (col.Kind == ColumnKind.Lookup)
                    {
                        ComboBox combo = (ComboBox)editor;
                        if (col.Lookup.IsDependent)
                        {
                            LoadLookupItems(col, null, false);
                        }
                        else
                        {
                            combo.SelectedIndex = (col.IsNullable && combo.Items.Count > 0) ? 0 : -1;
                        }
                        continue;
                    }

                    if (col.Kind == ColumnKind.Integer || col.Kind == ColumnKind.Decimal || col.Kind == ColumnKind.Float)
                    {
                        NumericUpDown numeric = (NumericUpDown)editor;
                        decimal defaultValue;
                        if (!string.IsNullOrEmpty(col.DefaultValue) &&
                            decimal.TryParse(col.DefaultValue, NumberStyles.Any, CultureInfo.InvariantCulture, out defaultValue))
                        {
                            numeric.Value = Clamp(defaultValue, numeric.Minimum, numeric.Maximum);
                        }
                        else
                        {
                            numeric.Value = Clamp(0m, numeric.Minimum, numeric.Maximum);
                        }
                        continue;
                    }

                    if (col.Kind == ColumnKind.Date || col.Kind == ColumnKind.DateTime)
                    {
                        DateTimePicker picker = (DateTimePicker)editor;
                        picker.Value = col.Kind == ColumnKind.Date ? DateTime.Today : DateTime.Now;
                        picker.Checked = true;
                        continue;
                    }

                    if (col.Kind == ColumnKind.Bool)
                    {
                        ((CheckBox)editor).Checked = false;
                        continue;
                    }

                    TextBox textBox = (TextBox)editor;
                    textBox.Text = col.IsReadOnly ? string.Empty : (col.DefaultValue ?? string.Empty);
                }

                SetKeyEditorReadOnly(false);
                SetMode("🆕 Yeni kayıt modu");
            }
            finally
            {
                _loadingRecord = previousLoading;
                _suppressEvents = previousSuppress;
            }
        }

        private static decimal Clamp(decimal value, decimal min, decimal max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        private static string FormatKey(object keyValue)
        {
            return keyValue == null || keyValue == DBNull.Value
                ? "(yok)"
                : Convert.ToString(keyValue, CultureInfo.InvariantCulture);
        }
    }
}
