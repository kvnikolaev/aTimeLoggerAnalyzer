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
            int index = 0;
            foreach (string[]? fields in _recordsReader.ReadRecords())
            {
                _validationFactory.UpdateParsingState(fields);
                var validationObject = _validationFactory.Parse(fields);
                validationObject.Index = index;

                _dataModel.AddAndValidate(validationObject);
                index++;
            }
        }

        public void EditRecord(int index, IValidationObject newRecord)
        {
            if (newRecord.DataSegment != Records[index].DataSegment)
                throw new InvalidOperationException("Нельзя заменять DataSegment при редактировании записи");
            //Records[index] = newRecord;
            //_dataModel.EditAndValidate(index, newRecord);

            newRecord.Index = index;
            _modified.Add(newRecord);
        }

        public void EditRecord(int index, string recordLine)
        {
            var segment = Records[index].DataSegment;
            var separator = ',';
            var fields = recordLine.Trim().Split(separator, StringSplitOptions.TrimEntries);

            var validationObject = _validationFactory.Parse(fields, segment);
            validationObject.Index = index;
            _modified.Add(validationObject);
        }

        private List<IValidationObject> _modified = new List<IValidationObject>();

        public bool HasModifies => _modified != null && _modified.Count != 0;

        //public int ModificationsCount => _modified.Count;

        public void WriteModifies()
        {
            foreach(var mod in _modified)
            {
                _dataModel.EditAndValidate(mod.Index, mod);
            }
            _modified.Clear();
        }

    }
}
