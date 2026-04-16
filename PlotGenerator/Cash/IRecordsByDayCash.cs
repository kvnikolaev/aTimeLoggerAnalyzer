using PlotGenerator.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlotGenerator.Cash
{
    internal interface IRecordsByDayCash
    {
        void AddToDay(DateOnly day, IEnumerable<RecordPresentation> records);
    }
}
