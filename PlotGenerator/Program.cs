using ScottPlot;
using aTimeLoggerDataStorage;
using System.Collections.Generic;
using PlotGenerator.Model;

namespace PlotGenerator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            // подготовка Endpoint
            var api = new ChartRecordsApi(aTimeLoggerDataStorage.SQLite.SQLiteManager.ConnectUser("default"));

            var begin = new DateTime(2026, 1, 5);
            var end = new DateTime(2026, 2, 1); // chart by days, so we add 1 day

            var categories = api.GetCategories();

            api.GetLineChart(begin, end.AddDays(1), null, true);
            api.GetLineChart(begin, end.AddDays(1), new[] { "Работа", "Учеба", "Чтение", "Ванна", "Игры", "Социальная активность" });

            api.GetLineChart(begin, end.AddDays(1), new[] { "Работа"/*, "Игры" */}, GroupeBy.Week);

            api.GetSingleDayPresenceLineChart(begin, null, true);
            api.GetSingleDayPresenceLineChart(begin, categories);

            api.GetLineChart(new DateTime(2026, 4, 6), new DateTime(2026, 4, 12), new[] { "Работа", "Учеба", "Работа+Учеба" });
        }
    }
}