using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    public class enTaxType
    {
        public int TaxTypeID { get; set; }
        public string Name { get; set; }
    }

    public class cmTaxType : Edl256.cmCRUD
    {
        private int _taxtypeid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int TaxTypeID
        {
            get { return _taxtypeid; }
            set { _taxtypeid = value; RaisePropertyChanged("TaxTypeID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
    }
}
