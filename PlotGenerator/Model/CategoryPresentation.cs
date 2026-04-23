using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlotGenerator.Model
{
    internal class CategoryPresentation
    {
        public string CategoryName { get; init; } = null!;
        public string[] SubCategories { get; init; } = null!;
    }
}
