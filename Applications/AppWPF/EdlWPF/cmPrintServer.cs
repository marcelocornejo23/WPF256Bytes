using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlWPF
{
    public class enPrintServer
    {
        public int PrintServerID { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
    }

    public class cmPrintServer : Edl256.cmCRUD
    {
        private int _printserverid;
        private string _name;
        private bool? _active;
        private bool? _enabled;
        private string _location;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int PrintServerID
        {
            get { return _printserverid; }
            set { _printserverid = value; RaisePropertyChanged("PrintServerID"); }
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
        public string Location
        {
            get { return _location; }
            set { _location = value; RaisePropertyChanged("Location"); }
        }
    }
}
