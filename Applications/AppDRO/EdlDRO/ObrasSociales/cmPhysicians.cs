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
    }

    public class cmPhysician : Edl256.cmCRUD
    {
        private int _physicianid;
        private string _name;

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
    }
}
