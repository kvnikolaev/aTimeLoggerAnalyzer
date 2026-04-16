using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aTimeLoggerDataStorage.DTO
{
    public class PeriodDataDto
    {
        public ActivityDto[] Activities { get; set; } = null!;

        public string[] CategoriesInPeriod { get; set; } = null!;
    }
}
