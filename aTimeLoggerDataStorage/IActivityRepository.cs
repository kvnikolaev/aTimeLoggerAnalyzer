using aTimeLoggerDataStorage.DbEntities;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aTimeLoggerDataStorage
{
    internal interface IActivityRepository<TRowId>
    {
        TRowId AddActivity(ActivityEntity activity, DbConnection connection, DbTransaction transaction);
        void AddBatchActivities(IEnumerable<ActivityEntity> activities, DbConnection connection, DbTransaction transaction);
        ActivityEntity EditActivity(TRowId id, ActivityEntity activity);
        int DeleteActivity(params TRowId[] ids);
        void Clear(DbConnection connection, DbTransaction transaction);

        IEnumerable<ActivityEntity> GetActivities(DateTime begin, DateTime end, DbConnection connection, DbTransaction transaction);
        //IEnumerable<ActivityEntity> GetActivities(ActivityCategoryEntity category);
        //IEnumerable<ActivityEntity> GetActivities(Filter filter);
    }
}
