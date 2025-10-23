using ConsoleTest.DataManager;
using ConsoleTest.Validation;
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
        public AutoCommand((RecordsManager, ConsoleVisualizer) enviroment)
        {
            _enviroment = enviroment;
        }
        public static string CallName => "auto";

        public CommandResult Execute(string[] args)
        {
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

                    if (_enviroment.Visualizer.EditScreen(record, newRecord))
                        return new CommandResult { ExitCode = ExitCode.Done, VisualMessage = $"Запись {record.Index} отредактирована" };
                    else
                        return new CommandResult { ExitCode = ExitCode.Canceled };
                }
                else
                    return new CommandResult { ExitCode = ExitCode.Fail, VisualMessage = "Параметр индекс не распознан либо вне границ" };
            }
        }
    }
}
