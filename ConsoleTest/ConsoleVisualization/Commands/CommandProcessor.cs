using ConsoleTest.DataManager;
using CsvHelper.Expressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ConsoleTest.ConsoleVisualization.Commands
{
    internal class CommandProcessor
    {
        private readonly Dictionary<string, ICommand> _commands;

        private (RecordsManager RecordsManager, ConsoleVisualizer ConsoleVisualizer) _enviroment;

        public CommandProcessor((RecordsManager, ConsoleVisualizer) enviroment)
        {
            _enviroment = enviroment;
            _commands = new Dictionary<string, ICommand>(StringComparer.OrdinalIgnoreCase)
            {
                {AutoCommand.CallName, new AutoCommand(_enviroment) },
                {EditCommand.CallName, new EditCommand(_enviroment) }
            };
        }

        public CommandProcessor(RecordsManager recordsManager, ConsoleVisualizer visualizer) : this((recordsManager, visualizer)) { }


        public CommandResult TryExecuteCommand(string commandName, string[] args)
        {
            if (_commands.TryGetValue(commandName, out var command))
            {
                try
                {
                    return command.Execute(args);
                }
                catch (Exception e)
                {
                    return new CommandResult { ExitCode = ExitCode.Fail, Exception = e };
                }
            }
            else
                return new CommandResult { ExitCode = ExitCode.Fail, VisualMessage = "Команда не найдена" };
        }
    }
}
