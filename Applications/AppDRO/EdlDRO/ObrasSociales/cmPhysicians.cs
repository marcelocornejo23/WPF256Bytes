using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.ObrasSociales
{
    public class enPhysician
    {
        public int PhysicianID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
    }

    public class cmPhysician : Edl256.cmCRUD
    {
        private int _physicianid;
        private string _name;
        private string _matriculaprovincial;
        private string _matriculanacional;
        private bool? _active;
        private bool? _enabled;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int PhysicianID
        {
            get { return _physicianid; }
            set { _physicianid = value; RaisePropertyChanged("PhysicianID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public string MatriculaProvincial
        {
            get { return _matriculaprovincial; }
            set { _matriculaprovincial = value; RaisePropertyChanged("MatriculaProvincial"); }
        }
        public string MatriculaNacional
        {
            get { return _matriculanacional; }
            set { _matriculanacional = value; RaisePropertyChanged("MatriculaNacional"); }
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
