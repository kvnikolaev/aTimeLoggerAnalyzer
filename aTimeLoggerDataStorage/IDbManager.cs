using aTimeLoggerDataStorage.Common;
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
        PeriodDataDto GetPeriodData(DateTime begin, DateTime end);

        TRowId AddActivity(ActivityDto activity);

        bool AddBatchActivities(IEnumerable<ActivityDto> activities);

        IEnumerable<ActivityDto> GetActivities(DateTime begin, DateTime end);
        IEnumerable<ActivityDto> GetActivities(ActivityFilter filter);

        int DeleteActivity(params TRowId[] ids);

        IEnumerable<string> GetCategories();

        bool SetHeaders(HeadersDto headers);

        HeadersDto GetHeaders();

        bool Clear();
    }
}
