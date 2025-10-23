using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.Validation.ValidationCheckers
{
    internal class EmptyFieldsChecker : ValidationChecker
    {
        public static Guid StaticId { get; } = Guid.NewGuid();
        public override Guid Id => StaticId;

        public override ValidationErrorLevel Level => ValidationErrorLevel.Error;

        public override DataSegment DataSegment => DataSegment.All;

        public override string ValidationText => "Пустая запись";

        protected override bool IsValidData(IValidationObject validationObject, out Func<IValidationObject, IValidationObject>? recoverWarninFunc, out string? validationText)
        {
            recoverWarninFunc = null;
            validationText = null;
            var anyNotNull = validationObject.GetDataFieldProperties()
                .Any(x => x.GetValue(validationObject) != null);
            return anyNotNull;
        }
    }
}
