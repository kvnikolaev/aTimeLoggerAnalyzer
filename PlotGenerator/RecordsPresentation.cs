using aTimeLoggerDataStorage.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlotGenerator
{
    internal class RecordsPresentation
    {
        public readonly ActivityDto BaseActivity;

        private readonly DateTime _baseDate;
        private readonly DateTime _periodDate;

        public RecordsPresentation(ActivityDto activityDto, DateTime baseDate)
        {
            BaseActivity = activityDto;
            _baseDate = baseDate.Date;
            _periodDate = _baseDate.AddDays(1).AddSeconds(-1);
        }

        public DateTime Begin { 
            get
            {
                if (BaseActivity.Begin < _baseDate) return _baseDate;
                else return BaseActivity.Begin;
            } 
        }

        public DateTime End
        {
            get
            {
                if (BaseActivity.End > _periodDate) return _periodDate;
                return BaseActivity.End;
            }
        }
    }
}
