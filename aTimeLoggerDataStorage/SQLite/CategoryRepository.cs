using aTimeLoggerDataStorage.DbEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace aTimeLoggerDataStorage.SQLite
{
    internal class CategoryRepository : ICategoryRepository<int>
    {
        private Lazy<IEnumerable<CategoryEntity>> _categories = null!;
        public IEnumerable<CategoryEntity> Categories => _categories.Value;

        private string _connectionString;

        public CategoryRepository(string connectionString)
        {
            _connectionString = connectionString;
            ReloadCategories();
        }

        public int AddCategory(CategoryEntity category)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "INSERT INTO Activity_Type (description) VALUES (@descr);";
            command.Parameters.Add(new SqliteParameter("@descr", category.Description));
            var id = command.ExecuteNonQuery();
            ReloadCategories();
            return id;
        }

        public IEnumerable<CategoryEntity> GetCategories()
        {
            List<CategoryEntity> result = new List<CategoryEntity>();
            
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM Activity_Type;";
            var reader = command.ExecuteReader();
            
            while(reader.Read())
            {
                result.Add(new CategoryEntity
                {
                    Id = reader.GetInt32(0),
                    Description = reader.GetString(1)
                });
            }
            return result;
        }

        public void ReloadCategories()
        {
            _categories = new Lazy<IEnumerable<CategoryEntity>>(GetCategories);
        }

    }
}
