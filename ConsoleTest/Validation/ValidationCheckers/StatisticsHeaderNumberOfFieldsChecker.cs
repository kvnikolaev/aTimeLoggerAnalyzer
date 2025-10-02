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

        public override bool UpdateValidationState(IValidationObject validationObject)
        {
            var count = validationObject.GetDataFieldProperties()
                .Where(x => x.GetValue(validationObject) != null)
                .Count();

            if (count != aTimeLoggerDataModel.StatisticsHeaderFieldsCount)
            {
                validationObject.ValidationResults.Add(new ValidationResult(this.Id, this.Level, this.ValidationText));
                return false;
            }
            return true;
        }
    }
}
