using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO.AlfaBeta
{
    public class enUnitType
    {
        public int UTypeID { get; set; }
        public string Name { get; set; }
    }

    public class cmUnitType : Edl256.cmCRUD
    {
        private int _utypeid;
        private string _name;
        private string _unitname;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int UTypeID
        {
            get { return _utypeid; }
            set { _utypeid = value; RaisePropertyChanged("UTypeID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public string UnitName
        {
            get { return _unitname; }
            set { _unitname = value; RaisePropertyChanged("UnitName"); }
        }
    }
}
