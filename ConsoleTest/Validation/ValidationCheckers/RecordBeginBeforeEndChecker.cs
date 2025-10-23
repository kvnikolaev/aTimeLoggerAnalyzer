using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.Validation.ValidationCheckers
{
    internal class RecordBeginBeforeEndChecker : ValidationChecker
    {
        public static Guid StaticId = Guid.NewGuid();
        public override Guid Id => StaticId;

        public override ValidationErrorLevel Level => ValidationErrorLevel.Error;

        public override DataSegment DataSegment => DataSegment.Records;

        public override string ValidationText => "Время начала должна быть раньше конца";

        protected override bool IsValidData(IValidationObject validationObject, out Func<IValidationObject, IValidationObject>? recoverWarninFunc, out string? validationText)
        {
            recoverWarninFunc = null;
            validationText = null;
            if (validationObject is not RecordVO || validationObject.DataSegment != this.DataSegment)
                throw new ArgumentException("Переданный аргумент не соответствует DataSegment проверки");

            var record = validationObject as RecordVO;
            return !(record!.Begin > record.End);
        }
    }
}
