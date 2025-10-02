using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.Validation
{
    internal class ValidationObjectFactory
    {
        private Dictionary<ParsingStateEnum, Func<string[]?, IValidationObject>> _parsingHandlers;

        public ParsingStateEnum ParsingState { get; private set; } = ParsingStateEnum.None;

        public bool HasHeader { get; set; } = true;
        public int RecordsReaded { get; set; } = 0;

        public ValidationObjectFactory()
        {
            InitializeParsingHandlers();
        }

        private void InitializeParsingHandlers()
        {
            _parsingHandlers = new Dictionary<ParsingStateEnum, Func<string[]?, IValidationObject>>
            {
                { ParsingStateEnum.RecordsHeader, RecordsHeaderVO.Parse },
                { ParsingStateEnum.Records, RecordVO.Parse },
                { ParsingStateEnum.StatisticsHeader, StatisticsHeaderVO.Parse },
                { ParsingStateEnum.StatisticsRecords, StatisticsRecordVO.Parse },
                { ParsingStateEnum.StatisticsTotal, StatisticsTotalVO.Parse }
            };
        }

        public IValidationObject Parse(string[]? fields)
        {
            return this.Parse(fields, this.ParsingState);
        }

        public IValidationObject Parse(string[]? fields, ParsingStateEnum state)
        {
            if (!_parsingHandlers.Keys.Contains(ParsingState))
                throw new KeyNotFoundException("Handler not found for current parsing state.");

            var parsed = _parsingHandlers[ParsingState](fields);
            if (parsed != null) RecordsReaded++;
            return parsed;
        }


        public void UpdateParsingState(string[]? fields)
        {
            switch (ParsingState)
            {
                case ParsingStateEnum.None:
                    FromNoneToRecordsHeader(fields);
                    break;
                case ParsingStateEnum.RecordsHeader:
                    FromRecordsHeaderToRecords(fields);
                    break;
                case ParsingStateEnum.Records:
                    FromRecordsToStatisticsHeader(fields);
                    break;
                case ParsingStateEnum.StatisticsHeader:
                    FromStatisticsHeaderToStatisticsRecords(fields);
                    break;
                case ParsingStateEnum.StatisticsRecords:
                    FromStatisticsRecordsToStatisticsTotal(fields);
                    break;
                case ParsingStateEnum.StatisticsTotal:
                    FromStatisticsTotalToEnd(fields);
                    break;

            }
        }

        #region state transitions
        private void FromNoneToRecordsHeader(string[]? fields)
        {
            if (fields != null) ParsingState = ParsingStateEnum.RecordsHeader;
            // добавить проверку на соответствие количества полей заголовку
        }

        private void FromRecordsHeaderToRecords(string[]? fields)
        {
            if (HasHeader && RecordsReaded == 1)
                ParsingState = ParsingStateEnum.Records;
        }

        private void FromRecordsToStatisticsHeader(string[]? fields)
        {
            if (fields != null && fields.Length == 3)
                ParsingState = ParsingStateEnum.StatisticsHeader;
        }
        private void FromStatisticsHeaderToStatisticsRecords(string[]? fields)
        {
            ParsingState = ParsingStateEnum.StatisticsRecords; //!!
        }
        private void FromStatisticsRecordsToStatisticsTotal(string[]? fields)
        {
            if (fields != null && fields.Length == 3 &&
                fields[0] == "Всего")
            {
                ParsingState = ParsingStateEnum.StatisticsTotal;
            }
        }
        private void FromStatisticsTotalToEnd(string[]? fields)
        {
            ParsingState = ParsingStateEnum.End;
        }
        #endregion


        public enum ParsingStateEnum
        {
            None,
            RecordsHeader,
            Records,
            RecordsToStatistics,
            StatisticsHeader,
            StatisticsRecords,
            StatisticsTotal,
            End
        }
    }
}
