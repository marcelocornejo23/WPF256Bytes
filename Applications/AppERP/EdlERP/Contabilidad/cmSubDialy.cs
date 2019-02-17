using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    public class enSubDialy
    {
        public int SubDiaID { get; set; }
        public string Name { get; set; }
    }

    public class cmSubDialy : Edl256.cmCRUD
    {
        private int _subdiaid;
        private string _name;
        private int _entryno;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int SubDiaID
        {
            get { return _subdiaid; }
            set { _subdiaid = value; RaisePropertyChanged("SubDiaID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public int EntryNo
        {
            get { return _entryno; }
            set { _entryno = value; RaisePropertyChanged("EntryNo"); }
        }
    }
}
