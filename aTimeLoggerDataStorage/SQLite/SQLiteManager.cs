using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Microsoft.Data.Sqlite;
using aTimeLoggerDataStorage.DTO;
using aTimeLoggerDataStorage.DbEntities;

namespace aTimeLoggerDataStorage.SQLite
{
    public class SQLiteManager : IBdManager<int>//!!, IDisposable
    {

        #region Scripts
        private const string _createScript = 
"CREATE TABLE IF NOT EXISTS Activity_Type" +
"(" +
"	id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT UNIQUE, " +
"	description TEXT NOT NULL" +
");" +
"CREATE TABLE IF NOT EXISTS Activity" +
"(" +
"	id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT UNIQUE, " +
"	activity_type_id INTEGER, " +
"	duration TEXT NOT NULL, " +
"	begin TEXT NOT NULL, " +
"	end TEXT NOT NULL, " +
"	description TEXT NULL, " +
"	FOREIGN KEY (activity_type_id) REFERENCES Activity_Type(id)" +
");" +
"CREATE TABLE IF NOT EXISTS Tag" +
"(" +
"	id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT UNIQUE, " +
"	tag TEXT NOT NULL" +
");" +
"CREATE TABLE IF NOT EXISTS Activity_Tag" +
"(" +
"	id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT UNIQUE, " +
"	activity_id INTEGER," +
"	tag_id INTEGER," +
"	FOREIGN KEY (activity_id) REFERENCES Activity(id), " +
"	FOREIGN KEY (tag_id) REFERENCES Tag(id)" +
");" +
"CREATE TABLE IF NOT EXISTS Activity_History" +
"(" +
"	id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT UNIQUE, " +
"	activity_id INTEGER," +
"	activity_type_id INTEGER," +
"	duration TEXT NOT NULL, " +
"	begin TEXT NOT NULL, " +
"	end TEXT NOT NULL, " +
"	description TEXT NULL, " +
"	tag TEXT NULL, " +
"	changed_at TEXT NOT NULL, " +
"	changing_code TEXT NOT NULL," +
"	FOREIGN KEY (activity_id) REFERENCES Activity(id), " +
"	FOREIGN KEY (activity_type_id) REFERENCES Activity_Type(id)" +
");";
        #endregion
        //private SqliteConnection _connection;
        private string _connectionString = null!;

        internal IActivityManager<int> _activitiesManager { get; private set; }
        internal ICategoryManager<int> _categoriesManager { get; private set; }

        public static SQLiteManager CreateManager(string? dbName = null)
        {
            var connectionString = "Data Source=" + (dbName ?? "aDefault.db");
            var result = new SQLiteManager(connectionString);
            return result;
        }

        private SQLiteManager(string connectionString)
        {
            _connectionString = connectionString;
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = _createScript;
            command.ExecuteNonQuery();

            _activitiesManager = new ActivityManager(_connectionString);
            _categoriesManager = new CategoryManager(_connectionString);
        }

        public int AddActivity(ActivityDto activity)
        {
            // begin transaction
            var category = _categoriesManager.Categories.FirstOrDefault(x => x.Description == activity.Category /*, new CategoryEntity { }*/);
            if (category == null)
            {
                var id = _categoriesManager.AddCategory(new CategoryEntity { Description = activity.Category });
                category = new CategoryEntity { Id = id, Description = activity.Category };
                _categoriesManager.ReloadCategories();
            }

            var activityEntity = new ActivityEntity
            {
                // id == null
                CategoryId = category.Id.Value,  
                Begin = activity.Begin,
                End = activity.End,
                Duration = activity.Duration,
                Description = activity.Description 
                // Tag == null
            };
            var actId = _activitiesManager.AddActivity(activityEntity);
            return actId;
        }

        public IEnumerable<ActivityDto> GetActivities(DateTime begin, DateTime end)
        {
            throw new NotImplementedException();

            var activityEntities = _activitiesManager.GetActivities(begin, end);
            List<ActivityDto> result = new List<ActivityDto>();
            foreach(var act in activityEntities)
            {
                //act.ToDto();
                _categoriesManager.Categories.First(x => x.Id == act.CategoryId);
            }
        }

        public IEnumerable<string> GetCategories()
        {
            throw new NotImplementedException();
        }




    }
}
