using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlWPF
{
    #region enComputer
    public class enComputer
    {
        public int ComputerID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Users { get; set; }
        public int LocationID { get; set; }
        public string LocationName { get; set; }
        public string IPAddress { get; set; }
        public bool Active { get; set; }
        public bool Maintenance { get; set; }
    }
    #endregion

    #region cmComputer
    public class cmComputer : Edl256.cmCRUD
    {
        private int _computerid;
        private string _name;
        private string _description;
        private string _users;
        private bool? _active;
        private bool? _enabled;
        private bool? _maintenance;
        private int _printserverid;
        private string _ipaddress;
        private string _macaddress;
        private int _locationid;
        private string _locationname;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int ComputerID
        {
            get { return _computerid; }
            set { _computerid = value; RaisePropertyChanged("ComputerID"); }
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
        public string Users
        {
            get { return _users; }
            set { _users = value; RaisePropertyChanged("Users"); }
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
        public int PrintServerID
        {
            get { return _printserverid; }
            set { _printserverid = value; RaisePropertyChanged("PrintServerID"); }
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
    }
    #endregion

    #region cmCrudComputer
    public class cmCrudComputer : cmComputer
    {
        public Edl256.FullObservableCollection<dgPrinterForms> PrinterForms = new Edl256.FullObservableCollection<dgPrinterForms>();

        #region ResetList
        public override void ResetList()
        {
            if (PrinterForms != null) PrinterForms.Clear();
        }
        #endregion

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            PrinterForms.RemoveAt(currIndex);
        }
        #endregion
    }
    #endregion

    #region dgComputer
    public class dgComputer: Edl256.dgRow
    {
        private int _computerid;
        private string _name;
        private string _description="";
        private string _users="";
        private int _locationid;
        private string _locationname;
        private string _ipaddress = "";
        private string _macaddress="";
        private bool _active=true;
        private bool _maintenance;

        #region Properties
        public int ComputerID
        {
            get { return _computerid; }
            set { _computerid = value; RaisePropertyChanged("ComputerID"); }
        }
        public string Description
        {
            get { return _description; }
            set { _description = value; RaisePropertyChanged("Description"); }
        }
        public string Users
        {
            get { return _users; }
            set { _users = value; RaisePropertyChanged("Users"); }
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
                    if (LocationID==0)
                        ErrorMsg = "LA UBICACION NO PUEDE QUEDAR VACIA";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region rgComputers
    public class rgComputers : Edl256.cmRegs
    {
        public Edl256.FullObservableCollection<dgComputer> Detail = new Edl256.FullObservableCollection<dgComputer>();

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
