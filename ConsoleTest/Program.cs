using Microsoft.Extensions.Logging;

using ConsoleTest.DataManager;
using ConsoleTest.ConsoleVisualization;
using Nito.AsyncEx;

namespace ConsoleTest
{
    internal class Program
    {
        private static ILogger _logger;
        static void ErrorExit(string message)
        {
            Console.WriteLine(message);
            _logger.LogInformation("Incorrect application launch:" + message);
            Environment.Exit(1);
        }
        static void Main(string[] args)
        {
            AsyncContext.Run(() =>
            {

                _logger = Logger.GetLogger(typeof(Program));
                using var scope = _logger.BeginScope(MyExecutionContext.InvocationIdHex);
                AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

                if (args.Length < 1)
                    ErrorExit("Missing required argument 1");
                var fileName = args[0];
                if (!File.Exists(fileName))
                    ErrorExit("File not found");

                using StreamReader streamReader = new StreamReader(fileName);

                RecordsManager recordsManager = new RecordsManager(streamReader);

                recordsManager.ReadRecords();

                ConsoleVisualizer consoleVisualizer = new ConsoleVisualizer();
                consoleVisualizer.Activate(recordsManager);
            });
        }

        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            _logger.LogCritical((Exception)e.ExceptionObject, "Unhandled critical exception." );
        }
    }
}