using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.Validation.ValidationCheckers
{
    internal class RecordDurationIsDiffBeginEndChecker : ValidationChecker
    {
        public static Guid StaticId = Guid.NewGuid();
        public override Guid Id => StaticId;

        public override ValidationErrorLevel Level => ValidationErrorLevel.Error;

        public override DataSegment DataSegment => DataSegment.Records;

        public override string ValidationText => "Продолжительность не соответсвует разнице конца и начала";

        protected override bool IsValidData(IValidationObject validationObject, out Func<IValidationObject, IValidationObject>? recoverWarninFunc, out string? validationText)
        {
            recoverWarninFunc = null;
            validationText = null;
            if (validationObject is not RecordVO || validationObject.DataSegment != this.DataSegment) 
                throw new ArgumentException("Переданный аргумент не соответствует DataSegment проверки");

            var record = validationObject as RecordVO;
            if (record!.End is null || record.Begin is null || record.Duration is null) 
                return true; //!! покрываетися другими чекерами

            var span = record!.End - record.Begin;
            return record.Duration.Equals(span);
        }
    }
}
