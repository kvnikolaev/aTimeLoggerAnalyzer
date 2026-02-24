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

        public override ValidationErrorLevel Level => ValidationErrorLevel.Warning;

        public override DataSegment DataSegment => DataSegment.StatisticsTotal;

        public override string ValidationText => "Значение в поле Всего не соответствует сумме продолжительностей в статистике";

        private DataModel.aTimeLoggerDataModel _dataModel;
        public StatisticsTotalDurationChecker(DataModel.aTimeLoggerDataModel dataModel)
        {
            _dataModel = dataModel;
        }

        protected override bool IsValidData(IValidationObject validationObject, out Func<IValidationObject, IValidationObject>? recoverWarninFunc, out string? validationText)
        {
            recoverWarninFunc = CalculateTotalDuration;
            validationText = null;
            if (validationObject is not StatisticsTotalVO || validationObject.DataSegment != this.DataSegment)
                throw new ArgumentException("Переданный аргумент не соответствует DataSegment проверки");

            var total = validationObject as StatisticsTotalVO;
            if (_dataModel.StatisticsDurationComplete == null)
                _dataModel.CalculateTotal();
            return _dataModel.TotalCalculatedDuration == total!.Duration;
        }

        public IValidationObject CalculateTotalDuration(IValidationObject validationObject)
        {
            if (validationObject is not StatisticsTotalVO || validationObject.DataSegment != this.DataSegment)
                throw new ArgumentException("Переданный аргумент не соответствует DataSegment проверки");

            var total = validationObject as StatisticsTotalVO;
            if (_dataModel.StatisticsDurationComplete == null || !_dataModel.StatisticsDurationComplete.Value)
                throw new InvalidOperationException("Не удалось пересчитать статистику");

            var newTotal = (StatisticsTotalVO)total!.ShallowCopy();
            newTotal.Duration = _dataModel.TotalCalculatedDuration;
            return newTotal;
        }
    }
}
