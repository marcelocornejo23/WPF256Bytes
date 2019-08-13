using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlWPF
{
    public class enUserProfile
    {
        public int UserProfileID { get; set; }
        public string Name { get; set; }
    }

    public class cmUserProfile : Edl256.cmCRUD
    {
        private int _UserProfileid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int UserProfileID
        {
            get { return _UserProfileid; }
            set { _UserProfileid = value; RaisePropertyChanged("UserProfileID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
    }
}
