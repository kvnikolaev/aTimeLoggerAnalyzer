using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.Validation.ValidationCheckers
{
    internal class StatisticsTotalPercentChecker : ValidationChecker
    {
        public static Guid StaticId = Guid.NewGuid();
        public override Guid Id => StaticId;

        public override ValidationErrorLevel Level => ValidationErrorLevel.Error;

        public override DataSegment DataSegment => DataSegment.StatisticsTotal;

        public override string ValidationText => "Сумарный процент в статистике не соответствует полю Итог";

        private DataModel.aTimeLoggerDataModel _dataModel;
        public StatisticsTotalPercentChecker(DataModel.aTimeLoggerDataModel dataModel)
        {
            this._dataModel = dataModel;
        }

        public override bool UpdateValidationState(IValidationObject validationObject)
        {
            if (validationObject is not StatisticsTotalVO || validationObject.DataSegment != this.DataSegment)
                throw new ArgumentException("Переданный аргумент не соответствует DataSegment проверки");

            var total = validationObject as StatisticsTotalVO;
            if (_dataModel.TotalCalculatedPercent != total.Percent)
            {
                total.ValidationResults.Add(new ValidationResult(Id, Level, ValidationText));
                return false;
            }
            if (_dataModel.TotalCalculatedPercent != 100)
            {
                total.ValidationResults.Add(new ValidationResult(Id, Level, "Сумарный процент в статистике не равен 100%"));
                return false;
            }

            return true;
        }
    }
}
