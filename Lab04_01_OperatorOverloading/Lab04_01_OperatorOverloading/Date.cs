using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab04_01_OperatorOverloading
{
    class Date
    {
        public int Year { get; private set; }
        public int Month { get; private set; }
        public int Day { get; private set; }

        public Date(int day, int month, int year)
        {
            Day = day;
            Month = month;
            Year = year;
        }

        public override string ToString()
        {
            return string.Format("{0:D2}.{1:D2}.{2:D4}", this.Day, this.Month, this.Year);
        }

        public Date AddDays(int dayCount)
        {
            this.Day += dayCount;
            return this;
        }

        public static Date operator +(Date date, int dayCount)
        {
            //date.Day += dayCount;
            //return date;
            return new Date(date.Day + dayCount, date.Month, date.Year);
        }

        public static Date operator ++(Date date)
        {
            //date.Day++;
            //return date;
            return new Date(date.Day + 1, date.Month, date.Year);
        }

        public static bool operator ==(Date date1, Date date2)
        {
            if (ReferenceEquals(date1, date2))
            {
                return true;
            }
            if (ReferenceEquals(date1, null) || ReferenceEquals(date2, null))
            {
                return false;
            }

            return date1.Day == date2.Day
                && date1.Month == date2.Month
                && date1.Year == date2.Year;
        }

        public static bool operator !=(Date date1, Date date2)
        {
            return !(date1 == date2);
        }

        //public static explicit operator string(Date date)
        public static implicit operator string(Date date)
        {
            return date.ToString();
        }
    }
}
