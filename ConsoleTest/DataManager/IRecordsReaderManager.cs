using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.DataManager
{
    internal interface IRecordsReaderManager
    {
        public IEnumerable<string[]?> ReadRecords();

        //public DataModel.Header ReadRecordsHeader();
        //public IEnumerable<DataModel.Record> ReadRecords();
        //public DataModel.Header ReadStatiscticsHeader();
        //public IEnumerable<DataModel.StatisticRecord> ReadStatisticRecords();

    }
}
