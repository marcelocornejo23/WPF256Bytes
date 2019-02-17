using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    public class enAdmDoc
    {
        public int AdmDocID { get; set; }
        public string Name { get; set; }
    }

    public class cmAdmDoc : Edl256.cmCRUD
    {
        private int _admdocid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int AdmDocID
        {
            get { return _admdocid; }
            set { _admdocid = value; RaisePropertyChanged("AdmDocID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
    }
}
