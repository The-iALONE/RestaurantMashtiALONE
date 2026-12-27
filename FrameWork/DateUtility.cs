using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FrameWork
{
    public class DateUtility
    {
        public string ToPersianDateTime(DateTime t) {
            PersianCalendar pc = new PersianCalendar();
            return $"{pc.GetYear(t).ToString()}/{pc.GetMonth(t).ToString()}/{pc.GetDayOfMonth(t).ToString()}  {pc.GetHour(t).ToString()}:{pc.GetMinute(t).ToString()}:{pc.GetSecond(t).ToString()}";
        }
        public string ToPersianDate(DateTime date)
        {
            PersianCalendar pc = new PersianCalendar();
            return $"{pc.GetYear(date)}/{pc.GetMonth(date)}/{pc.GetDayOfMonth(date)}";
        }
        public string getCurrrentTimeToPersian()
        {
            return ToPersianDateTime(DateTime.Now);
        }
    }
}
