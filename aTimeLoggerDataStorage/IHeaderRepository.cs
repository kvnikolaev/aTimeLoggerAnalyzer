using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aTimeLoggerDataStorage
{
    internal interface IHeaderRepository<TRowId>
    {
        void SetHeaders(string[]? activityHeaders, string[]? statisticsHeader);
        (string[]? activityHeader, string[]? statisticsHeader) GetHeaders();
        void Clear(DbConnection connection, DbTransaction transaction);
    }
}
