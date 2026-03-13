using aTimeLoggerDataStorage.DbEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using System.Data.Common;

namespace aTimeLoggerDataStorage.SQLite
{
    internal class CategoryRepository : ICategoryRepository<long>
    {
        private Lazy<IEnumerable<CategoryEntity>> _categories = null!;
        public IEnumerable<CategoryEntity> Categories => _categories.Value;

        private string _connectionString;

        public CategoryRepository(string connectionString)
        {
            _connectionString = connectionString;
            ReloadCategories();
        }

        /// <summary>
        /// Adds unique category with open new connection.
        /// </summary>
        /// <param name="category"></param>
        /// <returns></returns>
        public long AddCategory(CategoryEntity category)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "INSERT INTO Activity_Type (description) VALUES (@descr); SELECT last_insert_rowid();";
            command.Parameters.Add(new SqliteParameter("@descr", category.Description));
            var id = (long)command.ExecuteScalar();
            ReloadCategories();
            return id;
        }

        public long AddCategory(CategoryEntity category, DbConnection connection, DbTransaction transaction)
        {
            var sqlText = "INSERT INTO Activity_Type (description) VALUES (@descr); SELECT last_insert_rowid();";
            var command = new SqliteCommand(sqlText, connection as SqliteConnection, transaction as SqliteTransaction);
            command.Parameters.Add(new SqliteParameter("@descr", category.Description));
            var id = (long)command.ExecuteScalar();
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
                    Id = reader.GetInt64(0),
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
