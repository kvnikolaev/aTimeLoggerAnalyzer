using ConsoleTest.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.Validation.ValidationCheckers
{
    internal class StatisticsTotalNumberOfFieldsChecker : ValidationChecker
    {
        public static Guid StaticId = Guid.NewGuid();
        public override Guid Id => StaticId;

        public override ValidationErrorLevel Level => ValidationErrorLevel.Warning;

        public override DataSegment DataSegment => DataSegment.StatisticsTotal;

        public override string ValidationText => "Отсутствует поле";

        public override bool UpdateValidationState(IValidationObject validationObject) //!! тот же код, что в StatisticsAnyFieldNullChecker
        {
            var nullFieldsIndices = validationObject.GetDataFieldProperties()
                .Where(x => x.GetValue(validationObject) == null)
                .Select(x => (x.GetCustomAttributes(typeof(DataFieldAttribute), false)[0] as DataFieldAttribute)?.Index)
                .ToArray();

            if (nullFieldsIndices != null && nullFieldsIndices.Length != 0)
            {
                var text = string.Format("{0} {1}", ValidationText, nullFieldsIndices[0] + 1);
                foreach (int index in nullFieldsIndices.AsSpan(1..))
                {
                    text += " и " + (index + 1);
                }

                validationObject.ValidationResults.Add(new ValidationResult(Id, Level, text));
                return false;
            }
            return true;
        }
    }
}
