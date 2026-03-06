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
using aTimeLoggerDataStorage.Common;

namespace aTimeLoggerDataStorage.SQLite
{
    public class SQLiteManager : IDbManager<int>//!!, IDisposable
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
"	duration INTEGER NOT NULL, " +
"	begin TEXT NOT NULL, " +
"	end TEXT NOT NULL, " +
"	description TEXT NULL, " +
"	is_deleted INTEGER DEFAULT 0," +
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
"	duration INTEGER NOT NULL, " +
"	begin TEXT NOT NULL, " +
"	end TEXT NOT NULL, " +
"	description TEXT NULL, " +
"	id_deleted INT," +
"	tag TEXT NULL, " +
"	changed_at TEXT NOT NULL, " +
"	changing_code TEXT NOT NULL," +
"	FOREIGN KEY (activity_id) REFERENCES Activity(id), " +
"	FOREIGN KEY (activity_type_id) REFERENCES Activity_Type(id)" +
");" +
"CREATE TABLE IF NOT EXISTS Headers" +
"(" +
"	header_type TEXT NOT NULL," +
"	columns TEXT NULL" +
");" +
"INSERT INTO Headers VALUES ('Activity', NULL), ('Statistics', NULL);" +
"CREATE VIEW IF NOT EXISTS Statistics AS" +
"	SELECT Activity_Type.description AS activity_type," +
"		SUM(Activity.duration) AS duration," +
"		ROUND(" +
"		(" +
"		SELECT SUM(Activity.duration)" +
"		FROM Activity" +
"		)" +
"		/SUM(Activity.duration) * 100) AS percent" +
"	FROM Activity" +
"	INNER JOIN Activity_Type ON Activity_Type.id = Activity.activity_type_id" +
"	GROUP BY Activity.activity_type_id" +
";"
;
        #endregion
        
        private string _connectionString = null!;

        internal IActivityRepository<int> _activitiesManager { get; private set; }
        internal ICategoryRepository<int> _categoriesManager { get; private set; }
        internal IHeaderRepository<int> _headersManager { get; private set; }
        //internal ITagRepository<int> _tagRepoistory { get; private set }

        public static SQLiteManager CreateManager(string? dbName = null)
        {
            var connectionString = "Data Source=" + (dbName ?? "aDefault.db");
            var result = new SQLiteManager(connectionString, !File.Exists(dbName));
            return result;
        }

        private SQLiteManager(string connectionString, bool createNewDb)
        {
            _connectionString = connectionString;
            if (createNewDb)
            {
                using var connection = new SqliteConnection(_connectionString);
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = _createScript;
                command.ExecuteNonQuery();
            }

            _activitiesManager = new ActivityRepository(_connectionString);
            _categoriesManager = new CategoryRepository(_connectionString);
            _headersManager = new HeadersRepository(_connectionString);
        }

        public int AddActivity(ActivityDto activity)
        {
            // begin transaction
            var category = _categoriesManager.Categories.FirstOrDefault(x => x.Description == activity.Category /*, new CategoryEntity { }*/);
            if (category == null)
            {
                var id = _categoriesManager.AddCategory(new CategoryEntity { Description = activity.Category });
                category = new CategoryEntity { Id = id, Description = activity.Category };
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
            var activityEntities = _activitiesManager.GetActivities(begin, end);
            return activityEntities.EntitiesToDto(_categoriesManager.Categories);
        }

        public int DeleteActivity(params int[] ids)
        {
            return _activitiesManager.DeleteActivity(ids);
        }

        public IEnumerable<string> GetCategories()
        {
            return _categoriesManager.Categories.Select(x => x.Description);
        }

        public void SetHeaders(HeadersDto headers)
        {
            _headersManager.SetHeaders(headers.ActivityHeaders , headers.StatisticsHeaders);
        }

        public HeadersDto GetHeaders()
        {
            HeadersDto result = new HeadersDto();
            (result.ActivityHeaders, result.StatisticsHeaders) =_headersManager.GetHeaders();
            return result;
        }
    }
}
