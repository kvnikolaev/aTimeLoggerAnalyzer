using CsvHelper;
using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.DataManager
{
    internal class TextFieldRecordsReader : IRecordsReaderManager, IDisposable
    {
        private TextFieldParser _parser;

        public TextFieldRecordsReader(StreamReader inputReader)
        {
            _parser = new TextFieldParser(inputReader);
            _parser.TextFieldType = FieldType.Delimited;
            _parser.SetDelimiters(",");
            _parser.HasFieldsEnclosedInQuotes = true;
        }


        public IEnumerable<string[]?> ReadRecords()
        {
            while (!_parser.EndOfData)
            {
                yield return _parser.ReadFields();
            }
        }

        #region IDisposable
        public void Dispose()
        {
            throw new NotImplementedException(); //!!
        }
        #endregion
    }
}
