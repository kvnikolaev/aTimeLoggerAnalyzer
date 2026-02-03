using aTimeLoggerDataStorage.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aTimeLoggerDataStorage
{
    internal interface IBdManager<TRowId>
    {
        //void OnStart(); //!! нужно ли в интерфейсе

        //IActivityManager<TRowId> Activities { get; }

        //ICategoryManager<TRowId> Categories { get; }

        int AddActivity(ActivityDto activity);

        IEnumerable<ActivityDto> GetActivities(DateTime begin, DateTime end);

        IEnumerable<string> GetCategories();
    }
}
