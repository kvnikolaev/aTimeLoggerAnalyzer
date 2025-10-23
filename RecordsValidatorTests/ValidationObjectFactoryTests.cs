using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleTest.Validation;

namespace RecordsValidatorTests
{
    internal class ValidationObjectFactoryTests
    {
        string[][] inputData =
        {
            new[] { "Тип","Продолжительность","Начало","Конец","Комментарий" },
            new[] { "Игры","01:00:00", "2025-05-20 15:21:00", "2025-05-20 16:22:00", """Тестовая жопа""" },
            new[] { "Игры", "00:03:00", "2025-05-20 15:05:00", "2025-05-20 15:09:00", """Тестовая жопа""" },
            new[] { "Туалет", "00:12:00", "2025-05-20 12:18:00", "2025-05-20 12:31:00", "" },
            new[] { "Тип","Продолжительность","%" },
            new[] { "Игры", "01:04:00", "83,56" },
            new[] { "Туалет", "00:12:00", "16,44" },
            new[] { "Всего","01:17:00","100,00" }
        };
        IValidationObject[] expectredResult;

        [SetUp]
        public void Init()
        {

            expectredResult = new IValidationObject[]
            {
                new RecordsHeaderVO { Type = inputData[0][0], Duration = inputData[0][1], Begin = inputData[0][2], End = inputData[0][3], Comment = inputData[0][4] },
                new RecordVO { Type = inputData[1][0], Duration = TimeSpan.Parse(inputData[1][1]), Begin = DateTime.Parse(inputData[1][2]), End = DateTime.Parse(inputData[1][3]), Comment = inputData[1][4] },
                new RecordVO { Type = inputData[2][0], Duration = TimeSpan.Parse(inputData[2][1]), Begin = DateTime.Parse(inputData[2][2]), End = DateTime.Parse(inputData[2][3]), Comment = inputData[2][4] },
                new RecordVO { Type = inputData[3][0], Duration = TimeSpan.Parse(inputData[3][1]), Begin = DateTime.Parse(inputData[3][2]), End = DateTime.Parse(inputData[3][3]), Comment = inputData[3][4] },
                new StatisticsHeaderVO { Type = inputData[4][0], Duration = inputData[4][1], Percent = inputData[4][2] },
                new StatisticsRecordVO { Type = inputData[5][0], Duration = TimeSpan.Parse(inputData[5][1]), Percent = double.Parse(inputData[5][2])},
                new StatisticsRecordVO { Type = inputData[6][0], Duration = TimeSpan.Parse(inputData[6][1]), Percent = double.Parse(inputData[6][2])},
                new StatisticsTotalVO { TotalString = inputData[7][0], Duration = TimeSpan.Parse(inputData[7][1]), Percent = double.Parse(inputData[7][2])}
            };
        }

        [Test]
        public void BaseParsing()
        {
            var validationObjectParser = new ValidationObjectFactory();

            for (int i = 0; i < inputData.Length; i++)
            {
                var fields = inputData[i];
                validationObjectParser.UpdateParsingState(fields);
                var parsed = validationObjectParser.Parse(fields);

                expectredResult[i].Equals(parsed).Should().BeTrue();
            }
        }
    }
}
