using ConsoleTest.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.Validation.ValidationCheckers
{
    internal abstract class FieldChecker : ValidationChecker
    {
        public override DataSegment DataSegment => DataSegment.Records;

        public abstract int FieldIndex { get; }

        public override bool UpdateValidationState(IValidationObject validationObject)
        {
            var isNotNull = validationObject.GetDataFieldProperties()
                .Any(x => (x.GetCustomAttributes(typeof(DataFieldAttribute), false)[0] as DataFieldAttribute)!.Index == FieldIndex 
                && x.GetValue(validationObject) != null);
   
            if (!isNotNull)
            {
                validationObject.ValidationResults.Add(new ValidationResult(Id, Level, ValidationText, Level == ValidationErrorLevel.Warning ? RecoverTimeFields : null));
            }
            return isNotNull;
        }

        public bool RecoverTimeFields(IValidationObject validationObject)
        {
            if (validationObject is not RecordVO || validationObject.DataSegment != this.DataSegment)
                throw new ArgumentException("Переданный аргумент не соответствует DataSegment проверки");

            var record = validationObject as RecordVO;

            var t = (record!.Duration == null, record.Begin == null, record.End == null);
            switch (t)
            {
                case (true, false, false):
                    if (record.Begin > record.End)
                        throw new ArgumentException("Начало позже конца");
                    record.Duration = record.End - record.Begin;
                    return true;
                case (false, true, false):
                    record.Begin = record.End - record.Duration;
                    return true;
                case (false, false, true):
                    record.End = record.Begin + record.Duration;
                    return true;
                default:
                    throw new ArgumentException("Недостаточно данных для восстановления промежутка времени");
            }
        }
    }

    internal class RecordTypeChecker : FieldChecker
    {
        public override int FieldIndex => 0;

        public static Guid StaticId { get; } = Guid.NewGuid();
        public override Guid Id => StaticId;

        public override ValidationErrorLevel Level => ValidationErrorLevel.Error;

        public override string ValidationText => "Не указан тип активности.";
    }

    internal class RecordDurationChecker : FieldChecker
    {
        public override int FieldIndex => 1;

        public static Guid StaticId { get; } = Guid.NewGuid();
        public override Guid Id => StaticId;

        public override ValidationErrorLevel Level => ValidationErrorLevel.Warning;

        public override string ValidationText => "Не указана продолжительность";
    }

    internal class RecordBeginChecker : FieldChecker
    {
        public override int FieldIndex => 2;

        public static Guid StaticId { get; } = Guid.NewGuid();
        public override Guid Id => StaticId;

        public override ValidationErrorLevel Level => ValidationErrorLevel.Warning;

        public override string ValidationText => "Не указано время начала";
    }

    internal class RecordEndChecker : FieldChecker
    {
        public override int FieldIndex => 3;

        public static Guid StaticId { get; } = Guid.NewGuid();
        public override Guid Id => StaticId;

        public override ValidationErrorLevel Level => ValidationErrorLevel.Warning;

        public override string ValidationText => "Не указано время конца";
    }
}
