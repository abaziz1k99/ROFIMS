
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
    public class CalendarEventInfoReposit : RepositoryBase<CalendarEventInfo>, ICalendarEventInfo
    {
        public CalendarEventInfoReposit(IServiceProvider provider) : base(provider)
        {
        }
    }
}
