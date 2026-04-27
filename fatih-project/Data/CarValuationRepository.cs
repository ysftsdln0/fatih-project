using fatih_project.Models;
using Microsoft.Data.Sqlite;

namespace fatih_project.Data
{
    public sealed class CarValuationRepository
    {
        private readonly string _dbPath;

        public CarValuationRepository(string dbPath)
        {
            _dbPath = dbPath;
        }

        public void InitializeDatabase()
        {
            using var connection = OpenConnection();
            var command = connection.CreateCommand();
            command.CommandText = """
                CREATE TABLE IF NOT EXISTS CarValuations (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    ModelYear INTEGER NOT NULL,
                    Km INTEGER NOT NULL,
                    Power INTEGER NOT NULL,
                    BodyType TEXT NOT NULL,
                    Transmission TEXT NOT NULL,
                    Color TEXT NOT NULL,
                    ChangedParts INTEGER NOT NULL,
                    PaintedParts INTEGER NOT NULL,
                    Tramer INTEGER NOT NULL,
                    EstimatedPrice REAL NOT NULL,
                    PriceBreakdown TEXT NOT NULL DEFAULT '',
                    BiggestDropReason TEXT NOT NULL DEFAULT '',
                    CreatedAt TEXT NOT NULL
                );
                """;
            command.ExecuteNonQuery();

            EnsureColumnExists(connection, "PriceBreakdown", "TEXT NOT NULL DEFAULT ''");
            EnsureColumnExists(connection, "BiggestDropReason", "TEXT NOT NULL DEFAULT ''");
        }

        public void Save(CarValuationInput input, PriceCalculationResult result)
        {
            using var connection = OpenConnection();
            var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO CarValuations
                (ModelYear, Km, Power, BodyType, Transmission, Color, ChangedParts, PaintedParts, Tramer, EstimatedPrice, PriceBreakdown, BiggestDropReason, CreatedAt)
                VALUES ($modelYear, $km, $power, $bodyType, $transmission, $color, $changedParts, $paintedParts, $tramer, $estimatedPrice, $priceBreakdown, $biggestDropReason, $createdAt);
                """;

            command.Parameters.AddWithValue("$modelYear", input.ModelYear);
            command.Parameters.AddWithValue("$km", input.Km);
            command.Parameters.AddWithValue("$power", input.Power);
            command.Parameters.AddWithValue("$bodyType", input.BodyType);
            command.Parameters.AddWithValue("$transmission", input.Transmission);
            command.Parameters.AddWithValue("$color", input.Color);
            command.Parameters.AddWithValue("$changedParts", input.ChangedParts);
            command.Parameters.AddWithValue("$paintedParts", input.PaintedParts);
            command.Parameters.AddWithValue("$tramer", input.Tramer);
            command.Parameters.AddWithValue("$estimatedPrice", result.EstimatedPrice);
            command.Parameters.AddWithValue("$priceBreakdown", result.PriceBreakdown);
            command.Parameters.AddWithValue("$biggestDropReason", result.BiggestDropReason);
            command.Parameters.AddWithValue("$createdAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            command.ExecuteNonQuery();
        }

        public List<CarValuationRecord> GetRecentRecords(int limit = 500)
        {
            using var connection = OpenConnection();
            var command = connection.CreateCommand();
            command.CommandText = """
                SELECT
                    Id,
                    CreatedAt,
                    ModelYear,
                    Km,
                    Power,
                    BodyType,
                    Transmission,
                    Color,
                    ChangedParts,
                    PaintedParts,
                    Tramer,
                    EstimatedPrice,
                    BiggestDropReason,
                    PriceBreakdown
                FROM CarValuations
                ORDER BY Id DESC
                LIMIT $limit;
                """;
            command.Parameters.AddWithValue("$limit", limit);

            using var reader = command.ExecuteReader();
            var records = new List<CarValuationRecord>();
            while (reader.Read())
            {
                records.Add(new CarValuationRecord
                {
                    Id = reader.GetInt64(0),
                    CreatedAt = reader.GetString(1),
                    ModelYear = reader.GetInt32(2),
                    Km = reader.GetInt32(3),
                    Power = reader.GetInt32(4),
                    BodyType = reader.GetString(5),
                    Transmission = reader.GetString(6),
                    Color = reader.GetString(7),
                    ChangedParts = reader.GetInt32(8),
                    PaintedParts = reader.GetInt32(9),
                    Tramer = reader.GetInt32(10),
                    EstimatedPrice = reader.GetDecimal(11),
                    BiggestDropReason = reader.GetString(12),
                    PriceBreakdown = reader.GetString(13)
                });
            }

            return records;
        }

        public void DeleteById(long id)
        {
            using var connection = OpenConnection();
            var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM CarValuations WHERE Id = $id;";
            command.Parameters.AddWithValue("$id", id);
            command.ExecuteNonQuery();
        }

        public void DeleteAll()
        {
            using var connection = OpenConnection();
            var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM CarValuations;";
            command.ExecuteNonQuery();
        }

        private SqliteConnection OpenConnection()
        {
            var connection = new SqliteConnection($"Data Source={_dbPath}");
            connection.Open();
            return connection;
        }

        private static void EnsureColumnExists(SqliteConnection connection, string columnName, string columnTypeSql)
        {
            var checkCommand = connection.CreateCommand();
            checkCommand.CommandText = "PRAGMA table_info(CarValuations);";

            var exists = false;
            using (var reader = checkCommand.ExecuteReader())
            {
                while (reader.Read())
                {
                    var existingColumnName = reader.GetString(1);
                    if (string.Equals(existingColumnName, columnName, StringComparison.OrdinalIgnoreCase))
                    {
                        exists = true;
                        break;
                    }
                }
            }

            if (!exists)
            {
                var alterCommand = connection.CreateCommand();
                alterCommand.CommandText = $"ALTER TABLE CarValuations ADD COLUMN {columnName} {columnTypeSql};";
                alterCommand.ExecuteNonQuery();
            }
        }
    }
}
