using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using aTimeLoggerDataStorage.DbEntities;
using aTimeLoggerDataStorage.DTO;
using aTimeLoggerDataStorage.SQLite;


namespace ConsoleApp1
{
    internal record ActivityEntity
    {
        public int? Id { get; init; }
        public required int CategoryId { get; init; }
        //public CategoryEntity Category { get; init; }
        public required TimeSpan Duration { get; init; }
        public required DateTime Begin { get; init; }
        public required DateTime End { get; init; }
        public string? Description { get; init; }
        //public TagEntity? Tag { get; init; }
    }
    internal class ProgramDataStorage
    {
        public static void Main(string[] args)
        {
            var bd = SQLiteManager.CreateNewInstance();

            bd.AddActivity(new ActivityDto { Category = "SomeCategory", Begin = DateTime.Now, End = DateTime.Now.AddMinutes(-15), Duration = TimeSpan.FromMinutes(15), Description = "SomeComment" });
        }
    }
}
