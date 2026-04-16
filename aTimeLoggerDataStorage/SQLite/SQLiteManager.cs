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
using Microsoft.Extensions.Logging;
using System.Xml.Linq;

namespace aTimeLoggerDataStorage.SQLite
{
    public class SQLiteManager : IDbManager<long>//!!, IDisposable
    {

        #region Scripts
        private const string _createScript =
"CREATE TABLE IF NOT EXISTS Activity_Type" +
"(" +
"	id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT UNIQUE, " +
"	description TEXT NOT NULL UNIQUE" +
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
"		sum(Activity.duration) AS duration," +
"		sum(Activity.duration)  * 100.00 / (SELECT sum(Activity.duration) FROM Activity) AS percent" +
"	FROM Activity" +
"	INNER JOIN Activity_Type ON Activity_Type.id = Activity.activity_type_id" +
"	GROUP BY Activity.activity_type_id" +
";"
;
        #endregion
        
        private string _connectionString = null!;

        internal IActivityRepository<long> _activitiesManager { get; private set; }
        internal ICategoryRepository<long> _categoriesManager { get; private set; }
        internal IHeaderRepository<long> _headersManager { get; private set; }
        //internal ITagRepository<int> _tagRepoistory { get; private set }

        private ILogger? _logger;

        public static SQLiteManager ConnectUser(string userId, ILogger? logger = null)
        {
            string dbName;
            switch (userId)
            {
                case "default": dbName = "aDefault.db"; break;
                case "test": dbName = "aTest.db"; break;

                default: throw new NotImplementedException();
            }

            var connectionString = "Data Source=" + dbName;
            return new SQLiteManager(connectionString, false, logger);
        }

        public static SQLiteManager CreateNewInstance(string? dbName = null, ILogger? logger = null)
        {
            dbName ??= "aDefault.db";
            var connectionString = "Data Source=" + dbName;
            if (File.Exists(dbName))
                File.Delete(dbName);
            var result = new SQLiteManager(connectionString, true, logger);
            return result;
        }

        private SQLiteManager(string connectionString, bool createNewDb, ILogger? logger)
        {
            _logger = logger;
            _connectionString = connectionString;
            if (createNewDb)
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = _createScript;
                    command.ExecuteNonQuery();
                }
            }
            _activitiesManager = new ActivityRepository(_connectionString);
            _categoriesManager = new CategoryRepository(_connectionString);
            _headersManager = new HeadersRepository(_connectionString);
        }

        public long AddActivity(ActivityDto activity)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();
            try
            {
                var category = _categoriesManager.GetCategories(connection, transaction).FirstOrDefault(x => x.Description == activity.Category);
                if (category == null)
                {
                    var id = _categoriesManager.AddCategory(new CategoryEntity { Description = activity.Category }, connection, transaction);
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
                var actId = _activitiesManager.AddActivity(activityEntity, connection, transaction);
                transaction.Commit();
                return actId;
            }
            catch (Exception e)
            {
                _logger?.LogError(e, "Error adding activity:");
                transaction.Rollback();
                throw;
            }
        }

        public bool AddBatchActivities(IEnumerable<ActivityDto> activities)
        {
            List<ActivityEntity> activityEntities = new List<ActivityEntity>();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open(); 
            using var transaction = connection.BeginTransaction();
            try
            {
                foreach (var activity in activities)
                {
                    var category = _categoriesManager.GetCategories(connection, transaction).FirstOrDefault(x => x.Description == activity.Category);
                    if (category == null)
                    {
                        var id = _categoriesManager.AddCategory(new CategoryEntity { Description = activity.Category }, connection, transaction);
                        category = new CategoryEntity { Id = id, Description = activity.Category };
                    }

                    activityEntities.Add(new ActivityEntity()
                    {
                        // id == null
                        CategoryId = category.Id.Value,
                        Begin = activity.Begin,
                        End = activity.End,
                        Duration = activity.Duration,
                        Description = activity.Description
                        // Tag == null
                    });
                }

                _activitiesManager.AddBatchActivities(activityEntities, connection, transaction);
                transaction.Commit(); 
                return true;
            }
            catch (Exception e)
            {
                _logger?.LogError(e, "Error adding batch activities:");
                transaction.Rollback();
                return false;
            }
        }

        public IEnumerable<ActivityDto> GetActivities(DateTime begin, DateTime end)
        {
            var data = InnerGetActivitiesCategories(begin, end);
            return data.activities.EntitiesToDto(data.categories);
        }

        public PeriodDataDto GetPeriodData(DateTime begin, DateTime end)
        {
            var data = InnerGetActivitiesCategories(begin, end);
            return data.activities.EntitiesToPeriodDataDto(data.categories);
        }

        protected (IEnumerable<ActivityEntity> activities, IEnumerable<CategoryEntity> categories) InnerGetActivitiesCategories(DateTime begin, DateTime end)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();
            try
            {
                var activityEntities = _activitiesManager.GetActivities(begin, end, connection, transaction).ToList(); //!! почему?
                var categoryEntities = _categoriesManager.GetCategories(connection, transaction);
                return (activityEntities, categoryEntities);
            }
            catch (Exception e)
            {
                _logger?.LogError(e, $"Exception while getting activities from {begin} to {end}.");
                transaction.Rollback();
                throw;
            }
        }

        public IEnumerable<ActivityDto> GetActivities(ActivityFilter filter)
        {
            throw new NotImplementedException();
        }

        public int DeleteActivity(params long[] ids)
        {
            return _activitiesManager.DeleteActivity(ids);
        }

        public IEnumerable<string> GetCategories()
        {
            return _categoriesManager.GetCategories().Select(x => x.Description);
        }

        public bool SetHeaders(HeadersDto headers)
        {
            _headersManager.SetHeaders(headers.ActivityHeaders , headers.StatisticsHeaders);
            return true;
        }

        public HeadersDto GetHeaders()
        {
            HeadersDto result = new HeadersDto();
            (result.ActivityHeaders, result.StatisticsHeaders) =_headersManager.GetHeaders();
            return result;
        }

        public bool Clear()
        {
            var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();
            try
            {
                _categoriesManager.Clear(connection, transaction);
                _activitiesManager.Clear(connection, transaction);
                _headersManager.Clear(connection, transaction);
                transaction.Commit();
                return true;
            }
            catch (Exception e)
            {
                _logger?.LogError(e, "Exception while clearing Db:");
                transaction.Rollback();
                return false;
            }
        }
    }
}
