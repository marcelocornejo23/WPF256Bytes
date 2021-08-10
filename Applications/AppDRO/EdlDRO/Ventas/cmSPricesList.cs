using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    public class enSPriceList
    {
        public int PListID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public int PListTypeID { get; set; }
        public string PListTypeName { get; set; }
        public int DaysDue { get; set; }
    }

    public class cmSPriceList : Edl256.cmCRUD
    {
        private int _plistid;
        private string _name;
        private bool? _active;
        private bool? _enabled;
        private int _plisttypeid;
        private string _plisttypename;
        private int _plistbaseid;
        private int _daysdue;
        private decimal _peradj;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int PListID
        {
            get { return _plistid; }
            set { _plistid = value;
                _name = (String.IsNullOrEmpty(_plisttypename) ? "" : _plisttypename.Trim() + " ") +
                    (_daysdue == 0 ? "" : _daysdue.ToString().Trim() + " DIAS") +
                    (_plistid == 0 ? "" : " (" + Edl256.Helper.StrZero(_plistid, 3) + ")");
                RaisePropertyChanged("PListID");
                RaisePropertyChanged("Name");
            }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public bool? Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public bool? Enabled
        {
            get { return _enabled; }
            set { _enabled = value; RaisePropertyChanged("Enabled"); }
        }
        public int PListTypeID
        {
            get { return _plisttypeid; }
            set { _plisttypeid = value; RaisePropertyChanged("PListTypeID"); }
        }
        public int PListBaseID
        {
            get { return _plistbaseid; }
            set { _plistbaseid = value; RaisePropertyChanged("PListBaseID"); }
        }
        public int DaysDue
        {
            get { return _daysdue; }
            set { _daysdue = value;
                _name = (String.IsNullOrEmpty(_plisttypename) ? "" : _plisttypename.Trim() + " ") +
                    (_daysdue == 0 ? "" : _daysdue.ToString().Trim() + " DIAS") +
                    (_plistid == 0 ? "" : " (" + Edl256.Helper.StrZero(_plistid, 3) + ")");
                RaisePropertyChanged("DaysDue");
                RaisePropertyChanged("Name");
            }
        }
        public decimal PerAdj
        {
            get { return _peradj; }
            set { _peradj = value; RaisePropertyChanged("PerAdj"); }
        }
        public string PListTypeName
        {
            get { return _plisttypename; }
            set
            {
                _plisttypename = value;
                _name = (String.IsNullOrEmpty(_plisttypename) ? "" : _plisttypename.Trim() + " ") +
                    (_daysdue == 0 ? "" : _daysdue.ToString().Trim() + " DIAS") +
                    (_plistid == 0 ? "" : " (" + Edl256.Helper.StrZero(_plistid, 3) + ")");
                RaisePropertyChanged("PListTypeName");
                RaisePropertyChanged("Name");
            }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (!(bool)_enabled) retval = "darkslategray";
                else
                {
                    if (_active != true) retval = "gray";
                }
                return retval;
            }
        }
    }
}
