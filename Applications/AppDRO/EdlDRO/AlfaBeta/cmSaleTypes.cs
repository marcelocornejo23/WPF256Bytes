using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO.AlfaBeta
{
    public class enSaleType
    {
        public int STypeID { get; set; }
        public string Name { get; set; }
    }

    public class cmSaleType : Edl256.cmCRUD
    {
        private int _stypeid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int STypeID
        {
            get { return _stypeid; }
            set { _stypeid = value; RaisePropertyChanged("STypeID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
    }
}
