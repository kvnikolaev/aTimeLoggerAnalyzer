using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.Validation.ValidationCheckers
{
    internal abstract class ValidationChecker
    {
        public abstract Guid Id { get; }

        public abstract ValidationErrorLevel Level { get; }

        public abstract DataSegment DataSegment { get; }

        public abstract string ValidationText { get; }

        
        public void UpdateValidationState(IValidationObject validationObject)
        {
            var checkerResult = validationObject.ValidationResults.FirstOrDefault(x => x.CheckerId == this.Id);
            if (checkerResult != null)
            {
                validationObject.ValidationResults.Remove(checkerResult);
            }
            if (!IsValidData(validationObject, out Func<IValidationObject, IValidationObject>? recoverWarninFunc, out string? validationText))
                validationObject.ValidationResults.Add(new ValidationResult(this.Id, this.Level, validationText ?? this.ValidationText, recoverWarninFunc));

        }

        protected abstract bool IsValidData(IValidationObject validationObject, out Func<IValidationObject, IValidationObject>? recoverWarninFunc, out string? validationText);

        public override bool Equals(object? obj)
        {
            if (obj is not ValidationChecker) return false;
            var result = this.Id == (obj as ValidationChecker)!.Id;
            return result;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id);
        }
    }


}
