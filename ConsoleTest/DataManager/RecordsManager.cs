using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleTest.DataModel;
using ConsoleTest.Validation;
using aTimeLoggerDataStorage;
using aTimeLoggerDataStorage.DTO;
using ConsoleTest.Validation.ValidationCheckers;
using Microsoft.Extensions.Logging;
using aTimeLoggerDataStorage.SQLite;

namespace ConsoleTest.DataManager
{
    internal class RecordsManager
    {
        private IRecordsReaderManager _recordsReader;
        private ValidationObjectFactory _validationFactory;
        private aTimeLoggerDataModel _dataModel;
        private ILogger _logger;

        private IDbManager<long> _dbManager;

        public List<IValidationObject> Records => _dataModel.Records;
        
        public RecordsManager(StreamReader streamReader, int recordsCapacity = 0)
        {
            _recordsReader = new TextFieldRecordsReader(streamReader);
            _validationFactory = new ValidationObjectFactory();
            _dataModel = new aTimeLoggerDataModel(recordsCapacity);
            _logger = Logger.GetLogger(typeof(RecordsManager));

            _dbManager = SQLiteManager.CreateManager(logger: Logger.GetLogger(typeof(SQLiteManager)));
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

            _logger.LogInformation("Readed {0} records", index);
        }

        public void EditRecord(int index, IValidationObject newRecord)
        {
            if (newRecord.DataSegment != Records[index].DataSegment)
                throw new InvalidOperationException("Нельзя заменять DataSegment при редактировании записи");
            //Records[index] = newRecord;
            //_dataModel.EditAndValidate(index, newRecord);

            newRecord.Index = index;
            _modified.Add(newRecord);
            _logger.LogTrace("Record was modified: {1} --> {2}", Records[index].ToString(), newRecord.ToString());
        }

        public void EditRecord(int index, string recordLine)
        {
            var segment = Records[index].DataSegment;
            var separator = ',';
            var fields = recordLine.Trim().Split(separator, aTimeLoggerDataModel.RecoredHeaderFieldsCount, StringSplitOptions.TrimEntries);

            var validationObject = _validationFactory.Parse(fields, segment);
            validationObject.Index = index;
            _modified.Add(validationObject);
            _logger.LogTrace("Record was modified: {1} --> {2}", Records[index].ToString(), validationObject.ToString());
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
            _logger.LogInformation("Saved {0} records", _modified.Count);
            _modified.Clear();
        }

        public bool SaveDataModel()
        {
            HeadersDto headers = new HeadersDto();
            foreach (var record in Records)
            {
                switch (record.DataSegment)
                {
                    case DataSegment.Records:
                        var activityDto = ((RecordVO)record).ToDto();
                        _dbManager.AddActivity(activityDto);
                        break;
                    case DataSegment.RecordsHeader:
                        headers.ActivityHeaders = record.GetDataFieldStrings();
                        break;
                    case DataSegment.StatisticsHeader:
                        headers.StatisticsHeaders = record.GetDataFieldStrings();
                        break;
                }
            }

            _dbManager.SetHeaders(headers);
            _logger.LogInformation("Model save to data storage");
            return true;
        }

        //public bool SaveDataModel_Batch()
        //{
        // 
        //}
    }
}
