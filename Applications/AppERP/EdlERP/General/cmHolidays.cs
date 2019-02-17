using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    public class enHoliday
    {
        public DateTime HolidayID { get; set; }
        public string Name { get; set; }
    }

    public class cmHoliday : Edl256.cmCRUD
    {
        private DateTime _holidayid;
        private string _name;
        private bool? _bank;
        private bool? _logistic;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public DateTime HolidayID
        {
            get { return _holidayid; }
            set { _holidayid = value; RaisePropertyChanged("HolidayID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public bool? Bank
        {
            get { return _bank; }
            set { _bank = value; RaisePropertyChanged("Bank"); }
        }
        public bool? Logistic
        {
            get { return _logistic; }
            set { _logistic = value; RaisePropertyChanged("Logistic"); }
        }
    }
}
