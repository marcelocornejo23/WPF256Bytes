using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    public class enShipType
    {
        public int ShipTypeID { get; set; }
        public string Name { get; set; }
    }

    public class cmShipType : Edl256.cmCRUD
    {
        private int _shiptypeid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int ShipTypeID
        {
            get { return _shiptypeid; }
            set { _shiptypeid = value; RaisePropertyChanged("ShipTypeID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
    }
}
