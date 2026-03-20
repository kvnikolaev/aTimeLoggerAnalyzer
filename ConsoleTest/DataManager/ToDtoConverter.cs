using aTimeLoggerDataStorage.DTO;
using ConsoleTest.Validation;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.DataManager
{
    internal static class ToDtoConverter
    {
        public static ActivityDto ToDto(this IValidationObject validationObject)
            => validationObject.DataSegment switch
            {
                DataSegment.Records => ((RecordVO)validationObject).ToDto(),
                _ => throw new ArgumentException("Unknown record Data Segment")
            };
       

        public static ActivityDto ToDto([NotNull] this RecordVO record)
        {
            var result = new ActivityDto
            {
                Begin = record.Begin!.Value,
                End = record.End!.Value,
                Duration = record.Duration!.Value,
                Category = record.Type!,
                Description = record.Comment
            };
            return result;
        }
    }
}
