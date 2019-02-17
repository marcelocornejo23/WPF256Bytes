using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    public class enRegion
    {
        public int RegionID { get; set; }
        public string Name { get; set; }
    }

    public class cmRegion : Edl256.cmCRUD
    {
        private int _regionid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int RegionID
        {
            get { return _regionid; }
            set { _regionid = value; RaisePropertyChanged("RegionID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
    }
}
