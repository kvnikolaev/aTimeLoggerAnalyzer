using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.DataManager
{
    //internal class _RecordsManager
    //{
    //    private IRecordsReaderManager _recordsReader;

    //    private DataModel.Header? _recordsHeader, _statisticsHeader;

    //    private List<DataModel.Record> _records;
    //    private List<DataModel.StatisticRecord> _statisticsRecords;

    //    public ParsingStateEnum ParsingState { get; private set; } = ParsingStateEnum.Empty;

    //    public _RecordsManager(StreamReader streamReader, int recordsCapacity = 0, int statisticsRecordsCapacity = 0)
    //    {
    //        _records = new List<DataModel.Record>(recordsCapacity);
    //        _statisticsRecords = new List<DataModel.StatisticRecord>(statisticsRecordsCapacity);

    //        _recordsReader = new CsvRecordReaderManager(streamReader);
    //    }

    //    public void ReadRecords()
    //    {
    //        this.ParsingState = ParsingStateEnum.RecordsHeader;
    //        _recordsHeader = _recordsReader.ReadRecordsHeader();
    //        // проверить Header

    //        this.ParsingState = ParsingStateEnum.Records;
    //        foreach (var record in _recordsReader.ReadRecords())
    //        {
    //            // ПРОВЕРИТЬ  record
    //            _records.Add(record);
    //        }
            
    //        this.ParsingState = ParsingStateEnum.RecordsToStatistics;
    //        //

    //        this.ParsingState = ParsingStateEnum.StatisticsHeader;
    //        _statisticsHeader = _recordsReader.ReadStatiscticsHeader();
    //        // проверка _statisticsHeader

    //        this.ParsingState = ParsingStateEnum.StatisticsRecords;
    //        foreach (var statistics in _recordsReader.ReadStatisticRecords())
    //        {
    //            // проверка statistics

    //            _statisticsRecords.Add(statistics);
    //        }

    //        this.ParsingState = ParsingStateEnum.End;
    //    }



    //    public enum ParsingStateEnum
    //    {
    //        Empty,
    //        RecordsHeader,
    //        Records,
    //        RecordsToStatistics,
    //        StatisticsHeader,
    //        StatisticsRecords,
    //        StatisticsTotal,
    //        End
    //    }

    //}
}
