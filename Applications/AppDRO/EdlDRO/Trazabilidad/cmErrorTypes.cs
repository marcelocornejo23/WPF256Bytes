using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    public class enErrorType
    {
        public int ErrorID { get; set; }
        public string Name { get; set; }
    }

    public class cmErrorType : Edl256.cmCRUD
    {
        private int _errorid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int ErrorID
        {
            get { return _errorid; }
            set { _errorid = value; RaisePropertyChanged("ErrorID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
    }
}
