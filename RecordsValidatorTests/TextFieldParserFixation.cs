using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordsValidatorTests
{
    internal class TextFieldParserFixation
    {
        [Test]
        public void BaseParsing()
        {
            StringBuilder succeedMessage = new StringBuilder();
            using (Stream inputStream = new MemoryStream())
            {
                StreamWriter writer = new StreamWriter(inputStream);
                writer.Write(TestCaseContainer.InputText);
                writer.Flush();

                using (TextFieldParser parser = new TextFieldParser(inputStream))
                {
                    inputStream.Position = 0;

                    parser.TextFieldType = FieldType.Delimited;
                    parser.SetDelimiters(",");
                    parser.HasFieldsEnclosedInQuotes = true;

                    for (int caseCounter = 0; caseCounter < TestCaseContainer.CaseCount; caseCounter++)
                    {
                        var caseHeader = parser.ReadFields();
                        var caseResult = parser.ReadFields();
                        if (!TestCaseContainer.IsQqualsExpectedResult(caseResult, caseCounter))
                            Assert.Fail(caseHeader[0]);

                        succeedMessage.AppendLine(caseHeader[0] + " ✔");
                    }
                }
                Assert.Pass(succeedMessage.ToString());
            }

        }
    }
}
