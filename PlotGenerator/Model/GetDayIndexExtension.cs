using ScottPlot.TickGenerators.TimeUnits;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace PlotGenerator.Model
{
    internal static class GetDayIndexExtension
    {
        private static DateTime _baseDate = new DateTime();

        public static int GetDayIndex(this DateTime day)
        {
            return (_baseDate - day).Days;
        }
    }
}
