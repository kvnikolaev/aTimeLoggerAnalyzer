using ConsoleTest.Validation;
using ConsoleTest.Validation.ValidationCheckers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.DataModel
{
    internal class aTimeLoggerDataModel
    {
        public const int RecoredHeaderFieldsCount = 5;
        public const int StatisticsHeaderFieldsCount = 3;

        private List<IValidationObject> _records;
        public List<IValidationObject> Records => _records;

        public bool? StatisticsDurationComplete { get; private set; }
        public TimeSpan TotalCalculatedDuration { get; private set; }

        public bool? StatisticsPercentComplete { get; private set; }
        public double TotalCalculatedPercent { get; private set; }

        public List<ValidationChecker> ValidationRules { private set; get; }

        public aTimeLoggerDataModel(int recordsCapacity = 0)
        {
            _records = new List<IValidationObject>(recordsCapacity);
            InitValidationRules();
        }

        private void InitValidationRules()
        {
            ValidationRules = new List<ValidationChecker>
            {
                new EmptyFieldsChecker(),
                new HeaderNumberOfFieldsChecker(),
                new RecordTypeChecker(),
                new RecordDurationChecker(),
                new RecordBeginChecker(),
                new RecordEndChecker(),
                new RecordBeginBeforeEndChecker(),
                new RecordCanRestoreFieldsChecker(),
                new RecordDurationIsDiffBeginEndChecker(),
                new StatisticsHeaderNumberOfFieldsChecker(),
                new StatisticsAnyFieldNullChecker(),
                new StatisticsTotalNumberOfFieldsChecker(),
                new StatisticsTotalDurationChecker(this),
                new StatisticsTotalPercentChecker(this),



            };

        }

        public void AddAndValidate(IValidationObject validationObject)
        {
            // перенес в CalculateTotal()
            //if (validationObject is StatisticsRecordVO statistics)
            //{
            //    if (statistics.Duration != null) TotalCalculatedDuration += statistics.Duration.Value;
            //    if (statistics.Percent != null) TotalCalculatedPercent += statistics.Percent.Value;
            //}

            CheckRules(validationObject);
            _records.Add(validationObject);
        }

        public void EditAndValidate(int index, IValidationObject newRecord)
        {
            newRecord.Index = index;
            CheckRules(newRecord);
            _records[index] = newRecord;
        }

        private void CheckRules(IValidationObject validationObject)
        {
            foreach (var rule in ValidationRules.Where(r => r.DataSegment == validationObject.DataSegment))
            {
                rule.UpdateValidationState(validationObject);
            }
        }

        //!! тесты: нет полей статистики, сумма продолжительностей
        // вызывается только в чекерах
        public void CalculateTotal()
        {
            StatisticsDurationComplete = null;
            StatisticsPercentComplete = null;
            TotalCalculatedDuration = new TimeSpan();
            TotalCalculatedPercent = 0;
            
            var statistics = _records.Where(r => r.DataSegment == DataSegment.StatisticsRecords);
            foreach (var record in statistics)
            {
                var stat = record as StatisticsRecordVO;
                if (stat!.Duration == null)
                    StatisticsDurationComplete = false;
                else
                    TotalCalculatedDuration += stat.Duration.Value;
                if (stat.Percent == null)
                    StatisticsPercentComplete = false;
                else
                    TotalCalculatedPercent += stat.Percent.Value;
            }
            if (StatisticsDurationComplete != false) StatisticsDurationComplete = true;
            if (StatisticsPercentComplete != false) StatisticsPercentComplete = true;

        }

    }
}
