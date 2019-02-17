using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region enSaleType
    public class enSaleType
    {
        public int HTypeID { get; set; }
        public string Name { get; set; }
    }
    #endregion

    #region cmSaleType
    public class cmSaleType : Edl256.cmCRUD
    {
        private int _htypeid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int HTypeID
        {
            get { return _htypeid; }
            set { _htypeid = value; RaisePropertyChanged("HTypeID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
    }
    #endregion
}
