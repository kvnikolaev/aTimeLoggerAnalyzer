using aTimeLoggerDataStorage.DbEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aTimeLoggerDataStorage
{
    internal interface IActivityManager<TRowId>
    {
        TRowId AddActivity(ActivityEntity activity);
        ActivityEntity EditActivity(TRowId id, ActivityEntity activity);
        bool DeleteActivity(TRowId id);

        IEnumerable<ActivityEntity> GetActivities(DateTime begin, DateTime end);
        //IEnumerable<ActivityEntity> GetActivities(ActivityCategoryEntity category);
        //IEnumerable<ActivityEntity> GetActivities(Filter filter);
    }
}
