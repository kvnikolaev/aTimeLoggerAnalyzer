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

        protected override bool IsValidData(IValidationObject validationObject, out Func<IValidationObject, IValidationObject>? recoverWarninFunc, out string? validationText)
        {
            recoverWarninFunc = null;
            validationText = null;
            var canRestoreIfOnlyOneCheckerFailed = new[]
            {
                RecordDurationChecker.StaticId,
                RecordBeginChecker.StaticId,
                RecordEndChecker.StaticId,
            };

            var checkFailCount = validationObject.ValidationResults.Count(x => canRestoreIfOnlyOneCheckerFailed.Contains(x.CheckerId));
            return !(checkFailCount > 1);
        }
    }
}
