using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO.Deudores
{
    public class enFacType
    {
        public int FacTypeID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public int InvTypeID { get; set; }
        public string AccAcrID { get; set; }
    }

    public class enFacTypeCust
    {
        public int FacTypeID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public bool IsDefault { get; set; }
        public int InvTypeID { get; set; }
        public string InvTypeName { get; set; }
        public string AccAcrID { get; set; }
        public string AccAcrName { get; set; }
        public int OrdNum { get; set; }
        public bool DatDefault { get; set; }
        public int DocTypeID { get; set; }
        public int StockID { get; set; }
        public int CustInvID { get; set; }
        public int CustPayID { get; set; }
        public string NoteInv { get; set; }
        public string NoteDoc { get; set; }
        public int RemCopies { get; set; }
        public int InvCopies { get; set; }
        public int RemCopDif { get; set; }
        public int InvCopDif { get; set; }
        public int TemplateID { get; set; }
        public int PayTypeID { get; set; }
        public int DaysExp { get; set; }
        public decimal Discount1 { get; set; }
        public decimal Discount2 { get; set; }
        public int DaysFin { get; set; }
        public decimal DiscFinc { get; set; }
        public int PListID { get; set; }
        public bool LimCredCtr { get; set; }
        public bool SignDispatchNotes { get; set; }
        public bool FinPrice { get; set; }
        public int PurTypeID { get; set; }
        public int FixPrice { get; set; }
        public int DecPrice { get; set; }
        public bool DruPrice { get; set; }
        public bool UniPrice { get; set; }
        public bool UtiPrice { get; set; }
        public bool EnabledPBase { get; set; }
        public bool EnabledDisc1 { get; set; }
        public bool EnabledDisc2 { get; set; }
        public bool EnabledPrice { get; set; }
        public bool EnabledPCost { get; set; }
        public bool EnabledPUtil { get; set; }

    }
    public class cdFacType : EdlERP.Deudores.cmFacType
    {
        private bool? _datdefault;
        private int _custinvid;
        private int _custpayid;
        private int _doctypeid;
        private int _stockid;

        private string _noteinv;
        private string _notedoc;
        private int _remcopies;
        private int _remcopdif;
        private int _invcopies;
        private int _invcopdif;
        private int _templateid;

        private int _paytypeid;
        private int _daysexp;
        private decimal _discount1;
        private decimal _discount2;
        private int _daysfin;
        private decimal _discfinc;
        private int _plistid;
        private bool? _limcredctr;
        private bool? _signdispatchnotes;
        private int _purtypeid;
        private bool? _finprice;
        private int _fixprice;
        private int _decprice;
        private bool? _druprice;
        private bool? _uniprice;
        private bool? _utiprice;
        private bool? _enabledpbase;
        private bool? _enableddisc1;
        private bool? _enableddisc2;
        private bool? _enabledprice;
        private bool? _enabledpcost;
        private bool? _enabledputil;
        public bool? DatDefault
        {
            get { return _datdefault; }
            set { _datdefault = value; RaisePropertyChanged("DatDefault"); }
        }
        public int CustInvID
        {
            get { return _custinvid; }
            set { _custinvid = value; RaisePropertyChanged("CustInvID"); }
        }
        public int CustPayID
        {
            get { return _custpayid; }
            set { _custpayid = value; RaisePropertyChanged("CustPayID"); }
        }
        public int DocTypeID
        {
            get { return _doctypeid; }
            set { _doctypeid = value; RaisePropertyChanged("DocTypeID"); }
        }
        public int StockID
        {
            get { return _stockid; }
            set { _stockid = value; RaisePropertyChanged("StockID"); }
        }

        public string NoteInv
        {
            get { return _noteinv; }
            set { _noteinv = value; RaisePropertyChanged("NoteInv"); }
        }
        public string NoteDoc
        {
            get { return _notedoc; }
            set { _notedoc = value; RaisePropertyChanged("NoteDoc"); }
        }
        public int RemCopies
        {
            get { return _remcopies; }
            set { _remcopies = value; RaisePropertyChanged("RemCopies"); }
        }
        public int RemCopDif
        {
            get { return _remcopdif; }
            set { _remcopdif = value; RaisePropertyChanged("RemCopDif"); }
        }
        public int InvCopies
        {
            get { return _invcopies; }
            set { _invcopies = value; RaisePropertyChanged("InvCopies"); }
        }
        public int InvCopDif
        {
            get { return _invcopdif; }
            set { _invcopdif = value; RaisePropertyChanged("InvCopDif"); }
        }
        public int TemplateID
        {
            get { return _templateid; }
            set { _templateid = value; RaisePropertyChanged("TemplateID"); }
        }
        public int PayTypeID
        {
            get { return _paytypeid; }
            set { _paytypeid = value; RaisePropertyChanged("PayTypeID"); }
        }
        public int DaysExp
        {
            get { return _daysexp; }
            set { _daysexp = value; RaisePropertyChanged("DaysExp"); }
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
        public decimal DiscFinc
        {
            get { return _discfinc; }
            set { _discfinc = value; RaisePropertyChanged("DiscFinc"); }
        }
        public int DaysFin
        {
            get { return _daysfin; }
            set { _daysfin = value; RaisePropertyChanged("DaysFin"); }
        }
        public int PListID
        {
            get { return _plistid; }
            set { _plistid = value; RaisePropertyChanged("PListID"); }
        }
        public bool? LimCredCtr
        {
            get { return _limcredctr; }
            set { _limcredctr = value; RaisePropertyChanged("LimCredCtr"); }
        }
        public bool? SignDispatchNotes
        {
            get { return _signdispatchnotes; }
            set { _signdispatchnotes = value; RaisePropertyChanged("SignDispatchNotes"); }
        }
        public int PurTypeID
        {
            get { return _purtypeid; }
            set { _purtypeid = value; RaisePropertyChanged("PurTypeID"); }
        }
        public bool? FinPrice
        {
            get { return _finprice; }
            set { _finprice = value; RaisePropertyChanged("FinPrice"); }
        }
        public int FixPrice
        {
            get { return _fixprice; }
            set { _fixprice = value; RaisePropertyChanged("FixPrice"); }
        }
        public int DecPrice
        {
            get { return _decprice; }
            set { _decprice = value; RaisePropertyChanged("DecPrice"); }
        }
        public bool? DruPrice
        {
            get { return _druprice; }
            set { _druprice = value; RaisePropertyChanged("DruPrice"); }
        }
        public bool? UniPrice
        {
            get { return _uniprice; }
            set { _uniprice = value; RaisePropertyChanged("UniPrice"); }
        }
        public bool? UtiPrice
        {
            get { return _utiprice; }
            set { _utiprice = value; RaisePropertyChanged("UtiPrice"); }
        }
        public bool? EnabledPBase
        {
            get { return _enabledpbase; }
            set { _enabledpbase = value; RaisePropertyChanged("EnabledPBase"); }
        }
        public bool? EnabledDisc1
        {
            get { return _enableddisc1; }
            set { _enableddisc1 = value; RaisePropertyChanged("EnabledDisc1"); }
        }
        public bool? EnabledDisc2
        {
            get { return _enableddisc2; }
            set { _enableddisc2 = value; RaisePropertyChanged("EnabledDisc2"); }
        }
        public bool? EnabledPrice
        {
            get { return _enabledprice; }
            set { _enabledprice = value; RaisePropertyChanged("EnabledPrice"); }
        }
        public bool? EnabledPCost
        {
            get { return _enabledpcost; }
            set { _enabledpcost = value; RaisePropertyChanged("EnabledPCost"); }
        }
        public bool? EnabledPUtil
        {
            get { return _enabledputil; }
            set { _enabledputil = value; RaisePropertyChanged("EnabledPUtil"); }
        }
    }
}
