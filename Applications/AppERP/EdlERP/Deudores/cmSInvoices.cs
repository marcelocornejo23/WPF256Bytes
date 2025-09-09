using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Deudores
{
    #region enInvoice
    public class enInvoice : Edl256.enDocs
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string ProvCode { get; set; }
        public string CityName { get; set; }
        public decimal Amount { get; set; }
    }
    #endregion

    #region enCbteAsoc
    public class enCbteAsoc
    {
        public int DocPto;
        public int DocNum;
        public DateTime CbteFch;
        public int CbteTipo;
    }
    #endregion

    #region cmInvoice
    public class cmInvoice : EdlERP.cmDocEntry
    {
        public cmInvoice()
        {
            DocTyp = "FV";
        }

        public int IvaTaxID = 1;   // Iva Debito Fiscal
        public bool FDiscount;
        public bool Autorizado;

        public List<enCbteAsoc> CbtesAsoc = new List<enCbteAsoc>();

        #region Fields
        private int _invtypeid;
        private int _factypeid;
        private int _facitemid;
        private string _factipoid;
        private int _doctypeid;
        private string _doc;
        private string _doclet;
        private int _docpto;
        private int _cbtetipo;
        private bool? _fce;
        private int _trans;
        private DateTime _docdate;
        private DateTime _duedate;
        private DateTime _findate;
        private int _customerid;
        private string _customername;
        private string _provcode;
        private string _cityname;
        private int _custpayid;
        private int _paytypeid;
        private int _paymethid;
        private int _daysval;
        private int _daysdue;
        private decimal _discdue;
        private int _daysfin;
        private decimal _discfin;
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
        private string _cai;
        private DateTime _caiexp;
        private int _concepto;
        private DateTime _perserini;
        private DateTime _perserend;
        private string _noteheader;
        private string _notefooter;
        private string _cuit;
        private int _ivaid;
        private string _gln;
        private string _ivaname;
        private string _paytypename;
        private string _paymethname;
        private string _address;
        private string _postalcode;
        private string _provincename;
        #endregion

        #region Properties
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

        public int DocTypeID
        {
            get { return _doctypeid; }
            set { _doctypeid = value; RaisePropertyChanged("DocTypeID"); }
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

        private string _docfull;
        public string DocFull
        {
            get
            {
                string RetVal = "";
                if (!String.IsNullOrEmpty(_doc) & !String.IsNullOrEmpty(_doclet))
                {
                    RetVal = _doc + _doclet + Edl256.Helper.StrZero(_docpto, 5) + Edl256.Helper.StrZero(DocNum, 8);
                }
                return RetVal;
            }
            set
            {
                _docfull = "";
                if (!String.IsNullOrEmpty(_doc) & !String.IsNullOrEmpty(_doclet))
                {
                    _docfull = _doc + _doclet + Edl256.Helper.StrZero(_docpto, 5) + Edl256.Helper.StrZero(DocNum, 8);
                }
            }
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
            set
            {
                _docdate = value;
                RaisePropertyChanged("DocDate");
                if (InEdition != null && (bool)InEdition)
                {
                    if (_docdate != null)
                    {
                        _duedate = _docdate.AddDays(_daysdue);
                        _findate = _docdate.AddDays(_daysfin == 0 ? _daysdue : _daysfin);
                    }
                    RaisePropertyChanged("DueDate");
                    RaisePropertyChanged("FinDate");
                }
            }
        }
        public DateTime DueDate
        {
            get { return _duedate; }
            set { _duedate = value; RaisePropertyChanged("DueDate"); }
        }
        public DateTime FinDate
        {
            get { return _findate; }
            set { _findate = value; RaisePropertyChanged("FinDate"); }
        }
        public int DaysDue
        {
            get { return _daysdue; }
            set
            {
                _daysdue = value;
                if (_docdate != null)
                {
                    _duedate = _docdate.AddDays(_daysdue);
                    _findate = _docdate.AddDays(_daysfin == 0 ? _daysdue : _daysfin);
                }
                RaisePropertyChanged("DaysDue");
                RaisePropertyChanged("DueDate");
                RaisePropertyChanged("FinDate");
            }
        }
        public int DaysFin
        {
            get { return _daysfin; }
            set
            {
                _daysfin = value;
                if (_docdate != null)
                    _findate = _docdate.AddDays(_daysfin == 0 ? _daysdue : _daysfin);
                RaisePropertyChanged("DaysFin");
                RaisePropertyChanged("FinDate");
            }
        }
        public decimal DiscDue
        {
            get { return _discdue; }
            set
            { _discdue = value; RaisePropertyChanged("DiscDue"); }
        }
        public decimal DiscFin
        {
            get { return _discfin; }
            set
            { _discfin = value; RaisePropertyChanged("DiscFin"); }
        }

        [Edl256.Help(HelpText = "EntityKey")]
        public int CustomerID
        {
            get { return _customerid; }
            set { _customerid = value; RaisePropertyChanged("CustomerID"); }
        }
        public string CustomerName
        {
            get { return _customername; }
            set { _customername = value; RaisePropertyChanged("CustomerName"); }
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
        public int CustPayID
        {
            get { return _custpayid; }
            set { _custpayid = value; RaisePropertyChanged("CustPayID"); }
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
            set { _amountifac = value; RaisePropertyChanged("AmountIFac"); }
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
                RaisePropertyChanged("DiscFinc");
                RaisePropertyChanged("AmountFinc");
            }
        }
        public decimal AmountDiscf
        {
            get
            {
                return Math.Round(_amount * _discfinc / 100, 2);
            }
        }
        public decimal AmountFinc
        {
            get
            {
                return _amount - Math.Round(_amount * _discfinc / 100, 2);
            }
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

        public int Concepto
        {
            get { return _concepto; }
            set { _concepto = value; RaisePropertyChanged("Concepto"); }
        }
        public DateTime PerSerIni
        {
            get { return _perserini; }
            set { _perserini = value; RaisePropertyChanged("PerSerIni"); }
        }
        public DateTime PerSerEnd
        {
            get { return _perserend; }
            set { _perserend = value; RaisePropertyChanged("PerSerEnd"); }
        }
        public string NoteHeader
        {
            get { return _noteheader; }
            set { _noteheader = value; RaisePropertyChanged("NoteHeader"); }
        }
        public string NoteFooter
        {
            get { return _notefooter; }
            set { _notefooter = value; RaisePropertyChanged("NoteFooter"); }
        }
        public string Cuit
        {
            get { return _cuit; }
            set { _cuit = value; RaisePropertyChanged("Cuit"); }
        }
        public int IvaID
        {
            get { return _ivaid; }
            set { _ivaid = value; RaisePropertyChanged("IvaID"); }
        }
        public string Gln
        {
            get { return _gln; }
            set { _gln = value; RaisePropertyChanged("Gln"); }
        }
        public string IvaName
        {
            get { return _ivaname; }
            set { _ivaname = value; RaisePropertyChanged("IvaName"); }
        }
        public string PayTypeName
        {
            get { return _paytypename; }
            set { _paytypename = value; RaisePropertyChanged("PayTypeName"); }
        }
        public string PayMethName
        {
            get { return _paymethname; }
            set { _paymethname = value; RaisePropertyChanged("PayMethName"); }
        }
        public string Address
        {
            get { return _address; }
            set { _address = value; RaisePropertyChanged("Address"); }
        }
        public string PostalCode
        {
            get { return _postalcode; }
            set { _postalcode = value; RaisePropertyChanged("PostalCode"); }
        }
        public string ProvinceName
        {
            get { return _provincename; }
            set { _provincename = value; RaisePropertyChanged("ProvinceName"); }
        }

        private string _obsadicionales1;
        public string ObsAdicionales1
        {
            get { return _obsadicionales1; }
            set { _obsadicionales1 = value; RaisePropertyChanged("ObsAdicionales1"); }
        }
        private string _obsadicionales2;
        public string ObsAdicionales2
        {
            get { return _obsadicionales2; }
            set { _obsadicionales2 = value; RaisePropertyChanged("ObsAdicionales2"); }
        }
        private string _obsadicionales3;
        public string ObsAdicionales3
        {
            get { return _obsadicionales3; }
            set { _obsadicionales3 = value; RaisePropertyChanged("ObsAdicionales3"); }
        }
        private string _obsadicionales4;
        public string ObsAdicionales4
        {
            get { return _obsadicionales4; }
            set { _obsadicionales4 = value; RaisePropertyChanged("ObsAdicionales4"); }
        }
        private string _obsadicionales5;
        public string ObsAdicionales5
        {
            get { return _obsadicionales5; }
            set { _obsadicionales5 = value; RaisePropertyChanged("ObsAdicionales5"); }
        }
        private string _obsadicionales6;
        public string ObsAdicionales6
        {
            get { return _obsadicionales6; }
            set { _obsadicionales6 = value; RaisePropertyChanged("ObsAdicionales6"); }
        }
        #endregion

        #region Varios

        public string DocSource;

        private int _tmpnum;
        public int TmpNum
        {
            get { return _tmpnum; }
            set { _tmpnum = value; RaisePropertyChanged("TmpNum"); }
        }

        private int _spersonid;
        private decimal _persale;
        private decimal _perpaid;
        private bool? _asocfce;
        private int _asocdocid;
        private string _asocdoc = "";
        private string _asocdoclet = "";
        private int _asocdocpto;
        private int _asocdocnum;
        private int _asoccbtetipo;
        private DateTime _asoccbtefch;
        private int _daystol;
        public int DaysTol
        {
            get { return _daystol; }
            set { _daystol = value; RaisePropertyChanged("DaysTol"); }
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

        public int AsocDocID
        {
            get { return _asocdocid; }
            set { _asocdocid = value; RaisePropertyChanged("AsocDocID"); }
        }
        public string AsocDoc
        {
            get { return _asocdoc; }
            set { _asocdoc = value; RaisePropertyChanged("AsocDoc"); }
        }
        public string AsocDocLet
        {
            get { return _asocdoclet; }
            set { _asocdoclet = value; RaisePropertyChanged("AsocDocLet"); }
        }
        public int AsocDocPto
        {
            get { return _asocdocpto; }
            set { _asocdocpto = value; RaisePropertyChanged("AsocDocPto"); }
        }
        public int AsocDocNum
        {
            get { return _asocdocnum; }
            set { _asocdocnum = value; RaisePropertyChanged("AsocDocNum"); }
        }
        public int AsocCbteTipo
        {
            get { return _asoccbtetipo; }
            set { _asoccbtetipo = value; RaisePropertyChanged("AsocCbteTipo"); }
        }
        public DateTime AsocCbteFch
        {
            get { return _asoccbtefch; }
            set { _asoccbtefch = value; RaisePropertyChanged("AsocCbteFch"); }
        }
        public bool? AsocFCE
        {
            get { return _asocfce; }
            set { _asocfce = value; RaisePropertyChanged("AsocFCE"); }
        }
        #endregion

        #region ReportFileName
        public override string ReportFileName()
        {
            return Doc + "_" + DocLet + "_" + Edl256.Helper.StrZero(DocPto, 5) + "_" + Edl256.Helper.StrZero(DocNum, 8);
        }
        #endregion
    }
    #endregion

    #region rfInvoice
    public class rfInvoice : Edl256.cmReps
    {
        #region Fields
        private int _customerid;
        private int _invtypeid;
        private int _spersonid;
        private int _custtypeid;
        private int _provinceid;
        private string _doc;
        private string _stdid = "";
        #endregion

        #region Properties
        public int CustomerID
        {
            get { return _customerid; }
            set
            {
                _customerid = value;
                RaisePropertyChanged("CustomerID");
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
        public int SPersonID
        {
            get { return _spersonid; }
            set
            {
                _spersonid = value;
                RaisePropertyChanged("SPersonID");
                IsParamsChanged = true;
            }
        }
        public int CustTypeID
        {
            get { return _custtypeid; }
            set
            {
                _custtypeid = value;
                RaisePropertyChanged("CustTypeID");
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
        public string StdID
        {
            get { return _stdid; }
            set
            {
                _stdid = value;
                RaisePropertyChanged("StdID");
                IsParamsChanged = true;
            }
        }
        #endregion
    }
    #endregion

    #region rdInvoice
    public class rdInvoice : Edl256.cmReps
    {
        #region Fields
        private int _customerid;
        private int _invtypeid;
        private int _spersonid;
        private int _custtypeid;
        private int _provinceid;
        private string _doc;
        #endregion

        #region Properties
        public int CustomerID
        {
            get { return _customerid; }
            set
            {
                _customerid = value;
                RaisePropertyChanged("CustomerID");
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
        public int SPersonID
        {
            get { return _spersonid; }
            set
            {
                _spersonid = value;
                RaisePropertyChanged("SPersonID");
                IsParamsChanged = true;
            }
        }
        public int CustTypeID
        {
            get { return _custtypeid; }
            set
            {
                _custtypeid = value;
                RaisePropertyChanged("CustTypeID");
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

        private bool _copie1;
        public bool Copie1
        {
            get { return _copie1; }
            set { _copie1 = value; RaisePropertyChanged("Copie1"); }
        }
        private bool _copie2;
        public bool Copie2
        {
            get { return _copie2; }
            set { _copie2 = value; RaisePropertyChanged("Copie2"); }
        }
        private bool _copie3;
        public bool Copie3
        {
            get { return _copie3; }
            set { _copie3 = value; RaisePropertyChanged("Copie3"); }
        }
        private bool _copie4;
        public bool Copie4
        {
            get { return _copie4; }
            set { _copie4 = value; RaisePropertyChanged("Copie4"); }
        }

        public bool ImagePrn { get; set; }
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
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string InvTypeName { get; set; }
        public string CustTypeName { get; set; }
        public string SPersonName { get; set; }
        public string CityName { get; set; }
        public string ProvCode { get; set; }
        public string ProvinceName { get; set; }
        public decimal Amount { get; set; }
    }
    #endregion

    #region rpInvoiceSum
    public class rpInvoiceSum
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public int InvTypeID { get; set; }
        public string InvTypeName { get; set; }
        public string CustTypeName { get; set; }
        public string SPersonName { get; set; }
        public string CityName { get; set; }
        public string ProvCode { get; set; }
        public string ProvinceName { get; set; }
        public decimal Amount { get; set; }
    }
    #endregion

    #region rpInvoiceMen
    public class rpInvoiceMen
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string InvTypeName { get; set; }
        public string CustTypeName { get; set; }
        public string SPersonName { get; set; }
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
