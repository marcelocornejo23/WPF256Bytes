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
    }

    public class cmDiagnoses : Edl256.cmCRUD
    {
        private int _diagnoseid;
        private string _name;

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
    }
}
