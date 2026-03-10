using ConsoleTest.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.Validation
{
    internal class StatisticsHeaderVO : ValidationObject<StatisticsHeaderVO>
    {
        [DataField(0)]
        public string? Type { get; set; }
        [DataField(1)]
        public string? Duration { get; set; }
        [DataField(2)]
        public string? Percent { get; set; }

        public override DataSegment DataSegment => DataSegment.StatisticsHeader;

        public static IValidationObject Parse(string[]? fields)
        {
            var result = new StatisticsHeaderVO();
            result.OriginFields = fields;
            if (fields == null) return result;

            var orderedProps = typeof(StatisticsHeaderVO).GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public)
                .Where(x => Attribute.IsDefined(x, typeof(DataFieldAttribute)))
                .OrderBy(x => x.GetCustomAttribute<DataFieldAttribute>()!.Index).ToArray();

            for (int i = 0; i < orderedProps.Length; i++)
            {
                if (i >= fields.Length) return result;
                orderedProps[i].SetValue(result, fields[i]);
            }
            return result;
        }

        public override bool Equals(StatisticsHeaderVO? other)
        {
            var baseFields = base.Equals(other);
            var newFields = Type == other!.Type &&
                            Duration == other.Duration &&
                            Percent == other.Percent;
            return baseFields && newFields;
        }

        public override bool Equals(object? obj)
        {
            return obj is StatisticsHeaderVO && Equals(obj as StatisticsHeaderVO);
        }

    }
}
