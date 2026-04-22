using aTimeLoggerDataStorage;
using aTimeLoggerDataStorage.Common;
using PlotGenerator.Model;
using PlotGenerator.ScottPlotModel;
using ScottPlot;
using ScottPlot.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PlotGenerator
{
    internal class ChartRecordsApi
    {
        private readonly IDbManager<long> _dbManager;
        private PlotConfig _config;

        public ChartRecordsApi(IDbManager<long> dbManager)
        {
            _dbManager = dbManager;
            _config = PlotConfig.GetDefault();
        }

        
        #region Cash
        Dictionary<int, RecordPresentationsByDay> Cash = new Dictionary<int, RecordPresentationsByDay>();
        #endregion

        public object GetLineChart(DateTime begin, DateTime end, IEnumerable<string>? categories, bool forAll = false)
        { 
            if(categories == null && forAll == false || categories != null && categories.Count() == 0) 
                throw new ArgumentException("Empty category list");
            if (begin > end)
                throw new InvalidOperationException("Begin should be before End.");

            RetrieveActivities(begin, end);
            
            return DrawLineChart(begin, end, forAll, categories);
        }

        public object GetLineChart(DateTime begin, DateTime end, IEnumerable<string> categories, GroupeBy groupBy)
        {
            if (categories == null /*&& forAll == false */|| categories != null && categories.Count() == 0)
                throw new ArgumentException("Empty category list");
            if (begin > end)
                throw new InvalidOperationException("Begin should be before End.");
            if (groupBy != GroupeBy.Week) throw new ArgumentException("Unexpected groupe by parameter.");

            RetrieveActivities(begin, end);

            // DrawLineChart grouped

            Dictionary<string, List<Coordinates>> coordsByCategory;
            double maxHeight;

            switch (groupBy)
            {
                case GroupeBy.Week:
                    coordsByCategory = CalculateCoordsGrouped(begin, end, categories!, (int)groupBy, out maxHeight); // day to day by week (across weeks)
                    break;
                default:
                    throw new ArgumentException("Unexpected groupe by parameter.");
            }

            _config.PlotTitle = string.Join('+', categories!) + " day to day" + $" by {groupBy.ToString().ToLowerInvariant()}.";
            Plot plot = PresetPlot(1, 7, maxHeight);

            // добавление точек
            foreach (var coords in coordsByCategory)
            {
                var scatter = plot.Add.Scatter(coords.Value);
                scatter.LegendText = coords.Key;
            }

            plot.SavePng("GroupedByWeek.png", 1500, 300);

            Cash.Clear(); //!! убрать
            return null;
        }

        public object GetSingleDayPresenceLineChart(DateTime date, IEnumerable<string>? categories, bool forAll = false)
        {
            if (categories == null && forAll == false || categories != null && categories.Count() == 0)
                throw new ArgumentException("Empty category list");

            RetrieveActivities(date, date.AddDays(1));

            Dictionary<string, List<Coordinates>> coordsByCategory;

            coordsByCategory =  CalculateCoordsForSingleDayPresence(date, forAll ? null : categories);

            _config.PlotTitle = "Distribution throughout the day.";
            _config.OutFileName = $"SingleDay-{date.ToString("dd.MM.yyyy")}.png";
            Plot plot = PresetPlotForSingleDayPresence(date);

            // добавление точек
            foreach (var coords in coordsByCategory)
            {
                var scatter = plot.Add.Scatter(coords.Value);
                scatter.LegendText = coords.Key;
            }

            plot.SavePng(_config.OutFileName, 1500, 300);

            Cash.Clear(); //!! убрать
            return null;
        }

        #region private methods
        private void RetrieveActivities(DateTime begin, DateTime end)
        {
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
        }

        private object DrawLineChart(DateTime begin, DateTime end, bool forAll, IEnumerable<string>? categories)
        {
            Dictionary<string, List<Coordinates>> coordsByCategory;
            double maxHeight;

            if (forAll) coordsByCategory = CalculateCoords(begin, end, out maxHeight);
            else coordsByCategory = CalculateCoordsByCategory(begin, end, categories!, out maxHeight);

            _config.PlotTitle = forAll ? "All activities by day." : "Categories by day.";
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

        #region Calculation methods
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

        private Dictionary<string, List<Coordinates>> CalculateCoordsGrouped(DateTime begin, DateTime end, IEnumerable<string> categories, int groupeRange, out double maxHeight)
        {
            Dictionary<string, List<Coordinates>> coordsByCategory = new Dictionary<string, List<Coordinates>>();
            maxHeight = 0;

            int dayIndex = 1;
            var currentDay = begin;
            string currentCategory = GetGroupedCategoryName(currentDay, end, 7);
            while (currentDay < end)
            {
                if (dayIndex > 7)
                {
                    currentCategory = GetGroupedCategoryName(currentDay, end, 7);
                    dayIndex = 1;
                }

                var duration = Cash[currentDay.GetDayIndex()].List.Where(x => categories.Contains(x.BaseActivity.Category)).Sum(x => x.BaseActivity.Duration.TotalHours);
                if (!coordsByCategory.ContainsKey(currentCategory)) coordsByCategory.Add(currentCategory, new List<Coordinates>());
                coordsByCategory[currentCategory].Add(new Coordinates { X = dayIndex, Y = duration });

                if (maxHeight < duration) maxHeight = duration;
                dayIndex++;
                currentDay = currentDay.AddDays(1);
            }
            return coordsByCategory;
        }

        private string GetGroupedCategoryName(DateTime currentDay, DateTime end, int groupeRange)
        {
            var endRange = currentDay.AddDays(groupeRange - 1) < end ? currentDay.AddDays(groupeRange - 1).ToString("dd.MM") : end.ToString("dd.MM");
            string currentCategory = $"{currentDay.ToString("dd.MM")} - {endRange}";
            return currentCategory;
        }

        private Dictionary<string, List<Coordinates>> CalculateCoordsForSingleDayPresence(DateTime date, IEnumerable<string>? categories = null)
        {
            Dictionary<string, List<Coordinates>> coordsByCategory = new Dictionary<string, List<Coordinates>>();
            // считаем координаты для дня по часам
            var records = Cash[date.GetDayIndex()].InFilter(categories);
            foreach (var record in records)
            {
                if (!coordsByCategory.ContainsKey(record.BaseActivity.Category)) coordsByCategory.Add(record.BaseActivity.Category, new List<Coordinates>());
                coordsByCategory[record.BaseActivity.Category].AddRange(new[]
                    {
                        new Coordinates { X = record.BaseActivity.Begin.AddSeconds(-1).ToOADate(), Y = 0 },
                        new Coordinates { X = record.BaseActivity.Begin.ToOADate(), Y = 1 },
                        new Coordinates { X = record.BaseActivity.End.ToOADate(), Y = 1 },
                        new Coordinates { X = record.BaseActivity.End.AddSeconds(1).ToOADate(), Y = 0 }
                    });
            }
            _config.MaxPlotHeight = 1;
            return coordsByCategory;
        }
        #endregion
        #region Preset Plot View

        private Plot PresetPlot(DateTime begin, DateTime end, double maxHeight)
        {
            // настройка внешенего вида графика
            Plot plot = new Plot();
            plot.Title(_config.PlotTitle);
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

        private Plot PresetPlot(double begin, double end, double maxHeight)
        {
            // настройка внешенего вида графика
            Plot plot = new Plot();
            plot.Title(_config.PlotTitle);
            plot.YLabel("Hours spend");
            plot.XLabel("Date");

            // настройка засечек по оси X 
            var dtAx = plot.Axes.NumericTicksBottom();
            dtAx.TickGenerator = new ScottPlot.TickGenerators.NumericFixedInterval(1);

            // настройка границ по осям
            plot.Axes.SetLimitsX(begin, end);
            //plot.Axes.AutoScale();
            //var autoLimits = plot.Axes.GetLimits();
            plot.Axes.SetLimitsY(0, maxHeight * 1.3);
            return plot;
        }

        private Plot PresetPlotForSingleDayPresence(DateTime date)
        {
            // настройка внешенего вида графика
            Plot plot = new Plot();
            plot.Title(_config.PlotTitle);
            plot.YLabel("Presence activity");
            plot.XLabel("Time");

            // настройка часовых засечек по оси X
            var dtAx = plot.Axes.DateTimeTicksBottom();
            dtAx.TickGenerator = new ScottPlot.TickGenerators.DateTimeFixedInterval(
                new ScottPlot.TickGenerators.TimeUnits.Hour());

            // настройка отображения дат
            plot.RenderManager.RenderStarting += (s, e) =>
            {
                Tick[] ticks = plot.Axes.Bottom.TickGenerator.Ticks;
                for (int i = 0; i < ticks.Length; i++)
                {
                    DateTime dt = DateTime.FromOADate(ticks[i].Position);
                    string label = $"{dt:HH:00}";
                    ticks[i] = new Tick(ticks[i].Position, label);
                }
            };

            // настройка границ по осям
            plot.Axes.SetLimitsX(date.Date.ToOADate(), date.Date.AddDays(1).AddSeconds(-1).ToOADate());
            plot.Axes.SetLimitsY(0, _config.MaxPlotHeight + 1);
            return plot;
        }
        #endregion
        #endregion



    }
}
