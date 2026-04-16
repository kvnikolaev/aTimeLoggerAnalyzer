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
        private string _connectionString;

        public CategoryRepository(string connectionString)
        {
            _connectionString = connectionString;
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
            return AddCategory(category, connection, connection.BeginTransaction());
        }

        public long AddCategory(CategoryEntity category, DbConnection connection, DbTransaction transaction)
        {
            var sqliteCon = connection as SqliteConnection; 
            var sqliteTra = transaction as SqliteTransaction;
            if (sqliteCon == null || sqliteTra == null)
                throw new InvalidOperationException("Invalid connection type.");

            var sqlText = "INSERT INTO Activity_Type (description) VALUES (@descr); SELECT last_insert_rowid();";
            var command = new SqliteCommand(sqlText, sqliteCon, sqliteTra);
            command.Parameters.Add(new SqliteParameter("@descr", category.Description));
            var id = (long)command.ExecuteScalar();
            return id;
        }

        public IEnumerable<CategoryEntity> GetCategories()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            return GetCategories(connection, connection.BeginTransaction());
        }

        public IEnumerable<CategoryEntity> GetCategories(DbConnection connection, DbTransaction transaction)
        {
            var sqliteCon = connection as SqliteConnection;
            var sqliteTra = transaction as SqliteTransaction;
            if (sqliteCon == null || sqliteTra == null)
                throw new InvalidOperationException("Invalid connection type.");

            List<CategoryEntity> result = new List<CategoryEntity>();

            var command = new SqliteCommand(null, connection as SqliteConnection, transaction as SqliteTransaction);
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

        public void Clear(DbConnection connection, DbTransaction transaction)
        {
            var sqliteCon = connection as SqliteConnection;
            var sqliteTra = transaction as SqliteTransaction;
            if (sqliteCon == null || sqliteTra == null)
                throw new InvalidOperationException("Invalid connection type.");

            var command = new SqliteCommand(null, connection as SqliteConnection, transaction as SqliteTransaction);
            command.CommandText = "DELETE FROM Activity_Type;";
            command.ExecuteNonQuery();
        }

    }
}
