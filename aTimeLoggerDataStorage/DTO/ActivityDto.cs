using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aTimeLoggerDataStorage.DTO
{
    public class ActivityDto
    {
        public string Category { get; set; } = null!;
        public DateTime Begin { get; set; }
        public DateTime End { get; set; }
        public TimeSpan Duration { get; set; }
        public string Description { get; set; } = null!;
    }
}
