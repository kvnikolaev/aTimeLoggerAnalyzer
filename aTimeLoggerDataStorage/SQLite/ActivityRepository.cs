using System;
using System.Collections.Generic;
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
    internal class ActivityRepository : IActivityRepository<int>
    {
        private string _connectionString;

        public ActivityRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public int AddActivity(ActivityEntity activity)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "INSERT INTO Activity (activity_type_id, duration, begin, end, description) " +
                                  "VALUES (@type_id, @duration, @begin, @end, @descr);";
            command.Parameters.AddRange(new[]
            {
                new SqliteParameter("@type_id", activity.CategoryId),
                new SqliteParameter("@duration", activity.Duration.TotalSeconds),
                new SqliteParameter("@begin", activity.Begin),
                new SqliteParameter("@end", activity.End),
                new SqliteParameter("@descr", activity.Description)
            });
            var id = command.ExecuteNonQuery();
            return id;
        }

        public ActivityEntity EditActivity(int id, ActivityEntity activity)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<ActivityEntity> GetActivities(DateTime begin, DateTime end)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM Activity " +
                                  "WHERE datetime(begin) >= datetime(@begin) AND datetime(begin) <= datetime(@end) AND is_deleted != 1";
            Trace.WriteLine(DateTime.SpecifyKind(begin, DateTimeKind.Unspecified).ToString("O"));
            Trace.WriteLine(DateTime.SpecifyKind(end, DateTimeKind.Unspecified).ToString("O"));
            command.Parameters.AddRange(new[]
            {
                new SqliteParameter("@begin", DateTime.SpecifyKind(begin, DateTimeKind.Unspecified).ToString("O")),
                new SqliteParameter("@end", DateTime.SpecifyKind(end, DateTimeKind.Unspecified).ToString("O"))
            });
            using var reader = command.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    var activity = new ActivityEntity
                    {
                        Id = reader.GetInt32(0),
                        Begin = reader.GetDateTime(reader.GetOrdinal("begin")),
                        End = reader.GetDateTime(reader.GetOrdinal("end")),
                        Duration = TimeSpan.FromSeconds(reader.GetInt32(reader.GetOrdinal("duration"))),
                        CategoryId = reader.GetInt32(reader.GetOrdinal("activity_type_id")),
                        Description = reader.GetString(reader.GetOrdinal("description")),
                    };

                    //activity.Tag = GetActivityTags(activity.Id);
                    yield return activity;
                }

            }
        }

        public int DeleteActivity(params int[] ids)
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

        public bool DeleteActivity(int id)
        {
            throw new NotImplementedException();
        }
    }
}
