using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlotGenerator.Model
{
    internal class RecordPresentationsByDay : IEnumerable<RecordPresentation>
    {
        readonly int _hashCode;
        public List<RecordPresentation> List { get; } = new List<RecordPresentation>();

        public RecordPresentationsByDay(DateTime day)
        {
            _hashCode = day.GetDayIndex();
        }

        public IEnumerable<RecordPresentation> InFilter(IEnumerable<string>? categories)
        {
            var result = List.AsEnumerable();
            if (categories != null)
                result = result.Where(x => categories.Contains(x.BaseActivity.Category));

            return result;
        }

        public IEnumerator<RecordPresentation> GetEnumerator()
        {
            return List.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return List.GetEnumerator();
        }

        public override int GetHashCode()
        {
            return _hashCode;
        }
    }
}
