using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;
using CustomDB.Data;

namespace CustomDB.Forms
{
    public sealed partial class CrudForm
    {
        private sealed class ValidationException : Exception
        {
            public ValidationException(string message) : base(message)
            {
            }
        }

        /* ------------------------------ CRUD islemleri ------------------------------ */

        private void ExecuteCreate()
        {
            List<SqlParameter> parameters;
            try
            {
                parameters = BuildParameters(false);
            }
            catch (ValidationException ex)
            {
                Warn(ex.Message);
                return;
            }

            try
            {
                object result = DbHelper.ExecuteScalar(_def.CreateProc, parameters.ToArray());
                object newKey = result != null && result != DBNull.Value
                    ? result
                    : GetEditorValue(_def.Key, false);

                _selectedKey = null;
                _preferredKey = newKey;
                LoadData();
                LoadTriggerLogs();
                SetStatus(_def.TableName + " tablosuna yeni kayıt eklendi (" + _def.CreateProc + ").", false, true);
            }
            catch (Exception ex)
            {
                ShowDbError("Kayıt eklenemedi", ex);
            }
        }

        private void ExecuteUpdate()
        {
            if (_selectedKey == null)
            {
                Warn("Önce listeden güncellenecek kaydı seçin.");
                return;
            }

            List<SqlParameter> parameters;
            try
            {
                parameters = BuildParameters(true);
            }
            catch (ValidationException ex)
            {
                Warn(ex.Message);
                return;
            }

            object key = _selectedKey;
            try
            {
                DbHelper.ExecuteNonQuery(_def.UpdateProc, parameters.ToArray());
                _preferredKey = key;
                LoadData();
                LoadTriggerLogs();
                SetStatus(
                    _def.TableName + " kaydı güncellendi (" + _def.UpdateProc + ")." +
                    (_def.Trigger != null ? " Trigger logları yenilendi." : string.Empty),
                    false, true);
            }
            catch (Exception ex)
            {
                ShowDbError("Kayıt güncellenemedi", ex);
            }
        }

        private void ExecuteDelete()
        {
            if (_selectedKey == null)
            {
                Warn("Önce listeden silinecek kaydı seçin.");
                return;
            }

            string question = _def.TableName + " tablosundan " + _def.KeyColumn + " = " + FormatKey(_selectedKey) +
                              " olan kaydı silmek istiyor musunuz?";
            DialogResult answer = MessageBox.Show(
                this, question, "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.Yes) return;

            try
            {
                DbHelper.ExecuteNonQuery(_def.DeleteProc, DbHelper.Param(_def.Key.ParameterName, _selectedKey));
                _selectedKey = null;
                _preferredKey = null;
                LoadData();
                LoadTriggerLogs();
                SetStatus(_def.TableName + " kaydı silindi (" + _def.DeleteProc + ").", false, true);
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Number == 50001)
                {
                    string message = sqlEx.Message;
                    SetStatus("Silme engellendi (INSTEAD OF DELETE trigger): " + message, true, false);
                    MessageBox.Show(
                        this,
                        "Silme işlemi trigger tarafından engellendi:\n\n" + message,
                        "INSTEAD OF DELETE Trigger",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    ShowDbError("Kayıt silinemedi", sqlEx);
                }
            }
            catch (Exception ex)
            {
                ShowDbError("Kayıt silinemedi", ex);
            }
        }

        /* ------------------------------ Parametre / dogrulama ------------------------------ */

        private List<SqlParameter> BuildParameters(bool isUpdate)
        {
            List<SqlParameter> parameters = new List<SqlParameter>();
            if (isUpdate)
            {
                if (_selectedKey == null)
                {
                    throw new ValidationException("Önce listeden güncellenecek kaydı seçin.");
                }
                parameters.Add(DbHelper.Param(_def.Key.ParameterName, _selectedKey));
            }

            foreach (ColumnDefinition col in _def.EditableColumns)
            {
                if (col.IsKey)
                {
                    if (isUpdate) continue;
                    if (col.IsIdentity) continue;
                }

                object value = GetEditorValue(col, true);
                parameters.Add(DbHelper.Param(col.ParameterName, value));
            }
            return parameters;
        }

        private object GetEditorValue(ColumnDefinition col, bool validate)
        {
            Control editor = _editors[col.DbName];

            if (col.Kind == ColumnKind.Lookup)
            {
                object value = GetComboValue((ComboBox)editor);
                if (value == null)
                {
                    if (validate && !col.IsNullable)
                    {
                        throw new ValidationException(col.Label + " alanı için bir seçim yapmalısınız.");
                    }
                    return DBNull.Value;
                }
                return value;
            }

            if (col.Kind == ColumnKind.Integer)
            {
                decimal number = ((NumericUpDown)editor).Value;
                if (col.NumericMax <= 255m) return Convert.ToByte(number);
                if (col.NumericMax <= 32767m) return Convert.ToInt16(number);
                return Convert.ToInt32(number);
            }

            if (col.Kind == ColumnKind.Decimal)
            {
                return ((NumericUpDown)editor).Value;
            }

            if (col.Kind == ColumnKind.Float)
            {
                double number = Convert.ToDouble(((NumericUpDown)editor).Value);
                if (validate && _def.TableName == "ITEMS" && col.DbName == "UNITPRICE" && number <= 0)
                {
                    throw new ValidationException("Birim Fiyat sıfırdan büyük olmalıdır.");
                }
                return number;
            }

            if (col.Kind == ColumnKind.Date || col.Kind == ColumnKind.DateTime)
            {
                DateTimePicker picker = (DateTimePicker)editor;
                if (col.IsNullable && !picker.Checked) return DBNull.Value;
                return picker.Value;
            }

            if (col.Kind == ColumnKind.Bool)
            {
                return ((CheckBox)editor).Checked;
            }

            string text = ((TextBox)editor).Text.Trim();
            if (text.Length == 0)
            {
                if (col.IsNullable) return DBNull.Value;
                bool autoFilled = col.IsReadOnly && !string.IsNullOrEmpty(col.AutoFillFromColumn);
                if (validate && !autoFilled)
                {
                    throw new ValidationException(col.Label + " alanı boş olamaz.");
                }
            }
            if (validate && col.MaxLength > 0 && text.Length > col.MaxLength)
            {
                throw new ValidationException(col.Label + " alanı en fazla " + col.MaxLength + " karakter olabilir.");
            }
            return text;
        }
    }
}
