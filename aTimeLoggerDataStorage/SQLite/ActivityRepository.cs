using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using aTimeLoggerDataStorage;
using aTimeLoggerDataStorage.DbEntities;
using Microsoft.Data.Sqlite;

namespace aTimeLoggerDataStorage.SQLite
{
    internal class ActivityRepository : IActivityRepository<long>
    {
        private string _connectionString;

        public ActivityRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public long AddActivity(ActivityEntity activity, DbConnection connection, DbTransaction transaction)
        {
            var sqliteCon = connection as SqliteConnection;
            var sqliteTra = transaction as SqliteTransaction;
            if (sqliteCon == null || sqliteTra == null)
                throw new InvalidOperationException("Invalid connection type.");

            var sqlText = "INSERT INTO Activity (activity_type_id, duration, begin, end, description) " +
                          "VALUES (@type_id, @duration, @begin, @end, @descr); " +
                          "SELECT last_insert_rowid();";
            var command = new SqliteCommand(sqlText, connection as SqliteConnection, transaction as SqliteTransaction);
            command.Parameters.AddRange(new[]
            {
                new SqliteParameter("@type_id", activity.CategoryId),
                new SqliteParameter("@duration", activity.Duration.TotalSeconds),
                new SqliteParameter("@begin", activity.Begin),
                new SqliteParameter("@end", activity.End),
                new SqliteParameter("@descr", activity.Description)
            });
            var id = (long)command.ExecuteScalar();
            return id;
        }

        public void AddBatchActivities(IEnumerable<ActivityEntity> activities, DbConnection connection, DbTransaction transaction)
        {
            var sqliteCon = connection as SqliteConnection;
            var sqliteTra = transaction as SqliteTransaction;
            if (sqliteCon == null || sqliteTra == null)
                throw new InvalidOperationException("Invalid connection type.");

            var (sqlText, parameters) = SqliteCommandBuilder.BuildActivityBatchInsert(activities);
            var command = new SqliteCommand(sqlText, connection as SqliteConnection, transaction as SqliteTransaction);
            command.Parameters.AddRange(parameters);
            var t = command.ExecuteNonQuery();
            return ;
        }

        public ActivityEntity EditActivity(long id, ActivityEntity activity)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<ActivityEntity> GetActivities(DateTime begin, DateTime end, DbConnection connection, DbTransaction transaction)
        {
            var sqliteCon = connection as SqliteConnection;
            var sqliteTra = transaction as SqliteTransaction;
            if (sqliteCon == null || sqliteTra == null)
                throw new InvalidOperationException("Invalid connection type.");

            var command = new SqliteCommand(null, sqliteCon, sqliteTra);
            command.CommandText = "SELECT * FROM Activity " +
                                  "WHERE datetime(begin) >= datetime(@begin) AND datetime(begin) <= datetime(@end) AND is_deleted != 1";
            Trace.WriteLine(DateTime.SpecifyKind(begin, DateTimeKind.Unspecified).ToString("O"));
            Trace.WriteLine(DateTime.SpecifyKind(end, DateTimeKind.Unspecified).ToString("O"));
            command.Parameters.AddRange(new[]
            {
                new SqliteParameter("@begin", DateTime.SpecifyKind(begin, DateTimeKind.Unspecified).ToString("O")),
                new SqliteParameter("@end", DateTime.SpecifyKind(end.AddDays(1), DateTimeKind.Unspecified).ToString("O"))
            });
            using var reader = command.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    var activity = new ActivityEntity
                    {
                        Id = reader.GetInt64(0),
                        Begin = reader.GetDateTime(reader.GetOrdinal("begin")),
                        End = reader.GetDateTime(reader.GetOrdinal("end")),
                        Duration = TimeSpan.FromSeconds(reader.GetInt32(reader.GetOrdinal("duration"))),
                        CategoryId = reader.GetInt64(reader.GetOrdinal("activity_type_id")),
                        Description = reader.GetString(reader.GetOrdinal("description")),
                    };

                    //activity.Tag = GetActivityTags(activity.Id);
                    yield return activity;
                }

            }
        }

        public int DeleteActivity(params long[] ids)
        {
            var paramNames = ids.Select((id, index) => "@act" + index).ToArray();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "UPDATE Activity " +
                                  "SET is_deleted = 1 " +
                                  $"WHERE id IN ({string.Join(", ", paramNames)});";

            command.Parameters.AddRange(
                ids.Select((id, index) => new SqliteParameter(paramNames[index], id)) 
            );
            var count = command.ExecuteNonQuery();
            return count;
        }

        public void Clear(DbConnection connection, DbTransaction transaction)
        {
            var sqliteCon = connection as SqliteConnection;
            var sqliteTra = transaction as SqliteTransaction;
            if (sqliteCon == null || sqliteTra == null)
                throw new InvalidOperationException("Invalid connection type.");

            var command = new SqliteCommand(null, connection as SqliteConnection, transaction as SqliteTransaction);
            command.CommandText = "DELETE FROM Activity;";
            command.ExecuteNonQuery();
        }
    }
}
