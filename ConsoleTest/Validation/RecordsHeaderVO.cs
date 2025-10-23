using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using ConsoleTest.DataModel;

namespace ConsoleTest.Validation
{
    /// <summary>
    /// "Тип","Продолжительность","Начало","Конец","Комментарий"
    /// </summary>
    internal class RecordsHeaderVO : ValidationObject<RecordsHeaderVO>
    {
        [DataField(0)]
        public string? Type { get; set; }
        [DataField(1)]
        public string? Duration { get; set; }
        [DataField(2)]
        public string? Begin { get; set; }
        [DataField(3)]
        public string? End { get; set; }
        [DataField(4)]
        public string? Comment { get; set; }

        public override DataSegment DataSegment => DataSegment.RecordsHeader;

        public static IValidationObject Parse(string[]? fields)
        {
            var result = new RecordsHeaderVO();
            if (fields == null) return result;

            var orderedProps = typeof(RecordsHeaderVO).GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public)
                .Where(x => Attribute.IsDefined(x, typeof(DataFieldAttribute)))
                .OrderBy(x => x.GetCustomAttribute<DataFieldAttribute>()!.Index).ToArray();

            for (int i = 0; i < orderedProps.Length; i++)
            {
                if (i >= fields.Length) return result;
                orderedProps[i].SetValue(result, fields[i]);
            }

            result.OriginFields = fields;
            return result;
        }

        public override bool Equals(RecordsHeaderVO? other)
        {
            var baseFields = base.Equals(other);
            var newFields = Type == other!.Type &&
                            Duration == other.Duration &&
                            Begin == other.Begin &&
                            End == other.End;
            return baseFields && newFields;
        }

        public override bool Equals(object? obj)
        {
            return obj is RecordsHeaderVO && Equals(obj as RecordsHeaderVO);
        }


    }
}
