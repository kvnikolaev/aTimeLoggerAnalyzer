using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.Validation.ValidationCheckers
{
    internal class StatisticsTotalDurationChecker : ValidationChecker
    {
        public static Guid StaticId = Guid.NewGuid();
        public override Guid Id => StaticId;

        public override ValidationErrorLevel Level => ValidationErrorLevel.Error;

        public override DataSegment DataSegment => DataSegment.StatisticsTotal;

        public override string ValidationText => "Сумарная продолжительности в статистике не соответствует полю Итог";

        private DataModel.aTimeLoggerDataModel _dataModel;
        public StatisticsTotalDurationChecker(DataModel.aTimeLoggerDataModel dataModel)
        {
            _dataModel = dataModel;
        }

        public override bool UpdateValidationState(IValidationObject validationObject)
        {
            if (validationObject is not StatisticsTotalVO || validationObject.DataSegment != this.DataSegment)
                throw new ArgumentException("Переданный аргумент не соответствует DataSegment проверки");

            var total = validationObject as StatisticsTotalVO;
            if (_dataModel.TotaCalculatedlDuration != total.Duration)
            {
                total.ValidationResults.Add(new ValidationResult(Id, Level, ValidationText));
                return false;
            }
            return true;
        }
    }
}
