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

            var begin = new DateTime(2026, 1, 1);
            var end = new DateTime(2026, 1, 28); // chart by days, so we add 1 day
            api.GetLineChart(begin, end.AddDays(1));
            api.GetChartLine(begin, end.AddDays(1), new[] { "Работа", "Учеба", "Чтение", "Ванна", "Игры", "Социальная активность" });
            api.GetLineChart(begin, end.AddDays(1), null, true);
            api.GetLineChart(begin, end.AddDays(1), new[] { "Работа", "Учеба", "Чтение", "Ванна", "Игры", "Социальная активность" });


        }
    }
}