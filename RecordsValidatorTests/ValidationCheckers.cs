using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleTest.Validation;
using ConsoleTest.Validation.ValidationCheckers;

namespace RecordsValidatorTests
{
    internal class ValidationCheckers
    {
        static IEnumerable<IValidationObject> ValidRecordsHeaders()
        {
            yield return new RecordsHeaderVO { Type = "SomeType", Duration = "SomeDuration", Begin = "OnceBegin", End = "OnceEnd", Comment = "SomeComment" };
            yield return new RecordVO { Type = "SomeType", Duration = TimeSpan.FromMinutes(6), Begin = DateTime.Parse("2020-02-02 19:12"), End = DateTime.Parse("2020-02-02 19:19"), Comment = "Comment" };
        }

        [TestCaseSource(nameof(ValidRecordsHeaders))]
        public void HeaderNumberOfFields_Valid(IValidationObject record)
        {
            ValidationChecker? validationChecker = null;
            if (record is RecordsHeaderVO) validationChecker = new HeaderNumberOfFieldsChecker();
            if (record is RecordVO) validationChecker = new NumberOfFieldsChecker();
            if (validationChecker == null) throw new AssertionException("Не инициализирован validatonChecker");

            validationChecker.UpdateValidationState(record);
            record.ValidationResults.Should().BeEmpty();
        }

        static IEnumerable<IValidationObject> NotValidRecordsHeaders()
        {
            yield return new RecordsHeaderVO { Type = "SomeType", Duration = "SomeDuration", Begin = "OnceBegin", Comment = "SomeComment" };
            yield return new RecordsHeaderVO { Type = "SomeType" };
            yield return new RecordsHeaderVO { };
            yield return new RecordVO { Type = "SomeType", Duration = TimeSpan.FromMinutes(6), Begin = DateTime.Parse("2020-02-02 19:12"), Comment = "Comment" };
        }

        [TestCaseSource(nameof(NotValidRecordsHeaders))]
        public void HeaderNumberOfFields_NotValid(IValidationObject record)
        {
            ValidationChecker? validationChecker = null;
            if (record is RecordsHeaderVO) validationChecker = new HeaderNumberOfFieldsChecker();
            if (record is RecordVO) validationChecker = new NumberOfFieldsChecker();
            if (validationChecker == null) throw new AssertionException("Не инициализирован validatonChecker");

            validationChecker.UpdateValidationState(record);
            record.ValidationResults.Should().NotBeEmpty();
        }

        [TestCaseSource(nameof(NotValidRecordsHeaders))]
        public void TwoSameCheckers_AddedOnlyOnce(IValidationObject record)
        {
            ValidationChecker? validationChecker = null;
            if (record is RecordsHeaderVO) validationChecker = new HeaderNumberOfFieldsChecker();
            if (record is RecordVO) validationChecker = new NumberOfFieldsChecker();
            if (validationChecker == null) throw new AssertionException("Не инициализирован validatonChecker");

            validationChecker.UpdateValidationState(record);
            validationChecker.UpdateValidationState(record);
            record.ValidationResults.Count.Should().Be(1);
        }

        static IEnumerable<IValidationObject> CanRestoreFields()
        {
            yield return new RecordVO { Type = "SomeType", Duration = null, Begin = DateTime.Parse("2020-02-02 19:12"), End = DateTime.Parse("2020-02-02 19:19") };
            yield return new RecordVO { Type = "SomeType", Duration = TimeSpan.FromMinutes(6), Begin = null, End = DateTime.Parse("2020-02-02 19:19") };
            yield return new RecordVO { Type = "SomeType", Duration = TimeSpan.FromMinutes(6), Begin = DateTime.Parse("2020-02-02 19:12"), End = null };

        }

        [TestCaseSource(nameof(CanRestoreFields))]
        public void RecordCanRestoreFields_WhenOneFieldMissing(IValidationObject record)
        {
            var checkers = new ValidationChecker[]
            {
                new RecordDurationChecker(),
                new RecordBeginChecker(),
                new RecordEndChecker(),
                new RecordCanRestoreFieldsChecker()
            };

            foreach (var checker in checkers)
                checker.UpdateValidationState(record);

            record.ValidationResults.Any(result => result.CheckerId == RecordCanRestoreFieldsChecker.StaticId)
                .Should().BeFalse();
        }

        static IEnumerable<IValidationObject> CanNotRestoreFields()
        {
            yield return new RecordVO { Type = "SomeType", Duration = null, Begin = null, End = null };
            yield return new RecordVO { Type = "SomeType", Duration = TimeSpan.FromMinutes(6), Begin = null, End = null };
            yield return new RecordVO { Type = "SomeType", Duration = null, Begin = DateTime.Parse("2020-02-02 19:12"), End = null };
            yield return new RecordVO { Type = "SomeType", Duration = null, Begin = null, End = DateTime.Parse("2020-02-02 19:19") };
        }
        [TestCaseSource(nameof(CanNotRestoreFields))]
        public void RecordCanNotRestoreFields_WhenTwoFieldsMissing(IValidationObject record)
        {
            var checkers = new ValidationChecker[]
            {
                new RecordDurationChecker(),
                new RecordBeginChecker(),
                new RecordEndChecker(),
                new RecordCanRestoreFieldsChecker()
            };

            foreach (var checker in checkers)
                checker.UpdateValidationState(record);

            record.ValidationResults.Any(result => result.CheckerId == RecordCanRestoreFieldsChecker.StaticId)
                .Should().BeTrue();
        }

