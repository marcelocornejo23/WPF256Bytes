using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlWPF
{
    #region enPrinter
    public class enPrinter
    {
        public int PrinterID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Location { get; set; }
        public bool Active { get; set; }
        public bool Maintenance { get; set; }
    }
    #endregion

    #region cmPrinter
    public class cmPrinter : Edl256.cmCRUD
    {
        private int _printerid;
        private string _name;
        private string _description;
        private bool? _active;
        private bool? _enabled;
        private bool? _maintenance;
        private int _trays;
        private string _macaddress;
        private string _location;
        private string _driver;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int PrinterID
        {
            get { return _printerid; }
            set { _printerid = value; RaisePropertyChanged("PrinterID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public string Description
        {
            get { return _description; }
            set { _description = value; RaisePropertyChanged("Description"); }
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
        public bool? Maintenance
        {
            get { return _maintenance; }
            set { _maintenance = value; RaisePropertyChanged("Maintenance"); }
        }
        public int Trays
        {
            get { return _trays; }
            set { _trays = value; RaisePropertyChanged("Trays"); }
        }
        public string MacAddress
        {
            get { return _macaddress; }
            set { _macaddress = value; RaisePropertyChanged("MacAddress"); }
        }
        public string Driver
        {
            get { return _driver; }
            set { _driver = value; RaisePropertyChanged("Driver"); }
        }
        public string Location
        {
            get { return _location; }
            set { _location = value; RaisePropertyChanged("Location"); }
        }
    }
    #endregion

    #region cmCrudPrinter
    public class cmCrudPrinter : cmPrinter
    {
        public Edl256.FullObservableCollection<dgPrinterTrays> PrinterTrays = new Edl256.FullObservableCollection<dgPrinterTrays>();

        #region ResetList
        public override void ResetList()
        {
            if (PrinterTrays != null) PrinterTrays.Clear();
        }
        #endregion
    }
    #endregion
}
