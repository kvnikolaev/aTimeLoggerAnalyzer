using ConsoleTest.DataManager;
using ConsoleTest.Validation;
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
        public EditCommand((RecordsManager, ConsoleVisualizer) enviroment)
        {
            _enviroment = enviroment;
        }
        public static string CallName => "edit";

        public CommandResult Execute(string[] args)
        {
            if (args.Length == 0)
                return new CommandResult { ExitCode = ExitCode.Fail, VisualMessage = "Не указан параметр" };
            
            if (int.TryParse(args[0], out int recordIndex) && recordIndex < _enviroment.RecordsManager.Records.Count)
            {
                var record = _enviroment.RecordsManager.Records[recordIndex];

                if (_enviroment.Visualizer.EditScreen(record))
                    return new CommandResult { ExitCode = ExitCode.Done, VisualMessage = $"Запись {record.Index} отредактирована" };
                else
                    return new CommandResult { ExitCode = ExitCode.Canceled };
            }    
            else
                return new CommandResult { ExitCode = ExitCode.Fail, VisualMessage = "Параметр индекс не распознан либо вне границ" };


        }
    }
}
