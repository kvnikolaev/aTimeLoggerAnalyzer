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
        static IEnumerable<IValidationObject> RecordRecoverFieldsCases()
        {
            // на каждый отсут. параметр
            yield return new RecordVO { Type = "SomeType", Duration = TimeSpan.Parse("00:06:16"), Begin = DateTime.Parse("2020-02-02 19:12:51"), End = null };
            yield return new RecordVO { Type = "SomeType", Duration = TimeSpan.Parse("00:06:16"), Begin = null, End = DateTime.Parse("2020-02-02 19:19:07") };
            yield return new RecordVO { Type = "SomeType", Duration = null, Begin = DateTime.Parse("2020-02-02 19:12:51"), End = DateTime.Parse("2020-02-02 19:19:07") };
        }

        [TestCaseSource(nameof(RecordRecoverFieldsCases))]
        public void RecordRecoverTimeFields_Recover(IValidationObject record)
        {
            var expected = new RecordVO { Type = "SomeType", Duration = TimeSpan.Parse("00:06:16"), Begin = DateTime.Parse("2020-02-02 19:12:51"), End = DateTime.Parse("2020-02-02 19:19:07") };

            ValidationChecker[] fieldsCheckers = new ValidationChecker[]
            {
                new RecordTypeChecker(),
                new RecordDurationChecker(),
                new RecordBeginChecker(),
                new RecordEndChecker(),
                new RecordBeginBeforeEndChecker()
            };

            foreach (var checker in fieldsCheckers)
                checker.UpdateValidationState(record);

            foreach (var validationResult in record.ValidationResults)
            {
                if (validationResult.HaveFixFunc)
                {
                    record = validationResult.FixWarningFunc!.Invoke(record);
                }
            }

            foreach (var checker in fieldsCheckers)
                checker.UpdateValidationState(record);
            record.ValidationResults.Should().BeEmpty();
            record.Equals(expected).Should().BeTrue();
        }

        static IEnumerable<IValidationObject> RecordNotRecoverFieldsCases()
        {
            // тест на null
            yield return new RecordVO { Type = "SomeType", Duration = null, Begin = null, End = null };
            // на Begin > end 
            yield return new RecordVO { Type = null, Duration = null, Begin = DateTime.Parse("2020-02-02 19:22:51"), End = DateTime.Parse("2020-02-02 19:19:07") };
        }

        [TestCaseSource(nameof(RecordNotRecoverFieldsCases))]
        public void RecordRecoverTimeFields_RecoverException(IValidationObject record)
        {
            ValidationChecker[] fieldsCheckers = new ValidationChecker[]
            {
                new RecordTypeChecker(),
                new RecordDurationChecker(),
                new RecordBeginChecker(),
                new RecordEndChecker(),
                new RecordBeginBeforeEndChecker()
            };

            foreach (var checker in fieldsCheckers)
                checker.UpdateValidationState(record);

            foreach (var validationResult in record.ValidationResults)
            {
                if (validationResult.HaveFixFunc)
                {
                    Assert.Throws<InvalidOperationException>(() =>
                    {
                        validationResult.FixWarningFunc!.Invoke(record);
                    });
                }
            }

            foreach (var checker in fieldsCheckers)
                checker.UpdateValidationState(record);
            record.ValidationResults.Count.Should().Be(3);
        }

        [Test]
        public void RecordRecoverTimeFileds_WhenTypeNull_DoNothing()
        {
            // на отсутствие типа
            var record = new RecordVO { Type = null, Duration = TimeSpan.FromMinutes(6), Begin = DateTime.Parse("2020-02-02 19:12:51"), End = DateTime.Parse("2020-02-02 19:19:07") };
            ValidationChecker[] fieldsCheckers = new ValidationChecker[]
            {
                new RecordTypeChecker(),
                new RecordDurationChecker(),
                new RecordBeginChecker(),
                new RecordEndChecker(),
                new RecordBeginBeforeEndChecker()
            };

            foreach (var checker in fieldsCheckers)
                checker.UpdateValidationState(record);

            foreach (var validationResult in record.ValidationResults)
            {
                if (validationResult.HaveFixFunc)
                {
                    Assert.Fail("Не должно быть метода для исправление отсутствующего типа");
                }
            }

            foreach (var checker in fieldsCheckers)
                checker.UpdateValidationState(record);
            record.ValidationResults.Count.Should().Be(1);
        }
        
    }
}
