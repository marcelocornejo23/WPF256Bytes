using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Acreedores
{
    #region enInvoice
    public class enInvoice : Edl256.enDocs
    {
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string ProvCode { get; set; }
        public string CityName { get; set; }
        public decimal Amount { get; set; }
    }
    #endregion

    #region cmInvoice
    public class cmInvoice : EdlERP.cmDocEntry
    {
        public cmInvoice()
        {
            DocTyp = "FC";
        }

        public decimal GciaIvaM;

        private bool? _amountdocismodified;
        public bool? AmountDocIsModified
        {
            get { return _amountdocismodified; }
            set { _amountdocismodified = value; RaisePropertyChanged("AmountDocIsModified"); }
        }

        private int _invtypeid;
        private int _factypeid;
        private int _facitemid;
        private string _factipoid;
        private string _doclet;
        private string _doc;
        private int _docpto;
        private int _cbtetipo;
        private bool? _fce;
        private int _trans;
        private DateTime _docdate;
        private DateTime _duedate;
        private DateTime _findate;
        private DateTime _regdate;
        private DateTime _recdate;
        private int _supplierid;
        private string _suppliername;
        private string _provcode;
        private string _cityname;
        private int _supppayid;
        private int _paytypeid;
        private int _paymethid;
        private int _daysval;
        private int _daysdue;
        private decimal _discdue;
        private int _daysfin;
        private decimal _discfin;
        private int _gciatypeid;
        private decimal _amount;
        private decimal _amountgrav;
        private decimal _amountngra;
        private decimal _amountiva;
        private int _ivatasas;
        private decimal _amountpiva;
        private decimal _amountpibr;
        private decimal _amountpmun;
        private decimal _amountiint;
        private decimal _amountotri;
        private decimal _amountifac;
        private decimal _discountg;
        private decimal _discfinc;
        private decimal _amountdiscf;
        private int _dociddiscf;
        private string _docdiscf;
        private int _purchaseorder;
        private string _cai;
        private DateTime _caiexp;
        public int InvTypeID
        {
            get { return _invtypeid; }
            set { _invtypeid = value; RaisePropertyChanged("InvTypeID"); }
        }
        public int FacTypeID
        {
            get { return _factypeid; }
            set { _factypeid = value; RaisePropertyChanged("FacTypeID"); }
        }
        public int FacItemID
        {
            get { return _facitemid; }
            set
            {
                _facitemid = value;
                RaisePropertyChanged("FacItemID");
                if (String.IsNullOrEmpty(_factipoid))
                {
                    _factipoid = Edl256.Helper.StrZero(_factypeid, 3) + Edl256.Helper.StrZero(_facitemid, 3);
                    RaisePropertyChanged("FacTipoID");
                }
            }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public string FacTipoID
        {
            get { return _factipoid; }
            set
            {
                _factipoid = value;
                RaisePropertyChanged("FacTipoID");
                if (!String.IsNullOrEmpty(_factipoid) && _factipoid.Length == 6)
                {
                    _factypeid = Edl256.Helper.ConvertToInt32(_factipoid.Substring(0, 3));
                    _facitemid = Edl256.Helper.ConvertToInt32(_factipoid.Substring(3, 3));
                    RaisePropertyChanged("FacTypeID");
                    RaisePropertyChanged("FacItemID");
                }
            }
        }
        public string DocLet
        {
            get { return _doclet; }
            set { _doclet = value; RaisePropertyChanged("DocLet"); }
        }
        public string Doc
        {
            get { return _doc; }
            set
            {
                _doc = value;
                RaisePropertyChanged("Doc");
                UpdEntry();
            }
        }
        public int DocPto
        {
            get { return _docpto; }
            set { _docpto = value; RaisePropertyChanged("DocPto"); }
        }
        public int CbteTipo
        {
            get { return _cbtetipo; }
            set { _cbtetipo = value; RaisePropertyChanged("CbteTipo"); }
        }

        public bool? FCE
        {
            get { return _fce; }
            set { _fce = value; RaisePropertyChanged("FCE"); }
        }
        public int Trans
        {
            get { return _trans; }
            set { _trans = value; RaisePropertyChanged("Trans"); }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        public DateTime RegDate
        {
            get { return _regdate; }
            set { _regdate = value; RaisePropertyChanged("RegDate"); }
        }
        public DateTime RecDate
        {
            get { return _recdate; }
            set
            {
                _recdate = value;
                if (_recdate != null && _recdate.ToString("dd/MM/yy") != "01/01/01")
                {
                    _duedate = _recdate.AddDays(_daysdue);
                    _findate = _recdate.AddDays(_daysfin == 0 ? _daysdue : _daysfin);
                }
                RaisePropertyChanged("RecDate");
                RaisePropertyChanged("DueDate");
                RaisePropertyChanged("FinDate");
            }
        }
        public DateTime DueDate
        {
            get { return _duedate; }
            set
            {
                _duedate = value;
                if (_recdate != null && _recdate.ToString("dd/MM/yy") != "01/01/01")
                {
                    _daysdue = Convert.ToInt32((_duedate - _recdate).TotalDays);
                }
                RaisePropertyChanged("DueDate");
                RaisePropertyChanged("DaysDue");
            }
        }
        public int DaysDue
        {
            get { return _daysdue; }
            set
            {
                _daysdue = value;
                if (_recdate != null && _recdate.ToString("dd/MM/yy") != "01/01/01")
                {
                    _duedate = _recdate.AddDays(_daysdue);
                }
                RaisePropertyChanged("DaysDue");
                RaisePropertyChanged("DueDate");
            }
        }
        public decimal DiscDue
        {
            get { return _discdue; }
            set
            { _discdue = value; RaisePropertyChanged("DiscDue"); }
        }
        public DateTime FinDate
        {
            get { return _findate; }
            set
            {
                _findate = value;
                RaisePropertyChanged("FinDate");
                RaisePropertyChanged("DaysFin");
            }
        }
        public int DaysFin
        {
            get { return _daysfin; }
            set
            {
                _daysfin = value;
                if (_recdate != null && _recdate.ToString("dd/MM/yy") != "01/01/01")
                    _findate = _recdate.AddDays(_daysfin == 0 ? _daysdue : _daysfin);
                RaisePropertyChanged("DaysFin");
                RaisePropertyChanged("FinDate");
            }
        }
        public decimal DiscFin
        {
            get { return _discfin; }
            set
            { _discfin = value; RaisePropertyChanged("DiscFin"); }
        }
        public int GciaTypeID
        {
            get { return _gciatypeid; }
            set { _gciatypeid = value; RaisePropertyChanged("GciaTypeID"); }
        }

        [Edl256.Help(HelpText = "EntityKey")]
        public int SupplierID
        {
            get { return _supplierid; }
            set { _supplierid = value; RaisePropertyChanged("SupplierID"); }
        }
        public string SupplierName
        {
            get { return _suppliername; }
            set { _suppliername = value; RaisePropertyChanged("SupplierName"); }
        }
        public string ProvCode
        {
            get { return _provcode; }
            set { _provcode = value; RaisePropertyChanged("ProvCode"); }
        }
        public string CityName
        {
            get { return _cityname; }
            set { _cityname = value; RaisePropertyChanged("CityName"); }
        }
        public int SuppPayID
        {
            get { return _supppayid; }
            set { _supppayid = value; RaisePropertyChanged("SuppPayID"); }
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
        public decimal Amount
        {
            get { return _amount; }
            set
            {
                _amount = value;
                RaisePropertyChanged("Amount");
                RaisePropertyChanged("AmountExen");
                RaisePropertyChanged("AmountFinc");
                UpdEntry();
            }
        }
        public decimal AmountGrav
        {
            get { return _amountgrav; }
            set
            {
                _amountgrav = value;
                RaisePropertyChanged("AmountGrav");
                RaisePropertyChanged("AmountExen");
            }
        }

        public decimal AmountNGra
        {
            get { return _amountngra; }
            set
            {
                _amountngra = value;
                RaisePropertyChanged("AmountNGra");
                RaisePropertyChanged("AmountExen");
            }
        }
        public decimal AmountIva
        {
            get { return _amountiva; }
            set
            {
                _amountiva = value;
                RaisePropertyChanged("AmountIva");
                RaisePropertyChanged("AmountExen");
            }
        }
        public int IvaTasas
        {
            get { return _ivatasas; }
            set { _ivatasas = value; RaisePropertyChanged("IvaTasas"); }
        }
        public decimal AmountPIva
        {
            get { return _amountpiva; }
            set
            {
                _amountpiva = value;
                RaisePropertyChanged("AmountPIva");
                RaisePropertyChanged("AmountExen");
            }
        }
        public decimal AmountPIBr
        {
            get { return _amountpibr; }
            set
            {
                _amountpibr = value;
                RaisePropertyChanged("AmountPIBr");
                RaisePropertyChanged("AmountExen");
            }
        }
        public decimal AmountPMun
        {
            get { return _amountpmun; }
            set
            {
                _amountpmun = value;
                RaisePropertyChanged("AmountPMun");
                RaisePropertyChanged("AmountExen");
            }
        }

        public decimal AmountIInt
        {
            get { return _amountiint; }
            set
            {
                _amountiint = value;
                RaisePropertyChanged("AmountIInt");
                RaisePropertyChanged("AmountExen");
            }
        }
        public decimal AmountOTri
        {
            get { return _amountotri; }
            set
            {
                _amountotri = value;
                RaisePropertyChanged("AmountOTri");
                RaisePropertyChanged("AmountExen");
            }
        }
        public decimal AmountExen
        {
            get
            {
                decimal retval = _amount - (_amountgrav + _amountngra + _amountiva + _amountpiva + _amountpibr + _amountpmun + _amountiint + _amountotri);
                return retval;
            }
        }
        public decimal AmountIFac
        {
            get { return _amountifac; }
            set
            { _amountifac = value; RaisePropertyChanged("AmountIFac"); }
        }
        public decimal DiscountG
        {
            get { return _discountg; }
            set
            { _discountg = value; RaisePropertyChanged("DiscountG"); }
        }
        public decimal DiscFinc
        {
            get { return _discfinc; }
            set
            {
                _discfinc = value;
                _amountdiscf = _discfinc > 0 & _amount > 0 ? Math.Round(_amount * _discfinc / 100, 2) : _amountdiscf;
                RaisePropertyChanged("DiscFinc");
                RaisePropertyChanged("AmountDiscf");
            }
        }
        public decimal AmountDiscf
        {
            get { return _amountdiscf; }
            set
            {
                _amountdiscf = value;
                _discfinc = _amountdiscf > 0 & _amount > 0 ? Math.Round(_amountdiscf * 100 / _amount, 2) : _discfinc;
                RaisePropertyChanged("AmountDiscf");
                RaisePropertyChanged("DiscFinc");
            }
        }
        public decimal AmountFinc
        {
            get
            {
                return _amount - Math.Round(_amount * _discfinc / 100, 2);
            }
        }
        public int DocIDDiscf
        {
            get { return _dociddiscf; }
            set { _dociddiscf = value; RaisePropertyChanged("DocIDDiscf"); }
        }
        public string DocDiscf
        {
            get { return _docdiscf; }
            set { _docdiscf = value; RaisePropertyChanged("DocDiscf"); }
        }
        public int PurchaseOrder
        {
            get { return _purchaseorder; }
            set { _purchaseorder = value; RaisePropertyChanged("PurchaseOrder"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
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
    }
    #endregion

    #region rfInvoice
    public class rfInvoice : Edl256.cmReps
    {
        #region Fields
        private int _supplierid;
        private int _invtypeid;
        private int _supptypeid;
        private int _provinceid;
        private string _doc;
        #endregion

        #region Properties
        public int SupplierID
        {
            get { return _supplierid; }
            set
            {
                _supplierid = value;
                RaisePropertyChanged("SupplierID");
                IsParamsChanged = true;
            }
        }
        public int InvTypeID
        {
            get { return _invtypeid; }
            set
            {
                _invtypeid = value;
                RaisePropertyChanged("InvTypeID");
                IsParamsChanged = true;
            }
        }
        public int SuppTypeID
        {
            get { return _supptypeid; }
            set
            {
                _supptypeid = value;
                RaisePropertyChanged("SuppTypeID");
                IsParamsChanged = true;
            }
        }
        public int ProvinceID
        {
            get { return _provinceid; }
            set
            {
                _provinceid = value;
                RaisePropertyChanged("ProvinceID");
                IsParamsChanged = true;
            }
        }
        public string Doc
        {
            get { return _doc; }
            set
            {
                _doc = value;
                RaisePropertyChanged("Doc");
                IsParamsChanged = true;
            }
        }
        #endregion
    }
    #endregion

    #region rpInvoiceDet
    public class rpInvoiceDet
    {
        public DateTime DocDate { get; set; }
        public string DocLet { get; set; }
        public string Doc { get; set; }
        public int DocPto { get; set; }
        public int DocNum { get; set; }
        public string StdID { get; set; }
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string InvTypeName { get; set; }
        public string SuppTypeName { get; set; }
        public string CityName { get; set; }
        public string ProvCode { get; set; }
        public string ProvinceName { get; set; }
        public decimal Amount { get; set; }
    }
    #endregion

    #region rpInvoiceSum
    public class rpInvoiceSum
    {
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string InvTypeName { get; set; }
        public string SuppTypeName { get; set; }
        public string CityName { get; set; }
        public string ProvCode { get; set; }
        public string ProvinceName { get; set; }
        public decimal Amount { get; set; }
    }
    #endregion

    #region rpInvoiceMen
    public class rpInvoiceMen
    {
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string InvTypeName { get; set; }
        public string SuppTypeName { get; set; }
        public string CityName { get; set; }
        public string ProvCode { get; set; }
        public string ProvinceName { get; set; }
        public decimal ENE { get; set; }
        public decimal FEB { get; set; }
        public decimal MAR { get; set; }
        public decimal ABR { get; set; }
        public decimal MAY { get; set; }
        public decimal JUN { get; set; }
        public decimal JUL { get; set; }
        public decimal AGO { get; set; }
        public decimal SEP { get; set; }
        public decimal OCT { get; set; }
        public decimal NOV { get; set; }
        public decimal DIC { get; set; }
    }
    #endregion
}
