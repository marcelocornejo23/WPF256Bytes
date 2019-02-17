using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    public class enWareHouses
    {
        public int WareHID { get; set; }
        public string Name { get; set; }
        public int OrdNum { get; set; }
        public int QtyDisp { get; set; }
    }

    public class cmWareHouses : Edl256.cmCRUD
    {
        private int _warehid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int WareHID
        {
            get { return _warehid; }
            set { _warehid = value; RaisePropertyChanged("WareHID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
    }
}
