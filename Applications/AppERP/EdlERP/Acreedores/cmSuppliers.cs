using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    #region enSupplier
    public class enSupplier
    {
        public int SupplierID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public string ProvCode { get; set; }
        public string CityName { get; set; }
        public string Phone { get; set; }
    }
    #endregion

    #region cmSupplier
    public class cmSupplier : Edl256.cmCRUD
    {
        private int _supplierid;
        private string _name;
        private int _supptypeid;
        private int _paytypeid;
        private int _paymethid;
        private int _daysval;
        private int _daysexp;
        private decimal _discexp;
        private int _daysfin;
        private decimal _discfin;
        private bool? _active;
        private bool? _enabled;
        private bool? _admdoc;
        private string _taxname;
        private string _cuit;
        private int _ivaid;
        private string _ivaname;
        private string _gciainsc;
        private int _gciatypeid;
        private int _gciainscid;
        private decimal _gciacomm;
        private decimal _gciaivae;
        private decimal _gciaivam;
        private DateTime _gciaexcini;
        private DateTime _gciaexcend;
        private decimal _gciaexcper;
        private string _ingbinsc;
        private int _ingbtypeid;
        private DateTime _ingbexcini;
        private DateTime _ingbexcend;
        private decimal _ingbexcper;
        private string _accdeuid;
        private string _accdeuname;
        private string _accacrid;
        private string _accacrname;
        private string _cai;
        private DateTime _caiexp;
        private int _bankid;
        private string _bankaccount;
        private string _cbu;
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
        private string _noteinv;
        private int _supppayid;
        private string _supppayname;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int SupplierID
        {
            get { return _supplierid; }
            set { _supplierid = value; RaisePropertyChanged("SupplierID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public int SuppTypeID
        {
            get { return _supptypeid; }
            set { _supptypeid = value; RaisePropertyChanged("SuppTypeID"); }
        }
        public int PayTypeID
        {
            get { return _paytypeid; }
            set { _paytypeid = value; RaisePropertyChanged("PayTypeID"); }
        }
        public int PayMethID
        {
            get { return _paymethid; }
            set { _paymethid = value; RaisePropertyChanged("PayMethID"); }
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
        public int GciaInscID
        {
            get { return _gciainscid; }
            set { _gciainscid = value; RaisePropertyChanged("GciaInscID"); }
        }
        public decimal GciaComm
        {
            get { return _gciacomm; }
            set { _gciacomm = value; RaisePropertyChanged("GciaComm"); }
        }
        public decimal GciaIvaE
        {
            get { return _gciaivae; }
            set { _gciaivae = value; RaisePropertyChanged("GciaIvaE"); }
        }
        public decimal GciaIvaM
        {
            get { return _gciaivam; }
            set { _gciaivam = value; RaisePropertyChanged("GciaIvaM"); }
        }
        public DateTime GciaExcIni
        {
            get { return _gciaexcini; }
            set { _gciaexcini = value; RaisePropertyChanged("GciaExcIni"); }
        }
        public DateTime GciaExcEnd
        {
            get { return _gciaexcend; }
            set { _gciaexcend = value; RaisePropertyChanged("GciaExcEnd"); }
        }
        public decimal GciaExcPer
        {
            get { return _gciaexcper; }
            set { _gciaexcper = value; RaisePropertyChanged("GciaExcPer"); }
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
        public DateTime IngBExcIni
        {
            get { return _ingbexcini; }
            set { _ingbexcini = value; RaisePropertyChanged("IngBExcIni"); }
        }
        public DateTime IngBExcEnd
        {
            get { return _ingbexcend; }
            set { _ingbexcend = value; RaisePropertyChanged("IngBExcEnd"); }
        }
        public decimal IngBExcPer
        {
            get { return _ingbexcper; }
            set { _ingbexcper = value; RaisePropertyChanged("IngBExcPer"); }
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
        public string Cai
        {
            get { return _cai; }
            set { _cai = value; RaisePropertyChanged("Cai"); }
        }
        public DateTime CaiExp
        {
            get { return _caiexp; }
            set { _caiexp = value; RaisePropertyChanged("CaiExp"); }
        }
        public int BankID
        {
            get { return _bankid; }
            set { _bankid = value; RaisePropertyChanged("BankID"); }
        }
        public string BankAccount
        {
            get { return _bankaccount; }
            set { _bankaccount = value; RaisePropertyChanged("BankAccount"); }
        }
        public string CBU
        {
            get { return _cbu; }
            set { _cbu = value; RaisePropertyChanged("CBU"); }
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
        public string NoteInv
        {
            get { return _noteinv; }
            set { _noteinv = value; RaisePropertyChanged("NoteInv"); }
        }
        public int SuppPayID
        {
            get { return _supppayid; }
            set { _supppayid = value; RaisePropertyChanged("SuppPayID"); }
        }
        public string SuppPayName
        {
            get { return _supppayname; }
            set { _supppayname = value; RaisePropertyChanged("SuppPayName"); }
        }
    }
    #endregion

    #region cmCrudSupplier
    public class cmCrudSupplier : cmSupplier
    {
        public Edl256.FullObservableCollection<EdlERP.Acreedores.dgSubAccount> SubAccounts = new Edl256.FullObservableCollection<EdlERP.Acreedores.dgSubAccount>();
        public Edl256.FullObservableCollection<EdlERP.Acreedores.dgFacTypesEnt> FacTypes = new Edl256.FullObservableCollection<EdlERP.Acreedores.dgFacTypesEnt>();
        public Edl256.FullObservableCollection<dgAdmDocSupp> AdmDocs = new Edl256.FullObservableCollection<dgAdmDocSupp>();
        public Edl256.FullObservableCollection<dgTaxes> Taxes = new Edl256.FullObservableCollection<dgTaxes>();
        public Edl256.FullObservableCollection<dgRetencionesIBSupp> RetencionesIB = new Edl256.FullObservableCollection<dgRetencionesIBSupp>();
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
            if (RetencionesIB != null) RetencionesIB.Clear();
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

    #region rfSupplier
    public class rfSupplier : Edl256.cmReps
    {
        public int InvTypeID { get; set; }
        public int GroupID { get; set; }
        public int SuppTypeID { get; set; }
        public int PayTypeID { get; set; }
        public int CityID { get; set; }
        public int ProvinceID { get; set; }
        public string ProvCode { get; set; }
        public int IvaID { get; set; }
        public int IngBTypeID { get; set; }
        public int GciaTypeID { get; set; }
    }
    #endregion

    #region rpSupplier
    public class rpSupplier : cmSupplier
    {
        private string _supptypename;
        private string _paytypename;
        private string _ingbtypename;
        private string _gciatypename;
        public int ProvinceID { get; set; }
        public string SuppTypeName
        {
            get { return _supptypename; }
            set { _supptypename = value; RaisePropertyChanged("SuppTypeName"); }
        }
        public string PayTypeName
        {
            get { return _paytypename; }
            set { _paytypename = value; RaisePropertyChanged("PayTypeName"); }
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

