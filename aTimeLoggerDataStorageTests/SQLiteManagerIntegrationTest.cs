using aTimeLoggerDataStorage.DTO;
using aTimeLoggerDataStorage.SQLite;
using Microsoft.Data.Sqlite;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Text;

namespace aTimeLoggerDataStorageTests
{
    public class SQLiteManager_IntegrationTest
    {
        private string dbName = "aTest.db";
        private DateTime fixedTime = DateTime.Now;
        
        [SetUp]
        public void Setup()
        {
            
        }

        // Как запускать тесты последовательно: описать их в одном тесте разными методами; добавить Order и глобальную переменную указывающую продожать или нет
        [Test, Order(10)]
        public void CreationDb()
        {
            if (File.Exists(dbName))
                File.Delete(dbName);

            SQLiteManager.CreateManager(dbName);
            File.Exists(dbName).Should().Be(true);
        }

        [Test, Order(20)]
        public void CheckingDbTables()
        {
            string[] dbSchema = { "Activity", "Activity_Type", "Tag", "Activity_Tag", "Activity_History", "Headers", "Statistics" };
            using SqliteConnection connection = new SqliteConnection("Data Source=" + dbName);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM sqlite_master " +
                "WHERE type in ('table', 'view') and tbl_name not like 'sqlite%';";
            List<string> tableNames = new List<string>();
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    tableNames.Add(reader.GetString(reader.GetOrdinal("name")));
                }
            }

