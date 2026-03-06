using aTimeLoggerDataStorage.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aTimeLoggerDataStorage
{
    public interface IDbManager<TRowId>
    {
        //void OnStart(); //!! нужно ли в интерфейсе

        TRowId AddActivity(ActivityDto activity);

        IEnumerable<ActivityDto> GetActivities(DateTime begin, DateTime end);

        int DeleteActivity(params TRowId[] ids);

        IEnumerable<string> GetCategories();

        void SetHeaders(HeadersDto headers);

        HeadersDto GetHeaders();
    }
}
