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
        IEnumerable<CategoryEntity> Categories { get; }

        TRowId AddCategory(CategoryEntity category);
        TRowId AddCategory(CategoryEntity category, DbConnection connection, DbTransaction transaction);
        IEnumerable<CategoryEntity> GetCategories();
        void ReloadCategories();
    }
}
