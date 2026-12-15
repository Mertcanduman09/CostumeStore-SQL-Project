using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace CustomDB.Data
{
    /// <summary>
    /// CostumeStoreDB icin ortak veritabani erisim katmani.
    /// Butun CRUD islemleri Stored Procedure cagrilarak yapilir.
    /// </summary>
    public static class DbHelper
    {
        private const string DefaultConnectionString =
            "Data Source=localhost;Initial Catalog=CostumeStoreDB;Integrated Security=True;TrustServerCertificate=True;";

        private static string _connectionString;

        public static string ConnectionString
        {
            get
            {
                if (string.IsNullOrEmpty(_connectionString))
                {
                    ConnectionStringSettings setting = ConfigurationManager.ConnectionStrings["CostumeStoreDB"];
                    _connectionString = setting != null && !string.IsNullOrWhiteSpace(setting.ConnectionString)
                        ? setting.ConnectionString
                        : DefaultConnectionString;
                }
                return _connectionString;
            }
            set { _connectionString = value; }
        }

        public static DataTable ExecuteDataTable(string procedureName, params SqlParameter[] parameters)
        {
            DataTable table = new DataTable();
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand(procedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 60;
                AddParameters(command, parameters);

                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    connection.Open();
                    adapter.Fill(table);
                }
            }
            return table;
        }

        public static int ExecuteNonQuery(string procedureName, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand(procedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 60;
                AddParameters(command, parameters);
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(string procedureName, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand(procedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 60;
                AddParameters(command, parameters);
                connection.Open();
                return command.ExecuteScalar();
            }
        }

        /// <summary>Baglanti bilgisini (sunucu / veritabani) dondurur; baglanti yoksa exception firlatir.</summary>
        public static string GetConnectionInfo()
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(
                    "SELECT CAST(@@SERVERNAME AS nvarchar(128)) + N'  /  ' + DB_NAME()", connection))
                {
                    return Convert.ToString(command.ExecuteScalar());
                }
            }
        }

        public static SqlParameter Param(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        /// <summary>
        /// Stored procedure parametre adlari SQL tarafinda farkli buyuk/kucuk harfle tanimlanmis olabilir
        /// (ornek: @UnitPrice, @YeniFiyat). SqlClient parametreleri ada gore birebir eslestirdigi icin
        /// gonderilen parametre adlarini procedure'un gercek parametre adlarina ceviririz.
        /// </summary>
        private static readonly object SyncRoot = new object();
        private static readonly Dictionary<string, Dictionary<string, string>> ParameterNameCache =
            new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);

        private static void AddParameters(SqlCommand command, SqlParameter[] parameters)
        {
            if (parameters == null || parameters.Length == 0) return;

            Dictionary<string, string> nameMap = GetParameterNameMap(command.CommandText);
            foreach (SqlParameter parameter in parameters)
            {
                if (parameter == null) continue;
                string actualName;
                if (nameMap != null && nameMap.TryGetValue(NormalizeParameterName(parameter.ParameterName), out actualName))
                {
                    parameter.ParameterName = actualName;
                }
                command.Parameters.Add(parameter);
            }
        }

        private static string NormalizeParameterName(string name)
        {
            if (name == null) return string.Empty;
            return name.Trim().TrimStart('@').ToLowerInvariant();
        }

        private static Dictionary<string, string> GetParameterNameMap(string procedureName)
        {
            if (string.IsNullOrWhiteSpace(procedureName)) return null;

            lock (SyncRoot)
            {
                Dictionary<string, string> cached;
                if (ParameterNameCache.TryGetValue(procedureName, out cached))
                {
                    return cached;
                }
            }

            Dictionary<string, string> map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand(
                    "SELECT p.name FROM sys.parameters AS p " +
                    "WHERE p.object_id = OBJECT_ID(@procName) AND p.parameter_id > 0", connection))
                {
                    command.Parameters.AddWithValue("@procName", procedureName);
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string actualName = reader.GetString(0);
                            string key = NormalizeParameterName(actualName);
                            if (!map.ContainsKey(key))
                            {
                                map[key] = actualName;
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Metadata alinamazsa (ornek: gecici baglanti sorunu) asil cagri kendi hatasini uretsin.
                return null;
            }

            lock (SyncRoot)
            {
                ParameterNameCache[procedureName] = map;
            }
            return map;
        }
    }
}
