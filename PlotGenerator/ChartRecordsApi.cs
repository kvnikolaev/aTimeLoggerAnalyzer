using aTimeLoggerDataStorage;
using aTimeLoggerDataStorage.Common;
using ScottPlot;
using ScottPlot.Rendering;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlotGenerator
{
    internal class ChartRecordsApi
    {
        private readonly IDbManager<long> _dbManager;

        public ChartRecordsApi(IDbManager<long> dbManager)
        {
            _dbManager = dbManager;
        }

        // O(n*k)
        /* Begin: 0
           Gotten data: 288 ~288
           Processed data: 926 ~638
           Setted up Plot: 986 ~60
           Saved file: 1343 ~357
        */
        public object GetLineChart(DateTime begin, DateTime end)
        {
            var timer = new Stopwatch();
            timer.Start();
            Debug.WriteLine("Begin: " + timer.ElapsedMilliseconds.ToString());
            var activities = _dbManager.GetActivities(begin, end).ToArray();

            List<(DateTime, double)> coords = new List<(DateTime, double)>();
            double maxHeight = 0;

            var currentDay = begin;
            Debug.WriteLine("Gotten data: " + timer.ElapsedMilliseconds.ToString());
            while (currentDay <= end)
            {
                var currentDayActivities = activities.Where(a => a.Begin.Date == currentDay && a.End.Date >= currentDay).ToList(); //!! убрать  tolist()
                var activityPresentations = currentDayActivities.Select(x => new RecordsPresentation(x, currentDay));
                
                var duration = activityPresentations.Sum(a => a.BaseActivity.Duration.TotalHours);
                coords.Add((currentDay, duration));

                if (maxHeight < duration) maxHeight = duration;
                // if (x == activities.Count) break;
                currentDay = currentDay.AddDays(1);
            }
            Debug.WriteLine("Processed data: " + timer.ElapsedMilliseconds.ToString());

            // настройка внешенего вида графика
            Plot plot = new Plot();
            plot.Title("All activities by days.");
            plot.YLabel("Hours spend");
            plot.XLabel("Date");

            // настройка часовых засечек по оси X
            var dtAx = plot.Axes.DateTimeTicksBottom();
            dtAx.TickGenerator = new ScottPlot.TickGenerators.DateTimeFixedInterval(
                new ScottPlot.TickGenerators.TimeUnits.Day());

            // настройка отображения дат
            plot.RenderManager.RenderStarting += (s, e) =>
             {
                 Tick[] ticks = plot.Axes.Bottom.TickGenerator.Ticks;
                 for (int i = 0; i < ticks.Length; i++)
                 {
                     DateTime dt = DateTime.FromOADate(ticks[i].Position);
                     string label = $"{dt:dd}.{dt:MM}";
                     ticks[i] = new Tick(ticks[i].Position, label);
                 }
             };

            // добавление точек
            var scatter = plot.Add.Scatter<DateTime, double>(coords.Select(x => x.Item1).ToArray(), coords.Select(x => x.Item2).ToArray());
            scatter.LegendText = "All";
            
            // настройка границ по осям
            plot.Axes.SetLimitsX(begin.ToOADate(), end.ToOADate());
            //plot.Axes.AutoScale();
            //var autoLimits = plot.Axes.GetLimits();
            plot.Axes.SetLimitsY(0, maxHeight * 1.3);
            Debug.WriteLine("Setted up Plot: " + timer.ElapsedMilliseconds.ToString());
            plot.SavePng("quickstart.png", 500, 300);
            Debug.WriteLine("Saved file: " + timer.ElapsedMilliseconds.ToString());
            return null;
        }

        // O(n*(k+j^2))
        /*
            Все данные по категориям "Работа", "Учеба", "Чтение", "Ванна", "Игры", "Социальная активность":
            Begin: 0
            Gotten data: 141 ~141
            Processed data: 799 ~658
            Setted up Plot: 802 ~3
            Saved file: 1179 ~377

            Все данные по категории "Социальная активность":
            Begin: 0
            Gotten data: 159 ~159
            Processed data: 640 ~481
            Setted up Plot: 643 ~3
            Saved file: 860 ~217
         */
        public object GetChartLine(DateTime begin, DateTime end, IEnumerable<string> categories)
        {
            var timer = new Stopwatch();
            timer.Start();
            Debug.WriteLine("Begin: " + timer.ElapsedMilliseconds.ToString());
            if (categories.Count() == 0) throw new ArgumentException("Empty category list");

            int categoriesCount = categories.Count();
            Dictionary<string, List<Coordinates>> coordsByCategory = new Dictionary<string, List<Coordinates>>();

            var activities = _dbManager.GetActivities(begin, end).ToArray();

            double maxHeight = 0;
            var currentDay = begin;
            Debug.WriteLine("Gotten data: " + timer.ElapsedMilliseconds.ToString());
            while (currentDay <= end)
            {
                var currentDayActivities = activities.Where(a => a.Begin.Date == currentDay && a.End.Date >= currentDay).ToList();
                var activityPresentations = currentDayActivities.Select(x => new RecordsPresentation(x, currentDay));

                foreach(var category in categories)
                {
                    var duration = activityPresentations.Where(x => x.BaseActivity.Category == category).Sum(a => a.BaseActivity.Duration.TotalHours);
                    
                    if (!coordsByCategory.ContainsKey(category)) coordsByCategory.Add(category, new List<Coordinates>());
                    coordsByCategory[category].Add(new Coordinates { X = currentDay.ToOADate(), Y = duration });

                    if (maxHeight < duration) maxHeight = duration;
                }
                currentDay = currentDay.AddDays(1);
            }
            Debug.WriteLine("Processed data: " + timer.ElapsedMilliseconds.ToString());
            // настройка внешенего вида графика
            Plot plot = new Plot();
            plot.Title("Categories by days.");
            plot.YLabel("Hours spend");
            plot.XLabel("Date");

            // настройка часовых засечек по оси X
            var dtAx = plot.Axes.DateTimeTicksBottom();
            dtAx.TickGenerator = new ScottPlot.TickGenerators.DateTimeFixedInterval(
                new ScottPlot.TickGenerators.TimeUnits.Day());

            // настройка отображения дат
            plot.RenderManager.RenderStarting += (s, e) =>
            {
                Tick[] ticks = plot.Axes.Bottom.TickGenerator.Ticks;
                for (int i = 0; i < ticks.Length; i++)
                {
                    DateTime dt = DateTime.FromOADate(ticks[i].Position);
                    string label = $"{dt:dd}.{dt:MM}";
                    ticks[i] = new Tick(ticks[i].Position, label);
                }
            };

            // добавление точек
            foreach(var coords in coordsByCategory)
            {
                var scatter = plot.Add.Scatter(coords.Value);
                scatter.LegendText = coords.Key;
            }

            // настройка границ по осям
            plot.Axes.SetLimitsX(begin.ToOADate(), end.ToOADate());
            //plot.Axes.AutoScale();
            //var autoLimits = plot.Axes.GetLimits();
            plot.Axes.SetLimitsY(0, maxHeight * 1.3);
            Debug.WriteLine("Setted up Plot: " + timer.ElapsedMilliseconds.ToString());
            plot.SavePng("ByCategory.png", 1500, 300);
            Debug.WriteLine("Saved file: " + timer.ElapsedMilliseconds.ToString());
            return null;
        }
    }
}
