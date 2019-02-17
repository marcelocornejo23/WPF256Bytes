using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    public class enBankAccountType
    {
        public int BTypeID { get; set; }
        public string Name { get; set; }
    }

    public class cmBankAccountType : Edl256.cmCRUD
    {
        private int _btypeid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int BTypeID
        {
            get { return _btypeid; }
            set { _btypeid = value; RaisePropertyChanged("BTypeID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
    }
}
