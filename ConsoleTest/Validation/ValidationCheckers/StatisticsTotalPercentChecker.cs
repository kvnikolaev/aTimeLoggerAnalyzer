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

        protected override bool IsValidData(IValidationObject validationObject, out Func<IValidationObject, IValidationObject>? recoverWarninFunc, out string? validationText)
        {
            recoverWarninFunc = CalculateTotalPercent;
            validationText = null;
            if (validationObject is not StatisticsTotalVO || validationObject.DataSegment != this.DataSegment)
                throw new ArgumentException("Переданный аргумент не соответствует DataSegment проверки");

            var total = validationObject as StatisticsTotalVO;
            if (_dataModel.StatisticsPercentComplete == null)
                _dataModel.CalculateTotal();
            if (_dataModel.TotalCalculatedPercent != total!.Percent)
            {
                return false;
            }
            if (_dataModel.TotalCalculatedPercent != 100)
            {
                validationText = "Сумарный процент в статистике не равен 100%";
                return false;
            }
            
            return true;
        }

        public IValidationObject CalculateTotalPercent(IValidationObject validationObject)
        {
            if (validationObject is not StatisticsTotalVO || validationObject.DataSegment != this.DataSegment)
                throw new ArgumentException("Переданный аргумент не соответствует DataSegment проверки");

            var total = validationObject as StatisticsTotalVO;
            if (_dataModel.StatisticsPercentComplete == null || !_dataModel.StatisticsPercentComplete.Value)
                throw new InvalidOperationException("Не удалось пересчитать статистику");

            var newTotal = (StatisticsTotalVO)total.ShallowCopy();
            newTotal!.Percent = _dataModel.TotalCalculatedPercent;
            return newTotal;
        }
    }
}
