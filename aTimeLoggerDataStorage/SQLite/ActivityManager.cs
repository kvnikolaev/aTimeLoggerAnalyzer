using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using aTimeLoggerDataStorage;
using aTimeLoggerDataStorage.DbEntities;
using Microsoft.Data.Sqlite;

namespace aTimeLoggerDataStorage.SQLite
{
    internal class ActivityManager : IActivityManager<int>
    {
        private string _connectionString;

        public ActivityManager(string connectionString)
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
                new SqliteParameter("@duration", activity.Duration),
                new SqliteParameter("@begin", activity.Begin),
                new SqliteParameter("@end", activity.End),
                new SqliteParameter("@descr", activity.Description)
            });
            var id = command.ExecuteNonQuery();
            return id;
        }

        public bool DeleteActivity(int id)
        {
            throw new NotImplementedException();
        }

        public ActivityEntity EditActivity(int id, ActivityEntity activity)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<ActivityEntity> GetActivities(DateTime start, DateTime end)
        {
            throw new NotImplementedException();
        }
    }
}
