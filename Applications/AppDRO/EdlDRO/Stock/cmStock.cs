using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region enStock
    public class enStock
    {
        public int StockID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public int NumLabel { get; set; }
    }
    #endregion

    #region cmStock
    public class cmStock : Edl256.cmCRUD
    {
        private int _stockid;
        private string _name;
        private bool? _active;
        private bool? _enabled;
        private int _expminmonth;
        private int _numlabel;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int StockID
        {
            get { return _stockid; }
            set { _stockid = value; RaisePropertyChanged("StockID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public bool? Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public bool? Enabled
        {
            get { return _enabled; }
            set { _enabled = value; RaisePropertyChanged("Enabled"); }
        }
        public int ExpMinMonth
        {
            get { return _expminmonth; }
            set { _expminmonth = value; RaisePropertyChanged("ExpMinMonth"); }
        }
        public int NumLabel
        {
            get { return _numlabel; }
            set { _numlabel = value; RaisePropertyChanged("NumLabel"); }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (!(bool)_enabled) retval = "darkslategray";
                else
                {
                    if (_active != true) retval = "gray";
                }
                return retval;
            }
        }
    }
    #endregion
}
