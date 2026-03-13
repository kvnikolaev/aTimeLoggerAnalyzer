using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aTimeLoggerDataStorage.DbEntities
{
    internal record ActivityEntity
    {
        public long? Id { get; init; }
        public required long CategoryId { get; init; }
        //public CategoryEntity Category { get; init; }
        public required TimeSpan Duration { get; init; }
        public required DateTime Begin { get; init; }
        public required DateTime End { get; init; }
        public string? Description { get; init; }
        public TagEntity? Tag { get; init; }
    }
}
