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
        [Test]
        public void RecordVO_Empty_WhenEmptyFields()
        {
            // Arrange
            string[]? testCase = null;
            var expected = new RecordVO
            {
                Type = null,
                Duration = null,
                Begin = null,
                End = null,
                Comment = null
            };

            // Act
            var result = RecordVO.Parse(testCase);

            // Assert
            result.Equals(expected).Should().BeTrue();
        }

        [Test]
        public void RecordVO_WhenEmptyType()
        {
            // Arrange
            string[]? testCase = new[] { "", "01:00", "2025-05-20 15:21", "2025-05-20 16:22", """Тестовая жопа""" };
            var expected = new RecordVO
            {
                Type = null,
                Duration = new TimeSpan(1, 0, 0),
                Begin = DateTime.Parse("2025-05-20 15:21"),
                End = DateTime.Parse("2025-05-20 16:22"),
                Comment = "\"\"Тестовая жопа\"\""
            };

            // Act
            var result = RecordVO.Parse(testCase);

            // Assert
            result.Equals(expected).Should().BeTrue();
        }

        [Test]
        public void RecordVO_WhenWhiteSpaceDuration()
        {
            // Arrange
            var testCase = new[] { "Игры", "    ", "2025-05-20 15:21", "2025-05-20 16:22", """Тестовая жопа""" };
            var expected = new RecordVO
            {
                Type = "Игры",
                Duration = null,
                Begin = DateTime.Parse("2025-05-20 15:21"),
                End = DateTime.Parse("2025-05-20 16:22"),
                Comment = "\"\"Тестовая жопа\"\""
            };

            // Act
            var result = RecordVO.Parse(testCase);

            // Assert
            result.Equals(expected).Should().BeTrue();
        }

        [Test]
        public void RecordVO_WhenNullBegin()
        {
            // Arrange
            var testCase = new[] { "Игры", "01:00", null, "2025-05-20 16:22", """Тестовая жопа""" };
            var expected = new RecordVO
            {
                Type = "Игры",
                Duration = new TimeSpan(1, 0, 0),
                Begin = null,
                End = DateTime.Parse("2025-05-20 16:22"),
                Comment = "\"\"Тестовая жопа\"\""
            };

            // Act
            var result = RecordVO.Parse(testCase);

            // Assert
            result.Equals(expected).Should().BeTrue();
        }

        [Test]
        public void RecordVO_WhenWrongEnd()
        {
            // Arrange
            var testCase = new[] { "Игры", "01:00", "2025-05-20 15:21", "wrongEnd", """Тестовая жопа""" };
            var expected = new RecordVO
            {
                Type = "Игры",
                Duration = new TimeSpan(1, 0, 0),
                Begin = DateTime.Parse("2025-05-20 15:21"),
                End = null,
                Comment = "\"\"Тестовая жопа\"\""
            };

            // Act
            var result = RecordVO.Parse(testCase);

            // Assert
            result.Equals(expected).Should().BeTrue();
        }

        [Test]
        public void RecordVO_WhenCannotRestoreFields()
        {
            // Arrange
            var testCase = new[] { "Игры", "wrongDuration", "    ", null, """Тестовая жопа""" };
            var expected = new RecordVO
            {
                Type = "Игры",
                Duration = null,
                Begin = null,
                End = null,
                Comment = "\"\"Тестовая жопа\"\""
            };
           
            // Act
            var result = RecordVO.Parse(testCase);

            // Assert
            result.Equals(expected).Should().BeTrue();
        }
        #endregion

        #region StatisticRecordVO

        [Test]
        public void StaticRecordVO_WhenDurationUnder24Minutes()
        {
            // Arrange
            var testCase = new[] { "Прогулка", "1636:16:27", "13,99" };
            var expected = new StatisticsRecordVO
            {
                Type = "Прогулка",
                Duration = new TimeSpan(1636, 16, 27),
                Percent = 13.99d
            };

            // Act
            var result = StatisticsRecordVO.Parse(testCase);

            // Assert
            result.Equals(expected).Should().BeTrue();
            result.IsValid.Should().BeTrue();
        }

        [Test]
        public void StaticRecordVO_WhenDurationAbove24Minutess()
        {
            // Arrange
            var testCase = new[] { "Работа", "1211:25:36", "10,36" };
            var expected = new StatisticsRecordVO
            {
                Type = "Работа",
                Duration = new TimeSpan(1211, 25, 36),
                Percent = 10.36d
            };

            // Act
            var result = StatisticsRecordVO.Parse(testCase);

            // Assert
            result.Equals(expected).Should().BeTrue();
            result.IsValid.Should().BeTrue();
        }

        [Test]
        public void StaticRecordVO_WhenDurationUnderHour()
        {
            // Arrange
            var testCase = new[] { "Чтение", "0:25:36", "100" };
            var expected = new StatisticsRecordVO
            {
                Type = "Чтение",
                Duration = new TimeSpan(0, 25, 36),
                Percent = 100d
            };

            // Act
            var result = StatisticsRecordVO.Parse(testCase);

            // Assert
            result.Equals(expected).Should().BeTrue();
            result.IsValid.Should().BeTrue();
        }
        #endregion
    }
}
