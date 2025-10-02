using ConsoleTest.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.Validation
{
    internal interface IValidationObject
    {
        public DataSegment DataSegment { get; }
        public ICollection<ValidationResult> ValidationResults { get; }
        public bool IsValid => ValidationResults.Count == 0; //!! !ValidationResults.Any(x => x.ErrorLevel == ValidationErrorLevel.Error);
        public bool IsWarning => !IsValid && !ValidationResults.Any(x => x.ErrorLevel == ValidationErrorLevel.Error);
        public bool IsError => !IsValid && ValidationResults.Any(x => x.ErrorLevel == ValidationErrorLevel.Error);

        public IEnumerable<System.Reflection.PropertyInfo> GetDataFieldProperties();
        //!! public static virtual IValidationObject? Parse(string[]? fields) => throw new NotImplementedException("Call overridden Parse method in inherited types");

    }

}
