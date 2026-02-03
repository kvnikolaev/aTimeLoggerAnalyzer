using aTimeLoggerDataStorage.DbEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aTimeLoggerDataStorage
{
    internal interface ICategoryManager<TRowId>
    {
        IEnumerable<CategoryEntity> Categories { get; }

        TRowId AddCategory(CategoryEntity category);
        IEnumerable<CategoryEntity> GetCategories();
        void ReloadCategories();
    }
}
