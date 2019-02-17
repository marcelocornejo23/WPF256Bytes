using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    public class enIngBrutosType
    {
        public int IngBTypeID { get; set; }
        public string Name { get; set; }
    }

    public class cmIngBrutosType : Edl256.cmCRUD
    {
        private int _ingbtypeid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int IngBTypeID
        {
            get { return _ingbtypeid; }
            set { _ingbtypeid = value; RaisePropertyChanged("IngBTypeID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
    }
}
