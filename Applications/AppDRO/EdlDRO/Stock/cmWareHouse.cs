using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    public class enWarehouses
    {
        public int WarehID { get; set; }
        public string Name { get; set; }
        public int OrdNum { get; set; }
        public int QtyDisp { get; set; }
    }

    public class cmWarehouses : Edl256.cmCRUD
    {
        private int _warehid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int WarehID
        {
            get { return _warehid; }
            set { _warehid = value; RaisePropertyChanged("WarehID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
    }
}
