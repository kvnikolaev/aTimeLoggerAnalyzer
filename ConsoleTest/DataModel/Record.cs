using CsvHelper.Configuration.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CsvHelper.Configuration.Attributes;

namespace ConsoleTest.DataModel
{
    internal class Record
    {
        [Index(0)]
        public string? Category { get; set; }
        [Index(1)]
        public TimeSpan? Duration { get; set; }
        [Index(2)]
        public DateTime? Start { get; set; }
        [Index(3)]
        public DateTime? End { get; set; }
        [Index(4)]
        public string? Comment { get; set; }

        public override string ToString()
        {
            return string.Format("{0} {1} -> {2} : {3} [{4}]", Category, Start, End, Duration, Comment);
        }
    }
}
