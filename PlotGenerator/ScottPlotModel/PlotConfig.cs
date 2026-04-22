using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlotGenerator.ScottPlotModel
{
    internal record struct PlotConfig (string PlotTitle, string OutFileName, double MaxPlotHeight)
    {
        public static PlotConfig GetDefault()
        {
            return new PlotConfig();
        }
    }
    
}
