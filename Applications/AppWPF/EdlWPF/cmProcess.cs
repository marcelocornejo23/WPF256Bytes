using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlWPF
{
    public class enProces
    {
        public int ProcID { get; set; }
        public string Name { get; set; }
        public string Folder { get; set; }
    }

    public class cmProces : Edl256.cmCRUD
    {
        private int _procid;
        private string _name;
        private string _folder;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int ProcID
        {
            get { return _procid; }
            set { _procid = value; RaisePropertyChanged("ProcID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }

        public string Folder
        {
            get { return _folder; }
            set { _folder = value; RaisePropertyChanged("Folder"); }
        }
    }
}
