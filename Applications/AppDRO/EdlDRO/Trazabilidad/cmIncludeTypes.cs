using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    public class enIncludeType
    {
        public int ITypeID { get; set; }
        public string Name { get; set; }
    }

    public class cmIncludeType : Edl256.cmCRUD
    {
        private int _itypeid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int ITypeID
        {
            get { return _itypeid; }
            set { _itypeid = value; RaisePropertyChanged("ITypeID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
    }
}
