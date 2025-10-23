using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.Validation
{
    internal class ValidationObjectFactory
    {
        private Dictionary<DataSegment, Func<string[]?, IValidationObject>> _parsingHandlers;

        public DataSegment? ParsingState { get; private set; } = null;

        public bool HasHeader { get; set; } = true;
        public int RecordsReaded { get; set; } = 0;

        public ValidationObjectFactory()
        {
            InitializeParsingHandlers();
        }

        private void InitializeParsingHandlers()
        {
            _parsingHandlers = new Dictionary<DataSegment, Func<string[]?, IValidationObject>>
            {
                { DataSegment.RecordsHeader, RecordsHeaderVO.Parse },
                { DataSegment.Records, RecordVO.Parse },
                { DataSegment.StatisticsHeader, StatisticsHeaderVO.Parse },
                { DataSegment.StatisticsRecords, StatisticsRecordVO.Parse },
                { DataSegment.StatisticsTotal, StatisticsTotalVO.Parse }
            };
        }

        public IValidationObject Parse(string[]? fields)
        {
            if (ParsingState == null) throw new InvalidOperationException("Parsing state not updated.");

            RecordsReaded++;
            return this.Parse(fields, this.ParsingState.Value);
        }

        public IValidationObject Parse(string[]? fields, DataSegment dataSegment)
        {
            if (!_parsingHandlers.Keys.Contains(dataSegment))
                throw new KeyNotFoundException("Handler not found for current parsing state.");

            var parsed = _parsingHandlers[dataSegment](fields);
            return parsed;
        }


        public void UpdateParsingState(string[]? fields)
        {
            switch (ParsingState)
            {
                case null:
                    FromNoneToRecordsHeader(fields);
                    break;
                case DataSegment.RecordsHeader:
                    FromRecordsHeaderToRecords(fields);
                    break;
                case DataSegment.Records:
                    FromRecordsToStatisticsHeader(fields);
                    break;
                case DataSegment.StatisticsHeader:
                    FromStatisticsHeaderToStatisticsRecords(fields);
                    break;
                case DataSegment.StatisticsRecords:
                    FromStatisticsRecordsToStatisticsTotal(fields);
                    break;
                case DataSegment.StatisticsTotal:
                    FromStatisticsTotalToEnd(fields);
                    break;
            }
        }

        #region state transitions
        private void FromNoneToRecordsHeader(string[]? fields)
        {
            if (fields != null) ParsingState = DataSegment.RecordsHeader;
            // добавить проверку на соответствие количества полей заголовку
        }

        private void FromRecordsHeaderToRecords(string[]? fields)
        {
            if (HasHeader && RecordsReaded == 1)
                ParsingState = DataSegment.Records;
        }

        
        private void FromRecordsToStatisticsHeader(string[]? fields)
        {
            if (fields != null && fields.Length == 3)
                ParsingState = DataSegment.StatisticsHeader;
        }
        private void FromStatisticsHeaderToStatisticsRecords(string[]? fields)
        {
            ParsingState = DataSegment.StatisticsRecords; //!!
        }
        private void FromStatisticsRecordsToStatisticsTotal(string[]? fields)
        {
            if (fields != null && fields.Length == 3 &&
                fields[0] == "Всего")
            {
                ParsingState = DataSegment.StatisticsTotal;
            }
        }
        private void FromStatisticsTotalToEnd(string[]? fields)
        {
            ParsingState = null;
        }
        #endregion

    }
}
