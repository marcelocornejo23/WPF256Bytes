using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlWPF
{
    #region enLocation
    public class enLocation
    {
        public int LocationID { get; set; }
        public string Name { get; set; }
    }
    #endregion

    #region cmLocation
    public class cmLocation : Edl256.cmCRUD
    {
        private int _locationid;
        private string _name;
        private bool? _active;
        private bool? _enabled;
        private int _printserverid;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int LocationID
        {
            get { return _locationid; }
            set { _locationid = value; RaisePropertyChanged("LocationID"); }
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
        public int PrintServerID
        {
            get { return _printserverid; }
            set { _printserverid = value; RaisePropertyChanged("PrintServerID"); }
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

    #region cmCrudLocation
    public class cmCrudLocation : cmLocation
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
