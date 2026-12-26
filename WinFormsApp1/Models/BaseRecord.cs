using System;

namespace WinFormsApp1.Models
{
    public abstract class BaseRecord
    {
        private DateTime _date;

        public DateTime Date
        {
            get => _date;
            protected set
            {
                if (value == default)
                    throw new ArgumentException("تاريخ البيانات غير صالح.");
                _date = value.Date;
            }
        }

        protected BaseRecord(DateTime date)
        {
            Date = date;
        }

        public abstract void Validate();

        public virtual string GetSummary()
        {
            return $"التاريخ: {Date:dd-MM-yyyy}";
        }
    }
}
