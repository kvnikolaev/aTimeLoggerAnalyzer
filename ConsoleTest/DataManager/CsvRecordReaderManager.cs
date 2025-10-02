using ConsoleTest.DataModel;
using CsvHelper.Configuration;
using CsvHelper;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.DataManager
{
    //internal class CsvRecordReaderManager : IRecordsReaderManager
    //{
    //    private CsvReader _parser;

    //    public CsvRecordReaderManager(StreamReader inputReader)
    //    {
    //        var config = new CsvConfiguration(System.Globalization.CultureInfo.InvariantCulture)
    //        {
    //            HasHeaderRecord = true,
    //            IgnoreBlankLines = false,
    //            MissingFieldFound = null
    //        };
    //        _parser = new CsvReader(inputReader, config);
    //    }

    //    public Header ReadRecordsHeader()
    //    {
    //        return ReadHeader(HeaderType.Records);
    //    }

    //    public IEnumerable<Record> ReadRecords()
    //    {
    //        while (_parser.Read())
    //        {
    //            if (string.IsNullOrWhiteSpace(_parser.Parser.RawRecord))
    //                yield break;

    //            var record = _parser.GetRecord<DataModel.Record>();
    //            yield return record;
    //        }
    //    }


    //    public Header ReadStatiscticsHeader()
    //    {
    //        return ReadHeader(HeaderType.Statistics);
    //    }


    //    public IEnumerable<StatisticRecord> ReadStatisticRecords()
    //    {
    //        while (_parser.Read())
    //        {
    //            if (string.IsNullOrWhiteSpace(_parser.Parser.RawRecord))
    //                yield break;

    //            var statisticsRecord = _parser.GetRecord<DataModel.StatisticRecord>();
    //            yield return statisticsRecord;
    //        }
    //    }

    //    private Header ReadHeader(DataModel.HeaderType headerType)
    //    {
    //        _parser.Read();
    //        try
    //        {
    //            _parser.ReadHeader();
    //        }
    //        catch (ReaderException e)
    //        {
    //            //!! logger?
    //        }

    //        return new DataModel.Header { Columns = _parser.HeaderRecord, HeaderType = headerType };
    //    }
    //}
}
