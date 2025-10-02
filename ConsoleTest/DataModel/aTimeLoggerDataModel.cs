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

        public TimeSpan TotaCalculatedlDuration { get; private set; }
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
            if (validationObject is StatisticsRecordVO statistics)
            {
                if (statistics.Duration != null) TotaCalculatedlDuration += statistics.Duration.Value;
                if (statistics.Percent != null) TotalCalculatedPercent += statistics.Percent.Value;
            }

            CheckRules(validationObject);
            _records.Add(validationObject);
        }

        private void CheckRules(IValidationObject validationObject)
        {
            foreach (var rule in ValidationRules.Where(r => r.DataSegment == validationObject.DataSegment))
            {
                rule.UpdateValidationState(validationObject);
            }
        }

    }
}
