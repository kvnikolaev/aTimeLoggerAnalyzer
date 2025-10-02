using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleTest.Validation;
using ConsoleTest.Validation.ValidationCheckers;

namespace RecordsValidatorTests
{
    internal class ValidationObjectsParsing
    {
        #region RecordVO
        [Test]
        public void RecordVO_WhenValidFields()
        {
            // Arrange
            var testCase = new[] { "Игры", "01:00", "2025-05-20 15:21", "2025-05-20 16:22", """Тестовая жопа""" };
            var expected = new RecordVO 
            { 
                Type = "Игры", 
                Duration = new TimeSpan(1, 0, 0), 
                Begin = DateTime.Parse("2025-05-20 15:21"), 
                End = DateTime.Parse("2025-05-20 16:22"), 
                Comment = "\"\"Тестовая жопа\"\"" 
            };

            // Act
            var result = RecordVO.Parse(testCase);

            // Assert
            result.Equals(expected).Should().BeTrue();
            result.IsValid.Should().BeTrue();
        }

        //!! до того как перенес чекеры из парсинга
        //[Test]
        //public void RecordVO_WhenEmptyFields()
        //{
        //    // Arrange
        //    string[]? testCase = null;
        //    var expected = new RecordVO
        //    {
        //        Type = null,
        //        Duration = null,
        //        Begin = null,
        //        End = null,
        //        Comment = null
        //    };
        //    expected.ValidationResults.Add(new ValidationResult(EmptyFieldsChecker.StaticId, ValidationErrorLevel.Error, "Пустая запись"));

        //    // Act
        //    var result = RecordVO.Parse(testCase);

        //    // Assert
        //    result.Equals(expected).Should().BeTrue();
        //    result.IsValid.Should().BeFalse();
        //}

        //[Test]
        //public void RecordVO_WhenEmptyType()
        //{
        //    // Arrange
        //    string[]? testCase = new[] { " ", "01:00", "2025-05-20 15:21", "2025-05-20 16:22", """Тестовая жопа""" };
        //    var expected = new RecordVO
        //    {
        //        Type = null,
        //        Duration = new TimeSpan(1, 0, 0),
        //        Begin = DateTime.Parse("2025-05-20 15:21"),
        //        End = DateTime.Parse("2025-05-20 16:22"),
        //        Comment = "\"\"Тестовая жопа\"\""
        //    };
        //    expected.ValidationResults.Add(new ValidationResult(RecordTypeChecker.StaticId, ValidationErrorLevel.Error, "Не указан тип"));

        //    // Act
        //    var result = RecordVO.Parse(testCase);

        //    // Assert
        //    result.Equals(expected).Should().BeTrue();
        //    result.IsValid.Should().BeFalse();
        //}

        //[Test]
        //public void RecordVO_WhenEmptyDuration()
        //{
        //    // Arrange
        //    var testCase = new[] { "Игры", "    ", "2025-05-20 15:21", "2025-05-20 16:22", """Тестовая жопа""" };
        //    var expected = new RecordVO
        //    {
        //        Type = "Игры",
        //        Duration = null,
        //        Begin = DateTime.Parse("2025-05-20 15:21"),
        //        End = DateTime.Parse("2025-05-20 16:22"),
        //        Comment = "\"\"Тестовая жопа\"\""
        //    };
        //    expected.ValidationResults.Add(new ValidationResult(RecordDurationChecker.StaticId, ValidationErrorLevel.Warning, "Не указана продолжительность"));

        //    // Act
        //    var result = RecordVO.Parse(testCase);

        //    // Assert
        //    result.Equals(expected).Should().BeTrue();
        //    result.IsValid.Should().BeFalse();
        //}

        //[Test]
        //public void RecordVO_WhenEmptyBegin()
        //{
        //    // Arrange
        //    var testCase = new[] { "Игры", "01:00", null, "2025-05-20 16:22", """Тестовая жопа""" };
        //    var expected = new RecordVO
        //    {
        //        Type = "Игры",
        //        Duration = new TimeSpan(1, 0, 0),
        //        Begin = null,
        //        End = DateTime.Parse("2025-05-20 16:22"),
        //        Comment = "\"\"Тестовая жопа\"\""
        //    };
        //    expected.ValidationResults.Add(new ValidationResult(RecordBeginChecker.StaticId, ValidationErrorLevel.Warning, "Не указано начало"));

        //    // Act
        //    var result = RecordVO.Parse(testCase);

        //    // Assert
        //    result.Equals(expected).Should().BeTrue();
        //    result.IsValid.Should().BeFalse();
        //}

        //[Test]
        //public void RecordVO_WhenEmptyEnd()
        //{
        //    // Arrange
        //    var testCase = new[] { "Игры", "01:00", "2025-05-20 15:21", "wrongEnd", """Тестовая жопа""" };
        //    var expected = new RecordVO
        //    {
        //        Type = "Игры",
        //        Duration = new TimeSpan(1, 0, 0),
        //        Begin = DateTime.Parse("2025-05-20 15:21"),
        //        End =  null,
        //        Comment = "\"\"Тестовая жопа\"\""
        //    };
        //    expected.ValidationResults.Add(new ValidationResult(RecordEndChecker.StaticId, ValidationErrorLevel.Warning, "Не указан конец"));

        //    // Act
        //    var result = RecordVO.Parse(testCase);

        //    // Assert
        //    result.Equals(expected).Should().BeTrue();
        //    result.IsValid.Should().BeFalse();
        //}

        //[Test]
        //public void RecordVO_WhenCannotRestoreFields()
        //{
        //    // Arrange
        //    var testCase = new[] { "Игры", "wrongDuration", "    ", null, """Тестовая жопа""" };
        //    var expected = new RecordVO
        //    {
        //        Type = "Игры",
        //        Duration = null,
        //        Begin = null,
        //        End = null,
        //        Comment = "\"\"Тестовая жопа\"\""
        //    };
        //    expected.ValidationResults.Add(new ValidationResult(RecordDurationChecker.StaticId, ValidationErrorLevel.Warning, "Не указана продолжительность"));
        //    expected.ValidationResults.Add(new ValidationResult(RecordBeginChecker.StaticId, ValidationErrorLevel.Warning, "Не указано начало"));
        //    expected.ValidationResults.Add(new ValidationResult(RecordEndChecker.StaticId, ValidationErrorLevel.Warning, "Не указан конец"));
        //    expected.ValidationResults.Add(new ValidationResult(RecordCanRestoreFieldsChecker.StaticId, ValidationErrorLevel.Error, "Не возможно восстановить продолжительность и временные рамки"));

        //    // Act
        //    var result = RecordVO.Parse(testCase);

        //    // Assert
        //    result.Equals(expected).Should().BeTrue();
        //    result.IsValid.Should().BeFalse();
        //}
        #endregion
    }
}
