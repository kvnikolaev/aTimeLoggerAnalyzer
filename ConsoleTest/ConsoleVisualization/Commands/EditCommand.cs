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
    internal class EditCommand : ICommand
    {
        private (RecordsManager RecordsManager, ConsoleVisualizer Visualizer) _enviroment;
        private ILogger? _logger;
        public EditCommand((RecordsManager, ConsoleVisualizer) enviroment, ILogger? logger)
        {
            _enviroment = enviroment;
            _logger = logger;
        }
        public static string CallName => "edit";

        public CommandResult Execute(string[] args)
        {
            _logger?.LogInformation("Run command '{0}'{1}", CallName, args.Length != 0 ? (" with params: " + string.Join(", ", args)) : "");
            if (args.Length == 0)
                return new CommandResult { ExitCode = ExitCode.Fail, VisualMessage = "Не указан параметр" };
            
            if (int.TryParse(args[0], out int recordIndex) && recordIndex < _enviroment.RecordsManager.Records.Count)
            {
                var record = _enviroment.RecordsManager.Records[recordIndex];

                var edited = _enviroment.Visualizer.EditScreen(record);
                if (edited == null)
                    return new CommandResult { ExitCode = ExitCode.Canceled };

                _enviroment.RecordsManager.EditRecord(record.Index, edited);
                //!! временная говноконструкция
                if (_enviroment.RecordsManager.HasModifies)
                {
                    _enviroment.RecordsManager.WriteModifies();
                }
                //^^
                _logger?.LogInformation("Command '{0}' executed successfully", CallName);
                return new CommandResult { ExitCode = ExitCode.Done, VisualMessage = $"Запись {record.Index} отредактирована" };
            }    
            else
                return new CommandResult { ExitCode = ExitCode.Fail, VisualMessage = "Параметр индекс не распознан либо вне границ" };
        }
    }
}
