using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO.AlfaBeta
{
    public class enAdministrationMethod
    {
        public int AMethID { get; set; }
        public string Name { get; set; }
    }

    public class cmAdministrationMethod : Edl256.cmCRUD
    {
        private int _amethid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int AMethID
        {
            get { return _amethid; }
            set { _amethid = value; RaisePropertyChanged("AMethID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
    }
}
