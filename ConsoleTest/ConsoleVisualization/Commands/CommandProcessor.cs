using ConsoleTest.DataManager;
using CsvHelper.Expressions;
using Microsoft.Extensions.Logging;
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
        private ILogger _logger;

        public CommandProcessor((RecordsManager, ConsoleVisualizer) enviroment)
        {
            _enviroment = enviroment;
            _logger = Logger.GetLogger(typeof(CommandProcessor));
            _commands = new Dictionary<string, ICommand>(StringComparer.OrdinalIgnoreCase)
            {
                {AutoCommand.CallName, new AutoCommand(_enviroment, _logger) },
                {EditCommand.CallName, new EditCommand(_enviroment, _logger) }
            };
        }

        public CommandProcessor(RecordsManager recordsManager, ConsoleVisualizer visualizer) : this((recordsManager, visualizer)) { }


        public CommandResult ExecuteCommand(string commandName, string[] args)
        {
            if (_commands.TryGetValue(commandName, out var command))
            {
                try
                {
                    return command.Execute(args);
                }
                catch (Exception e) when (e is ArgumentException or InvalidOperationException)
                {
                    _logger.LogError(e, "Error executing command {0}:", commandName);
                    return new CommandResult { ExitCode = ExitCode.Fail, Exception = e };
                }
                //catch (работа с бд)
            }
            else
                return new CommandResult { ExitCode = ExitCode.Fail, VisualMessage = "Команда не найдена" };
        }
    }
}
