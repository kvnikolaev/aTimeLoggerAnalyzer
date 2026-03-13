using aTimeLoggerDataStorage.DbEntities;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aTimeLoggerDataStorage.SQLite
{
    internal static class SqliteCommandBuilder
    {
        public static (string, SqliteParameter[] ) BuildActivityBatchInsert(IEnumerable<ActivityEntity> activities)
        {
            StringBuilder sql = new StringBuilder("INSERT INTO Activity (activity_type_id, duration, begin, end, description) VALUES ");
            for (int i = 0; i < activities.Count(); i++)
            {
                var row = string.Join(", ", Enumerable.Range(0, 5).Select(x => $"@a{i}f{x}"));
                sql.Append($"({row})");
                if (i != (activities.Count() - 1))
                    sql.Append(", ");
            }
            sql.Append(';');

            var parameters = new List<SqliteParameter>();
            int actIndex = 0;
            foreach(var act in activities)
            {
                parameters.AddRange(new[] 
                {
                    new SqliteParameter($"@a{actIndex}f0", act.CategoryId),
                    new SqliteParameter($"@a{actIndex}f1", act.Duration.TotalSeconds),
                    new SqliteParameter($"@a{actIndex}f2", act.Begin),
                    new SqliteParameter($"@a{actIndex}f3", act.End),
                    new SqliteParameter($"@a{actIndex}f4", act.Description)
                });
                actIndex++;
            }

            return (sql.ToString(), parameters.ToArray());
        }
    }
}
