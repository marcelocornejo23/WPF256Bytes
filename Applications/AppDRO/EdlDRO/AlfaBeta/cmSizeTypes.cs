using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO.AlfaBeta
{
    public class enSizeType
    {
        public int ZTypeID { get; set; }
        public string Name { get; set; }
    }

    public class cmSizeType : Edl256.cmCRUD
    {
        private int _ztypeid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int ZTypeID
        {
            get { return _ztypeid; }
            set { _ztypeid = value; RaisePropertyChanged("ZTypeID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
    }
}
