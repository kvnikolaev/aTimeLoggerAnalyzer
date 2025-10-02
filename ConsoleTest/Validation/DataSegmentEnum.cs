using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.Validation
{
    internal enum DataSegment
    {
        RecordsHeader,
        Records,
        StatisticsHeader,
        StatisticsRecords,
        StatisticsTotal,
        All
    }
}
