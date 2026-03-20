using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aTimeLoggerDataStorage.SQLite
{
    internal class HeadersRepository : IHeaderRepository<long>
    {
        private string _connectionString;
        public HeadersRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void SetHeaders(string[]? activityHeaders, string[]? statisticsHeader)
        {
            if (activityHeaders == null && statisticsHeader == null) return;

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            if (activityHeaders != null)
            {
                command.CommandText +=
                    "UPDATE Headers SET columns = @aHeaders WHERE header_type = 'Activity'; ";
                command.Parameters.Add(new SqliteParameter("@aHeaders", string.Join(',', activityHeaders!)));
            }
            if (statisticsHeader != null)
            {
                command.CommandText +=
                    "UPDATE Headers SET columns = @sHeaders WHERE header_type = 'Statistics'; ";
                command.Parameters.Add(new SqliteParameter("@sHeaders", string.Join(',', statisticsHeader!)));
            }
            var id = command.ExecuteNonQuery();
        }

        public (string[]? activityHeader, string[]? statisticsHeader) GetHeaders()
        {
            (string[]? activityHeader, string[]? statisticsHeader) result = (null, null);

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM Headers WHERE header_type = 'Activity'; " +
                "SELECT * FROM Headers WHERE header_type = 'Statistics'; ";

            using var reader = command.ExecuteReader();
            if (reader.HasRows)
            {
                reader.Read();
                var t = reader.GetString(reader.GetOrdinal("columns"));
                result.activityHeader = t.Split(',');
            }
            if (reader.NextResult())
            {
                reader.Read();
                var t = reader.GetString(reader.GetOrdinal("columns"));
                result.statisticsHeader = t.Split(',');
            }

            return result;
        }

        public void Clear(DbConnection connection, DbTransaction transaction)
        {
            var sqliteCon = connection as SqliteConnection;
            var sqliteTra = transaction as SqliteTransaction;
            if (sqliteCon == null || sqliteTra == null)
                throw new InvalidOperationException("Invalid connection type.");

            var command = new SqliteCommand(null, connection as SqliteConnection, transaction as SqliteTransaction);
            command.CommandText = "DELETE FROM Headers;";
            command.ExecuteNonQuery();
        }
    }
}
