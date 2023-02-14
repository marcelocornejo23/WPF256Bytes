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
        public bool Active { get; set; }
    }

    public class cmInsurance : Edl256.cmCRUD
    {
        private int _medinsid;
        private string _name;
        private string _description;
        private string _rnos;
        private int _admid;
        private bool? _active;
        private bool? _enabled;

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
        public string Description
        {
            get { return _description; }
            set { _description = value; RaisePropertyChanged("Description"); }
        }
        public string RNOS
        {
            get { return _rnos; }
            set { _rnos = value; RaisePropertyChanged("RNOS"); }
        }
        public bool? Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public bool? Enabled
        {
            get { return _enabled; }
            set { _enabled = value; RaisePropertyChanged("Enabled"); }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (!(bool)_enabled) retval = "darkslategray";
                else
                {
                    if (_active != true) retval = "gray";
                }
                return retval;
            }
        }
    }
}
