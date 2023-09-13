using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Ventas
{
    #region cmTender
    public class cmTender : EdlDRO.Ventas.cmDocSal
    {
        public override void Init()
        {
            DocTyp = "LI";
        }

        #region Fields
        private DateTime _docdate;
        private int _priority;
        private int _tendertypeid;
        private string _tendernum;
        private DateTime _tendate;
        private DateTime _opedate;
        private string _opehour;
        private int _daysbid;
        private int _daysdis;
        private string _expediente;
        private decimal _amountgar;
        private decimal _amountsel;
        private decimal _amountpli;
        private string _noteheader;
        private string _notefooter;
        private string _notedispatch;
        private string _noteinvoice;
        private bool _pricecost;
        private bool _priceqped;
        private bool _finprice;
        private bool _rowautomatic;
        private int _qtyitems;
        #endregion

        #region Properties
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        public int Priority
        {
            get { return _priority; }
            set { _priority = value; RaisePropertyChanged("Priority"); }
        }
        public int TenderTypeID
        {
            get { return _tendertypeid; }
            set { _tendertypeid = value; RaisePropertyChanged("TenderTypeID"); }
        }
        public string TenderNum
        {
            get { return _tendernum; }
            set { _tendernum = value; RaisePropertyChanged("TenderNum"); }
        }
        public DateTime TenDate
        {
            get { return _tendate; }
            set { _tendate = value; RaisePropertyChanged("TenDate"); }
        }
        public DateTime OpeDate
        {
            get { return _opedate; }
            set { _opedate = value; RaisePropertyChanged("OpeDate"); }
        }
        public string OpeHour
        {
            get { return _opehour; }
            set { _opehour = value; RaisePropertyChanged("OpeHour"); }
        }
        public int DaysBid
        {
            get { return _daysbid; }
            set { _daysbid = value; RaisePropertyChanged("DaysBid"); }
        }
        public int DaysDis
        {
            get { return _daysdis; }
            set { _daysdis = value; RaisePropertyChanged("DaysDis"); }
        }
        public string Expediente
        {
            get { return _expediente; }
            set { _expediente = value; RaisePropertyChanged("Expediente"); }
        }
        public decimal AmountGar
        {
            get { return _amountgar; }
            set { _amountgar = value; RaisePropertyChanged("AmountGar"); }
        }
        public decimal AmountSel
        {
            get { return _amountsel; }
            set { _amountsel = value; RaisePropertyChanged("AmountSel"); }
        }
        public decimal AmountPli
        {
            get { return _amountpli; }
            set { _amountpli = value; RaisePropertyChanged("AmountPli"); }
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
        public string NoteDispatch
        {
            get { return _notedispatch; }
            set { _notedispatch = value; RaisePropertyChanged("NoteDispatch"); }
        }
        public string NoteInvoice
        {
            get { return _noteinvoice; }
            set { _noteinvoice = value; RaisePropertyChanged("NoteInvoice"); }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public bool PriceCost
        {
            get { return _pricecost; }
            set { _pricecost = value; RaisePropertyChanged("PriceCost"); }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public bool PriceQPed
        {
            get { return _priceqped; }
            set { _priceqped = value; RaisePropertyChanged("PriceQPed"); }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public bool FinPrice
        {
            get { return _finprice; }
            set { _finprice = value; RaisePropertyChanged("FinPrice"); }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public bool RowAutomatic
        {
            get { return _rowautomatic; }
            set { _rowautomatic = value; RaisePropertyChanged("RowAutomatic"); }
        }
        [Edl256.Help(HelpText = "NotQuery")]
        public int QtyItems
        {
            get { return _qtyitems; }
            set { _qtyitems = value; RaisePropertyChanged("QtyItems"); }
        }
        #endregion

        #region Varios
        public string FacTypeName;
        public string Address;
        public string PostalCode;
        public string Cuit;
        public string IvaName;

        public bool DruPrice;

        private bool _enabledputil;
        private bool _enabledpbase;
        private bool _enableddisc1;
        private bool _enableddisc2;
        private bool _enabledpcost;
        private bool _enabledprice;

        [Edl256.Help(HelpText = "NotQuery")]
        public bool EnabledPUtil
        {
            get { return _enabledputil; }
            set { _enabledputil = value; RaisePropertyChanged("EnabledPUtil"); }
        }
        [Edl256.Help(HelpText = "NotQuery")]
        public bool EnabledPBase
        {
            get { return _enabledpbase; }
            set { _enabledpbase = value; RaisePropertyChanged("EnabledPBase"); }
        }
        [Edl256.Help(HelpText = "NotQuery")]
        public bool EnabledDisc1
        {
            get { return _enableddisc1; }
            set { _enableddisc1 = value; RaisePropertyChanged("EnabledDisc1"); }
        }
        [Edl256.Help(HelpText = "NotQuery")]
        public bool EnabledDisc2
        {
            get { return _enableddisc2; }
            set { _enableddisc2 = value; RaisePropertyChanged("EnabledDisc2"); }
        }
        [Edl256.Help(HelpText = "NotQuery")]
        public bool EnabledPCost
        {
            get { return _enabledpcost; }
            set { _enabledpcost = value; RaisePropertyChanged("EnabledPCost"); }
        }
        [Edl256.Help(HelpText = "NotQuery")]
        public bool EnabledPrice
        {
            get { return _enabledprice; }
            set { _enabledprice = value; RaisePropertyChanged("EnabledPrice"); }
        }
        #endregion
    }
    #endregion

    #region dgProdTenDetail
    //Obtengo y grabo los datos en UnitPrice,UnitPCost,Disc1,Disc2,QtyOrd,QtyTen
    //Edito en UnixPrice,UnixPCost,PriceUnix,QtyOrdUnix,QtyTenUnix
    public class dgProdTenDetail : dgProdInfDetail
    {

        #region UnitPrice
        private decimal _unitprice;
        private decimal _unidprice;
        private decimal _unixprice;
        public decimal UnitPrice
        {
            get { return _unitprice; }
            set
            {
                _unitprice = value;
                RaisePropertyChanged("UnitPrice");
                _unidprice = EdlDRO.DrogPricesHelper.GetUnidPriceByUnitPrice(_unitprice, Units, _decprice);
                _unixprice = PriceUnit ? _unidprice : _unitprice;
                RaisePropertyChanged("UnidPrice");
                RaisePropertyChanged("UnixPrice");
                UpdUnitPrice();
            }
        }
        public decimal UnidPrice
        {
            get { return _unidprice; }
            set
            {
                _unidprice = value;
                RaisePropertyChanged("UnidPrice");
                _unitprice = EdlDRO.DrogPricesHelper.GetUnitPriceByUnidPrice(_unidprice, Units, DecPrice);
                _unixprice = PriceUnit ? _unidprice : _unitprice;
                RaisePropertyChanged("UnitPrice");
                RaisePropertyChanged("UnixPrice");
                UpdUnitPrice();
            }
        }
        public decimal UnixPrice
        {
            get { return _unixprice; }
            set
            {
                _unixprice = value;
                RaisePropertyChanged("UnixPrice");
                if (IsFormEditing)
                {
                    _unitprice = PriceUnit ? EdlDRO.DrogPricesHelper.GetUnitPriceByUnidPrice(_unixprice, Units, DecPrice) : _unixprice;
                    _unidprice = PriceUnit ? _unixprice : EdlDRO.DrogPricesHelper.GetUnidPriceByUnitPrice(_unixprice, Units, DecPrice);
                    RaisePropertyChanged("UnitPrice");
                    RaisePropertyChanged("UnidPrice");
                    UpdUnitPrice();
                }
            }
        }
        private void UpdUnitPrice()
        {
            _price = EdlDRO.DrogPricesHelper.GetPriceByDiscs(_unitprice, _disc1, _disc2, _decprice);
            _priceunid = EdlDRO.DrogPricesHelper.GetPriceUnidByPrice(_price, Units, _decprice);
            _priceunix = PriceUnit ? _priceunid : _price;
            _unitpcost = EdlDRO.DrogPricesHelper.GetUnitPCostByPDiscs(_unitprice, _pdisc1, _pdisc2, _decprice);
            _unidpcost = EdlDRO.DrogPricesHelper.GetUnidPCostByUnitPCost(_unitpcost, Units, _decprice);
            _unixpcost = PriceUnit ? _unidpcost : _unitpcost;
            _putil = EdlDRO.DrogPricesHelper.GetPUtilByPrice(_unitpcost, _price, _decprice);
            RaisePropertyChanged("Price");
            RaisePropertyChanged("PriceUnid");
            RaisePropertyChanged("PriceUnix");
            RaisePropertyChanged("UnitPCost");
            RaisePropertyChanged("UnidPCost");
            RaisePropertyChanged("UnixPCost");
            RaisePropertyChanged("PUtil");
            UpdTotPrice();
        }
        #endregion

        #region UnitPCost
        private decimal _unitpcost;
        private decimal _unidpcost;
        private decimal _unixpcost;
        public decimal UnitPCost
        {
            get { return _unitpcost; }
            set
            {
                _unitpcost = value;
                RaisePropertyChanged("UnitPCost");
                _unidpcost = EdlDRO.DrogPricesHelper.GetUnidPCostByUnitPCost(_unitpcost, Units, DecPrice);
                _unixpcost = PriceUnit ? _unidpcost : _unitpcost;
                RaisePropertyChanged("UnidPCost");
                RaisePropertyChanged("UnixPCost");
                UpdUnitPCost();
            }
        }
        public decimal UnidPCost
        {
            get { return _unidpcost; }
            set
            {
                _unidpcost = value;
                RaisePropertyChanged("UnidPCost");
                _unitpcost = EdlDRO.DrogPricesHelper.GetUnitPCostByUnidPCost(_unidpcost, Units, DecPrice);
                _unixpcost = PriceUnit ? _unidpcost : _unitpcost;
                RaisePropertyChanged("UnitPCost");
                RaisePropertyChanged("UnixPCost");
                UpdUnitPCost();
            }
        }
        public decimal UnixPCost
        {
            get { return _unixpcost; }
            set
            {
                _unixpcost = value;
                RaisePropertyChanged("UnixPCost");
                if (IsFormEditing)
                {
                    _unitpcost = PriceUnit ? EdlDRO.DrogPricesHelper.GetUnitPCostByUnidPCost(_unixpcost, Units, DecPrice) : _unixpcost;
                    _unidpcost = PriceUnit ? _unixpcost : EdlDRO.DrogPricesHelper.GetUnidPCostByUnitPCost(_unixpcost, Units, DecPrice);
                    RaisePropertyChanged("UnitPCost");
                    RaisePropertyChanged("UnidPCost");
                    UpdUnitPCost();
                }
            }
        }
        private void UpdUnitPCost()
        {
            _price = EdlDRO.DrogPricesHelper.GetDrogPriceByPUtil(_unitpcost, PUtil, DecPrice);
            _priceunid = EdlDRO.DrogPricesHelper.GetPriceUnidByPrice(_price, Units, _decprice);
            _priceunix = PriceUnit ? _priceunid : _price;
            _pdisc1 = EdlDRO.DrogPricesHelper.GetPDiscByUnitPCost(_unitprice, _unitpcost, DecPrice);
            _pdisc2 = 0;
            RaisePropertyChanged("Price");
            RaisePropertyChanged("PriceUnid");
            RaisePropertyChanged("PriceUnix");
            RaisePropertyChanged("PDisc1");
            RaisePropertyChanged("PDisc2");
            UpdTotPrice();
        }
        #endregion

        #region Price
        private decimal _price;
        private decimal _priceunid;
        private decimal _priceunix;
        public decimal Price
        {
            get { return _price; }
            set
            {
                _price = value;
                RaisePropertyChanged("Price");
                _priceunid = EdlDRO.DrogPricesHelper.GetPriceUnidByPrice(_price, Units, DecPrice);
                _priceunix = PriceUnit ? _priceunid : _price;
                RaisePropertyChanged("PriceUnid");
                RaisePropertyChanged("PriceUnix");
                UpdPrice();
            }
        }
        public decimal PriceUnid
        {
            get { return _priceunid; }
            set
            {
                _priceunid = value;
                RaisePropertyChanged("PriceUnid");
                _price = EdlDRO.DrogPricesHelper.GetPriceByPriceUnid(_priceunid, Units, DecPrice);
                _priceunix = PriceUnit ? _priceunid : _price;
                RaisePropertyChanged("Price");
                RaisePropertyChanged("PriceUnix");
                UpdPrice();
            }
        }
        public decimal PriceUnix
        {
            get { return _priceunix; }
            set
            {
                _priceunix = value;
                RaisePropertyChanged("PriceUnix");
                if (IsFormEditing)
                {
                    _price = PriceUnit ? EdlDRO.DrogPricesHelper.GetPriceByPriceUnid(_priceunix, Units, DecPrice) : _priceunix;
                    _priceunid = PriceUnit ? _priceunix : EdlDRO.DrogPricesHelper.GetPriceUnidByPrice(_price, Units, DecPrice);
                    RaisePropertyChanged("Price");
                    RaisePropertyChanged("PriceUnid");
                    UpdPrice();
                }
            }
        }
        private void UpdPrice()
        {
            _putil = EdlDRO.DrogPricesHelper.GetPUtilByPrice(_unitpcost, _price, _decprice);
            RaisePropertyChanged("PUtil");
            UpdTotPrice();
        }
        #endregion

        #region PDisc
        private decimal _pdisc1;
        private decimal _pdisc2;
        public decimal PDisc1
        {
            get { return _pdisc1; }
            set
            {
                _pdisc1 = value;
                RaisePropertyChanged("PDisc1");
                if (IsFormEditing)
                {
                    UpdPDisc();
                }
            }
        }
        public decimal PDisc2
        {
            get { return _pdisc2; }
            set
            {
                _pdisc2 = value;
                RaisePropertyChanged("PDisc2");
                if (IsFormEditing)
                {
                    UpdPDisc();
                }
            }
        }
        private void UpdPDisc()
        {
            _unitpcost = EdlDRO.DrogPricesHelper.GetUnitPCostByPDiscs(_unitprice, _pdisc1, _pdisc2, DecPrice);
            _unidpcost = EdlDRO.DrogPricesHelper.GetUnidPCostByUnitPCost(_unitpcost, Units, DecPrice);
            _unixpcost = PriceUnit ? _unidpcost : _unitpcost;
            _putil = EdlDRO.DrogPricesHelper.GetPUtilByPrice(_unitpcost, _price, DecPrice);
            RaisePropertyChanged("UnitPCost");
            RaisePropertyChanged("UnidPCost");
            RaisePropertyChanged("UnixPCost");
            RaisePropertyChanged("PUtil");
            UpdTotPrice();
        }
        #endregion

        #region Disc
        private decimal _disc1;
        private decimal _disc2;
        public decimal Disc1
        {
            get { return _disc1; }
            set
            {
                _disc1 = value;
                RaisePropertyChanged("Disc1");
                if (IsFormEditing)
                {
                    UpdDisc();
                }
            }
        }
        public decimal Disc2
        {
            get { return _disc2; }
            set
            {
                _disc2 = value;
                RaisePropertyChanged("Disc2");
                if (IsFormEditing)
                {
                    UpdDisc();
                }
            }
        }
        private void UpdDisc()
        {
            _price = EdlDRO.DrogPricesHelper.GetPriceByDiscs(UnitPrice, Disc1, Disc2, DecPrice);
            _priceunid = EdlDRO.DrogPricesHelper.GetPriceUnidByPrice(_price, Units, DecPrice);
            _priceunix = PriceUnit ? _priceunid : _price;
            _putil = EdlDRO.DrogPricesHelper.GetPUtilByPrice(UnitPCost, Price, DecPrice);
            RaisePropertyChanged("Price");
            RaisePropertyChanged("PriceUnid");
            RaisePropertyChanged("PriceUnix");
            RaisePropertyChanged("PUtil");
            UpdTotPrice();
        }
        #endregion

        #region PUtil
        private decimal _putil;
        public decimal PUtil
        {
            get { return _putil; }
            set
            {
                _putil = value;
                RaisePropertyChanged("PUtil");
                if (IsFormEditing)
                {
                    _price = EdlDRO.DrogPricesHelper.GetDrogPriceByPUtil(UnitPCost, PUtil, DecPrice);
                    _priceunid = EdlDRO.DrogPricesHelper.GetPriceUnidByPrice(_price, Units, DecPrice);
                    _priceunix = PriceUnit ? _priceunid : _price;
                    _disc1 = EdlDRO.DrogPricesHelper.GetDiscByPrice(UnitPrice, _price, DecPrice);
                    _disc2 = 0;
                    RaisePropertyChanged("Price");
                    RaisePropertyChanged("PriceUnid");
                    RaisePropertyChanged("PriceUnix");
                    RaisePropertyChanged("Disc1");
                    RaisePropertyChanged("Disc2");
                    UpdTotPrice();
                }
            }
        }
        #endregion

        #region Varios
        public bool IsTotalPrice;
        private string _costtype = "";
        private string _pricetype = "";
        private bool _pricecost;
        private bool _priceunit;
        private int _decprice;
        private decimal _averagecost;
        private bool _pbase;
        private DateTime _unitpcostdate;
        public DateTime UnitPCostDate
        {
            get { return _unitpcostdate; }
            set { _unitpcostdate = value; RaisePropertyChanged("UnitPCostDate"); }
        }
        private DateTime _unitpricedate;
        public DateTime UnitPriceDate
        {
            get { return _unitpricedate; }
            set { _unitpricedate = value; RaisePropertyChanged("UnitPriceDate"); }
        }
        public string CostType
        {
            get { return _costtype; }
            set { _costtype = value; RaisePropertyChanged("CostType"); }
        }
        public string PriceType
        {
            get { return _pricetype; }
            set { _pricetype = value; RaisePropertyChanged("PriceType"); }
        }
        public bool PriceCost
        {
            get { return _pricecost; }
            set
            {
                _pricecost = value;
                RaisePropertyChanged("PriceCost");
                RaisePropertyChanged("Price");
                RaisePropertyChanged("PriceUnid");
            }
        }
        public bool PriceUnit
        {
            get { return _priceunit; }
            set
            {
                _priceunit = value;
                RaisePropertyChanged("PriceUnit");
            }
        }

        public string FlagUnd
        {
            get
            {
                return PriceUnit ? "lightgray" : "";
            }
        }



        public int DecPrice
        {
            get { return _decprice; }
            set
            {
                _decprice = value;
                RaisePropertyChanged("DecPrice");
                RaisePropertyChanged("Price");
                RaisePropertyChanged("PriceUnid");
                UpdTotPrice();
            }
        }


        public decimal AverageCost
        {
            get { return _averagecost; }
            set { _averagecost = value; RaisePropertyChanged("AverageCost"); }
        }

        public bool PBase
        {
            get { return _pbase; }
            set { _pbase = value; RaisePropertyChanged("PBase"); }
        }
        #endregion

        #region RaiseProperties
        public void RaiseProperties()
        {
            RaisePropertyChanged("SaleType");
            RaisePropertyChanged("PriceType");
            RaisePropertyChanged("UnitPrice");
            RaisePropertyChanged("Disc1");
            RaisePropertyChanged("Disc2");
            RaisePropertyChanged("Price");
        }
        #endregion

        #region UpdPrices
        public virtual void UpdTotPrice() { }
        public void UpdPrices()
        {
            _unidprice = EdlDRO.DrogPricesHelper.GetUnidPriceByUnitPrice(_unitprice, Units, _decprice);
            _price = EdlDRO.DrogPricesHelper.GetPriceByDiscs(_unitprice, _disc1, _disc2, _decprice);
            _priceunid = EdlDRO.DrogPricesHelper.GetPriceUnidByPrice(_price, Units, _decprice);
            _priceunix = PriceUnit ? _priceunid : _price;
            _unitpcost = EdlDRO.DrogPricesHelper.GetUnitPCostByPDiscs(_unitprice, _pdisc1, _pdisc2, _decprice);
            _unidpcost = EdlDRO.DrogPricesHelper.GetUnidPCostByUnitPCost(_unitpcost, Units, _decprice);
            _unixpcost = PriceUnit ? _unidpcost : _unitpcost;
            _putil = EdlDRO.DrogPricesHelper.GetPUtilByPrice(_unitpcost, _price, _decprice);
            RaisePropertyChanged("UnidPrice");
            RaisePropertyChanged("UnixPrice");
            RaisePropertyChanged("Price");
            RaisePropertyChanged("PriceUnid");
            RaisePropertyChanged("PriceUnix");
            RaisePropertyChanged("UnitPCost");
            RaisePropertyChanged("UnidPCost");
            RaisePropertyChanged("UnixPCost");
            RaisePropertyChanged("PUtil");
            RaisePropertyChanged("Units");
            UpdTotPrice();
        }
        #endregion

        #region UpdUtiMin
        public decimal PriceSug
        {
            get { return Edl256.Helper.GetDrogPriceByPUtil(UnitPCost, PerUtiSug, DecPrice); }
        }
        public decimal PriceMin
        {
            get { return Edl256.Helper.GetDrogPriceByPUtil(UnitPCost, PerUtiMin, DecPrice); }
        }
        public decimal PriceSugUnid
        {
            get { return Edl256.Helper.GetDrogPriceByPUtil(UnidPCost, PerUtiSug, DecPrice); }
        }
        public decimal PriceMinUnid
        {
            get { return Edl256.Helper.GetDrogPriceByPUtil(UnidPCost, PerUtiMin, DecPrice); }
        }
        public decimal PriceSugUnix
        {
            get { return Edl256.Helper.GetDrogPriceByPUtil(UnixPCost, PerUtiSug, DecPrice); }
        }
        public decimal PriceMinUnix
        {
            get { return Edl256.Helper.GetDrogPriceByPUtil(UnixPCost, PerUtiMin, DecPrice); }
        }
        public void UpdUtiMin(decimal perutisug, decimal perutimin)
        {
            PerUtiSug = perutisug;
            PerUtiMin = perutimin;
            RaisePropertyChanged("PriceSug");
            RaisePropertyChanged("PriceMin");
            RaisePropertyChanged("PriceSugUnid");
            RaisePropertyChanged("PriceMinUnid");
            RaisePropertyChanged("PriceSugUnix");
            RaisePropertyChanged("PriceMinUnix");
        }
        #endregion
    }
    #endregion

    #region dgTenderDetail
    public class dgTenderBase : dgProdTenDetail
    {
        #region Fields
        private bool _fixprice;
        private int _qtyord;
        private int _qtyten;
        private string _itemalt = "";
        #endregion

        #region Properties
        public string ItemAlt
        {
            get { return _itemalt; }
            set
            {
                _itemalt = value; RaisePropertyChanged("ItemAlt");
                if (_itemalt == "N")//sin cotizacion
                {
                    UnitPrice = 0;
                    UnitPrice = 0;
                    PDisc1 = 0;
                    PDisc2 = 0;
                    Disc1 = 0;
                    Disc2 = 0;
                    PUtil = 0;
                    UpdPrices();
                }
            }
        }
        public bool FixPrice
        {
            get { return _fixprice; }
            set { _fixprice = value; RaisePropertyChanged("FixPrice"); }
        }
        public int QtyOrd
        {
            get { return _qtyord; }
            set
            {
                _qtyord = value;
                RaisePropertyChanged("QtyOrd");
                RaisePropertyChanged("Flag");
                RaisePropertyChanged("TotOrd");
            }
        }
        public int QtyTen
        {
            get { return _qtyten; }
            set
            {
                _qtyten = value;
                RaisePropertyChanged("QtyTen");
                RaisePropertyChanged("Flag");
                RaisePropertyChanged("TotTen");
            }
        }

        public override void UpdTotPrice()
        {
            RaisePropertyChanged("TotOrd");
            RaisePropertyChanged("TotTen");
        }
        public decimal TotOrd
        {
            get
            {
                decimal RetVal = Math.Round(PriceUnix * QtyOrd, DecPrice);
                return RetVal;
            }
        }
        public decimal TotTen
        {
            get
            {
                decimal RetVal = Math.Round(PriceUnix * QtyTen, DecPrice);
                return RetVal;
            }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (DocID > 0 & ProductID != 0 & QtyOrd != QtyTen)
                {
                    if (QtyTen > 0) retval = "yellow"; else retval = "red";
                }
                return retval;
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "ItemAlt":
                    if (String.IsNullOrEmpty(ItemAlt) || ItemAlt == "A" || ItemAlt == "C" || ItemAlt == "N" || ItemAlt == "R" || ItemAlt == "E")
                    {
                        ErrorMsg = "";
                    }
                    else
                    {
                        ErrorMsg = "LAS OPCIONES PERMITIDAS SON (A)-ALTERNATIVO, (E)-ALTERNATIVO EXCEPCIONAL, (C)-COMPLETAR, (N)-SIN COTIZAR, (R)-PRODUCTO REPETIDO, ( )-NORMAL O PRINCIPAL";
                    }
                    break;
                case "DrugID":
                    if (DrugID == 0 & QtyOrd > 0)
                        ErrorMsg = "DEBE SELECCIONAR LA DROGA";
                    break;
                case "MUnitID":
                    if (MUnitID == 0 & QtyOrd > 0)
                        ErrorMsg = "DEBE ESPECIFICAR LA UNIDAD DE MEDIDA";
                    break;
                case "DosageID":
                    if (DosageID == 0 & QtyOrd > 0)
                        ErrorMsg = "DEBE SELECCIONAR LA FORMA FARAMCEUTICA";
                    break;
                case "QtyOrd":
                    if (QtyOrd <= 0 & DrugID != 0)
                        ErrorMsg = "DEBE INGRESAR LA CANTIDAD PEDIDA";
                    break;
                case "QtyTen":
                    if (ProductID != 0 & QtyOrd > 0 & ItemAlt != "N")
                    {
                        if (QtyTen == 0)
                            ErrorMsg = "DEBE INGRESAR LA CANTIDAD OFRECIDA";
                        else
                        {
                            if (PriceUnit & QtyTen > 1)
                            {
                                if (ItemAlt == "C")
                                {
                                    if (!Edl256.Helper.IsDivisble(QtyTen, Units))
                                        ErrorMsg = "LA CANTIDAD OFRECIDA DEBE SER MULTIPLO DE LAS UNIDADES DEL PRODUCTO"
                                            + Environment.NewLine + "EN CASO DE QUE LA CANTIDAD OFRECIDA NO LO SEA"
                                            + "SE PERMITIRA UNA CANTIDAD APROXIMADA";
                                }
                                else
                                {
                                    if (!Edl256.Helper.IsDivisble(QtyTen, Units) || QtyTen > QtyOrd + Units)
                                        ErrorMsg = "LA CANTIDAD OFRECIDA DEBE SER MULTIPLO DE LAS UNIDADES DEL PRODUCTO"
                                            + Environment.NewLine + "EN CASO DE QUE LA CANTIDAD OFRECIDA NO LO SEA"
                                            + "SE PERMITIRA UNA CANTIDAD MENOR O SUPERIOR APROXIMADA";
                                }
                            }
                        }
                    }
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    public class dgTenderPliego : dgTenderBase
    {
        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return DrugID.ToString() + "*" + (string.IsNullOrEmpty(Power) ? "" : Power.ToString()) + "*" +
                    MUnitID.ToString() + "*" + (string.IsNullOrEmpty(DosageComp) ? "" : DosageComp.ToString());
            }
        }
        #endregion
    }
    public class dgTenderDetail : dgTenderBase
    {
        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return DrugID.ToString() + "*" + (string.IsNullOrEmpty(Power) ? "" : Power.ToString()) + "*" +
                    MUnitID.ToString() + "*" + (string.IsNullOrEmpty(DosageComp) ? "" :DosageComp.ToString()) + "*" + 
                    ProductID.ToString() + ItemAlt;
            }
        }
        #endregion
    }
    #endregion

    #region cmDocTender
    public class cmDocTender : cmTender
    {
        #region Detail
        public Edl256.FullObservableCollection<dgTenderPliego> Pliego = new Edl256.FullObservableCollection<dgTenderPliego>();
        public Edl256.FullObservableCollection<dgTenderDetail> Detail = new Edl256.FullObservableCollection<dgTenderDetail>();
        public cmDocTender()
        {
            Pliego.CollectionChanged += Pliego_CollectionChanged;
            Detail.CollectionChanged += Detail_CollectionChanged;
        }
        private void Pliego_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQtyPli");
        }
        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            UpdTotales();
        }
        #endregion

        public void UpdTotales()
        {
            RaisePropertyChanged("SumQtyOrd");
            RaisePropertyChanged("SumQtyTen");
            RaisePropertyChanged("SumTotOrd");
            RaisePropertyChanged("SumTotTen");
        }

        #region SubTotales
        public int SumQtyPli
        {
            get { return Pliego.Select(x => x.QtyOrd).Sum(); }
        }
        public int SumQtyOrd
        {
            get { return Detail.Where(x => x.ProductID != 0 & x.ItemAlt != "A" & x.ItemAlt != "C").Select(x => x.QtyOrd).Sum(); }
        }
        public decimal SumTotOrd
        {
            get { return Detail.Where(x => x.ProductID != 0 & x.ItemAlt != "A" & x.ItemAlt != "C").Select(x => x.TotOrd).Sum(); }
        }
        public int SumQtyTen
        {
            get { return Detail.Where(x => x.ProductID != 0 & x.ItemAlt != "A").Select(x => x.QtyTen).Sum(); }
        }
        public decimal SumTotTen
        {
            get { return Detail.Where(x => x.ProductID != 0 & x.ItemAlt != "A").Select(x => x.TotTen).Sum(); }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Pliego != null) Pliego.Clear();
            if (Detail != null) Detail.Clear();
        }
        #endregion

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            Type type = oRow.GetType();
            switch (type.Name)
            {
                case "dgTenderPliego":
                    Pliego.RemoveAt(currIndex);
                    break;
                case "dgTenderDetail":
                    Detail.RemoveAt(currIndex);
                    break;
            }
        }
        #endregion

        #region RemoveInvalidItems
        public override void RemoveInvalidItems()
        {
            List<Edl256.dgRow> dgRow = new List<Edl256.dgRow>();
            dgRow.AddRange(Detail.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            int j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    Detail.RemoveAt(j);
                    j--;
                }
                j++;
            }
        }
        #endregion

        #region ItemsList
        //public override void ItemsList()
        //{
        //    if (Edl256.Helper.ConvertToBool(InEdition))
        //    {
        //        for (int i = 0; i < Detail.Count; i++)
        //        {
        //            Detail[i].Item = i + 1;
        //        }
        //    }
        //}
        #endregion

        #region ChildrenQueryCondition
        public override string ChildrenQueryCondition()
        {
            string retval = "";
            for (int i = 0; i < Detail.Count; i++)
            {
                if (Detail[i].ProductID != 0)
                {
                    retval = "ProductID=" + Detail[i].ProductID.ToString();
                    break;
                }
            }
            return retval;
        }
        #endregion
    }
    #endregion
}
