using ConsoleTest.Validation;
using ConsoleTest.Validation.ValidationCheckers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordsValidatorTests
{
    internal class ValidationCheckersRestoreMethods
    {
        static IEnumerable<IValidationObject> RecordNullFieldsCases()
        {
            // тест на null
            yield return new RecordVO { Type = "SomeType", Duration = null, Begin = null, End = null };
            // на Begin > end 
            yield return new RecordVO { Type = "SomeType", Duration = null, Begin = DateTime.Parse("2020-02-02 19:22:51"), End = DateTime.Parse("2020-02-02 19:19:07") };
            // на каждый отсут. параметр
            yield return new RecordVO { Type = "SomeType", Duration = TimeSpan.FromMinutes(6), Begin = DateTime.Parse("2020-02-02 19:12:51"), End = null };
            yield return new RecordVO { Type = "SomeType", Duration = TimeSpan.FromMinutes(6), Begin = null, End = DateTime.Parse("2020-02-02 19:19:07") };
            yield return new RecordVO { Type = "SomeType", Duration = null, Begin = DateTime.Parse("2020-02-02 19:12:51"), End = DateTime.Parse("2020-02-02 19:19:07") };
            // на отсутствие типа
            yield return new RecordVO { Type = null, Duration = TimeSpan.FromMinutes(6), Begin = DateTime.Parse("2020-02-02 19:12:51"), End = DateTime.Parse("2020-02-02 19:19:07") };
        }

        [TestCaseSource(nameof(RecordNullFieldsCases))]
        public void RecordRecoverTimeFields(IValidationObject record)
        {
            FieldChecker[] fieldsCheckers = new FieldChecker[]
            {
                new RecordTypeChecker(),
                new RecordDurationChecker(),
                new RecordBeginChecker(),
                new RecordEndChecker()
            };

            foreach (var checker in fieldsCheckers)
                checker.UpdateValidationState(record);

            foreach (var validationResult in record.ValidationResults)
            {
                if (validationResult.HaveFixFunc)
                {
                    var result = validationResult.FixWarningFunc!.Invoke(record);
                }
            }

            foreach (var checker in fieldsCheckers)
                checker.UpdateValidationState(record);
            record.ValidationResults.Should().BeEmpty();
        }
    }
}
