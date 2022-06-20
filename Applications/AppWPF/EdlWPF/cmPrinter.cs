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
        public int LocationID { get; set; }
        public string LocationName { get; set; }
        public string IPAddress { get; set; }
        public bool Active { get; set; }
        public bool Maintenance { get; set; }
        public int ComputerID { get; set; }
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
        private bool? _traysprn;
        private string _ipaddress;
        private string _macaddress;
        private int _locationid;
        private string _locationname;
        private string _driver;
        private int _computerid;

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
        public bool? TraysPrn
        {
            get { return _traysprn; }
            set { _traysprn = value; RaisePropertyChanged("TraysPrn"); }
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
        public string IPAddress
        {
            get { return _ipaddress; }
            set { _ipaddress = value; RaisePropertyChanged("IPAddress"); }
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
        public int LocationID
        {
            get { return _locationid; }
            set { _locationid = value; RaisePropertyChanged("LocationID"); }
        }
        public string LocationName
        {
            get { return _locationname; }
            set { _locationname = value; RaisePropertyChanged("LocationName"); }
        }
        public int ComputerID
        {
            get { return _computerid; }
            set { _computerid = value; RaisePropertyChanged("ComputerID"); }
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

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            PrinterTrays.RemoveAt(currIndex);
        }
        #endregion
    }
    #endregion

    #region dgPrinter
    public class dgPrinter : Edl256.dgRow
    {
        private int _printerid;
        private int _trays;
        private string _name;
        private string _description = "";
        private int _locationid;
        private string _locationname;
        private string _ipaddress = "";
        private string _macaddress = "";
        private bool _active = true;
        private bool _maintenance;
        private bool _traysprn;

        #region Properties
        public int PrinterID
        {
            get { return _printerid; }
            set { _printerid = value; RaisePropertyChanged("PrinterID"); }
        }
        public int Trays
        {
            get { return _trays; }
            set { _trays = value; RaisePropertyChanged("Trays"); }
        }
        public bool TraysPrn
        {
            get { return _traysprn; }
            set { _traysprn = value; RaisePropertyChanged("TraysPrn"); }
        }
        public string Description
        {
            get { return _description; }
            set { _description = value; RaisePropertyChanged("Description"); }
        }
        public int LocationID
        {
            get { return _locationid; }
            set { _locationid = value; RaisePropertyChanged("LocationID"); }
        }
        public string LocationName
        {
            get { return _locationname; }
            set { _locationname = value; RaisePropertyChanged("LocationName"); }
        }
        public string IPAddress
        {
            get { return _ipaddress; }
            set { _ipaddress = value; RaisePropertyChanged("IPAddress"); }
        }
        public string MacAddress
        {
            get { return _macaddress; }
            set { _macaddress = value; RaisePropertyChanged("MacAddress"); }
        }
        public bool Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public bool Maintenance
        {
            get { return _maintenance; }
            set { _maintenance = value; RaisePropertyChanged("Maintenance"); }
        }
        #endregion

        #region Validation Unique
        public string Name
        {
            get { return _name; }
            set
            {
                _name = value;
                RaisePropertyChanged("Name");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return Name.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {

            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "Name":
                    if (string.IsNullOrEmpty(Name))
                        ErrorMsg = "EL NOMBRE NO PUEDE QUEDAR VACIO";
                    break;
                case "LocationID":
                    if (LocationID == 0)
                        ErrorMsg = "LA UBICACION NO PUEDE QUEDAR VACIA";
                    break;
                case "Trays":
                    if (Trays==0)
                        ErrorMsg = "DEBE INGRESAR EL NUMERO DE BANDEJAS";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region rgPrinters
    public class rgPrinters : Edl256.cmRegs
    {

        public Edl256.FullObservableCollection<dgPrinter> Detail = new Edl256.FullObservableCollection<dgPrinter>();

        #region ResetList
        public override void ResetList()
        {
            if (Detail != null) Detail.Clear();
        }
        #endregion

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            Detail.RemoveAt(currIndex);
        }
        #endregion
    }
    #endregion
}
