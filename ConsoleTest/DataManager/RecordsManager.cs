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
        private IDbManager<long> _dbManager;

        private ILogger _logger;

        public List<IValidationObject> Records => _dataModel.Records;
        
        public RecordsManager(StreamReader streamReader, int recordsCapacity = 0)
        {
            _recordsReader = new TextFieldRecordsReader(streamReader);
            _validationFactory = new ValidationObjectFactory();
            _dataModel = new aTimeLoggerDataModel(recordsCapacity);
            _logger = Logger.GetLogger(typeof(RecordsManager));

            _dbManager = SQLiteManager.CreateNewInstance(logger: Logger.GetLogger(typeof(SQLiteManager)));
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

        const int _batchSize = 500;
        const int maxRertry = 3;
        public bool SaveDataModel(IProgress<int>? progress = null)
        {
            List<ActivityDto> batch = new List<ActivityDto>(_batchSize);
            int all = Records.Count;
            int done = 0;
            HeadersDto headers = new HeadersDto();
            foreach (var record in Records)
            {
                if (record.DataSegment == DataSegment.RecordsHeader)
                { 
                    headers.ActivityHeaders = record.GetDataFieldStrings();
                    continue;
                }
                if (record.DataSegment == DataSegment.StatisticsHeader)
                {
                    headers.StatisticsHeaders = record.GetDataFieldStrings();
                    continue;
                }
                if (record.DataSegment != DataSegment.Records) 
                    continue;
                
                batch.Add(record.ToDto());

                if (batch.Count >= _batchSize)
                {
                    ProcessWriteToDb(() => _dbManager.AddBatchActivities(batch), maxRertry);
                    batch.Clear();

                    done += _batchSize;
                    progress?.Report((done * 100) / all);
                }

            }
            if (batch.Count > 0)
            {
                ProcessWriteToDb(() => _dbManager.AddBatchActivities(batch), maxRertry);
            }

            ProcessWriteToDb(() => _dbManager.SetHeaders(headers), maxRertry);

            _logger.LogInformation("Model saved to data storage");
            return true;
        }

        private void ProcessWriteToDb(Func<bool> accessToDb, int retryCount) 
        {
            if (retryCount < 1) throw new ArgumentException();

            int count = 0;
            while (count < retryCount)
            {
                count++;

                try
                {
                    if (accessToDb())
                        return;
                }
                catch (Exception e)
                {
                    _logger.LogError(e, $"Exception while working with the database, retry: {count}.");
                    if (count == retryCount)
                    {
                        _dbManager.Clear();
                        throw;
                    }
                }
            }

            _logger.LogError("Exceeded max number of retry. Data base will be cleared.");
            _dbManager.Clear();
            throw new InvalidOperationException("Exceeded max number of retry.");
        }

        
    }
}
