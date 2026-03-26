using ConsoleTest.DataManager;
using CsvHelper.Expressions;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data.Common;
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
                {EditCommand.CallName, new EditCommand(_enviroment, _logger) },
                {SaveCommand.CallName, new SaveCommand(_enviroment, this, _logger) }
            };
        }

        public CommandProcessor(RecordsManager recordsManager, ConsoleVisualizer visualizer) : this((recordsManager, visualizer)) { }

        public Task<CommandResult> ExecuteCommandAsync(string commandName, string[] args, IProgress<int> progress)
        {
            return Task.Run<CommandResult>(() =>
            {
                if (_commands.TryGetValue(commandName, out var command))
                {
                    try
                    {
                        _logger.LogInformation("Run command '{0}'{1}", commandName, args.Length != 0 ? (" with params: " + string.Join(", ", args)) : "");
                        var result = command.Execute(args, progress);
                        _logger.LogInformation("Command '{0}' executed successfully, with exit code {1}.", commandName, Enum.GetName<ExitCode>(result.ExitCode));

                        return result;
                    }
                    catch (Exception e) when ((e is ArgumentException or InvalidOperationException) &&
                        LogError(e, $"Error executing command {commandName}:"))
                    {
                        return new CommandResult { ExitCode = ExitCode.Fail, Exception = e };
                    }
                    catch (Exception e) when (e is DbException &&
                        LogError(e, "Error with database:"))
                    {
                        return new CommandResult { ExitCode = ExitCode.Fail, Exception = e };
                    }
                }
                else
                    return new CommandResult { ExitCode = ExitCode.Fail, VisualMessage = "Команда не найдена" };
            });
        }

        public CommandResult ExecuteCommand(string commandName, string[] args)
        {
            if (_commands.TryGetValue(commandName, out var command))
            {
                try
                {
                    _logger.LogInformation("Run command '{0}'{1}", commandName, args.Length != 0 ? (" with params: " + string.Join(", ", args)) : "");
                    var result = command.Execute(args);
                    _logger.LogInformation("Command '{0}' executed successfully, with exit code {1}.", commandName, Enum.GetName<ExitCode>(result.ExitCode));

                    return result;
                }
                catch (Exception e) when ((e is ArgumentException or InvalidOperationException) && 
                    LogError(e, $"Error executing command {commandName}:"))
                {
                    return new CommandResult { ExitCode = ExitCode.Fail, Exception = e };
                }
                catch (Exception e) when (e is DbException && 
                    LogError(e, "Error with database:"))
                {
                    return new CommandResult { ExitCode = ExitCode.Fail, Exception = e };
                }
            }
            else
                return new CommandResult { ExitCode = ExitCode.Fail, VisualMessage = "Команда не найдена" };
        }

        private bool LogError(Exception e, string text)
        {
            _logger.LogError(e, text);
            return true;
        }
    }
}
