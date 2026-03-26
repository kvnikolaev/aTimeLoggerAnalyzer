using ConsoleTest.DataManager;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.ConsoleVisualization.Commands
{
    internal class SaveCommand : ICommand
    {
        private (RecordsManager RecordsManager, ConsoleVisualizer Visualizer) _enviroment;
        private CommandProcessor _commandProcessor;
        private ILogger? _logger;
        public SaveCommand((RecordsManager, ConsoleVisualizer) enviroment, CommandProcessor commandProcessor, ILogger? logger)
        {
            _enviroment = enviroment;
            _commandProcessor = commandProcessor;
            _logger = logger;
        }

        public static string CallName => "save";

        public CommandResult Execute(string[] args, IProgress<int>? progress)
        {
            if (_enviroment.RecordsManager.Records.Any(r => r.IsError))
                return new CommandResult { ExitCode = ExitCode.Fail, VisualMessage = "Не возможно сохранить, есть записи с ошибками." };

            if (_enviroment.RecordsManager.Records.Any(r => r.IsWarning))
                if (_enviroment.Visualizer.AcceptAutoScreen("Есть записи с предупреждениями. Исправить?"))
                {
                    var autoResult = _commandProcessor.ExecuteCommand(AutoCommand.CallName, new string[0]);
                    if (autoResult.ExitCode != ExitCode.Done)
                        return new CommandResult { ExitCode = ExitCode.Fail, VisualMessage = "Не удалось исправить записи с ошибками. " + autoResult.VisualMessage };
                }
                else
                    return new CommandResult { ExitCode = ExitCode.Canceled };

            var saveResult = _enviroment.RecordsManager.SaveDataModel(progress);
            if (saveResult == true) return new CommandResult { ExitCode = ExitCode.Done, VisualMessage = "Записи сохранены." };
            else return new CommandResult { ExitCode = ExitCode.Fail, VisualMessage = "Неудалось сохранить записи." };
        }
    }
}
