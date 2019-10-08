using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    #region enCustomer
    public class enCustomer
    {
        public int CustomerID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public string ProvCode { get; set; }
        public string CityName { get; set; }
        public string Phone { get; set; }
    }
    #endregion

    #region cmCustomer
    public class cmCustomer : Edl256.cmCRUD
    {
        private int _customerid;
        private string _name;
        private int _custtypeid;
        private int _paytypeid;
        private string _paytypename;
        private int _paymethid;
        private string _paymethname;
        private int _daysval;
        private int _daysexp;
        private decimal _discexp;
        private int _daysfin;
        private decimal _discfin;
        private bool? _fdiscount;
        private int _spersonid;
        private decimal _persale;
        private decimal _perpaid;
        private bool? _active;
        private bool? _enabled;
        private bool? _admdoc;
        private string _taxname;
        private string _cuit;
        private int _ivaid;
        private string _ivaname;
        private string _gciainsc;
        private int _gciatypeid;
        private string _ingbinsc;
        private int _ingbtypeid;
        private string _accdeuid;
        private string _accdeuname;
        private string _accacrid;
        private string _accacrname;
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
        private decimal _discount1;
        private decimal _discount2;
        private decimal _discountg;
        private bool? _vacations;
        private DateTime _vacationsdateini;
        private DateTime _vacationsdateend;
        private bool? _limcredctr;
        private decimal _limcredinv;
        private decimal _limcredval;
        private int _limcredday;
        private string _noteinv;
        private int _custpayid;
        private string _custpayname;
        private bool? _ownchecks;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int CustomerID
        {
            get { return _customerid; }
            set { _customerid = value; RaisePropertyChanged("CustomerID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public int CustTypeID
        {
            get { return _custtypeid; }
            set { _custtypeid = value; RaisePropertyChanged("CustTypeID"); }
        }
        public int PayTypeID
        {
            get { return _paytypeid; }
            set { _paytypeid = value; RaisePropertyChanged("PayTypeID"); }
        }
        public string PayTypeName
        {
            get { return _paytypename; }
            set { _paytypename = value; RaisePropertyChanged("PayTypeName"); }
        }
        public int PayMethID
        {
            get { return _paymethid; }
            set { _paymethid = value; RaisePropertyChanged("PayMethID"); }
        }
        public string PayMethName
        {
            get { return _paymethname; }
            set { _paymethname = value; RaisePropertyChanged("PayMethName"); }
        }
        public int DaysVal
        {
            get { return _daysval; }
            set { _daysval = value; RaisePropertyChanged("DaysVal"); }
        }
        public int DaysExp
        {
            get { return _daysexp; }
            set { _daysexp = value; RaisePropertyChanged("DaysExp"); }
        }
        public decimal DiscExp
        {
            get { return _discexp; }
            set { _discexp = value; RaisePropertyChanged("DiscExp"); }
        }
        public int DaysFin
        {
            get { return _daysfin; }
            set { _daysfin = value; RaisePropertyChanged("DaysFin"); }
        }
        public decimal DiscFin
        {
            get { return _discfin; }
            set { _discfin = value; RaisePropertyChanged("DiscFin"); }
        }
        public bool? FDiscount
        {
            get { return _fdiscount; }
            set { _fdiscount = value; RaisePropertyChanged("FDiscount"); }
        }
        public bool? OwnChecks
        {
            get { return _ownchecks; }
            set { _ownchecks = value; RaisePropertyChanged("OwnChecks"); }
        }
        public int SPersonID
        {
            get { return _spersonid; }
            set { _spersonid = value; RaisePropertyChanged("SPersonID"); }
        }
        public decimal PerSale
        {
            get { return _persale; }
            set { _persale = value; RaisePropertyChanged("PerSale"); }
        }
        public decimal PerPaid
        {
            get { return _perpaid; }
            set { _perpaid = value; RaisePropertyChanged("PerPaid"); }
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
        public int GciaTypeID
        {
            get { return _gciatypeid; }
            set { _gciatypeid = value; RaisePropertyChanged("GciaTypeID"); }
        }
        public string GciaInsc
        {
            get { return _gciainsc; }
            set { _gciainsc = value; RaisePropertyChanged("GciaInsc"); }
        }
        public int IngBTypeID
        {
            get { return _ingbtypeid; }
            set { _ingbtypeid = value; RaisePropertyChanged("IngBTypeID"); }
        }
        public string IngBInsc
        {
            get { return _ingbinsc; }
            set { _ingbinsc = value; RaisePropertyChanged("IngBInsc"); }
        }
        public string AccDeuID
        {
            get { return _accdeuid; }
            set { _accdeuid = value; RaisePropertyChanged("AccDeuID"); }
        }
        public string AccDeuName
        {
            get { return _accdeuname; }
            set { _accdeuname = value; RaisePropertyChanged("AccDeuName"); }
        }
        public string AccAcrID
        {
            get { return _accacrid; }
            set { _accacrid = value; RaisePropertyChanged("AccAcrID"); }
        }
        public string AccAcrName
        {
            get { return _accacrname; }
            set { _accacrname = value; RaisePropertyChanged("AccAcrName"); }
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
                    retval = retval + " "+_addressnumber.Trim();
                if (_addressfloor!=0)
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
        public decimal Discount1
        {
            get { return _discount1; }
            set { _discount1 = value; RaisePropertyChanged("Discount1"); }
        }
        public decimal Discount2
        {
            get { return _discount2; }
            set { _discount2 = value; RaisePropertyChanged("Discount2"); }
        }
        public decimal DiscountG
        {
            get { return _discountg; }
            set { _discountg = value; RaisePropertyChanged("DiscountG"); }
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
        public bool? LimCredCtr
        {
            get { return _limcredctr; }
            set { _limcredctr = value; RaisePropertyChanged("LimCredCtr"); }
        }
        public decimal LimCredInv
        {
            get { return _limcredinv; }
            set { _limcredinv = value; RaisePropertyChanged("LimCredInv"); }
        }
        public decimal LimCredVal
        {
            get { return _limcredval; }
            set { _limcredval = value; RaisePropertyChanged("LimCredVal"); }
        }
        public int LimCredDay
        {
            get { return _limcredday; }
            set { _limcredday = value; RaisePropertyChanged("LimCredDay"); }
        }

        public string NoteInv
        {
            get { return _noteinv; }
            set { _noteinv = value; RaisePropertyChanged("NoteInv"); }
        }
        public int CustPayID
        {
            get { return _custpayid; }
            set { _custpayid = value; RaisePropertyChanged("CustPayID"); }
        }
        public string CustPayName
        {
            get { return _custpayname; }
            set { _custpayname = value; RaisePropertyChanged("CustPayName"); }
        }
    }
    #endregion

    #region cmCrudCustomer
    public class cmCrudCustomer: cmCustomer
    {
        public Edl256.FullObservableCollection<EdlERP.Deudores.dgSubAccount> SubAccounts = new Edl256.FullObservableCollection<EdlERP.Deudores.dgSubAccount>();
        public Edl256.FullObservableCollection<EdlERP.Deudores.dgFacTypesEnt> FacTypes = new Edl256.FullObservableCollection<EdlERP.Deudores.dgFacTypesEnt>();
        public Edl256.FullObservableCollection<dgAdmDocCust> AdmDocs = new Edl256.FullObservableCollection<dgAdmDocCust>();
        public Edl256.FullObservableCollection<dgPercepcionesIBCust> PercepcionesIB = new Edl256.FullObservableCollection<dgPercepcionesIBCust>();
        public Edl256.FullObservableCollection<dgTaxes> Taxes = new Edl256.FullObservableCollection<dgTaxes>();
        public Edl256.FullObservableCollection<dgEntityContact> Notifications = new Edl256.FullObservableCollection<dgEntityContact>();
        public List<enEmailNotification> Emails = new List<enEmailNotification>();

        #region SetEmails
        public void SetEmails()
        {
            Emails.Clear();
            foreach (dgEntityContact item in Notifications)
            {
                foreach (dgEmailContact email in item.Emails)
                {
                    if (!String.IsNullOrEmpty(email.Email))
                    {
                        Emails.Add(new enEmailNotification()
                        {
                            InfTyp = item.InfTyp,
                            DocTyp = item.DocTyp,
                            EntityID = item.EntityID,
                            Email = email.Email,
                            Active = email.Active
                        });
                    }
                }
            }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (SubAccounts != null) SubAccounts.Clear();
            if (FacTypes != null) FacTypes.Clear();
            if (AdmDocs != null) AdmDocs.Clear();
            if (PercepcionesIB != null) PercepcionesIB.Clear();
            if (Taxes != null) Taxes.Clear();
            if (Notifications != null) Notifications.Clear();
            if (Emails != null) Emails.Clear();
        }
        #endregion

        #region RemoveInvalidItems
        public override void RemoveInvalidItems()
        {
            List<Edl256.dgRow> dgRow = new List<Edl256.dgRow>();
            dgRow.AddRange(SubAccounts.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            int j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    SubAccounts.RemoveAt(j);
                    j--;
                }
                j++;
            }
            dgRow.Clear();
            dgRow.AddRange(FacTypes.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    FacTypes.RemoveAt(j);
                    j--;
                }
                j++;
            }
            dgRow.Clear();
            dgRow.AddRange(AdmDocs.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    AdmDocs.RemoveAt(j);
                    j--;
                }
                j++;
            }
            dgRow.Clear();
            dgRow.AddRange(Taxes.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    Taxes.RemoveAt(j);
                    j--;
                }
                j++;
            }
            foreach (dgEntityContact item in Notifications)
            {
                if (item.Emails.Count > 0)
                {
                    dgRow.Clear();
                    dgRow.AddRange(item.Emails.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
                    j = 0;
                    for (int i = 0; i < dgRow.Count; i++)
                    {
                        if (dgRow[i].RowInvalid)
                        {
                            item.Emails.RemoveAt(j);
                            j--;
                        }
                        j++;
                    }
                }
            }
            SetEmails();
        }
        #endregion
    }
    #endregion

    #region rfCustomer
    public class rfCustomer : Edl256.cmReps
    {
        public int InvTypeID { get; set; }
        public int GroupID { get; set; }
        public int CustTypeID { get; set; }
        public int PayTypeID { get; set; }
        public int CityID { get; set; }
        public int ProvinceID { get; set; }
        public string ProvCode { get; set; }
        public int IvaID { get; set; }
        public int IngBTypeID { get; set; }
        public int GciaTypeID { get; set; }
    }
    #endregion

    #region rpCustomer
    public class rpCustomer: cmCustomer
    {
        private string _custtypename;
        private string _ingbtypename;
        private string _gciatypename;
        public int ProvinceID { get; set; }
        public string CustTypeName
        {
            get { return _custtypename; }
            set { _custtypename = value; RaisePropertyChanged("CustTypeName"); }
        }
        public string GciaTypeName
        {
            get { return _gciatypename; }
            set { _gciatypename = value; RaisePropertyChanged("GciaTypeName"); }
        }
        public string IngBTypeName
        {
            get { return _ingbtypename; }
            set { _ingbtypename = value; RaisePropertyChanged("IngBTypeName"); }
        }
    }
    #endregion
}

