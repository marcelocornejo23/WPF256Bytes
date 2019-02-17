using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO.AlfaBeta
{
    public class enControlType
    {
        public int CTypeID { get; set; }
        public string Name { get; set; }
    }

    public class cmControlType : Edl256.cmCRUD
    {
        private int _ctypeid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int CTypeID
        {
            get { return _ctypeid; }
            set { _ctypeid = value; RaisePropertyChanged("CTypeID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
    }
}