            tableNames.Count.Should().Be(dbSchema.Length, "the schema contains such a number of tables");
            tableNames.Any(x => !dbSchema.Contains(x)).Should().BeFalse("db contains not expected table name");
        }

        [Test, Order(30)]
        public void CheckingDbInitRows()
        {
            string[] dbSchema = { "Activity", "Activity_Type", "Tag", "Activity_Tag", "Activity_History" };
            using SqliteConnection connection = new SqliteConnection("Data Source=" + dbName);
            connection.Open();

            StringBuilder selectBuilder = new StringBuilder();
            foreach (var table in dbSchema)
            {
                selectBuilder.Append($"SELECT count() FROM {table}; ");
            }
            var selectCommand = connection.CreateCommand();
            selectCommand.CommandText = selectBuilder.ToString();
            using (var reader = selectCommand.ExecuteReader())
            {
                foreach (var table in dbSchema)
                {
                    reader.Read();
                    int countRows = reader.GetInt32(0);
                    countRows.Should().Be(0);
                    reader.NextResult();
                }
            }
        }

        [Test, Order(40)]
        public void AddingActivity_CheckingByRequest()
        {
            var dbManager = SQLiteManager.CreateManager(dbName);

            var activityDto = new ActivityDto 
            { Category = "TestCategory", Duration = TimeSpan.FromMinutes(16), End = fixedTime, Begin = fixedTime.AddMinutes(-16), Description = "Test comment\n123" };

            dbManager.AddActivity(activityDto);
            //dbManager.Dispose;

            using SqliteConnection connection = new SqliteConnection("Data Source=" + dbName);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM Activity; SELECT * FROM Activity_Type";
            var savedActivity = new ActivityDto();

            using (var reader = command.ExecuteReader())
            {
                reader.Read();
                savedActivity.Begin = reader.GetDateTime(reader.GetOrdinal("begin"));
                savedActivity.End = reader.GetDateTime(reader.GetOrdinal("end"));
                savedActivity.Duration = TimeSpan.FromSeconds(reader.GetInt32(reader.GetOrdinal("duration")));
                savedActivity.Description = reader.GetString(reader.GetOrdinal("description"));

                reader.NextResult();
                reader.Read();
                savedActivity.Category = reader.GetString(reader.GetOrdinal("description"));
            }
            ActivitiesAreEquals(activityDto, savedActivity).Should().BeTrue();
        }

        private bool ActivitiesAreEquals(ActivityDto a, ActivityDto b)
        {
            return a.Category == b.Category &&
                a.Begin == b.Begin &&
                a.End == b.End &&
                a.Duration == b.Duration &&
                a.Description == b.Description;
        }

        [Test, Order(45)]
        public void CheckingCategoryList()
        {

        }

        [Test, Order(50)]
        public void AddingActivity_CheckingByManager()
        {
            var dbManager = SQLiteManager.CreateManager(dbName);

            var fixedTime = DateTime.Now;
            var activityDto1 = new ActivityDto
            { Category = "TestCategory", Duration = TimeSpan.FromMinutes(16), End = fixedTime, Begin = fixedTime.AddMinutes(-16), Description = "Added for checking manager" };
            int id1 = dbManager.AddActivity(activityDto1);

            var activityDto2 = new ActivityDto
            { Category = "TestCategory", Duration = TimeSpan.FromMinutes(16), End = fixedTime, Begin = fixedTime.AddMinutes(-16), Description = "Added for checking manager x2" };
            int id2 = dbManager.AddActivity(activityDto2);

            var activities = dbManager.GetActivities(fixedTime.AddMinutes(-17), fixedTime.AddMinutes(1));
            activities.Count().Should().Be(3);
            activities.Where(x => ActivitiesAreEquals(x, activityDto1)).Count().Should().Be(1);
            activities.Where(x => ActivitiesAreEquals(x, activityDto2)).Count().Should().Be(1);
        }

        [Test, Order(60)]
        public void CheckingCategoryList_AfterAddingNewCategory()
        {
            var dbManager = SQLiteManager.CreateManager(dbName);
            var categories1 = dbManager.GetCategories();

            var fixedTime = DateTime.Now;
            var activityDto1 = new ActivityDto
            { Category = "New_TestCategory", Duration = TimeSpan.FromMinutes(16), End = fixedTime, Begin = fixedTime.AddMinutes(-16), Description = "Added for checking category list" };
            int id1 = dbManager.AddActivity(activityDto1);

            var categories2 = dbManager.GetCategories();

            categories2.Count().Should().Be(categories1.Count() + 1);
            categories2.Single(x => x == categories1.First());
        }

        [Test, Order(70)]
        public void DeleteActivities()
        {
            var dbManager = SQLiteManager.CreateManager(dbName);

            var count = dbManager.DeleteActivity(1, 2, 3);

            var activities = dbManager.GetActivities(fixedTime.AddMinutes(-17), fixedTime.AddMinutes(1));
            count.Should().Be(3);
            activities.Count().Should().Be(1);
        }

        [Test, Order(80)]
        public void DeletedActivities_MarkedIsDeleted()
        {
            using SqliteConnection connection = new SqliteConnection("Data Source=" + dbName);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT count() FROM Activity WHERE is_deleted == 1;";
            int countDeleted = Convert.ToInt32(command.ExecuteScalar());
            countDeleted.Should().Be(3);
        }

        [Test, Order (90)]
        public void Headers_ShouldBeEmpty()
        {
            using SqliteConnection connection = new SqliteConnection("Data Source=" + dbName);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT count() FROM Headers WHERE columns IS NOT NULL;";
            var count = Convert.ToInt32(command.ExecuteScalar());
            count.Should().Be(0);
        }

        [Test, Order(100)]
        public void SetHeaders()
        {
            string[] aHeaders = new[] { "Заголовок1", "Заголовок2" };
            string[] sHeaders = new[] { "Стат1", "Стат2", "Стат3" };
            var dataManager = SQLiteManager.CreateManager(dbName);

            dataManager.SetHeaders(
                new HeadersDto
                {
                    ActivityHeaders = aHeaders,
                    StatisticsHeaders = sHeaders
                });
            var gottenHeaders = dataManager.GetHeaders();

            string.Join(',', gottenHeaders.ActivityHeaders!).Should().Be(string.Join(',', aHeaders));
            string.Join(',', gottenHeaders.StatisticsHeaders!).Should().Be(string.Join(',', sHeaders));
        }
    }
}