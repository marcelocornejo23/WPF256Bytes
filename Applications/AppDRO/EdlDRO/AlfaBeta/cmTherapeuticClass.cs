using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO.AlfaBeta
{
    public class enTherapeuticClass
    {
        public int TClassID { get; set; }
        public string Name { get; set; }
    }

    public class cmTherapeuticClass : Edl256.cmCRUD
    {
        private int _tclassid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int TClassID
        {
            get { return _tclassid; }
            set { _tclassid = value; RaisePropertyChanged("TClassID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
    }
}
