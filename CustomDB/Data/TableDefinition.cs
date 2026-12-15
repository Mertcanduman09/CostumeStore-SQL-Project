using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace CustomDB.Data
{
    public enum ColumnKind
    {
        Text,
        Integer,
        Decimal,
        Float,
        Date,
        DateTime,
        Bool,
        Lookup
    }

    public enum TriggerUiKind
    {
        None,
        Items,
        Suppliers
    }

    /// <summary>ComboBox icinde gosterilecek tek bir anahtar/deger cifti.</summary>
    public sealed class LookupItem
    {
        public object Value { get; private set; }
        public string Display { get; private set; }

        public LookupItem(object value, string display)
        {
            Value = value;
            Display = display;
        }

        public override string ToString()
        {
            return Display;
        }
    }

    /// <summary>Foreign key kolonlari icin ComboBox verisini saglayan stored procedure tanimi.</summary>
    public sealed class LookupDefinition
    {
        public string ProcedureName;
        public string ValueMember;
        public string[] DisplayColumns;
        public string DisplayFormat;
        /// <summary>Bu lookup baska bir kolona bagliysa (ornek: DISTRICTS -> TOWNID) o kolonun adi.</summary>
        public string ParentColumn;
        /// <summary>Bagli lookup procedure'une gonderilen parametre adi (ornek: @TOWNID).</summary>
        public string ParentParameter;

        public bool IsDependent
        {
            get { return !string.IsNullOrEmpty(ParentColumn); }
        }

        public string FormatRow(DataRow row)
        {
            object[] values = new object[DisplayColumns.Length];
            for (int i = 0; i < DisplayColumns.Length; i++)
            {
                object value = row[DisplayColumns[i]];
                values[i] = value == DBNull.Value ? null : value;
            }

            string format = DisplayFormat;
            if (string.IsNullOrEmpty(format))
            {
                format = string.Join(" - ", DisplayColumns.Select((c, i) => "{" + i + "}"));
            }
            return string.Format(CultureInfo.CurrentCulture, format, values);
        }
    }

    public sealed class ColumnDefinition
    {
        public string DbName;
        public string Label;
        public ColumnKind Kind;
        public bool IsKey;
        public bool IsIdentity;
        public bool IsComputed;
        public bool IsReadOnly;
        public bool IsNullable = true;
        public int MaxLength;
        public decimal NumericMin;
        public decimal NumericMax = 999999999999M;
        public int DecimalPlaces;
        public string DefaultValue;
        public LookupDefinition Lookup;
        /// <summary>Bu kolon baska bir ComboBox kolonundan otomatik doldurulacaksa o kolonun adi.</summary>
        public string AutoFillFromColumn;

        public string ParameterName
        {
            get { return "@" + DbName; }
        }
    }

    public sealed class TriggerDefinition
    {
        public TriggerUiKind Kind;
        public string InfoText;
        /// <summary>ITEMS.Fiyat / ITEMS.Ad / SUPPLIERS.Ad ozel guncelleme procedure'u.</summary>
        public string PriceUpdateProc;
        public string NameUpdateProc;
        public string SupplierNameUpdateProc;
        public string PriceLogProc;
        public string NameLogProc;
        public string SupplierLogProc;
        public string LogTableName;
    }

    public sealed class TableDefinition
    {
        public string TableName;
        public string Title;
        public string ReadProc;
        public string CreateProc;
        public string UpdateProc;
        public string DeleteProc;
        public readonly List<ColumnDefinition> Columns = new List<ColumnDefinition>();
        public readonly Dictionary<string, string> ExtraColumnLabels =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        public TriggerDefinition Trigger;

        public ColumnDefinition Key
        {
            get { return Columns.First(c => c.IsKey); }
        }

        public string KeyColumn
        {
            get { return Key.DbName; }
        }

        public IEnumerable<ColumnDefinition> EditableColumns
        {
            get { return Columns.Where(c => !c.IsComputed); }
        }

        public string GetLabel(string columnName)
        {
            string label;
            if (ExtraColumnLabels.TryGetValue(columnName, out label))
            {
                return label;
            }

            ColumnDefinition column = Columns.FirstOrDefault(
                c => string.Equals(c.DbName, columnName, StringComparison.OrdinalIgnoreCase));
            return column != null ? column.Label : columnName;
        }
    }
}
