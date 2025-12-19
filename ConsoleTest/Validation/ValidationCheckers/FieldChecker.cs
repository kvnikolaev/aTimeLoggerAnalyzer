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

        protected override bool IsValidData(IValidationObject validationObject, out Func<IValidationObject, IValidationObject>? recoverWarninFunc, out string? validationText)
        {
            recoverWarninFunc = FieldIndex > 0 && FieldIndex < 4 ? RecoverTimeFields : null;
            validationText = null;
            var isNotNull = validationObject.GetDataFieldProperties()
                .Any(x => (x.GetCustomAttributes(typeof(DataFieldAttribute), false)[0] as DataFieldAttribute)!.Index == FieldIndex 
                && x.GetValue(validationObject) != null);

            return isNotNull;
        }

        public IValidationObject RecoverTimeFields(IValidationObject validationObject)
        {
            if (validationObject is not RecordVO || validationObject.DataSegment != this.DataSegment)
                throw new ArgumentException("Переданный аргумент не соответствует DataSegment проверки");

            var record = validationObject as RecordVO;
            RecordVO newRecord = (RecordVO)record!.ShallowCopy();

            var t = (record!.Duration == null, record.Begin == null, record.End == null);
            switch (t)
            {
                case (true, false, false):
                    if (record.Begin > record.End)
                        throw new InvalidOperationException("Начало позже конца");
                    newRecord.Duration = record.End - record.Begin;
                    return newRecord;
                case (false, true, false):
                    newRecord.Begin = record.End - record.Duration;
                    return newRecord;
                case (false, false, true):
                    newRecord.End = record.Begin + record.Duration;
                    return newRecord;
                default:
                    throw new InvalidOperationException("Недостаточно данных для восстановления промежутка времени");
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
