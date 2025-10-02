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

        public override bool UpdateValidationState(IValidationObject validationObject)
        {
            if (validationObject is not RecordVO || validationObject.DataSegment != this.DataSegment)
                throw new ArgumentException("Переданный аргумент не соответствует DataSegment проверки");

            var record = validationObject as RecordVO;
            if (record!.Begin > record.End)
            {
                record.ValidationResults.Add(new ValidationResult(Id, Level, ValidationText));
                return false;
            }
            return true;
        }
    }
}
