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
        #region Fields
        private int _customerid;
        private string _name;
        private int _custtypeid;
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
        private bool? _limcredctr;
        private decimal _limcredinv;
        private decimal _limcredval;
        private int _limcredday;
        private int _gendaystol;
        private string _noteinv;
        private int _custpayid;
        private string _custpayname;
        private bool? _ownchecks;
        private bool? _fce;
        private string _datadic;
        #endregion

        #region Properties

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
        public bool? OwnChecks
        {
            get { return _ownchecks; }
            set { _ownchecks = value; RaisePropertyChanged("OwnChecks"); }
        }
        public bool? FCE
        {
            get { return _fce; }
            set { _fce = value; RaisePropertyChanged("FCE"); }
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
        public int GenDaysTol
        {
            get { return _gendaystol; }
            set { _gendaystol = value; RaisePropertyChanged("GenDaysTol"); }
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
        public string DatAdic
        {
            get { return _datadic; }
            set { _datadic = value; RaisePropertyChanged("DatAdic"); }
        }
        #endregion

        #region FacAccounting
        public string AccDeuID;
        public string AccDeuName;
        public string AccAcrID;
        public string AccAcrName;
        #endregion

        #region FacCommissions
        public int SPersonID;
        public decimal PerSale;
        public decimal PerPaid;
        #endregion

        #region FacCommercials
        public int PayTypeID;
        public string PayTypeName;
        public int PayMethID;
        public string PayMethName;
        public int DaysDue;
        #endregion
    }
    #endregion

    #region cmCrudCustomer
    public class cmCrudCustomer : cmCustomer
    {
        public Edl256.FullObservableCollection<EdlERP.Deudores.dgSubAccount> SubAccounts = new Edl256.FullObservableCollection<EdlERP.Deudores.dgSubAccount>();
        public Edl256.FullObservableCollection<EdlERP.Deudores.dgFacTypesEnt> FacTypes = new Edl256.FullObservableCollection<EdlERP.Deudores.dgFacTypesEnt>();
        public Edl256.FullObservableCollection<dgAdmDocCust> AdmDocs = new Edl256.FullObservableCollection<dgAdmDocCust>();
        public Edl256.FullObservableCollection<dgPercepcionesIBCust> PercepcionesIB = new Edl256.FullObservableCollection<dgPercepcionesIBCust>();
        public Edl256.FullObservableCollection<dgTaxes> Taxes = new Edl256.FullObservableCollection<dgTaxes>();
        public Edl256.FullObservableCollection<dgEntityContact> Notifications = new Edl256.FullObservableCollection<dgEntityContact>();
        public List<enEmailNotification> Emails = new List<enEmailNotification>();

        public cmCrudCustomer()
        {
            FacTypes.CollectionChanged += FacTypes_CollectionChanged;
        }

        private void FacTypes_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (FacTypes.Where(x => x.FacItemID == 0).Count() > 0)
            {
                int FacTypeID = FacTypes.Where(x => x.FacItemID == 0).First().FacTypeID;
                if (FacTypeID > 0)
                {
                    int FacItemID = FacTypes.Where(x => x.FacTypeID == FacTypeID).OrderByDescending(x => x.FacItemID).First().FacItemID + 1;
                    FacTypes.Where(x => x.FacTypeID == FacTypeID & x.FacItemID == 0).First().FacItemID = FacItemID;
                }
            }
        }

        #region SetEmails
        public void SetEmails()
        {
            Emails.Clear();
            foreach (dgEntityContact item in Notifications)
            {
                foreach (Edl256.dgEmailContact email in item.Emails)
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

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            Type type = oRow.GetType();
            switch (type.Name)
            {
                case "dgSubAccount":
                    SubAccounts.RemoveAt(currIndex);
                    break;
                case "dgFacTypesEnt":
                    FacTypes.RemoveAt(currIndex);
                    break;
                case "dgAdmDocCust":
                    AdmDocs.RemoveAt(currIndex);
                    break;
                case "dgPercepcionesIBCust":
                    PercepcionesIB.RemoveAt(currIndex);
                    break;
                case "dgTaxes":
                    Taxes.RemoveAt(currIndex);
                    break;
            }
        }
        #endregion

        #region DuplicateItemList
        public override void DuplicateItemList(Edl256.dgRow oRow)
        {
            Type type = oRow.GetType();
            switch (type.Name)
            {
                case "dgFacTypesEnt":
                    int FacItemID = FacTypes.OrderByDescending(x => x.FacItemID).First().FacItemID + 1;
                    EdlERP.Deudores.dgFacTypesEnt obj = new Deudores.dgFacTypesEnt();
                    Edl256.InpcHelper.CopyObject((EdlERP.Deudores.dgFacTypesEnt)oRow, obj);
                    obj.FacItemID = FacItemID;
                    obj.Description = "";
                    obj.IsDefault = false;
                    FacTypes.Add(obj);
                    break;
            }
        }
        #endregion

        #region DropItemList
        public override void DropItemList(Edl256.dgRow oRow, int prevIndex, int currIndex)
        {
            Type type = oRow.GetType();
            switch (type.Name)
            {
                case "dgFacTypesEnt":
                    FacTypes.RemoveAt(prevIndex);
                    FacTypes.Insert(currIndex, (EdlERP.Deudores.dgFacTypesEnt)oRow);
                    break;
            }
        }
        #endregion
    }
    #endregion

    #region rfCustomer
    public class rfCustomer : Edl256.cmReps
    {
        public int CustTypeID { get; set; }
        public int CityID { get; set; }
        public int ProvinceID { get; set; }
        private string _filaccid = "";
        public string FilAccID
        {
            get { return _filaccid; }
            set { _filaccid = value == null ? "" : value; RaisePropertyChanged("FilAccID"); }
        }
        private string _filcomid = "";
        public string FilComID
        {
            get { return _filcomid; }
            set { _filcomid = value == null ? "" : value; RaisePropertyChanged("FilComID"); }
        }
        private string _filpayid = "";
        public string FilPayID
        {
            get { return _filpayid; }
            set { _filpayid = value == null ? "" : value; RaisePropertyChanged("FilPayID"); }
        }
        public int PayTypeID { get; set; }
        public int PayMethID { get; set; }
        private string _daysdue = "";
        public string DaysDue
        {
            get { return _daysdue; }
            set { _daysdue = value == null ? "" : value; RaisePropertyChanged("DaysDue"); }
        }
        private string _fdiscount = "";
        public string FDiscount
        {
            get { return _fdiscount; }
            set { _fdiscount = value == null ? "" : value; RaisePropertyChanged("FDiscount"); }
        }
        public int SPersonID { get; set; }
    }
    #endregion

    #region rpCustomer
    public class rpCustomer : cmCustomer
    {
        public int ProvinceID;
        public string CustTypeName;
        public string SPersonName;
        public string GciaTypeName;
        public string IngBTypeName;
        public string FilComName;
        public string FilPayName;
        public string DaysDueName;

        #region FacCommercials
        public int DaysVal;
        public decimal DiscDue;
        public int DaysFin;
        public decimal DiscFin;
        public bool FDiscount;
        public decimal DiscountG;
        public decimal Discount1;
        public decimal Discount2;
        #endregion
    }
    #endregion
}

