using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlWPF
{
    public class enUserLevel
    {
        public int UserLevelID { get; set; }
        public string Name { get; set; }
    }

    public class cmUserLevel : Edl256.cmCRUD
    {
        private int _userlevelid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int UserLevelID
        {
            get { return _userlevelid; }
            set { _userlevelid = value; RaisePropertyChanged("UserLevelID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
    }
}
