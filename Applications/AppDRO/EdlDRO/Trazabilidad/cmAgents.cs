using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region enAgent
    public class enAgent
    {
        public int AgentID { get; set; }
        public string AgentName { get; set; }
        public bool Active { get; set; }
        public bool GlnActive { get; set; }
        public string AgentProvCode { get; set; }
        public int CityID { get; set; }
        public string AgentCityName { get; set; }
        public string AgentPostalCode { get; set; }
        public string AgentAddress { get; set; }
        public string AgentAddressNote { get; set; }
        public string AgentCuit { get; set; }
        public string AgentGln { get; set; }
        public int ATypeID { get; set; }
        public string AgentTypeName { get; set; }
        public int OrdNum { get; set; }
        public string Schedule { get; set; }
        public bool Vacations { get; set; }
        public bool ExcepCompras { get; set; }
        public bool ExcepVentas { get; set; }
        public bool ExcepDevVtas { get; set; }
    }
    #endregion

    #region cmAgent
    public class cmAgent : Edl256.cmCRUD
    {
        #region Fields
        private int _agentid;
        private string _name;
        private int _atypeid;
        private string _atypename;
        private string _gln;
        private bool? _glnactive;
        private bool? _active;
        private bool? _enabled;
        private bool? _admdoc;
        private string _taxname;
        private string _cuit;
        private int _ivaid;
        private string _ivaname;
        private int _cityid;
        private string _postalcode;
        private string _provcode;
        private string _provincename;
        private string _cityname;
        private string _citypostalcode;
        private string _addressstreet;
        private string _addressnumber;
        private int _addressfloor;
        private string _addressnote;
        private string _email;
        private string _phone;
        private string _fax;
        private string _contact;
        private string _schedule;
        private string _note;
        private bool? _vacations;
        private DateTime _vacationsdateini;
        private DateTime _vacationsdateend;
        private DateTime _sntdatealta;
        private DateTime _sntdatemodi;
        private DateTime _sntdatebaja;
        private bool? _excepcompras;
        private bool? _excepventas;
        private bool? _excepdevvtas;
        private bool? _compras;
        private bool? _ventas;
        #endregion

        #region Properties

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int AgentID
        {
            get { return _agentid; }
            set { _agentid = value; RaisePropertyChanged("AgentID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public int ATypeID
        {
            get { return _atypeid; }
            set { _atypeid = value; RaisePropertyChanged("ATypeID"); }
        }
        public string ATypeName
        {
            get { return _atypename; }
            set { _atypename = value; RaisePropertyChanged("ATypeName"); }
        }
        public string Gln   
        {
            get { return _gln; }
            set { _gln = value; RaisePropertyChanged("Gln"); }
        }
        public bool? GlnActive
        {
            get { return _glnactive; }
            set { _glnactive = value; RaisePropertyChanged("GlnActive"); }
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
        public bool? AdmDoc
        {
            get { return _admdoc; }
            set { _admdoc = value; RaisePropertyChanged("AdmDoc"); }
        }
        public string TaxName
        {
            get { return _taxname; }
            set { _taxname = value; RaisePropertyChanged("TaxName"); }
        }
        public int IvaID
        {
            get { return _ivaid; }
            set { _ivaid = value; RaisePropertyChanged("IvaID"); }
        }
        public string IvaName
        {
            get { return _ivaname; }
            set { _ivaname = value; RaisePropertyChanged("IvaName"); }
        }
        public string Cuit
        {
            get { return _cuit; }
            set { _cuit = value; RaisePropertyChanged("Cuit"); }
        }
        public string AddressStreet
        {
            get { return _addressstreet; }
            set
            {
                _addressstreet = value;
                RaisePropertyChanged("AddressStreet");
                RaisePropertyChanged("Address");
            }
        }
        public string AddressNumber
        {
            get { return _addressnumber; }
            set
            {
                _addressnumber = value;
                RaisePropertyChanged("AddressNumber");
                RaisePropertyChanged("Address");
            }
        }
        public int AddressFloor
        {
            get { return _addressfloor; }
            set
            {
                _addressfloor = value;
                RaisePropertyChanged("AddressFloor");
                RaisePropertyChanged("Address");
            }
        }
        public string Address
        {
            get
            {
                string retval = "";
                if (!String.IsNullOrEmpty(_addressstreet))
                    retval = retval + _addressstreet.Trim();
                if (!String.IsNullOrEmpty(_addressnumber))
                    retval = retval + " " + _addressnumber.Trim();
                if (_addressfloor != 0)
                    retval = retval + " " + _addressfloor.ToString().Trim();
                return retval.Trim();
            }
        }
        public string AddressNote
        {
            get { return _addressnote; }
            set { _addressnote = value; RaisePropertyChanged("AddressNote"); }
        }
        public int CityID
        {
            get { return _cityid; }
            set { _cityid = value; RaisePropertyChanged("CityID"); }
        }

        public string PostalCode
        {
            get { return _postalcode; }
            set { _postalcode = value; RaisePropertyChanged("PostalCode"); }
        }
        public string ProvCode
        {
            get { return _provcode; }
            set { _provcode = value; RaisePropertyChanged("ProvCode"); }
        }

        public string ProvinceName
        {
            get { return _provincename; }
            set { _provincename = value; RaisePropertyChanged("ProvinceName"); }
        }
        public string CityName
        {
            get { return _cityname; }
            set { _cityname = value; RaisePropertyChanged("CityName"); }
        }
        public string CityPostalCode
        {
            get { return _citypostalcode; }
            set { _citypostalcode = value; RaisePropertyChanged("CityPostalCode"); }
        }
        public string Email
        {
            get { return _email; }
            set { _email = value; RaisePropertyChanged("Email"); }
        }
        public string Phone
        {
            get { return _phone; }
            set { _phone = value; RaisePropertyChanged("Phone"); }
        }
        public string Fax
        {
            get { return _fax; }
            set { _fax = value; RaisePropertyChanged("Fax"); }
        }
        public string Contact
        {
            get { return _contact; }
            set { _contact = value; RaisePropertyChanged("Contact"); }
        }
        public string Schedule
        {
            get { return _schedule; }
            set { _schedule = value; RaisePropertyChanged("Schedule"); }
        }
        public string Note
        {
            get { return _note; }
            set { _note = value; RaisePropertyChanged("Note"); }
        }

        public DateTime VacationsDateIni
        {
            get { return _vacationsdateini; }
            set
            {
                _vacationsdateini = value;
                DateTime today = DateTime.Now;
                bool? retval = null;
                if (_vacationsdateini > new DateTime(2001, 01, 01) & _vacationsdateend > new DateTime(2001, 01, 01))
                {
                    retval = (_vacationsdateend >= _vacationsdateini &
                        today >= _vacationsdateini & today < _vacationsdateend.AddDays(1)) ? true : false;
                }
                _vacations = retval;
                RaisePropertyChanged("VacationsDateIni");
                RaisePropertyChanged("Vacations");
            }
        }
        public DateTime VacationsDateEnd
        {
            get { return _vacationsdateend; }
            set
            {
                _vacationsdateend = value;
                DateTime today = DateTime.Now;
                bool? retval = null;
                if (_vacationsdateini > new DateTime(2001, 01, 01) & _vacationsdateend > new DateTime(2001, 01, 01))
                {
                    retval = (_vacationsdateend >= _vacationsdateini &
                        today >= _vacationsdateini & today < _vacationsdateend.AddDays(1)) ? true : false;
                }
                _vacations = retval;
                RaisePropertyChanged("VacationsDateEnd");
                RaisePropertyChanged("Vacations");
            }
        }
        public bool? Vacations
        {
            get { return _vacations; }
            set { _vacations = value; RaisePropertyChanged("Vacations"); }
        }
        public DateTime SNTDateAlta
        {
            get { return _sntdatealta; }
            set { _sntdatealta = value; RaisePropertyChanged("SNTDateAlta"); }
        }
        public DateTime SNTDateModi
        {
            get { return _sntdatemodi; }
            set { _sntdatemodi = value; RaisePropertyChanged("SNTDateModi"); }
        }
        public DateTime SNTDateBaja
        {
            get { return _sntdatebaja; }
            set { _sntdatebaja = value; RaisePropertyChanged("SNTDateBaja"); }
        }
        public bool? ExcepCompras
        {
            get { return _excepcompras; }
            set { _excepcompras = value; RaisePropertyChanged("ExcepCompras"); }
        }
        public bool? ExcepVentas
        {
            get { return _excepventas; }
            set { _excepventas = value; RaisePropertyChanged("ExcepVentas"); }
        }
        public bool? ExcepDevVtas
        {
            get { return _excepdevvtas; }
            set { _excepdevvtas = value; RaisePropertyChanged("ExcepDevVtas"); }
        }
        public bool? Compras
        {
            get { return _compras; }
            set { _compras = value; RaisePropertyChanged("Compras"); }
        }
        public bool? Ventas
        {
            get { return _ventas; }
            set { _ventas = value; RaisePropertyChanged("Ventas"); }
        }
        #endregion
    }
    #endregion

    #region cmCrudAgent
    public class cmCrudAgent : cmAgent
    {
        public Edl256.FullObservableCollection<dgAdmDocs> AdmDocs = new Edl256.FullObservableCollection<dgAdmDocs>();

        #region ResetList
        public override void ResetList()
        {
            if (AdmDocs != null) AdmDocs.Clear();
        }
        #endregion

        #region RemoveInvalidItems
        public override void RemoveInvalidItems()
        {
            List<Edl256.dgRow> dgRow = new List<Edl256.dgRow>();
            dgRow.AddRange(AdmDocs.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            int j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    AdmDocs.RemoveAt(j);
                    j--;
                }
                j++;
            }
        }
        #endregion

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            Type type = oRow.GetType();
            switch (type.Name)
            {
                case "dgAdmDocs":
                    AdmDocs.RemoveAt(currIndex);
                    break;
            }
        }
        #endregion
    }
    #endregion

    #region rfAgent
    public class rfAgent : Edl256.cmReps
    {
        public int ATypeID { get; set; }
        public int CityID { get; set; }
        public int ProvinceID { get; set; }
    }
    #endregion

    #region rpAgent
    public class rpAgent : cmAgent
    {
        public int ProvinceID;
    }
    #endregion
}

