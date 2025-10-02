using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.Validation.ValidationCheckers
{
    internal class RecordCanRestoreFieldsChecker : ValidationChecker
    {
        public static Guid StaticId { get; } = Guid.NewGuid();
        public override Guid Id => StaticId;

        public override ValidationErrorLevel Level => ValidationErrorLevel.Error;

        public override DataSegment DataSegment => DataSegment.Records;

        public override string ValidationText => "Указанных данных не хватает, чтобы восстановить время активности";

        public override bool UpdateValidationState(IValidationObject validationObject)
        {
            var canRestoreIfOnlyOneCheckerFailed = new[]
            {
                RecordDurationChecker.StaticId,
                RecordBeginChecker.StaticId,
                RecordEndChecker.StaticId,
            };

            if (validationObject.ValidationResults.Count(x => canRestoreIfOnlyOneCheckerFailed.Contains(x.CheckerId)) > 1)
            {
                validationObject.ValidationResults.Add(new ValidationResult(Id, Level, ValidationText));
                return false;
            }
            return true;
        }
    }
}
