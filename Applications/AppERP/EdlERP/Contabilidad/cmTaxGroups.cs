using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    public class enTaxGroup
    {
        public int TaxGroupID { get; set; }
        public string Name { get; set; }
    }

    public class cmTaxGroup : Edl256.cmCRUD
    {
        private int _taxgroupid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int TaxGroupID
        {
            get { return _taxgroupid; }
            set { _taxgroupid = value; RaisePropertyChanged("TaxGroupID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
    }
}
