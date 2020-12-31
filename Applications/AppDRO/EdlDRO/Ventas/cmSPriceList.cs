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
    }

    public class cmSPriceList : Edl256.cmCRUD
    {
        private int _plistid;
        private string _name;
        private bool? _active;
        private bool? _enabled;
        private int _invtypeid;
        private bool? _applyptope;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int PListID
        {
            get { return _plistid; }
            set { _plistid = value; RaisePropertyChanged("PListID"); }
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
        public int InvTypeID
        {
            get { return _invtypeid; }
            set { _invtypeid = value; RaisePropertyChanged("InvTypeID"); }
        }
        public bool? ApplyPTope
        {
            get { return _applyptope; }
            set { _applyptope = value; RaisePropertyChanged("ApplyPTope"); }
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
