using aTimeLoggerDataStorage;
using aTimeLoggerDataStorage.Common;
using PlotGenerator.Model;
using ScottPlot;
using ScottPlot.Rendering;
using System;
using System.Collections.Generic;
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

        [Obsolete]
        public object GetLineChart(DateTime begin, DateTime end)
        {
            var activities = _dbManager.GetActivities(begin, end).ToArray();

            List<(DateTime, double)> coords = new List<(DateTime, double)>();
            double maxHeight = 0;

            var currentDay = begin;
            while (currentDay <= end)
            {
                var currentDayActivities = activities.Where(a => a.Begin.Date == currentDay && a.End.Date >= currentDay).ToList(); //!! убрать  tolist()
                var activityPresentations = currentDayActivities.Select(x => new RecordPresentation(x, currentDay));
                
                var duration = activityPresentations.Sum(a => a.BaseActivity.Duration.TotalHours);
                coords.Add((currentDay, duration));

                if (maxHeight < duration) maxHeight = duration;
                // if (x == activities.Count) break;
                currentDay = currentDay.AddDays(1);
            }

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

            plot.SavePng("quickstart.png", 500, 300);

            return null;
        }
        
        [Obsolete]
        public object GetChartLine(DateTime begin, DateTime end, IEnumerable<string> categories)
        {
            if (categories.Count() == 0) throw new ArgumentException("Empty category list");

            int categoriesCount = categories.Count();
            Dictionary<string, List<Coordinates>> coordsByCategory = new Dictionary<string, List<Coordinates>>();

            var activities = _dbManager.GetActivities(begin, end).ToArray();

            double maxHeight = 0;
            var currentDay = begin;
            while (currentDay <= end)
            {
                var currentDayActivities = activities.Where(a => a.Begin.Date == currentDay && a.End.Date >= currentDay).ToList();
                var activityPresentations = currentDayActivities.Select(x => new RecordPresentation(x, currentDay));

                foreach(var category in categories)
                {
                    var duration = activityPresentations.Where(x => x.BaseActivity.Category == category).Sum(a => a.BaseActivity.Duration.TotalHours); // all || x.BaseActivity.Category == category

                    if (!coordsByCategory.ContainsKey(category)) coordsByCategory.Add(category, new List<Coordinates>());
                    coordsByCategory[category].Add(new Coordinates { X = currentDay.ToOADate(), Y = duration });

                    if (maxHeight < duration) maxHeight = duration;
                }
                currentDay = currentDay.AddDays(1);
            }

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

            plot.SavePng("ByCategory.png", 1500, 300);

            return null;
        }

        public object GetLineChart(DateTime begin, DateTime end, IEnumerable<string>? categories, bool forAll = false)
        { 
            if(categories == null && forAll == false || categories != null && categories.Count() == 0) 
                throw new ArgumentException("Empty category list");
            if (begin > end)
                throw new InvalidOperationException("Begin should be before End.");

            var activities = _dbManager.GetActivities(begin, end).ToArray();

            var currentDay = begin;
            while (currentDay <= end)
            {
                var currentDayActivities = activities.Where(a => a.Begin.Date == currentDay && a.End.Date >= currentDay).ToList();
                var activityPresentations = currentDayActivities.Select(x => new RecordPresentation(x, currentDay));

                Cash.Add(currentDay.GetDayIndex(), new RecordPresentationsByDay(currentDay));
                Cash[currentDay.GetDayIndex()].List.AddRange(activityPresentations);

                currentDay = currentDay.AddDays(1);
            }
            
            return DrawLineChart(begin, end, forAll, categories);
        }

        private object DrawLineChart(DateTime begin, DateTime end, bool forAll, IEnumerable<string>? categories)
        {
            Dictionary<string, List<Coordinates>> coordsByCategory;
            double maxHeight;

            if (forAll) coordsByCategory = CalculateCoords(begin, end, out maxHeight);
            else coordsByCategory = CalculateCoordsByCategory(begin, end, categories!, out maxHeight);

            Plot plot = PresetPlot(begin, end, maxHeight);

            // добавление точек
            foreach (var coords in coordsByCategory)
            {
                var scatter = plot.Add.Scatter(coords.Value);
                scatter.LegendText = coords.Key;
            }

            plot.SavePng(forAll ? "NewAll.png" : "NewByCategory.png", 1500, 300);

            Cash.Clear(); //!! убрать
            return null;
        }

        private Dictionary<string, List<Coordinates>> CalculateCoords(DateTime begin, DateTime end, out double maxHeight)
        {
            Dictionary<string, List<Coordinates>> coords = new Dictionary<string, List<Coordinates>>();
            maxHeight = 0;
            var allCoordsName = "All";
            coords.Add(allCoordsName, new List<Coordinates>());

            var currentDay = begin;
            while (currentDay <= end)
            {
                var duration = Cash[currentDay.GetDayIndex()].List.Sum(x => x.BaseActivity.Duration.TotalHours);
                coords[allCoordsName].Add(new Coordinates { X = currentDay.ToOADate(), Y = duration });

                if (maxHeight < duration) maxHeight = duration;
                currentDay = currentDay.AddDays(1);
            }
            return coords;
        }

        private Dictionary<string, List<Coordinates>> CalculateCoordsByCategory(DateTime begin, DateTime end, IEnumerable<string> categories, out double maxHeight)
        {
            Dictionary<string, List<Coordinates>> coordsByCategory = new Dictionary<string, List<Coordinates>>();
            maxHeight = 0;

            var currentDay = begin;
            while (currentDay <= end)
            {
                foreach (var category in categories)
                {
                    var duration = Cash[currentDay.GetDayIndex()].List.Where(x => x.BaseActivity.Category == category).Sum(x => x.BaseActivity.Duration.TotalHours);

                    if (!coordsByCategory.ContainsKey(category)) coordsByCategory.Add(category, new List<Coordinates>());
                    coordsByCategory[category].Add(new Coordinates { X = currentDay.ToOADate(), Y = duration });

                    if (maxHeight < duration) maxHeight = duration;
                }
                currentDay = currentDay.AddDays(1);
            }

            return coordsByCategory;
        }

        private Plot PresetPlot(DateTime begin, DateTime end, double maxHeight)
        {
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
                    string label = $"{dt:dd}";
                    ticks[i] = new Tick(ticks[i].Position, label);
                }
            };

            // настройка границ по осям
            plot.Axes.SetLimitsX(begin.ToOADate(), end.AddDays(-1).ToOADate());
            //plot.Axes.AutoScale();
            //var autoLimits = plot.Axes.GetLimits();
            plot.Axes.SetLimitsY(0, maxHeight * 1.3);
            return plot;
        }

        #region Cash
        Dictionary<int, RecordPresentationsByDay> Cash = new Dictionary<int, RecordPresentationsByDay>();

        #endregion
    }
}
