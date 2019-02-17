using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO.AlfaBeta
{
    public class enUnitOfMeasurement
    {
        public int MUnitID { get; set; }
        public string Name { get; set; }
    }

    public class cmUnitOfMeasurement : Edl256.cmCRUD
    {
        private int _munitid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int MUnitID
        {
            get { return _munitid; }
            set { _munitid = value; RaisePropertyChanged("MUnitID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
    }
}
