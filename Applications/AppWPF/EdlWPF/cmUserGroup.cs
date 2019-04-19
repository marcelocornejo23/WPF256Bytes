using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlWPF
{
    #region enUserGroup
    public class enUserGroup
    {
        public int UserGroupID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
    }
    #endregion

    #region cmUserGroup
    public class cmUserGroup : Edl256.cmCRUD
    {
        private int _usergroupid;
        private string _name;
        private bool? _active;
        private bool? _enabled;
        private int _printserverid;
        private string _location;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int UserGroupID
        {
            get { return _usergroupid; }
            set { _usergroupid = value; RaisePropertyChanged("UserGroupID"); }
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
        public int PrintServerID
        {
            get { return _printserverid; }
            set { _printserverid = value; RaisePropertyChanged("PrintServerID"); }
        }
        public string Location
        {
            get { return _location; }
            set { _location = value; RaisePropertyChanged("Location"); }
        }
    }
    #endregion

    #region cmCrudUserGroup
    public class cmCrudUserGroup : cmUserGroup
    {
        public Edl256.FullObservableCollection<dgPrinterForms> PrinterForms = new Edl256.FullObservableCollection<dgPrinterForms>();

        #region ResetList
        public override void ResetList()
        {
            if (PrinterForms != null) PrinterForms.Clear();
        }
        #endregion
    }
    #endregion
}
