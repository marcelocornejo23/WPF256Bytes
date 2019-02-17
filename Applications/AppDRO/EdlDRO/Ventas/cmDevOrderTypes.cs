using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO.Ventas
{
    public class enDevOrderType
    {
        public int DOrdTypeID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
    }

    public class cmDevOrderType : Edl256.cmCRUD
    {
        private int _dordtypeid;
        private string _name;
        private bool? _active;
        private bool? _enabled;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int DOrdTypeID
        {
            get { return _dordtypeid; }
            set { _dordtypeid = value; RaisePropertyChanged("DOrdTypeID"); }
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
    }
}
