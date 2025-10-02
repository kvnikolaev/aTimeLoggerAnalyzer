using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.Configuration.Attributes;

namespace RecordsValidatorTests
{
    internal class CsvHelperFixation
    {
        [Test]
        public void BaseParsingByRecords()
        {
            StringBuilder succeedMessage = new StringBuilder();

            using Stream inputStream = new MemoryStream();
            using StreamWriter writer = new StreamWriter(inputStream);
            writer.Write(TestCaseContainer.InputText);
            writer.Flush();

            inputStream.Position = 0;
            using var streamReader = new StreamReader(inputStream);

            var config = new CsvConfiguration(System.Globalization.CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = false,
                HeaderValidated = null
            };
            using var parser = new CsvReader(streamReader, config);

            for (int caseCount = 0; caseCount < TestCaseContainer.CaseCount; caseCount++)
            {
                parser.Read();
                var header = parser.GetField(0);

                parser.Read();
                var record = parser.GetRecord<Record>();

                var expectedFields = TestCaseContainer.ExpectedCase[caseCount];
                var expectedRecord = new Record 
                { 
                    Category = expectedFields[0], 
                    Duration = TimeSpan.Parse(expectedFields[1]),
                    Start = DateTime.Parse(expectedFields[2]),
                    //End = DateTime.Parse(expectedFields[3]),
                    Comment = expectedFields[4]
                };
                if (DateTime.TryParse(expectedFields[3], out DateTime expectedEnd)) 
                    expectedRecord.End = expectedEnd;
                else expectedRecord.End = null;

                if (!record.Equals(expectedRecord))
                    Assert.Fail(header);

                succeedMessage.AppendLine(header + " ✔");
            }
            Assert.Pass(succeedMessage.ToString());
        }

        internal class Record
        {
            [Index(0)]
            public string Category { get; set; }
            [Index(1)]
            public TimeSpan Duration { get; set; }
            [Index(2)]
            public DateTime Start { get; set; }
            [Index(3)]
            public DateTime? End { get; set; }
            [Index(4)]
            public string Comment { get; set; }

            public bool Equals(Record record)
            {
                return Category.Equals(record.Category) &&
                    Duration.Equals(record.Duration) &&
                    Start.Equals(record.Start) &&
                    End.Equals(record.End) &&
                    Comment.Equals(record.Comment);
            }
        }

        [Test]
        public void BaseParsing_ReadHeaderException_WhenEmptyText()
        {
            //StringBuilder succeedMessage = new StringBuilder();

            using Stream inputStream = new MemoryStream();
            using StreamWriter writer = new StreamWriter(inputStream);
            writer.Write("");
            writer.Flush();

            inputStream.Position = 0;
            using var streamReader = new StreamReader(inputStream);

            var config = new CsvConfiguration(System.Globalization.CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                HeaderValidated = null
            };
            using var parser = new CsvReader(streamReader, config);

            parser.Read();
            try
            {
                var header = parser.ReadHeader();
            }
            catch (ReaderException e)
            {
                Assert.Pass();
            }
            Assert.Fail();
        }

        [Test, NUnit.Framework.Ignore("Самый запарный вариант чтения CSV, т.к. нужно будет всё парсить самостоятельно")]
        public void BaseParsingByRow()
        {
            StringBuilder succeedMessage = new StringBuilder();

            using Stream inputStream = new MemoryStream();
            using StreamWriter writer = new StreamWriter(inputStream);
            writer.Write(TestCaseContainer.InputText);
            writer.Flush();

            inputStream.Position = 0;
            using var streamReader = new StreamReader(inputStream);

            var config = new CsvConfiguration(System.Globalization.CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = false,
                HeaderValidated = null
            };
            using var parser = new CsvReader(streamReader, config);

            for (int caseCount = 0; caseCount < TestCaseContainer.CaseCount; caseCount++)
            {
                parser.Parser.Read();
                var header = parser.Parser.RawRecord;

                parser.Parser.Read();
                var row = parser.Parser.RawRecord;
                row = row.Replace("\"", "").Replace("\r\n", "").Replace("\\", "");
                var result = row.Split(',');

                if (!TestCaseContainer.IsQqualsExpectedResult(result, caseCount))
                    Assert.Fail(header);

                succeedMessage.AppendLine(header + " ✔");
            }
            Assert.Pass(succeedMessage.ToString());
        }
    }

}
