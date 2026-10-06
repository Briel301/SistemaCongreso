using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Concurrent;

namespace CongressSystem.Services
{
    public class DbMetadataService
    {
        private readonly string _connectionString;
        private readonly ConcurrentDictionary<string, Dictionary<string, int>> _cache = new(StringComparer.OrdinalIgnoreCase);

        public DbMetadataService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("cadenaSQL") ?? "";
        }

        public Dictionary<string, int> GetColumnLengths(string tableName)
        {
            if (_cache.TryGetValue(tableName, out var cached))
            {
                return cached;
            }

            var limits = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            if (!string.IsNullOrWhiteSpace(_connectionString))
            {
                try
                {
                    using var connection = new SqlConnection(_connectionString);
                    connection.Open();

                    using var command = connection.CreateCommand();
                    command.CommandText = @"
                        SELECT COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH 
                        FROM INFORMATION_SCHEMA.COLUMNS 
                        WHERE TABLE_NAME = @tableName";
                    command.Parameters.Add(new SqlParameter("@tableName", tableName));

                    using var reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        string colName = reader.GetString(0);
                        string dataType = reader.GetString(1).ToLower();
                        int maxLen = reader.IsDBNull(2) ? -1 : Convert.ToInt32(reader.GetValue(2));

                        if (maxLen > 0 && maxLen < 8000)
                        {
                            limits[colName] = maxLen;
                        }
                    }
                }
                catch
                {
                    // En caso de error de conexión, se recurre a valores por defecto
                }
            }

            // Valores de respaldo si la columna es de tipo text/max o no se pudo consultar
            if (!limits.ContainsKey("titulo_congreso")) limits["titulo_congreso"] = 50;
            if (!limits.ContainsKey("lugar_congreso")) limits["lugar_congreso"] = 80;
            if (!limits.ContainsKey("subtitulo_congreso")) limits["subtitulo_congreso"] = 200;
            if (!limits.ContainsKey("descripcion_congreso")) limits["descripcion_congreso"] = 500;

            _cache[tableName] = limits;
            return limits;
        }

        public int GetColumnLength(string tableName, string columnName, int defaultLimit = 100)
        {
            var tableLimits = GetColumnLengths(tableName);
            if (tableLimits.TryGetValue(columnName, out var limit))
            {
                return limit;
            }
            return defaultLimit;
        }
    }
}
