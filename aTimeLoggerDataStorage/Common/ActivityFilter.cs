using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aTimeLoggerDataStorage.Common
{
    public record ActivityFilter(DateTime? begin, DateTime? end, IEnumerable<string> category);
}
