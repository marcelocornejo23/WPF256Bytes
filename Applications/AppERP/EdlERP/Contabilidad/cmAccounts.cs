using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    public class enAccount
    {
        public string AccountID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public bool Entries { get; set; }
    }

    public class cmAccount : Edl256.cmCRUD
    {
        private string _accountid;
        private string _name;
        private bool? _active;
        private bool? _enabled;
        private bool? _entries;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public string AccountID
        {
            get { return _accountid; }
            set { _accountid = value; RaisePropertyChanged("AccountID"); }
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
        public bool? Entries
        {
            get { return _entries; }
            set { _entries = value; RaisePropertyChanged("Entries"); }
        }
    }
}
