using aTimeLoggerDataStorage.DbEntities;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aTimeLoggerDataStorage
{
    internal interface ICategoryRepository<TRowId>
    {
        TRowId AddCategory(CategoryEntity category);
        TRowId AddCategory(CategoryEntity category, DbConnection connection, DbTransaction? transaction);
        IEnumerable<CategoryEntity> GetCategories();
        IEnumerable<CategoryEntity> GetCategories(DbConnection connection, DbTransaction? transaction);
        void Clear(DbConnection connection, DbTransaction transaction);
    }
}
