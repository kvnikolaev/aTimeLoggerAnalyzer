using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.Validation.ValidationCheckers
{
    internal class NumberOfFieldsChecker : HeaderNumberOfFieldsChecker
    {
        public override DataSegment DataSegment => DataSegment.Records;
        public override ValidationErrorLevel Level => ValidationErrorLevel.Warning;
    }
}
