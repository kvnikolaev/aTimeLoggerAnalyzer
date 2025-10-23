using ConsoleTest.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.Validation.ValidationCheckers
{
    internal class StatisticsHeaderNumberOfFieldsChecker : ValidationChecker
    {
        public static Guid StaticId = Guid.NewGuid();
        public override Guid Id => StaticId;

        public override ValidationErrorLevel Level => ValidationErrorLevel.Warning;

        public override DataSegment DataSegment => DataSegment.StatisticsHeader;

        public override string ValidationText => string.Format("Число полей не {0}.", aTimeLoggerDataModel.StatisticsHeaderFieldsCount);

        protected override bool IsValidData(IValidationObject validationObject, out Func<IValidationObject, IValidationObject>? recoverWarninFunc, out string? validationText)
        {
            recoverWarninFunc = null;
            validationText = null;
            var count = validationObject.GetDataFieldProperties()
                .Where(x => x.GetValue(validationObject) != null)
                .Count();

            return count == aTimeLoggerDataModel.StatisticsHeaderFieldsCount;
        }
    }
}
