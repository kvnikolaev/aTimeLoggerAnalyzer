using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CsvHelper.Configuration.Attributes;

namespace ConsoleTest.DataModel
{
    internal class StatisticRecord
    {
        [Index(0)]
        public string Category { get; set; }
        [Index(1)]
        public TimeSpan Duration { get; set; }
        [Index(2)]
        public double Percentage { get; set; }

        public override string ToString()
        {
            return string.Format("{0} - {1} : {2}%", Category, Duration, Percentage);
        }
    }
}
