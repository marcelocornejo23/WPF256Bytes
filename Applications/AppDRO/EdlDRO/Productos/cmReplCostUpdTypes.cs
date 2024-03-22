using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region enReplCostUpdType
    public class enReplCostUpdType
    {
        public int ReplCostUpdID { get; set; }
        public string Name { get; set; }
    }
    #endregion

    #region cmReplCostUpdType
    public class cmReplCostUpdType : Edl256.cmCRUD
    {
        private int _ReplCostUpdID;
        private string _name;
        private bool? _active;
        private bool? _enabled;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int ReplCostUpdID
        {
            get { return _ReplCostUpdID; }
            set { _ReplCostUpdID = value; RaisePropertyChanged("ReplCostUpdID"); }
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
    }
    #endregion
}
