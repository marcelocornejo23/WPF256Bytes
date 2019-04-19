using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    public class enSchedule
    {
        public int ScheduleID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
    }

    public class cmSchedule : Edl256.cmCRUD
    {
        private int _scheduleid;
        private string _name;
        private bool? _active;
        private bool? _enabled;
        private bool? _dmon;
        private bool? _dtue;
        private bool? _dwed;
        private bool? _dthu;
        private bool? _dfri;
        private bool? _dsat;
        private string _hourini;
        private string _hourend;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int ScheduleID
        {
            get { return _scheduleid; }
            set { _scheduleid = value; RaisePropertyChanged("ScheduleID"); }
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
        public string HourIni
        {
            get { return _hourini; }
            set { _hourini = value; RaisePropertyChanged("HourIni"); }
        }
        public bool? DMon
        {
            get { return _dmon; }
            set { _dmon = value; RaisePropertyChanged("DMon"); }
        }
        public bool? DTue
        {
            get { return _dtue; }
            set { _dtue = value; RaisePropertyChanged("DTue"); }
        }
        public bool? DWed
        {
            get { return _dwed; }
            set { _dwed = value; RaisePropertyChanged("DWed"); }
        }
        public bool? DThu
        {
            get { return _dthu; }
            set { _dthu = value; RaisePropertyChanged("DThu"); }
        }
        public bool? DFri
        {
            get { return _dfri; }
            set { _dfri = value; RaisePropertyChanged("DFri"); }
        }
        public bool? DSat
        {
            get { return _dsat; }
            set { _dsat = value; RaisePropertyChanged("DSat"); }
        }
        public string HourEnd
        {
            get { return _hourend; }
            set { _hourend = value; RaisePropertyChanged("HourEnd"); }
        }
    }
}
