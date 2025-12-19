using ConsoleTest.DataManager;
using ConsoleTest.Validation;
using CsvHelper.Expressions;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.ConsoleVisualization.Commands
{
    internal class AutoCommand : ICommand
    {
        private (RecordsManager RecordsManager, ConsoleVisualizer Visualizer) _enviroment;
        private ILogger? _logger;
        public static string CallName => "auto";

        public AutoCommand((RecordsManager, ConsoleVisualizer) enviroment, ILogger? logger)
        {
            _enviroment = enviroment;
            _logger = logger;
        }
        
        
        public CommandResult Execute(string[] args)
        {
            _logger?.LogInformation("Run command '{0}'{1}", CallName, args.Length != 0 ? (" with params: " + string.Join(", ", args)) : "");
            if (args.Length == 0)
            {
                int modCount = 0;
                var failRecords = _enviroment.RecordsManager.Records.Where(r => r.IsWarning || r.IsError);
                foreach (var record in failRecords)
                {
                    var validators = record.ValidationResults.Where(x => x.HaveFixFunc).ToArray();
                    if (validators == null || validators.Length == 0)
                        continue;

                    IValidationObject newRecord = record.ShallowCopy();
                    foreach (var validator in validators)
                    {
                        newRecord = validator.FixWarningFunc!.Invoke(newRecord);
                    }

                    if (newRecord != null)
                    {
                        modCount++;
                        _enviroment.RecordsManager.EditRecord(record.Index, newRecord!);
                    }
                }

                //!! временная говноконструкция
                if (_enviroment.RecordsManager.HasModifies)
                {
                    _enviroment.RecordsManager.WriteModifies();
                }
                //^^
                _logger?.LogInformation("Command '{0}' executed successfully", CallName);
                return new CommandResult { ExitCode = ExitCode.Done, VisualMessage = $"Было модифицировано {modCount} записей"};
            }
            else
            {
                if (int.TryParse(args[0], out int recordIndex) && recordIndex < _enviroment.RecordsManager.Records.Count)
                {
                    var record = _enviroment.RecordsManager.Records[recordIndex];
                    var validators = record.ValidationResults.Where(x => x.HaveFixFunc).ToArray();
                    if (validators == null || validators.Length == 0)
                        return new CommandResult { ExitCode = ExitCode.Fail, VisualMessage = "Нет метода авто исправления" };

                    IValidationObject newRecord = record.ShallowCopy();
                    foreach (var validator in validators)
                    {
                        newRecord = validator.FixWarningFunc!.Invoke(newRecord);
                    }

                    CommandResult result = null;
                    if (_enviroment.Visualizer.AcceptChangesScreen(record, newRecord))
                    {
                        _enviroment.RecordsManager.EditRecord(record.Index, newRecord);
                        //!! временная говноконструкция
                        if (_enviroment.RecordsManager.HasModifies)
                        {
                            _enviroment.RecordsManager.WriteModifies();
                        }
                        //^^
                        result = new CommandResult { ExitCode = ExitCode.Done, VisualMessage = $"Запись {record.Index} отредактирована" };
                    }
                    else
                        result = new CommandResult { ExitCode = ExitCode.Canceled };
                    _logger?.LogInformation("Command '{0}' executed successfully", CallName);
                    return result;
                }
                else
                    return new CommandResult { ExitCode = ExitCode.Fail, VisualMessage = "Параметр индекс не распознан либо вне границ" };
            }
        }
    }
}
