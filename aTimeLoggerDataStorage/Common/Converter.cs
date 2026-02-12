using aTimeLoggerDataStorage.DbEntities;
using aTimeLoggerDataStorage.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aTimeLoggerDataStorage.Common
{
    internal static class Converter
    {
        public static IEnumerable<ActivityDto> EntityToDto(IEnumerable<ActivityEntity> activities, IEnumerable<CategoryEntity> categories)
        {
            foreach(var act in activities)
            {
                var result = new ActivityDto
                {
                    Begin = act.Begin,
                    End = act.End,
                    Duration = act.Duration,
                    Description = act.Description,
                    Category = categories.First(x => x.Id == act.CategoryId).Description
                };
                yield return result;
            }
        }

        public static IEnumerable<ActivityDto> EntitiesToDto(this IEnumerable<ActivityEntity> activities, IEnumerable<CategoryEntity> categories)
        {
            foreach (var act in activities)
            {
                var result = new ActivityDto
                {
                    Begin = act.Begin,
                    End = act.End,
                    Duration = act.Duration,
                    Description = act.Description,
                    Category = categories.First(x => x.Id == act.CategoryId).Description
                };
                yield return result;
            }
        }
    }
}
