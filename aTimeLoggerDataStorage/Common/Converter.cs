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

        public static PeriodDataDto EntitiesToPeriodDataDto(this IEnumerable<ActivityEntity> activities, IEnumerable<CategoryEntity> categories)
        {
            var resultActivities = new List<ActivityDto>();
            var resultCategories = new List<string>();
            foreach (var act in activities)
            {
                var category = categories.First(x => x.Id == act.CategoryId).Description;
                resultActivities.Add(
                    new ActivityDto
                    {
                        Begin = act.Begin,
                        End = act.End,
                        Duration = act.Duration,
                        Description = act.Description,
                        Category = category
                    });
                resultCategories.Add(category);
            }

            return new PeriodDataDto { Activities = resultActivities.ToArray(), CategoriesInPeriod = resultCategories.ToArray() };
        }
    }
}
