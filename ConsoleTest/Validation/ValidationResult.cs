using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.Validation
{
    internal class ValidationResult : IEquatable<ValidationResult>
    {
        public ValidationErrorLevel ErrorLevel { get; private set; }

        public string Text { get; private set; }

        public Guid CheckerId { get; private set; }

        public bool HaveFixFunc => FixWarningFunc != null;

        public Func<IValidationObject, bool>? FixWarningFunc { get; private set; }

        public ValidationResult(Guid checkerId, ValidationErrorLevel level, string text, Func<IValidationObject, bool>? fixWarning = null)
        {
            this.CheckerId = checkerId;
            this.ErrorLevel = level;
            this.Text = text;
            this.FixWarningFunc = fixWarning;
        }

        public static ValidationResult CreateFromChecker(ValidationCheckers.ValidationChecker checker)
        {
            return new ValidationResult(checker.Id, checker.Level, checker.ValidationText);
        }

        //public bool TryRecoverWarning()
        //{
        //    if (!CanFixWarning) return false;


        //}

        public bool Equals(ValidationResult? other)
        {
            if (other == null) return false;
            return this.CheckerId == other.CheckerId;
        }

        public override bool Equals(object? obj)
        {
            return obj is ValidationResult && Equals(obj as ValidationResult);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(CheckerId);
        }

        public override string ToString()
        {
            return string.Format("{0}: {1}", ErrorLevel, Text);
        }
    }
}
