using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    #region enParameters
    public class enParameters : EdlERP.enParameters
    {
        public DateTime SntDateIni { get; set; }
        public int StockCri { get; set; }
        public string RevLet { get; set; }
        public int RevPto { get; set; }
        public int FavPto { get; set; }
        public string FavLet { get; set; }
        public int DaysBud { get; set; }
        public int PerAvgCtrlProd { get; set; }
        public bool CtrlGlnPedidos { get; set; }
        public bool CtrlGlnEnvios { get; set; }
        public int DaysDel { get; set; }
        public int ExpMonth { get; set; }
    }
    #endregion

    #region cmParameters
    public class cmParameters : Edl256.cmBaseINPC
    {
        #region ERP
        private string _accdeuid;
        private string _accacrid;
        private string _acccheid;
        private string _accchrid;
        private string _accvarid;
        private string _accibaid;
        private string _accsirid;
        private string _accidcid;
        private string _acccdtid;
        private string _acccdpid;
        private string _acccrgid;
        private string _accdeuname;
        private string _accacrname;
        private string _accchename;
        private string _accchrname;
        private string _accvarname;
        private string _accibaname;
        private string _accsirname;
        private string _accidcname;
        private string _acccdtname;
        private string _acccdpname;
        private string _acccrgname;
        private int _bexpcdtid;
        private int _bexpcdpid;
        private int _bexpidcid;
        private decimal _ivatasa;
        private decimal _idctasa;
        private decimal _sirtasa;
        private int _daystol;
        private decimal _percexp;
        private DateTime _valdatemin;
        private DateTime _valdatemax;
        private bool _stopfacturas;
        public string AccDeuID
        {
            get { return _accdeuid; }
            set { _accdeuid = value; RaisePropertyChanged("AccDeuID"); }
        }
        public string AccAcrID
        {
            get { return _accacrid; }
            set { _accacrid = value; RaisePropertyChanged("AccAcrID"); }
        }
        public string AccVarID
        {
            get { return _accvarid; }
            set { _accvarid = value; RaisePropertyChanged("AccVarID"); }
        }
        public string AccCheID
        {
            get { return _acccheid; }
            set { _acccheid = value; RaisePropertyChanged("AccCheID"); }
        }
        public string AccChrID
        {
            get { return _accchrid; }
            set { _accchrid = value; RaisePropertyChanged("AccChrID"); }
        }
        public string AccSirID
        {
            get { return _accsirid; }
            set { _accsirid = value; RaisePropertyChanged("AccSirID"); }
        }
        public string AccIbaID
        {
            get { return _accibaid; }
            set { _accibaid = value; RaisePropertyChanged("AccIbaID"); }
        }
        public string AccIdcID
        {
            get { return _accidcid; }
            set { _accidcid = value; RaisePropertyChanged("AccIdcID"); }
        }
        public string AccCdtID
        {
            get { return _acccdtid; }
            set { _acccdtid = value; RaisePropertyChanged("AccCdtID"); }
        }
        public string AccCdpID
        {
            get { return _acccdpid; }
            set { _acccdpid = value; RaisePropertyChanged("AccCdpID"); }
        }
        public string AccCrgID
        {
            get { return _acccrgid; }
            set { _acccrgid = value; RaisePropertyChanged("AccCrgID"); }
        }
        public string AccDeuName
        {
            get { return _accdeuname; }
            set { _accdeuname = value; RaisePropertyChanged("AccDeuName"); }
        }
        public string AccAcrName
        {
            get { return _accacrname; }
            set { _accacrname = value; RaisePropertyChanged("AccAcrName"); }
        }
        public string AccCheName
        {
            get { return _accchename; }
            set { _accchename = value; RaisePropertyChanged("AccCheName"); }
        }
        public string AccChrName
        {
            get { return _accchrname; }
            set { _accchrname = value; RaisePropertyChanged("AccChrName"); }
        }
        public string AccSirName
        {
            get { return _accsirname; }
            set { _accsirname = value; RaisePropertyChanged("AccSirName"); }
        }
        public string AccVarName
        {
            get { return _accvarname; }
            set { _accvarname = value; RaisePropertyChanged("AccVarName"); }
        }
        public string AccIbaName
        {
            get { return _accibaname; }
            set { _accibaname = value; RaisePropertyChanged("AccIbaName"); }
        }
        public string AccIdcName
        {
            get { return _accidcname; }
            set { _accidcname = value; RaisePropertyChanged("AccIdcName"); }
        }
        public string AccCdtName
        {
            get { return _acccdtname; }
            set { _acccdtname = value; RaisePropertyChanged("AccCdtName"); }
        }
        public string AccCdpName
        {
            get { return _acccdpname; }
            set { _acccdpname = value; RaisePropertyChanged("AccCdpName"); }
        }
        public string AccCrgName
        {
            get { return _acccrgname; }
            set { _acccrgname = value; RaisePropertyChanged("AccCrgName"); }
        }
        public int BExpCdtID
        {
            get { return _bexpcdtid; }
            set { _bexpcdtid = value; RaisePropertyChanged("BExpCdtID"); }
        }
        public int BExpCdpID
        {
            get { return _bexpcdpid; }
            set { _bexpcdpid = value; RaisePropertyChanged("BExpCdpID"); }
        }
        public int BExpIdcID
        {
            get { return _bexpidcid; }
            set { _bexpidcid = value; RaisePropertyChanged("BExpIdcID"); }
        }
        public decimal IvaTasa
        {
            get { return _ivatasa; }
            set { _ivatasa = value; RaisePropertyChanged("IvaTasa"); }
        }
        public decimal IdcTasa
        {
            get { return _idctasa; }
            set { _idctasa = value; RaisePropertyChanged("IdcTasa"); }
        }
        public decimal SirTasa
        {
            get { return _sirtasa; }
            set { _sirtasa = value; RaisePropertyChanged("SirTasa"); }
        }
        public int DaysTol
        {
            get { return _daystol; }
            set { _daystol = value; RaisePropertyChanged("DaysTol"); }
        }
        public decimal PercExp
        {
            get { return _percexp; }
            set { _percexp = value; RaisePropertyChanged("PercExp"); }
        }
        public DateTime ValDateMin
        {
            get { return _valdatemin; }
            set { _valdatemin = value; RaisePropertyChanged("ValDateMin"); }
        }
        public DateTime ValDateMax
        {
            get { return _valdatemax; }
            set { _valdatemax = value; RaisePropertyChanged("ValDateMax"); }
        }
        public bool StopFacturas
        {
            get { return _stopfacturas; }
            set { _stopfacturas = value; RaisePropertyChanged("StopFacturas"); }
        }
        #endregion

        #region DRO
        private int _peravgctrlprod;
        public int PerAvgCtrlProd
        {
            get { return _peravgctrlprod; }
            set { _peravgctrlprod = value; RaisePropertyChanged("PerAvgCtrlProd"); }
        }
        private int _daysbud;
        public int DaysBud
        {
            get { return _daysbud; }
            set { _daysbud = value; RaisePropertyChanged("DaysBud"); }
        }
        private decimal _padjprec;
        public decimal PAdjPrec
        {
            get { return _padjprec; }
            set { _padjprec = value; RaisePropertyChanged("PAdjPrec"); }
        }

        private decimal _pupdprec;
        public decimal PUpdPrec
        {
            get { return _pupdprec; }
            set { _pupdprec = value; RaisePropertyChanged("PUpdPrec"); }
        }

        private decimal _discdrog;
        public decimal DiscDrog
        {
            get { return _discdrog; }
            set { _discdrog = value; RaisePropertyChanged("DiscDrog"); }
        }
        private int _daysupdcosttroq;
        public int DaysUpdCostTroq
        {
            get { return _daysupdcosttroq; }
            set { _daysupdcosttroq = value; RaisePropertyChanged("DaysUpdCostTroq"); }
        }
        private int _daysupdcosthosp;
        public int DaysUpdCostHosp
        {
            get { return _daysupdcosthosp; }
            set { _daysupdcosthosp = value; RaisePropertyChanged("DaysUpdCostHosp"); }
        }
        private decimal _pervarprice;
        public decimal PerVarPrice
        {
            get { return _pervarprice; }
            set { _pervarprice = value; RaisePropertyChanged("PerVarPrice"); }
        }
        private int _dayvarprice;
        public int DayVarPrice
        {
            get { return _dayvarprice; }
            set { _dayvarprice = value; RaisePropertyChanged("DayVarPrice"); }
        }
        private bool _ctrlglnpedidos;
        public bool CtrlGlnPedidos
        {
            get { return _ctrlglnpedidos; }
            set { _ctrlglnpedidos = value; RaisePropertyChanged("CtrlGlnPedidos"); }
        }
        private bool _ctrlglnenvios;
        public bool CtrlGlnEnvios
        {
            get { return _ctrlglnenvios; }
            set { _ctrlglnenvios = value; RaisePropertyChanged("CtrlGlnEnvios"); }
        }
        private int _daysdel;
        public int DaysDel
        {
            get { return _daysdel; }
            set { _daysdel = value; RaisePropertyChanged("DaysDel"); }
        }
        private int _expmonth;
        public int ExpMonth
        {
            get { return _expmonth; }
            set { _expmonth = value; RaisePropertyChanged("ExpMonth"); }
        }
        #endregion
    }
    #endregion
}
