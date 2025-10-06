using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleTest.DataModel;
using ConsoleTest.Validation;
using ConsoleTest.Validation.ValidationCheckers;

namespace ConsoleTest.DataManager
{
    internal class RecordsManager
    {
        private IRecordsReaderManager _recordsReader;
        private ValidationObjectFactory _validationFactory;
        private aTimeLoggerDataModel _dataModel;

        public List<IValidationObject> Records => _dataModel.Records;
        
        public RecordsManager(StreamReader streamReader, int recordsCapacity = 0)
        {
            _recordsReader = new TextFieldRecordsReader(streamReader);
            _validationFactory = new ValidationObjectFactory();
            _dataModel = new aTimeLoggerDataModel(recordsCapacity);
        }


        public void ReadRecords()
        {
            foreach (string[]? fields in _recordsReader.ReadRecords())
            {
                _validationFactory.UpdateParsingState(fields);
                var validationObject = _validationFactory.Parse(fields);

                _dataModel.AddAndValidate(validationObject);
            }
            _dataModel.CalculateTotal();
        }



    }
}
