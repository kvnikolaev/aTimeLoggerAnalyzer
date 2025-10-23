using ConsoleTest.DataModel;
using ConsoleTest.Validation.ValidationCheckers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.Validation
{
    /// <summary>
    /// string Type, TimeSpan Duration, DateTime Begin, DateTime End, string Comment
    /// </summary>
    internal class RecordVO : ValidationObject<RecordVO>
    {
        [DataField(0)]
        public string? Type { get; set; }
        [DataField(1)]
        public TimeSpan? Duration { get; set; }
        [DataField(2)]
        public DateTime? Begin { get; set; }
        [DataField(3)]
        public DateTime? End { get; set; }
        [DataField(4)]
        public string? Comment { get; set; }

        public override DataSegment DataSegment => DataSegment.Records;

        public static IValidationObject Parse(string[]? fields)
        {
            var result = new RecordVO();
            if (fields == null || fields.Length != aTimeLoggerDataModel.RecoredHeaderFieldsCount)
                return result;

            if (!string.IsNullOrWhiteSpace(fields[0]))
                result.Type = fields[0];

            if (TimeSpan.TryParse(fields[1], out TimeSpan duration))
                result.Duration = duration;
            
            if (DateTime.TryParse(fields[2], out DateTime begin))
                result.Begin = begin;
            
            if (DateTime.TryParse(fields[3], out DateTime end))
                result.End = end;
            
            result.Comment = fields[4];
            result.OriginFields = fields;
            return result;
        }

        public override bool Equals(RecordVO? other)
        {
            var baseFields = base.Equals(other);
            var newFields = Type == other!.Type &&
                            Duration == other.Duration &&
                            Begin == other.Begin &&
                            End == other.End;
            return baseFields && newFields;
        }

        public override bool Equals(object? obj)
        {
            return obj is RecordVO && Equals(obj as RecordVO);
        }

        //public static IValidationObject Parse(string[]? fields)
        //{
        //    var result = new RecordVO();

        //    if (fields == null)
        //    {
        //        result._validationResult.Add(new ValidationResult(EmptyFieldsChecker.StaticId, ValidationErrorLevel.Error, "Пустая запись"));
        //        return result;
        //    }

        //    if (fields.Length != 5)
        //    {
        //        result._validationResult.Add(new ValidationResult(NumberOfFieldsChecker.StaticId, ValidationErrorLevel.Error, "Число полей не 5"));
        //        return result;
        //    }

        //    if (!string.IsNullOrWhiteSpace(fields[0]))
        //    {
        //        result.Type = fields[0];
        //    }
        //    else
        //    {
        //        result._validationResult.Add(new ValidationResult(RecordTypeChecker.StaticId, ValidationErrorLevel.Error, "Не указан тип"));
        //    }

        //    if (TimeSpan.TryParse(fields[1], out TimeSpan duration))
        //    {
        //        result.Duration = duration;
        //    }
        //    else
        //    {
        //        result._validationResult.Add(new ValidationResult(RecordDurationChecker.StaticId, ValidationErrorLevel.Warning, "Не указана продолжительность"));
        //    }

        //    if (DateTime.TryParse(fields[2], out DateTime begin))
        //    {
        //        result.Begin = begin;
        //    }
        //    else
        //    {
        //        result._validationResult.Add(new ValidationResult(RecordBeginChecker.StaticId, ValidationErrorLevel.Error, "Отсутвует время начала"));
        //    }

        //    if (DateTime.TryParse(fields[3], out DateTime end))
        //    {
        //        result.End = end;
        //    }
        //    else
        //    {
        //        result._validationResult.Add(new ValidationResult(RecordEndChecker.StaticId, ValidationErrorLevel.Error, "Отсутствует время конца"));
        //    }

        //    result.Comment = fields[4];

        //    return result;
        //}

    }
}