        static IEnumerable<IValidationObject> RecordValidDuration()
        {
            yield return new RecordVO { Type = "SomeType", Duration = TimeSpan.Parse("00:06:16"), Begin = DateTime.Parse("2020-02-02 19:12:51"), End = DateTime.Parse("2020-02-02 19:19:07") };
            yield return new RecordVO { Type = "SomeType", Duration = TimeSpan.FromMinutes(1), Begin = null, End = DateTime.Parse("2020-02-02 19:19") };
            yield return new RecordVO { Type = "SomeType", Duration = TimeSpan.FromMinutes(1), Begin = DateTime.Parse("2020-02-02 19:12"), End = null };
            yield return new RecordVO { Type = "SomeType", Duration = TimeSpan.FromMinutes(1), Begin = null, End = null };
        }

        [TestCaseSource(nameof(RecordValidDuration))]
        public void RecordDurationIsDiffBeginEnd_Valid(IValidationObject record)
        {
            var checker = new RecordDurationIsDiffBeginEndChecker();

            checker.UpdateValidationState(record);

            record.ValidationResults.Count.Should().Be(0);
        }

        static IEnumerable<IValidationObject> RecordWrongDuration()
        {
            yield return new RecordVO { Type = "SomeType", Duration = TimeSpan.FromMinutes(1), Begin = DateTime.Parse("2020-02-02 19:12"), End = DateTime.Parse("2020-02-02 19:19") };
            
        }

        [TestCaseSource(nameof(RecordWrongDuration))]
        public void RecordDurationIsDiffBeginEnd_NotValid(IValidationObject record)
        {
            var checker = new RecordDurationIsDiffBeginEndChecker();

            checker.UpdateValidationState(record);

            record.ValidationResults.Count.Should().Be(1);
            record.ValidationResults.Any(x => x.CheckerId == ConsoleTest.Validation.ValidationCheckers.RecordDurationIsDiffBeginEndChecker.StaticId)
                .Should().BeTrue();
        }

        static IEnumerable<IValidationObject> RecordBeginBeforeEndCases()
        {
            yield return new RecordVO { Type = "SomeType", Duration = TimeSpan.FromMinutes(1), Begin = DateTime.Parse("2020-02-02 19:12"), End = DateTime.Parse("2020-02-02 19:19") };
            yield return new RecordVO { Type = "SomeType", Duration = TimeSpan.FromMinutes(1), Begin = DateTime.Parse("2020-02-01 19:19"), End = DateTime.Parse("2020-02-02 19:19") };
            yield return new RecordVO { Type = "SomeType", Duration = TimeSpan.FromMinutes(1), Begin = DateTime.Parse("2020-02-02 19:19"), End = DateTime.Parse("2020-02-02 19:19") };
            // if any of dates null we get no validation errors
            yield return new RecordVO { Type = "SomeType", Duration = null, Begin = null, End = DateTime.Parse("2020-02-02 19:19") };
            yield return new RecordVO { Type = "SomeType", Duration = null, Begin = DateTime.Parse("2020-02-02 19:12"), End = null };
            yield return new RecordVO { Type = "SomeType", Duration = null, Begin = null, End = null };
        }

        [TestCaseSource(nameof(RecordBeginBeforeEndCases))]
        public void RecordBeginBeforeEnd(IValidationObject record)
        {
            var checker = new RecordBeginBeforeEndChecker();

            checker.UpdateValidationState(record);

            record.ValidationResults.Count.Should().Be(0);
        }

        static IEnumerable<IValidationObject> RecordSwappedBeginEnd()
        {
            yield return new RecordVO { Type = "SomeType", Duration = null, Begin = DateTime.Parse("2020-02-03 19:12"), End = DateTime.Parse("2020-02-02 19:19") };
            yield return new RecordVO { Type = "SomeType", Duration = null, Begin = DateTime.Parse("2020-02-02 20:12"), End = DateTime.Parse("2020-02-02 19:19") };
        }

        [TestCaseSource(nameof(RecordSwappedBeginEnd))]
        public void RecordNotBeginBeforeEnd(IValidationObject record)
        {
            var checker = new RecordBeginBeforeEndChecker();

            checker.UpdateValidationState(record);

            record.ValidationResults.Count.Should().Be(1);
            record.ValidationResults.Any(x => x.CheckerId == RecordBeginBeforeEndChecker.StaticId)
                .Should().BeTrue();
        }

        [Test]
        public void StatisticsAllFields_Valid()
        {
            var statistics = new StatisticsRecordVO { Type = "SomeType", Duration = TimeSpan.FromMinutes(6), Percent = 100 };
            var checker = new StatisticsAnyFieldNullChecker();

            checker.UpdateValidationState(statistics);

            statistics.ValidationResults.Count.Should().Be(0);
        }

        public static IEnumerable<IValidationObject> StatisticsNullFieldsCases()
        {
            yield return new StatisticsRecordVO { Type = null, Duration = TimeSpan.FromMinutes(6), Percent = 100 };
            yield return new StatisticsRecordVO { Type = "SomeType", Duration = null, Percent = 100 };
            yield return new StatisticsRecordVO { Type = "SomeType", Duration = TimeSpan.FromMinutes(6), Percent = null };
            yield return new StatisticsRecordVO { Type = null, Duration = null, Percent = null };
        }

        [TestCaseSource(nameof(StatisticsNullFieldsCases))]
        public void StatisticsAllFields_WhenNullFields_NotValid(IValidationObject statistics)
        {
            var checker = new StatisticsAnyFieldNullChecker();

            checker.UpdateValidationState(statistics);

            statistics.ValidationResults.Count.Should().Be(1);
        }
    }
    //{   "Работа","00:06:16","2020-02-02 19:12:51","2020-02-02 19:19:07","Читал: winforms"
    //    [TestCase(new RecordsHeaderVO { Type = "SomeType", Duration = TimeSpan.FromMinutes(6), Begin = DateTime.Parse(), End = DateTime.Parse(), Comment = "Comment"})]

}
