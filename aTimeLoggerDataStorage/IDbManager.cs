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

        TRowId AddActivity(ActivityDto activity);

        bool AddBatchActivities(IEnumerable<ActivityDto> activities);

        void RemoveEverything();

        IEnumerable<ActivityDto> GetActivities(DateTime begin, DateTime end);

        int DeleteActivity(params TRowId[] ids);

        IEnumerable<string> GetCategories();

        void SetHeaders(HeadersDto headers);

        HeadersDto GetHeaders();
    }
}
