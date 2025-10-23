using ConsoleTest.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.Validation.ValidationCheckers
{
    /// <summary>
    /// 
    /// </summary>
    internal class HeaderNumberOfFieldsChecker : ValidationChecker
    {
        public static Guid StaticId { get; } = Guid.NewGuid();
        public override Guid Id => StaticId;

        public override ValidationErrorLevel Level => ValidationErrorLevel.Warning;

        public override DataSegment DataSegment => DataSegment.RecordsHeader;

        public override string ValidationText => string.Format("Число полей не {0}.", aTimeLoggerDataModel.RecoredHeaderFieldsCount);

        protected override bool IsValidData(IValidationObject validationObject, out Func<IValidationObject, IValidationObject>? recoverWarninFunc, out string? validationText)
        {
            recoverWarninFunc = null;
            validationText = null;
            var count = validationObject.GetDataFieldProperties()
                .Where(x => x.GetValue(validationObject) != null)
                .Count();

            return count == aTimeLoggerDataModel.RecoredHeaderFieldsCount;
        }
    }

}
