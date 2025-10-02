using Microsoft.VisualBasic.FileIO;

using CsvHelper;
using CsvHelper.Configuration;

using ConsoleTest.DataManager;
using ConsoleTest.ConsoleVisualization;

//using ClassLibrary1.DataModel;

namespace ConsoleTest
{
    internal class Program
    {
        static void ErrorExit(string message)
        {
            Console.WriteLine(message);
            Environment.Exit(1);
        }
        static void Main(string[] args)
        {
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
        }
    }
}