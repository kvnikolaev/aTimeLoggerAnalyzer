using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.Validation.ValidationCheckers
{
    internal interface IValidationChecker//!! тоже не нужно
    {
        //abstract static Guid Id { get; }

        //abstract static ValidationErrorLevel Level { get; }

        //abstract static DataSegment DataSegment { get; }

        //abstract static string ValidationText { get; }


        //bool UpdateValidationState(IValidationObject validationObject);

        //static ValidationResult CreateValidationResult()
        //{
        //    return new ValidationResult(Id, Level, ValidationText);
        //}

        //public override bool Equals(object? obj)
        //{
        //    if (obj is not ValidationChecker) return false;
        //    var result = this.Id == (obj as ValidationChecker)!.Id;
        //    return result;
        //}

        //public override int GetHashCode()
        //{
        //    return HashCode.Combine(Id);
        //}

    }
}
