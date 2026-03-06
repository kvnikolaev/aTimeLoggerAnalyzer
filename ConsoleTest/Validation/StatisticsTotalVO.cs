using ConsoleTest.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleTest.Validation
{
    internal class StatisticsTotalVO : ValidationObject<StatisticsTotalVO>
    {
        [DataField(0)]
        public string? TotalString { get; set; }
        [DataField(1)]
        public TimeSpan? Duration { get; set; }
        [DataField(2)]
        public double? Percent { get; set; }

        public override DataSegment DataSegment => DataSegment.StatisticsTotal;

        public static StatisticsTotalVO Parse(string[]? fields)
        {
            StatisticsTotalVO result = new StatisticsTotalVO();
            if (fields == null || fields.Length != aTimeLoggerDataModel.StatisticsHeaderFieldsCount)
                return result;

            if (!string.IsNullOrWhiteSpace(fields[0]))
                result.TotalString = fields[0];

            result.Duration = ParseDurationField(fields[1]);

            if (double.TryParse(fields[2], out double percent))
                result.Percent = percent;

            result.OriginFields = fields;
            return result;
        }

        private static TimeSpan? ParseDurationField(string field)
        {
            var components = field.Split(':'); //[hours, minutes, seconds]
            if (components.Length == 3)
                if (int.TryParse(components[0], out int hours))
                    if (int.TryParse(components[1], out int minutes))
                        if (int.TryParse(components[2], out int secomds))
                            return new TimeSpan(hours, minutes, secomds);
            return null;
        }

        public override string ToString()
        {
            var durationFormate = Duration.HasValue ?
                $"{Math.Truncate(Duration.Value.TotalHours)}:{Duration.Value.Minutes.ToString("D2")}:{Duration.Value.Seconds.ToString("D2")}" :
                " ";
            return string.Join(", ", TotalString, durationFormate, Percent);
        }

        public override bool Equals(StatisticsTotalVO? other)
        {
            var baseFields = base.Equals(other);
            var newFields = TotalString == other.TotalString &&
                            Duration == other.Duration &&
                            Percent == other.Percent;
            return baseFields && newFields;
        }

        public override bool Equals(object? obj)
        {
            return obj is StatisticsTotalVO && Equals(obj as StatisticsTotalVO);
        }

    }
}
