using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.ObrasSociales
{
    public class enInsurance
    {
        public int MedInsID { get; set; }
        public string Name { get; set; }
    }

    public class cmInsurance : Edl256.cmCRUD
    {
        private int _medinsid;
        private string _name;
        private string _description;
        private string _rnos;
        private int _admid;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int MedInsID
        {
            get { return _medinsid; }
            set { _medinsid = value; RaisePropertyChanged("MedInsID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public int AdmID
        {
            get { return _admid; }
            set { _admid = value; RaisePropertyChanged("AdmID"); }
        }
        public string Descriptin
        {
            get { return _description; }
            set { _description = value; RaisePropertyChanged("Description"); }
        }
        public string RNOS
        {
            get { return _rnos; }
            set { _rnos = value; RaisePropertyChanged("RNOS"); }
        }
    }
}
