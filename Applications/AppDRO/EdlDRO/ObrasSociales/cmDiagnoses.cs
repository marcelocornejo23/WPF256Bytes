using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.ObrasSociales
{
    public class enDiagnose
    {
        public int DiagnoseID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
    }

    public class cmDiagnose : Edl256.cmCRUD
    {
        private int _diagnoseid;
        private string _name;
        private bool? _active;
        private bool? _enabled;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int DiagnoseID
        {
            get { return _diagnoseid; }
            set { _diagnoseid = value; RaisePropertyChanged("DiagnoseID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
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
