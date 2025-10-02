using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordsValidatorTests
{
    internal class TestCaseContainer
    {
        readonly public static string InputText;
        readonly public static List<string[]> ExpectedCase = new List<string[]>();

        static public int CaseCount => ExpectedCase.Count;

        static TestCaseContainer()
        {
            //InputText += "\"Простые текстовые поля\"\r\n\"Тип\",\"Продолжительность\",\"Начало\",\"Конец\",\"Комментарий\"\r\n";
            //ExpectedCase.Add(new[]
            //{
            //    "Тип",
            //    "Продолжительность",
            //    "Начало",
            //    "Конец",
            //    "Комментарий"
            //});

            InputText += "\"Простые поля\"\r\n\"Тип\",\"01:00\",\"2025-05-20 15:21\",\"2025-05-20 16:22\",\"Комментарий\"\r\n";
            ExpectedCase.Add(new[]
            {
                "Тип",
                "01:00",
                "2025-05-20 15:21",
                "2025-05-20 16:22",
                "Комментарий"
            });

            InputText += "\r\n";
            InputText += "\"Кавычки в тексте\"\r\n\"Игры\",\"01:00\",\"2025-05-20 15:21\",\"2025-05-20 16:22\",\"\"\"Тестовая жопа\"\"\"\r\n";
            ExpectedCase.Add( new[]
            {
                "Игры",
                "01:00",
                "2025-05-20 15:21",
                "2025-05-20 16:22",
                "\"Тестовая жопа\""
            });

            InputText += "\r\n";
            InputText += "\"Пустой текст в кавычках\"\r\n\"Туалет\",\"00:12\",\"2025-05-20 12:18\",\"2025-05-20 12:31\",\"\"\r\n";
            ExpectedCase.Add( new[]
            {
                "Туалет",
                "00:12",
                "2025-05-20 12:18",
                "2025-05-20 12:31",
                ""
            });

            InputText += "\r\n";
            InputText += "\"Пустое последнее поле\"\r\n\"Физра\",\"00:11\",\"2020-02-03 17:59\",\"2020-02-03 18:11\",\r\n";
            ExpectedCase.Add(new[]
            {
                "Физра",
                "00:11",
                "2020-02-03 17:59",
                "2020-02-03 18:11",
                ""
            });
            
            InputText += "\r\n";
            InputText += "\"Многострочное поле\"\r\n\"Физра\",\"00:11\",\"2020-02-03 17:59\",\"2020-02-03 18:11\",\"Одна строка\r\nвторая строка\"\r\n";
            ExpectedCase.Add(new[]
            {
                "Физра",
                "00:11",
                "2020-02-03 17:59",
                "2020-02-03 18:11",
                "Одна строка\r\nвторая строка"
            });

            InputText += "\"Пустое поле в середине\"\r\n\"Тип\",\"01:00\",\"2025-05-20 15:21\",,\"Комментарий\"\r\n";
            ExpectedCase.Add(new[]
            {
                "Тип",
                "01:00",
                "2025-05-20 15:21",
                "",
                "Комментарий"
            });

        }

        public static bool IsQqualsExpectedResult(string[]? a, int caseIndex)
        {
            var expecteCase = ExpectedCase[caseIndex];
            if (a == null || a.Length != expecteCase.Length) return false;

            for (int i = 0; i < a.Length; i++)
            {
                if (!a[i].Equals(expecteCase[i])) return false;
            }

            return true;
        }
    }
}
