using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.ObrasSociales
{
    public class enAdmAgreement
    {
        public int AdmID { get; set; }
        public string Name { get; set; }
    }

    public class cmAdmAgreement : Edl256.cmCRUD
    {
        private int _admid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int AdmID
        {
            get { return _admid; }
            set { _admid = value; RaisePropertyChanged("AdmID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
    }
}
