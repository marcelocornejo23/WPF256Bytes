using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.ObrasSociales
{
    public class enMember
    {
        public int MemberID { get; set; }
        public string Name { get; set; }
    }

    public class cmMember : Edl256.cmCRUD
    {
        private int _memberid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int MemberID
        {
            get { return _memberid; }
            set { _memberid = value; RaisePropertyChanged("MemberID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
    }
}
