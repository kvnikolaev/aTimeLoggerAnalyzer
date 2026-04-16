using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aTimeLoggerDataStorage.DbEntities
{
    public readonly record struct TagEntity
    {
        public long Id { get; init; }
        public string Tag { get; init; }
    }
}
