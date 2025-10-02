using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.Validation.ValidationCheckers
{
    internal interface ICreateValidationResult //!! нах оно тут
    {
        static abstract ValidationResult CreateValidationResult();
    }
}
