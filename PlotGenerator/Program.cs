using ScottPlot;
using aTimeLoggerDataStorage;
using System.Collections.Generic;

namespace PlotGenerator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            // подготовка Endpoint
            var api = new ChartRecordsApi(aTimeLoggerDataStorage.SQLite.SQLiteManager.ConnectUser("default"));

            var begin = new DateTime(2019, 1, 1);
            var end = new DateTime(2026, 3, 28);
            api.GetLineChart(begin, end);
            api.GetChartLine(begin, end, new[] { "Работа", "Учеба", "Чтение", "Ванна", "Игры", "Социальная активность" });



        }
    }
}