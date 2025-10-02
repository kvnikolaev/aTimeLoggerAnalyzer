using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1.DataModel
{
    public class StatisticRecord
    {
        public string Category { get; set; }
        public TimeSpan Duration { get; set; }
        public double Percentage { get; set; }

    }
}
