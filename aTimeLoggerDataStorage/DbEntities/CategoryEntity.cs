using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aTimeLoggerDataStorage.DbEntities
{
    internal record CategoryEntity //!! readonly struct
    {
        public long? Id { get; init; } 
        public required string Description { get; init; }
    }
}
