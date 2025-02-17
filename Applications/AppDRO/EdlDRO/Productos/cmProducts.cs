using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace EdlDRO
{
    #region enProduct
    public class enProduct : Edl256.cmBaseINot
    {
        public int ProductID { get; set; }
        public string Name { get; set; }
        public string Detail { get; set; }
        public string UnitName { get; set; }
        public bool Active { get; set; }

        public bool Discontinued { get; set; }
        public bool SNTInf { get; set; }
        public string SNTLet
        {
            get
            {
                return SNTInf ? "T" : " ";
            }
        }
        public bool Serialized { get; set; }
        public string SerLet
        {
            get
            {
                return Serialized ? "X" : " ";
            }
        }
        public bool Labelled { get; set; }
        public string LabLet
        {
            get
            {
                return Labelled ? "X" : " ";
            }
        }
        public int LaboratoryID { get; set; }
        public string LaboratoryName { get; set; }
        public int DrugID { get; set; }
        public string DrugName { get; set; }
        public string Description
        {
            get { return Name.Trim() + " " + Detail.Trim(); }
        }
        public string BarCode { get; set; }
        public string Troquel { get; set; }
        public string Gtin { get; set; }
        public string Certificate { get; set; }
        public int CTypeID { get; set; }
        public string PscLet
        {
            get
            {
                string RetVal = "";
                switch (CTypeID)
                {
                    case 2:
                        RetVal = "II";
                        break;
                    case 3:
                        RetVal = "III";
                        break;
                    case 4:
                        RetVal = "IV";
                        break;
                }
                return RetVal;
            }
        }
        public string EstLet
        {
            get
            {
                string RetVal = "";
                switch (CTypeID)
                {
                    case 5:
                        RetVal = "I";
                        break;
                    case 6:
                        RetVal = "II";
                        break;
                    case 7:
                        RetVal = "III";
                        break;
                }
                return RetVal;
            }
        }
        public int STypeID { get; set; }
        public int HTypeID { get; set; }
        public string HType
        {
            get
            {
                string RetVal = "";
                switch (HTypeID)
                {
                    case 1:
                        RetVal = " ";
                        break;
                    case 2:
                        RetVal = "H";
                        break;
                    case 3:
                        RetVal = "I";
                        break;
                    case 4:
                        RetVal = "F";
                        break;
                }
                return RetVal;
            }
        }

        public int CTempID { get; set; }
        public string CTempName { get; set; }
        public string CTempNote { get; set; }
        public string CTempLet
        {
            get
            {
                string RetVal = "";
                switch (CTempID)
                {
                    case 1:
                        RetVal = "";
                        break;
                    case 2:
                        RetVal = "F";
                        break;
                    case 3:
                        RetVal = "C";
                        break;
                }
                return RetVal;
            }
        }
        public int ExpMinMonth { get; set; }
        public int UnitItem { get; set; }
        public int UnitPack { get; set; }
        public int Units { get; set; }
        public string Power { get; set; }
        public DateTime AlfDate { get; set; }
        public DateTime CreDate { get; set; }
        public string CreUser { get; set; }
        public int QtyDisp { get; set; }
        public DateTime IngDate { get; set; }
        public DateTime InfDate { get; set; }
        public int IngID { get; set; }
        public string Remito { get; set; }
        public string Factura { get; set; }
        public int ProdFraID { get; set; }
        public string Flag
        {
            get
            {
                return CTempID > 1 ? "B" : "";
            }
        }
    }
    #endregion

    #region enProductInf
    public class enProductInf : enProduct
    {
        public bool TempLack { get; set; }
        public bool Fragile { get; set; }
        public int PDrugID { get; set; }
        public string CTypeName { get; set; }
        public string STypeName { get; set; }
        public int MUnitID { get; set; }
        public string MUnitName { get; set; }
        public int DosageID { get; set; }
        public string DosageName { get; set; }
        public string DosageComp { get; set; }
        public string DosageUnit { get; set; }
        public int UTypeID { get; set; }
        public string UTypeName { get; set; }
        public string HTypeName { get; set; }
        public int QtySRes { get; set; }
        public int QtySSeg { get; set; }
        //public int QtyDisp { get; set; }
        public bool PriceUnq { get; set; }

        #region Precio
        public decimal AverageCost { get; set; }
        public DateTime UnitPCostDate { get; set; }
        public DateTime UnitPriceDate { get; set; }
        public string CostType { get; set; }
        public string PriceType { get; set; }

        private int _decprice;
        private decimal _unitprice;
        private decimal _disc1;
        private decimal _disc2;
        private decimal _unitpcost;
        public decimal UnitPrice
        {
            get { return _unitprice; }
            set
            {
                _unitprice = value;
                RaisePropertyChanged("UnitPrice");
                RaisePropertyChanged("Price");
            }
        }
        public decimal Disc1
        {
            get { return _disc1; }
            set
            {
                _disc1 = value;
                RaisePropertyChanged("Disc1");
                RaisePropertyChanged("Price");
            }
        }
        public decimal Disc2
        {
            get { return _disc2; }
            set
            {
                _disc2 = value;
                RaisePropertyChanged("Disc2");
                RaisePropertyChanged("Price");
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
            }
        }
        public decimal Price
        {
            get
            {
                return Edl256.Helper.GetDrogPriceByDiscs(UnitPrice, Disc1, Disc2, DecPrice);
            }
        }
        public decimal UnitPCost
        {
            get { return _unitpcost; }
            set { _unitpcost = value; RaisePropertyChanged("UnitPCost"); }
        }
        #endregion
    }
    #endregion

    #region enProdPriceStock
    public class enProdPriceStock
    {
        public string CostType { get; set; }
        public string PriceType { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Disc1 { get; set; }
        public decimal Disc2 { get; set; }
        public decimal UnitPCost { get; set; }
        public decimal PUnit { get; set; }
        public int StoDisp { get; set; }
    }
    #endregion

    #region cmProduct
    public class cmProduct : Edl256.cmCRUD
    {
        #region Fields
        private int _productid;
        private string _name;
        private string _detail;
        private string _unitname;
        private bool? _active;
        private bool? _enabled;
        private int _laboratoryid;
        private string _laboratoryname;
        private int _pdrugid;
        private int _drugid;
        private string _drugname;
        private string _troquel;
        private string _barcode;
        private string _gtin;
        private string _certificate;
        private int _ptypeid;
        private int _htypeid;
        private int _alfabetaid;
        private bool? _upduprice;
        private bool? _updlprice;
        private bool? _updbasecost;
        private bool? _updreplcost;
        private bool? _updreplcosn;
        private int _amethid;
        private string _amethname;
        private int _dosageid;
        private string _dosagename;
        private string _dosagecomp;
        private string _dosageunit;
        private int _ctypeid;
        private string _ctypename;
        private int _stypeid;
        private string _stypename;
        private int _utypeid;
        private string _utypename;
        private int _ztypeid;
        private string _power;
        private int _munitid;
        private string _munitname;
        private bool? _priceunq;
        private int _tclassid;
        private string _tclassname;
        private int _ctempid;
        private string _ctempname;
        private string _ctempnote;
        private int _ivatasaid;
        private int _units;
        private int _unitpack;
        private int _unititem;
        private bool? _sntinf;
        private int _disposicionid;
        private bool? _pricelist;
        private bool? _discontinued;
        private bool? _templack;
        private bool? _serialized;
        private bool? _labelled;
        private bool? _imported;
        private bool? _fragile;
        private decimal _pprice;
        private DateTime _ppricedate;
        private decimal _uprice;
        private DateTime _upricedate;
        private decimal _lprice;
        private DateTime _lpricedate;
        private string _upriceuser;
        private int _upriceupdid;
        private decimal _lastcost;
        private DateTime _lastcostdate;
        private decimal _averagecost;
        private decimal _basecost;
        private DateTime _basecostdate;
        private DateTime _replcostdate;
        private string _replcostuser;
        private int _replcostupdid;
        private int _costctrldays;
        private string _costctrlnote;
        private string _costctrluser;
        private DateTime _costctrldate;
        private decimal _padjcost;
        private decimal _padjprec;
        private decimal _puticost;

        private int _sizeheight;
        private int _sizelength;
        private int _sizeweight;
        private int _sizewidth;
        private string _alfuser;
        private DateTime _alfdate;
        private decimal _tasaiva;
        private decimal _tasaimpint;
        private int _expminmonth;
        private int _stockcri;
        private int _stockmin;
        private bool? _allowchg;
        private bool? _allowdev;
        private bool? _quotereq;
        private string _infnote;
        private string _infuser;
        private DateTime _infdate;
        private bool? _inpricelist;
        private decimal _pdisc1;
        private decimal _pdisc2;
        private decimal _pdisc3;
        private DateTime _pdiscdate;
        private int _prodcliid;
        private int _unitscli;
        private bool? _ucostcli;
        private string _unamecli;
        private int _prodclnid;
        private int _prodfraid;
        private string _prodfraname;
        #endregion

        #region Properties
        [Edl256.Help(HelpText = "PrimaryKey")]
        public int ProductID
        {
            get { return _productid; }
            set { _productid = value; RaisePropertyChanged("ProductID"); }
        }
        public string Name
        {
            get { return _name; }
            set
            {
                _name = value;
                RaisePropertyChanged("Name");
                RaisePropertyChanged("ProdDesc");
            }
        }
        public string Detail
        {
            get { return _detail; }
            set
            {
                _detail = value;
                RaisePropertyChanged("Detail");
                RaisePropertyChanged("ProdDesc");
            }
        }
        public string UnitName
        {
            get { return _unitname; }
            set { _unitname = value; RaisePropertyChanged("UnitName"); }
        }
        public string ProdDesc
        {
            get
            {
                string RetVal = "";
                if (!String.IsNullOrEmpty(_name) & !String.IsNullOrEmpty(_detail))
                    RetVal = _name.Trim() + " " + _detail;
                return RetVal;
            }
        }
        public int LaboratoryID
        {
            get { return _laboratoryid; }
            set { _laboratoryid = value; RaisePropertyChanged("LaboratoryID"); }
        }
        public string LaboratoryName
        {
            get { return _laboratoryname; }
            set { _laboratoryname = value; RaisePropertyChanged("LaboratoryName"); }
        }

        public int PDrugID
        {
            get { return _pdrugid; }
            set { _pdrugid = value; RaisePropertyChanged("PDrugID"); }
        }
        public int DrugID
        {
            get { return _drugid; }
            set { _drugid = value; RaisePropertyChanged("DrugID"); }
        }
        public string DrugName
        {
            get { return _drugname; }
            set { _drugname = value; RaisePropertyChanged("DrugName"); }
        }
        [Edl256.Help(HelpText = "NotDuplicate")]
        public int AlfaBetaID
        {
            get { return _alfabetaid; }
            set { _alfabetaid = value; RaisePropertyChanged("AlfaBetaID"); }
        }
        public bool? UpdUPrice
        {
            get { return _upduprice; }
            set
            {
                _upduprice = value; RaisePropertyChanged("UpdUPrice");
            }
        }
        public bool? UpdLPrice
        {
            get { return _updlprice; }
            set
            {
                _updlprice = value; RaisePropertyChanged("UpdLPrice");
            }
        }
        public bool? UpdBaseCost
        {
            get { return _updbasecost; }
            set
            {
                _updbasecost = value; RaisePropertyChanged("UpdBaseCost");
                RaisePropertyChanged("BaseCost");
                RaisePropertyChanged("FlagAct");
            }
        }
        public bool? UpdReplCost
        {
            get { return _updreplcost; }
            set { _updreplcost = value; RaisePropertyChanged("UpdReplCost");
                RaisePropertyChanged("FlagAct");
            }
        }
        public bool? UpdReplCosN
        {
            get { return _updreplcosn; }
            set { _updreplcosn = value; RaisePropertyChanged("UpdReplCosN");
                RaisePropertyChanged("FlagAct");
            }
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

        [Edl256.Help(HelpText = "NotDuplicate")]
        public string Troquel
        {
            get { return _troquel; }
            set { _troquel = value; RaisePropertyChanged("Troquel"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public string BarCode
        {
            get { return _barcode; }
            set { _barcode = value; RaisePropertyChanged("BarCode"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public string Gtin
        {
            get { return _gtin; }
            set { _gtin = value; RaisePropertyChanged("Gtin"); }
        }
        public string Certificate
        {
            get { return _certificate; }
            set { _certificate = value; RaisePropertyChanged("Certificate"); }
        }
        public int PTypeID
        {
            get { return _ptypeid; }
            set { _ptypeid = value; RaisePropertyChanged("PTypeID"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public int HTypeID
        {
            get { return _htypeid; }
            set
            {
                _htypeid = value;
                RaisePropertyChanged("HTypeID");
                RaisePropertyChanged("SaleType");
            }
        }
        public string SaleType
        {
            get
            {
                return Edl256.Helper.GetSaleType(_htypeid, false);
            }
        }
        public int CTempID
        {
            get { return _ctempid; }
            set { _ctempid = value; RaisePropertyChanged("CTempID"); }
        }
        public string CTempName
        {
            get { return _ctempname; }
            set { _ctempname = value; RaisePropertyChanged("CTempName"); }
        }
        public string CTempNote
        {
            get { return _ctempnote; }
            set { _ctempnote = value; RaisePropertyChanged("CTempNote"); }
        }
        public int AMethID
        {
            get { return _amethid; }
            set { _amethid = value; RaisePropertyChanged("AMethID"); }
        }
        public string AMethName
        {
            get { return _amethname; }
            set { _amethname = value; RaisePropertyChanged("AMethName"); }
        }
        public int TClassID
        {
            get { return _tclassid; }
            set { _tclassid = value; RaisePropertyChanged("TClassID"); }
        }
        public string TClassName
        {
            get { return _tclassname; }
            set { _tclassname = value; RaisePropertyChanged("TClassName"); }
        }
        public int DosageID
        {
            get { return _dosageid; }
            set { _dosageid = value; RaisePropertyChanged("DosageID"); }
        }
        public string DosageName
        {
            get { return _dosagename; }
            set { _dosagename = value; RaisePropertyChanged("DosageName"); }
        }
        public string DosageComp
        {
            get { return _dosagecomp; }
            set { _dosagecomp = value; RaisePropertyChanged("DosageComp"); }
        }
        public string DosageUnit
        {
            get { return _dosageunit; }
            set { _dosageunit = value; RaisePropertyChanged("DosageUnit"); }
        }
        public int CTypeID
        {
            get { return _ctypeid; }
            set { _ctypeid = value; RaisePropertyChanged("CTypeID"); }
        }
        public string CTypeName
        {
            get { return _ctypename; }
            set { _ctypename = value; RaisePropertyChanged("CTypeName"); }
        }
        public int STypeID
        {
            get { return _stypeid; }
            set { _stypeid = value; RaisePropertyChanged("STypeID"); }
        }
        public string STypeName
        {
            get { return _stypename; }
            set { _stypename = value; RaisePropertyChanged("STypeName"); }
        }
        public int UTypeID
        {
            get { return _utypeid; }
            set { _utypeid = value; RaisePropertyChanged("UTypeID"); }
        }
        public string UTypeName
        {
            get { return _utypename; }
            set { _utypename = value; RaisePropertyChanged("UTypeName"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public int ZTypeID
        {
            get { return _ztypeid; }
            set { _ztypeid = value; RaisePropertyChanged("ZTypeID"); }
        }
        public string Power
        {
            get { return _power; }
            set { _power = value; RaisePropertyChanged("Power"); }
        }
        public int MUnitID
        {
            get { return _munitid; }
            set { _munitid = value; RaisePropertyChanged("MUnitID"); }
        }
        public string MUnitName
        {
            get { return _munitname; }
            set { _munitname = value; RaisePropertyChanged("MUnitName"); }
        }
        public bool? PriceUnq
        {
            get { return _priceunq; }
            set { _priceunq = value; RaisePropertyChanged("PriceUnq"); }
        }
        public int IvaTasaID
        {
            get { return _ivatasaid; }
            set { _ivatasaid = value; RaisePropertyChanged("IvaTasaID"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public int Units
        {
            get { return _units; }
            set
            {
                _units = value; RaisePropertyChanged("Units");
                RaisePropertyChanged("LastCostUnit");
                RaisePropertyChanged("ReplCostUnit");
                RaisePropertyChanged("AverageCostUnit");
                RaisePropertyChanged("BaseCostUnit");
                RaisePropertyChanged("UPriceUnit");
            }
        }
        public int UnitPack
        {
            get { return _unitpack; }
            set { _unitpack = value; RaisePropertyChanged("UnitPack"); }
        }
        public int UnitItem
        {
            get { return _unititem; }
            set { _unititem = value; RaisePropertyChanged("UnitItem"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public bool? SNTInf
        {
            get { return _sntinf; }
            set { _sntinf = value; RaisePropertyChanged("SNTInf"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public int DisposicionID
        {
            get { return _disposicionid; }
            set { _disposicionid = value; RaisePropertyChanged("DisposicionID"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public bool? Discontinued
        {
            get { return _discontinued; }
            set { _discontinued = value; RaisePropertyChanged("Discontinued"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public bool? TempLack
        {
            get { return _templack; }
            set { _templack = value; RaisePropertyChanged("TempLack"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public bool? Serialized
        {
            get { return _serialized; }
            set { _serialized = value; RaisePropertyChanged("Serialized"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public bool? Labelled
        {
            get { return _labelled; }
            set { _labelled = value; RaisePropertyChanged("Labelled"); }
        }
        public bool? Imported
        {
            get { return _imported; }
            set { _imported = value; RaisePropertyChanged("Imported"); }
        }
        public bool? Fragile
        {
            get { return _fragile; }
            set { _fragile = value; RaisePropertyChanged("Fragile"); }
        }
        [Edl256.Help(HelpText = "NotDuplicate")]
        public bool? PriceList
        {
            get { return _pricelist; }
            set { _pricelist = value; RaisePropertyChanged("PriceList"); }
        }
        [Edl256.Help(HelpText = "NotDuplicate")]
        public decimal PPrice
        {
            get { return _pprice; }
            set
            {
                _pprice = value; RaisePropertyChanged("PPrice");
            }
        }
        [Edl256.Help(HelpText = "NotDuplicate")]
        public DateTime PPriceDate
        {
            get { return _ppricedate; }
            set { _ppricedate = value; RaisePropertyChanged("PPriceDate"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public decimal UPrice
        {
            get { return _uprice; }
            set
            {
                _uprice = value; RaisePropertyChanged("UPrice");
                RaisePropertyChanged("UPriceUnit");
            }
        }
        public decimal UPriceUnit
        {
            get
            {
                return Units > 0 ? Math.Round(UPrice / Units, 2) : 0;
            }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public DateTime UPriceDate
        {
            get { return _upricedate; }
            set { _upricedate = value; RaisePropertyChanged("UPriceDate"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public decimal LPrice
        {
            get { return _lprice; }
            set
            {
                _lprice = value; RaisePropertyChanged("LPrice");
                RaisePropertyChanged("ReplCost");
                RaisePropertyChanged("ReplCostUnit");
                RaisePropertyChanged("BaseCost");
            }
        }
        [Edl256.Help(HelpText = "NotDuplicate")]
        public DateTime LPriceDate
        {
            get { return _lpricedate; }
            set { _lpricedate = value; RaisePropertyChanged("LPriceDate"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public string UPriceUser
        {
            get { return _upriceuser; }
            set { _upriceuser = value; RaisePropertyChanged("UPriceUser"); }
        }
        [Edl256.Help(HelpText = "NotDuplicate")]
        public int UPriceUpdID
        {
            get { return _upriceupdid; }
            set { _upriceupdid = value; RaisePropertyChanged("UPriceUpdID"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public decimal LastCost
        {
            get { return _lastcost; }
            set
            {
                _lastcost = value; RaisePropertyChanged("LastCost");
                RaisePropertyChanged("LastCostUnit");
                //if (_basecost == 0)
                //{
                //    _basecost = _lastcost;
                //    RaisePropertyChanged("BaseCost");
                //    RaisePropertyChanged("BaseCostUnit");
                //}
            }
        }
        public decimal LastCostUnit
        {
            get
            {
                return Units > 0 ? Math.Round(LastCost / Units, 2) : 0;
            }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public DateTime LastCostDate
        {
            get { return _lastcostdate; }
            set { _lastcostdate = value; RaisePropertyChanged("LastCostDate"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public decimal BaseCost
        {
            get { return _basecost; }
            set
            {
                _basecost = value; RaisePropertyChanged("BaseCost");
                RaisePropertyChanged("BaseCostUnit");
                if (_upduprice != null && (bool)_upduprice == false)
                {
                    _uprice = _basecost + Math.Round(_basecost * _padjprec / 100, 2);
                    RaisePropertyChanged("UPrice");
                    RaisePropertyChanged("UPriceUnit");
                }
                RaisePropertyChanged("PricePUtiCost");
                RaisePropertyChanged("PricePUtiCostUnit");
            }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public DateTime BaseCostDate
        {
            get { return _basecostdate; }
            set { _basecostdate = value; RaisePropertyChanged("BaseCostDate"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public decimal PAdjPrec
        {
            get { return _padjprec; }
            set
            {
                _padjprec = value; RaisePropertyChanged("PAdjPrec");
                if (_upduprice != null && (bool)_upduprice == false)
                {
                    _uprice = _basecost + Math.Round(_basecost * _padjprec / 100, 2);
                    RaisePropertyChanged("UPrice");
                    RaisePropertyChanged("UPriceUnit");
                }
            }
        }
        public decimal PricePUtiCost
        {
            get
            {
                return _basecost + Math.Round(_basecost * _puticost / 100, 2);
            }
        }
        public decimal PricePUtiCostUnit
        {
            get
            {
                return Math.Round((_basecost + Math.Round(_basecost * _puticost / 100, 2)) / (_units == 0 ? 1 : _units), 2);
            }
        }
        public decimal BaseCostUnit
        {
            get
            {
                return Units > 0 ? Math.Round(BaseCost / Units, 2) : 0;
            }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public DateTime ReplCostDate
        {
            get { return _replcostdate; }
            set { _replcostdate = value; RaisePropertyChanged("ReplCostDate"); }
        }
        [Edl256.Help(HelpText = "NotDuplicate")]
        public string ReplCostUser
        {
            get { return _replcostuser; }
            set { _replcostuser = value; RaisePropertyChanged("ReplCostUser"); }
        }
        [Edl256.Help(HelpText = "NotDuplicate")]
        public int ReplCostUpdID
        {
            get { return _replcostupdid; }
            set { _replcostupdid = value; RaisePropertyChanged("ReplCostUpdID"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public decimal AverageCost
        {
            get { return _averagecost; }
            set
            {
                _averagecost = value; RaisePropertyChanged("AverageCost");
                RaisePropertyChanged("AverageCostUnit");
            }
        }
        public decimal AverageCostUnit
        {
            get
            {
                return Units > 0 ? Math.Round(AverageCost / Units, 2) : 0;
            }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public decimal PAdjCost
        {
            get { return _padjcost; }
            set { _padjcost = value; RaisePropertyChanged("PAdjCost"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public decimal PUtiCost
        {
            get { return _puticost; }
            set
            {
                _puticost = value; RaisePropertyChanged("PUtiCost");
                RaisePropertyChanged("PricePUtiCost");
                RaisePropertyChanged("PricePUtiCostUnit");
            }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public int SizeHeight
        {
            get { return _sizeheight; }
            set { _sizeheight = value; RaisePropertyChanged("SizeHeight"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public int SizeLength
        {
            get { return _sizelength; }
            set { _sizelength = value; RaisePropertyChanged("SizeLength"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public int SizeWeight
        {
            get { return _sizeweight; }
            set { _sizeweight = value; RaisePropertyChanged("SizeWeight"); }
        }
        [Edl256.Help(HelpText = "NotDuplicate")]
        public int SizeWidth
        {
            get { return _sizewidth; }
            set { _sizewidth = value; RaisePropertyChanged("SizeWidth"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public string AlfUser
        {
            get { return _alfuser; }
            set { _alfuser = value; RaisePropertyChanged("AlfUser"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public DateTime AlfDate
        {
            get { return _alfdate; }
            set { _alfdate = value; RaisePropertyChanged("AlfDate"); }
        }
        public decimal TasaIva
        {
            get { return _tasaiva; }
            set { _tasaiva = value; RaisePropertyChanged("TasaIva"); }
        }
        public decimal TasaImpInt
        {
            get { return _tasaimpint; }
            set { _tasaimpint = value; RaisePropertyChanged("TasaImpInt"); }
        }
        public int ExpMinMonth
        {
            get { return _expminmonth; }
            set { _expminmonth = value; RaisePropertyChanged("ExpMinMonth"); }
        }
        public int StockCri
        {
            get { return _stockcri; }
            set { _stockcri = value; RaisePropertyChanged("StockCri"); }
        }
        public int StockMin
        {
            get { return _stockmin; }
            set { _stockmin = value; RaisePropertyChanged("StockMin"); }
        }
        public bool? AllowChg
        {
            get { return _allowchg; }
            set { _allowchg = value; RaisePropertyChanged("AllowChg"); }
        }
        public bool? AllowDev
        {
            get { return _allowdev; }
            set { _allowdev = value; RaisePropertyChanged("AllowDev"); }
        }
        public bool? QuoteReq
        {
            get { return _quotereq; }
            set { _quotereq = value; RaisePropertyChanged("QuoteReq"); }
        }
        [Edl256.Help(HelpText = "NotDuplicate")]
        public int CostCtrlDays
        {
            get { return _costctrldays; }
            set
            {
                _costctrldays = value; RaisePropertyChanged("CostCtrlDays");
                RaisePropertyChanged("FlagAct");
            }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public string CostCtrlNote
        {
            get { return _costctrlnote; }
            set { _costctrlnote = value; RaisePropertyChanged("CostCtrlNote"); }
        }
        [Edl256.Help(HelpText = "NotDuplicate")]
        public string CostCtrlUser
        {
            get { return _costctrluser; }
            set { _costctrluser = value; RaisePropertyChanged("CostCtrlUser"); }
        }
        [Edl256.Help(HelpText = "NotDuplicate")]
        public DateTime CostCtrlDate
        {
            get { return _costctrldate; }
            set
            {
                _costctrldate = value; RaisePropertyChanged("CostCtrlDate");
                RaisePropertyChanged("FlagAct");
            }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public string InfNote
        {
            get { return _infnote; }
            set { _infnote = value; RaisePropertyChanged("InfNote"); }
        }
        [Edl256.Help(HelpText = "NotDuplicate")]
        public string InfUser
        {
            get { return _infuser; }
            set { _infuser = value; RaisePropertyChanged("InfUser"); }
        }
        [Edl256.Help(HelpText = "NotDuplicate")]
        public DateTime InfDate
        {
            get { return _infdate; }
            set { _infdate = value; RaisePropertyChanged("InfDate"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public bool? InPriceList
        {
            get { return _inpricelist; }
            set { _inpricelist = value; RaisePropertyChanged("InPriceList"); }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public decimal PDisc1
        {
            get { return _pdisc1; }
            set
            {
                _pdisc1 = value; RaisePropertyChanged("PDisc1");
                RaisePropertyChanged("ReplCost");
                RaisePropertyChanged("ReplCostUnit");
                RaisePropertyChanged("BaseCost");
            }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public decimal PDisc2
        {
            get { return _pdisc2; }
            set
            {
                _pdisc2 = value; RaisePropertyChanged("PDisc2");
                RaisePropertyChanged("ReplCost");
                RaisePropertyChanged("ReplCostUnit");
                RaisePropertyChanged("BaseCost");
            }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public decimal PDisc3
        {
            get { return _pdisc3; }
            set
            {
                _pdisc3 = value; RaisePropertyChanged("PDisc3");
                RaisePropertyChanged("ReplCost");
                RaisePropertyChanged("ReplCostUnit");
                RaisePropertyChanged("BaseCost");
            }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public DateTime PDiscDate
        {
            get { return _pdiscdate; }
            set { _pdiscdate = value; RaisePropertyChanged("PDiscDate"); }
        }
        public decimal ReplCost
        {
            get
            {
                decimal RetVal;
                RetVal = LPrice;
                RetVal -= Math.Round(RetVal * PDisc1 / 100, 2);
                RetVal -= Math.Round(RetVal * PDisc2 / 100, 2);
                RetVal -= Math.Round(RetVal * PDisc3 / 100, 2);
                //if (UpdBaseCost != null && (bool)UpdBaseCost)
                //{
                //    BaseCost = RetVal;
                //}
                return RetVal;
            }
        }
        public decimal ReplCostUnit
        {
            get
            {
                decimal RetVal;
                RetVal = LPrice;
                RetVal -= Math.Round(RetVal * PDisc1 / 100, 2);
                RetVal -= Math.Round(RetVal * PDisc2 / 100, 2);
                RetVal -= Math.Round(RetVal * PDisc3 / 100, 2);
                if (Units > 0)
                    RetVal = Math.Round(RetVal / Units, 2);
                return RetVal;
            }
        }

        [Edl256.Help(HelpText = "NotDuplicate")]
        public int ProdCliID
        {
            get { return _prodcliid; }
            set { _prodcliid = value; RaisePropertyChanged("ProdCliID"); }
        }
        [Edl256.Help(HelpText = "NotDuplicate")]
        public int UnitsCli
        {
            get { return _unitscli; }
            set { _unitscli = value; RaisePropertyChanged("UnitsCli"); }
        }
        public int ProdFraID
        {
            get { return _prodfraid; }
            set { _prodfraid = value; RaisePropertyChanged("ProdFraID"); }
        }
        public string ProdFraName
        {
            get { return _prodfraname; }
            set { _prodfraname = value; RaisePropertyChanged("ProdFraName"); }
        }
        [Edl256.Help(HelpText = "NotDuplicate")]
        public bool? UCostCli
        {
            get { return _ucostcli; }
            set { _ucostcli = value; RaisePropertyChanged("UCostCli");
                RaisePropertyChanged("FlagAct");
            }
        }
        public string UNameCli
        {
            get { return _unamecli; }
            set { _unamecli = value; RaisePropertyChanged("UNameCli"); }
        }
        public int ProdClnID
        {
            get { return _prodclnid; }
            set { _prodclnid = value; RaisePropertyChanged("ProdClnID"); }
        }
        #endregion

        #region SetRule
        public void SetRule()
        {
            if (ProductID > 0 && UpdUPrice != null && UpdLPrice != null && UpdBaseCost != null)
            {
                if (AlfaBetaID > 0)
                {
                    if ((bool)UpdUPrice && (PPrice != UPrice || PPriceDate != UPriceDate))
                    {
                        UPrice = PPrice;
                        UPriceDate = PPriceDate;
                        RaisePropertyChanged("UPrice");
                        RaisePropertyChanged("UPriceUnit");
                        RaisePropertyChanged("UPriceDate");
                    }
                    if ((bool)UpdLPrice && (PPrice != LPrice || PPriceDate != LPriceDate))
                    {
                        LPrice = PPrice;
                        LPriceDate = PPriceDate;
                        RaisePropertyChanged("LPrice");
                        RaisePropertyChanged("LPriceUnit");
                        RaisePropertyChanged("LPriceDate");
                    }
                }
                if ((bool)UpdBaseCost && ReplCost != BaseCost)
                {
                    BaseCost = ReplCost;
                    BaseCostDate = ReplCostDate;
                    RaisePropertyChanged("BaseCost");
                    RaisePropertyChanged("BaseCostUnit");
                    RaisePropertyChanged("BaseCostDate");
                }
                if (!(bool)UpdUPrice && UPrice != BaseCost + Math.Round(BaseCost * PAdjPrec / 100, 2))
                {
                    UPrice = BaseCost + Math.Round(BaseCost * PAdjPrec / 100, 2);
                    UPriceDate = BaseCostDate;
                    RaisePropertyChanged("UPrice");
                    RaisePropertyChanged("UPriceUnit");
                    RaisePropertyChanged("UPriceDate");
                }
                if (PAdjPrec != (BaseCost > 0 ? (100 * UPrice / BaseCost) - 100 : 0))
                {
                    PAdjPrec = BaseCost > 0 ? (100 * UPrice / BaseCost) - 100 : 0;
                    RaisePropertyChanged("PAdjPrec");
                }
            }
        }
        #endregion

        #region Flags
        public string FlagAct
        {
            get
            {
                string retval = "white";
                if (ProductID != 0 && Active != null)
                {
                    DateTime Hoy = DateTime.Today;
                    if (!(bool)Active)
                        retval = "gray";
                    else
                    {
                        if (UpdReplCosN != null && (bool)UpdReplCosN)
                        {
                            retval = "brown";
                        }
                        else
                        {
                            if (UCostCli != null && (bool)UCostCli)
                            {
                                if (BaseCost <= 0) retval = "red";
                                else
                                {
                                    if (CostCtrlDate.AddDays(CostCtrlDays) >= Hoy)
                                    {
                                        if ((bool)UpdBaseCost)
                                            retval = "greenyellow";
                                        else
                                            retval = "violeta";
                                    }
                                    else
                                    {
                                        if (CostCtrlDate.AddDays(CostCtrlDays + CostCtrlDays) <= Hoy)
                                            retval = "red";
                                        else
                                            retval = "yellow";
                                    }
                                }
                            }
                        }
                    }
                }
                return retval;
            }
        }
        #endregion
    }
    #endregion

    #region dgProductStockDetail
    public class dgProductStockDetail : Edl256.dgRow
    {
        public int GroupID { get; set; }
        public int TypeID { get; set; }
        public string Name { get; set; }
        public int QtyUni { get; set; }
        public string ColName { get; set; }
    }
    #endregion

    #region dgProductSto
    public class dgProductSto : Edl256.dgRowCrud
    {
        #region Fields
        private int _stockid;
        private int _productid;
        private int _unids;
        private int _units;
        private int _wstocon;
        private int _wstosnt;
        private int _wstorep;
        private int _wstorev;
        private int _wstoaut;
        private int _wretdev;
        private int _wretsnv;
        private int _wretdec;
        private int _wretdes;
        private int _wretfal;
        private int _wreting;
        private int _wretrdv;
        private int _wretsnt;
        private int _wstoman;
        private int _qtysres;
        private int _qtysseg;
        private int _qtysadj;
        private int _qtypman;
        private int _qtypaut;
        private int _qtydisp;
        private int _qtypord;
        private int _qtysord;
        private int _qtysmin;
        private int _qtysfal;
        #endregion

        #region Properties
        public int StockID
        {
            get { return _stockid; }
            set { _stockid = value; RaisePropertyChanged("StockID"); }
        }
        public string StockName { get; set; }
        public string DosageName { get; set; }
        public string DosageComp { get; set; }
        public string ExpDate { get; set; }
        public int ProductID
        {
            get { return _productid; }
            set { _productid = value; RaisePropertyChanged("ProductID"); }
        }
        public int Unids
        {
            get { return _unids; }
            set { _unids = value; RaisePropertyChanged("Unids"); }
        }
        public int Units
        {
            get { return _units; }
            set { _units = value; RaisePropertyChanged("Units"); }
        }
        public int QtySRes
        {
            get { return _qtysres; }
            set { _qtysres = value; RaisePropertyChanged("QtySRes"); }
        }
        public int QtySSeg
        {
            get { return _qtysseg; }
            set { _qtysseg = value; RaisePropertyChanged("QtySSeg"); }
        }
        public int WRetDec
        {
            get { return _wretdec; }
            set
            {
                _wretdec = value; RaisePropertyChanged("WRetDec");
                RaisePropertyChanged("CantRet");
            }
        }
        public int WRetDes
        {
            get { return _wretdes; }
            set
            {
                _wretdes = value; RaisePropertyChanged("WRetDes");
                RaisePropertyChanged("CantRet");
            }
        }
        public int WRetDev
        {
            get { return _wretdev; }
            set
            {
                _wretdev = value; RaisePropertyChanged("WRetDev");
                RaisePropertyChanged("CantRet");
            }
        }
        public int WRetFal
        {
            get { return _wretfal; }
            set
            {
                _wretfal = value; RaisePropertyChanged("WRetFal");
                RaisePropertyChanged("CantRet");
            }
        }
        public int WRetIng
        {
            get { return _wreting; }
            set
            {
                _wreting = value; RaisePropertyChanged("WRetIng");
                RaisePropertyChanged("CantRet");
            }
        }
        public int WRetRdv
        {
            get { return _wretrdv; }
            set
            {
                _wretrdv = value; RaisePropertyChanged("WRetRdv");
                RaisePropertyChanged("CantRet");
            }
        }
        public int WRetSnt
        {
            get { return _wretsnt; }
            set
            {
                _wretsnt = value; RaisePropertyChanged("WRetSnt");
                RaisePropertyChanged("CantRet");
            }
        }
        public int WRetSnv
        {
            get { return _wretsnv; }
            set
            {
                _wretsnv = value; RaisePropertyChanged("WRetSnv");
                RaisePropertyChanged("CantRet");
            }
        }
        public int QtySAdj
        {
            get { return _qtysadj; }
            set
            {
                _qtysadj = value; RaisePropertyChanged("QtySAdj");
                RaisePropertyChanged("CantRet");
            }
        }
        public int CantRet
        {
            get { return _wretdec + _wretdes + _wretdev + _wretfal + _wreting + _wretrdv + _wretsnt + _wretsnv + _qtysadj; }
        }
        public int QtyDisp
        {
            get { return _qtydisp; }
            set
            {
                _qtydisp = value; RaisePropertyChanged("QtyDisp");
                RaisePropertyChanged("CantDis");
                RaisePropertyChanged("CantVta");
            }
        }
        public int CantDis
        {
            get { return _qtydisp; }
        }

        public int WStoMan
        {
            get { return _wstoman; }
            set { _wstoman = value; RaisePropertyChanged("WStoMan"); }
        }
        public int WStoAut
        {
            get { return _wstoaut; }
            set { _wstoaut = value; RaisePropertyChanged("WStoAut"); }
        }
        public int WStoCon
        {
            get { return _wstocon; }
            set
            {
                _wstocon = value; RaisePropertyChanged("WStoCon");
                RaisePropertyChanged("CantPre");
                RaisePropertyChanged("CantVta");
            }
        }
        public int WStoSnt
        {
            get { return _wstosnt; }
            set
            {
                _wstosnt = value; RaisePropertyChanged("WStoSnt");
                RaisePropertyChanged("CantPre");
                RaisePropertyChanged("CantVta");
            }
        }
        public int WStoRep
        {
            get { return _wstorep; }
            set
            {
                _wstorep = value; RaisePropertyChanged("WStoRep");
                RaisePropertyChanged("CantPre");
                RaisePropertyChanged("CantVta");
            }
        }
        public int WStoRev
        {
            get { return _wstorev; }
            set
            {
                _wstorev = value; RaisePropertyChanged("WStoRev");
                RaisePropertyChanged("CantPre");
                RaisePropertyChanged("CantVta");
            }
        }
        public int CantPre
        {
            get { return _wstocon + _wstosnt + _wstorep + _wstorev; }
        }
        public int CantVta
        {
            get { return _qtydisp - _wstocon - _wstosnt - _wstorep - _wstorev; }
        }
        public int QtyPMan
        {
            get { return _qtypman; }
            set { _qtypman = value; RaisePropertyChanged("QtyPMan"); }
        }
        public int QtyPAut
        {
            get { return _qtypaut; }
            set { _qtypaut = value; RaisePropertyChanged("QtyPAut"); }
        }
        public int QtyPOrd
        {
            get { return _qtypord; }
            set { _qtypord = value; RaisePropertyChanged("QtyPOrd"); }
        }
        public int QtySOrd
        {
            get { return _qtysord; }
            set { _qtysord = value; RaisePropertyChanged("QtySOrd"); }
        }
        public int QtySMin
        {
            get { return _qtysmin; }
            set { _qtysmin = value; RaisePropertyChanged("QtySMin"); }
        }
        public int QtySFal
        {
            get { return _qtysfal; }
            set { _qtysfal = value; RaisePropertyChanged("QtySFal"); }
        }
        #endregion
    }
    #endregion

    #region dgProductCos
    public class dgProductCos : Edl256.dgRow
    {
        public int PListID { get; set; }
        public string PListName { get; set; }
        public int ProductID { get; set; }
        public int Units { get; set; }
        public decimal PriceLis { get; set; }
        public decimal Disc1 { get; set; }
        public decimal Disc2 { get; set; }
        public decimal Disc3 { get; set; }
        public decimal Disc4 { get; set; }
        public int QtyIng { get; set; }
        public int QtyPay { get; set; }
        public decimal PriceFix { get; set; }
        public decimal PricePur { get; set; }
        public decimal PriceUni { get; set; }
    }
    #endregion

    #region dgProductPre
    public class dgProductPre : Edl256.dgRow
    {
        public DateTime PPriceDate { get; set; }
        public decimal PPrice { get; set; }
        public decimal PerGra { get; set; }
        public decimal PerVar { get; set; }
    }
    #endregion

    #region cmCrudProduct
    public class cmCrudProduct : cmProduct
    {
        public Edl256.FullObservableCollection<dgProductSto> Stock = new Edl256.FullObservableCollection<dgProductSto>();
        public Edl256.FullObservableCollection<dgProductCos> Costs = new Edl256.FullObservableCollection<dgProductCos>();
        public Edl256.FullObservableCollection<dgProductPre> Price = new Edl256.FullObservableCollection<dgProductPre>();
        public Edl256.FullObservableCollection<dgProductStockDetail> StockDetail = new Edl256.FullObservableCollection<dgProductStockDetail>();
        public Edl256.FullObservableCollection<dgProductCli> PClip = new Edl256.FullObservableCollection<dgProductCli>();

        public int StockIndex = -1;

        #region ResetList
        public override void ResetList()
        {
            if (Stock != null) Stock.Clear();
            if (Costs != null) Costs.Clear();
            if (Price != null) Price.Clear();
            if (PClip != null) PClip.Clear();
        }
        #endregion

        #region SetStockDetail
        public void SetStockDetail(int Index)
        {
            foreach (dgProductStockDetail item in StockDetail)
            {
                switch (item.ColName)
                {
                    case "Units":
                        item.QtyUni = Stock[Index].Units;
                        break;
                    case "WRetDes":
                        item.QtyUni = Stock[Index].WRetDes;
                        break;
                    case "WRetDec":
                        item.QtyUni = Stock[Index].WRetDec;
                        break;
                    case "WRetDev":
                        item.QtyUni = Stock[Index].WRetDev;
                        break;
                    case "WRetRdv":
                        item.QtyUni = Stock[Index].WRetRdv;
                        break;
                    case "WRetFal":
                        item.QtyUni = Stock[Index].WRetFal;
                        break;
                    case "WRetIng":
                        item.QtyUni = Stock[Index].WRetIng;
                        break;
                    case "WRetSnt":
                        item.QtyUni = Stock[Index].WRetSnt;
                        break;
                    case "WRetSnv":
                        item.QtyUni = Stock[Index].WRetSnv;
                        break;
                    case "QtySAdj":
                        item.QtyUni = Stock[Index].QtySAdj;
                        break;
                    case "QtySSeg":
                        item.QtyUni = Stock[Index].QtySSeg;
                        break;
                    case "QtySRes":
                        item.QtyUni = Stock[Index].QtySRes;
                        break;
                    case "QtyDisp":
                        item.QtyUni = Stock[Index].QtyDisp;
                        break;
                    case "WStoCon":
                        item.QtyUni = Stock[Index].WStoCon;
                        break;
                    case "WStoSnt":
                        item.QtyUni = Stock[Index].WStoSnt;
                        break;
                    case "WStoRep":
                        item.QtyUni = Stock[Index].WStoRep;
                        break;
                    case "WStoRev":
                        item.QtyUni = Stock[Index].WStoRev;
                        break;
                    case "WStoMan":
                        item.QtyUni = Stock[Index].WStoMan;
                        break;
                    case "WStoAut":
                        item.QtyUni = Stock[Index].WStoAut;
                        break;
                }
            }
            RaisePropertyChanged("SumQtyDisp");
            RaisePropertyChanged("SumCantVta");
        }
        public int SumQtyDisp
        {
            get { return StockDetail.Where(x => x.ColName == "QtyDisp").First().QtyUni; }
        }
        public int SumCantVta
        {
            get
            {
                return StockDetail.Where(x => x.ColName == "QtyDisp").First().QtyUni -
                  StockDetail.Where(x => x.GroupID == 2 & x.TypeID == 2).Sum(x => x.QtyUni);
            }
        }
        #endregion

    }
    #endregion

    #region dgProductDetail
    public class dgProductDetail : Edl256.dgDocDetail
    {
        #region Iva
        private int _ivatasaid;
        private decimal _ivatasa;
        private string _ivatasaname;
        private int _ivatypeid;
        public int IvaTasaID
        {
            get { return _ivatasaid; }
            set { _ivatasaid = value; RaisePropertyChanged("IvaTasaID"); }
        }
        public decimal IvaTasa
        {
            get { return _ivatasa; }
            set { _ivatasa = value; RaisePropertyChanged("IvaTasa"); }
        }
        public string IvaTasaName
        {
            get { return _ivatasaname; }
            set { _ivatasaname = value; RaisePropertyChanged("IvaTasaName"); }
        }
        public int IvaTypeID
        {
            get { return _ivatypeid; }
            set { _ivatypeid = value; RaisePropertyChanged("IvaTypeID"); }
        }
        #endregion

        #region Fields
        private int _productid;
        private bool _active;
        private string _productname;
        private string _detail;
        private string _unitname;
        private int _htypeid;
        private string _troquel;
        private string _barcode;
        private string _gtin;
        private string _certificate;
        private bool _sntinf;
        private bool _serialized;
        private bool _labelled;
        private bool _discontinued;
        private int _laboratoryid;
        private string _laboratoryname;
        private int _drugid;
        private string _drugname;
        private int _expminmonth;
        private int _ctypeid;
        private int _stypeid;
        private int _units;
        private int _qtydisp;
        #endregion

        #region Validation Unique
        public virtual void UpdateProductID() { }
        public int ProductID
        {
            get { return _productid; }
            set
            {
                _productid = value;
                RaisePropertyChanged("ProductID");
                RaisePropertyChanged("UniqueID");
                UpdateProductID();
            }
        }
        public override string UniqueID
        {
            get
            {
                return ProductID.ToString();
            }
        }
        #endregion

        #region Properties
        public bool Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }

        public int HTypeID
        {
            get { return _htypeid; }
            set
            {
                _htypeid = value;
                RaisePropertyChanged("HTypeID");
                RaisePropertyChanged("SaleType");
            }
        }
        public string SaleType
        {
            get
            {
                return Edl256.Helper.GetSaleType(_htypeid);
            }
        }

        public string ProductName
        {
            get { return _productname; }
            set
            {
                _productname = value;
                RaisePropertyChanged("ProductName");
                //RaisePropertyChanged("ProdDesc");
                //RaisePropertyChanged("ProdUnit");
            }
        }
        public string Detail
        {
            get { return _detail; }
            set
            {
                _detail = value;
                RaisePropertyChanged("Detail");
                RaisePropertyChanged("ProdDesc");
            }
        }
        public string UnitName
        {
            get { return _unitname; }
            set { _unitname = value; RaisePropertyChanged("UnitName"); }
        }
        public string ProdDesc
        {
            get
            {
                return (!String.IsNullOrEmpty(_productname) ? _productname.Trim() : "") +
                    (!String.IsNullOrEmpty(_detail) ? " " + _detail : "");
            }
        }
        //public virtual string ProdUnit { get { return ""; } }
        public virtual void UpdateTroquel() { }
        public string Troquel
        {
            get { return _troquel; }
            set
            {
                _troquel = value;
                RaisePropertyChanged("Troquel");
                UpdateTroquel();
            }
        }

        public virtual void UpdateBarCode() { }
        public string BarCode
        {
            get { return _barcode; }
            set
            {
                _barcode = value;
                RaisePropertyChanged("BarCode");
                UpdateBarCode();
            }
        }
        public virtual void UpdateGtin() { }
        public string Gtin
        {
            get { return _gtin; }
            set
            {
                _gtin = value;
                RaisePropertyChanged("Gtin");
                UpdateGtin();
            }
        }
        public string Certificate
        {
            get { return _certificate; }
            set { _certificate = value; RaisePropertyChanged("Certificate"); }
        }
        public bool SNTInf
        {
            get { return _sntinf; }
            set
            {
                _sntinf = value;
                RaisePropertyChanged("SNTInf");
                RaisePropertyChanged("SNTLet");
            }
        }
        public string SNTLet
        {
            get
            {
                return _sntinf ? "T" : " ";
            }
        }

        public bool Serialized
        {
            get { return _serialized; }
            set
            {
                _serialized = value; RaisePropertyChanged("Serialized");
                RaisePropertyChanged("SerLet");
            }
        }
        public string SerLet
        {
            get
            {
                return _serialized ? "X" : " ";
            }
        }
        public bool Labelled
        {
            get { return _labelled; }
            set
            {
                _labelled = value; RaisePropertyChanged("Labelled");
                RaisePropertyChanged("LabLet");
            }
        }
        public bool Discontinued
        {
            get { return _discontinued; }
            set { _discontinued = value; RaisePropertyChanged("Discontinued"); }
        }
        public string LabLet
        {
            get
            {
                return _labelled ? "X" : " ";
            }
        }
        public int STypeID
        {
            get { return _stypeid; }
            set { _stypeid = value; RaisePropertyChanged("STypeID"); }
        }
        public int CTypeID
        {
            get { return _ctypeid; }
            set
            {
                _ctypeid = value;
                RaisePropertyChanged("CTypeID");
                RaisePropertyChanged("PscLet");
                RaisePropertyChanged("EstLet");
            }
        }
        public string PscLet
        {
            get
            {
                string RetVal = "";
                switch (_ctypeid)
                {
                    case 2:
                        RetVal = "II";
                        break;
                    case 3:
                        RetVal = "III";
                        break;
                    case 4:
                        RetVal = "IV";
                        break;
                }
                return RetVal;
            }
        }
        public string EstLet
        {
            get
            {
                string RetVal = "";
                switch (_ctypeid)
                {
                    case 5:
                        RetVal = "I";
                        break;
                    case 6:
                        RetVal = "II";
                        break;
                    case 7:
                        RetVal = "III";
                        break;
                }
                return RetVal;
            }
        }
        public int Units
        {
            get { return _units; }
            set { _units = value; RaisePropertyChanged("Units"); }
        }

        public int LaboratoryID
        {
            get { return _laboratoryid; }
            set { _laboratoryid = value; RaisePropertyChanged("LaboratoryID"); }
        }
        public string LaboratoryName
        {
            get { return _laboratoryname; }
            set { _laboratoryname = value; RaisePropertyChanged("LaboratoryName"); }
        }
        public int DrugID
        {
            get { return _drugid; }
            set { _drugid = value; RaisePropertyChanged("DrugID"); }
        }
        public string DrugName
        {
            get { return _drugname; }
            set { _drugname = value; RaisePropertyChanged("DrugName"); }
        }
        public int ExpMinMonth
        {
            get { return _expminmonth; }
            set { _expminmonth = value; RaisePropertyChanged("ExpMinMonth"); }
        }
        public int QtyDisp
        {
            get { return _qtydisp; }
            set { _qtydisp = value; RaisePropertyChanged("QtyDisp"); }
        }
        #endregion

        #region Temperatura
        private int _ctempid;
        private string _ctempname;
        private string _ctempnote;
        public int CTempID
        {
            get { return _ctempid; }
            set
            {
                _ctempid = value;
                RaisePropertyChanged("CTempID");
                RaisePropertyChanged("CTempLet");
            }
        }
        public string CTempName
        {
            get { return _ctempname; }
            set
            {
                _ctempname = value;
                RaisePropertyChanged("CTempName");
                RaisePropertyChanged("CTempLet");
            }
        }
        public string CTempLet
        {
            get
            {
                string RetVal = "";
                switch (_ctempid)
                {
                    case 1:
                        RetVal = "";
                        break;
                    case 2:
                        RetVal = "F";
                        break;
                    case 3:
                        RetVal = "C";
                        break;
                    default:
                        if (!String.IsNullOrEmpty(_ctempname))
                            RetVal = _ctempname.Substring(0, 1);
                        break;
                }
                return RetVal;
            }
        }
        public string CTempNote
        {
            get { return _ctempnote; }
            set
            {
                _ctempnote = value;
                RaisePropertyChanged("CTempNote");
            }
        }
        #endregion
    }
    #endregion

    #region dgProdStoDetail
    public class dgProdStoDetail : dgProductDetail
    {
        #region Lote
        public bool AddNewBatch;
        private int _batchid;
        private string _batch = "";
        private DateTime _vtodate;
        private string _expdate = "";
        public int BatchID
        {
            get { return _batchid; }
            set
            {
                _batchid = value;
                RaisePropertyChanged("BatchID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string Batch
        {
            get { return _batch; }
            set
            {
                _batch = value;
                RaisePropertyChanged("Batch");
                RaisePropertyChanged("BatchLength");
                RaisePropertyChanged("LabelGS1");
            }
        }
        public int BatchLength
        {
            get
            {
                int RetVal = 0;
                if (!String.IsNullOrEmpty(_batch))
                {
                    RetVal = _batch.Length;
                }
                return RetVal;
            }
        }
        public DateTime VtoDate
        {
            get { return _vtodate; }
            set
            {
                _vtodate = value;
                RaisePropertyChanged("VtoDate");
                RaisePropertyChanged("ExpDate");
            }
        }
        public string ExpDate
        {
            get
            {
                if (_vtodate != null && _vtodate.ToString("dd/MM/yy") != "01/01/01")
                {
                    _expdate = Edl256.Helper.DateToYYMM(_vtodate);
                }
                return _expdate;
            }
            set
            {
                _expdate = value;
                RaisePropertyChanged("ExpDate");
            }
        }
        #endregion

        #region Stock
        private int _stockid;
        private string _stockname;
        private int _warehid;
        private string _warehname;
        public int StockID
        {
            get { return _stockid; }
            set { _stockid = value; RaisePropertyChanged("StockID"); }
        }
        public string StockName
        {
            get { return _stockname; }
            set { _stockname = value; RaisePropertyChanged("StockName"); }
        }
        public int WarehID
        {
            get { return _warehid; }
            set { _warehid = value; RaisePropertyChanged("WarehID"); }
        }
        public string WarehName
        {
            get { return _warehname; }
            set { _warehname = value; RaisePropertyChanged("WarehName"); }
        }
        #endregion
    }
    #endregion

    #region dgProdSerDetail
    public class dgProdSerDetail : dgProdStoDetail
    {
        #region UpdateBarcode
        public override void UpdateBarCode()
        {
            RaisePropertyChanged("Label");
            RaisePropertyChanged("LabelGS1");
            RaisePropertyChanged("TraceGS1");
            RaisePropertyChanged("FlagLabel");
        }
        #endregion

        #region Serie
        private int _serialid;
        private string _tracecode;
        private string _labelcode;
        private Int64 _transnum;
        private int _serielength;
        private int _unititem;
        private int _serialpackid;
        public int SerialID
        {
            get { return _serialid; }
            set
            {
                _serialid = value;
                RaisePropertyChanged("SerialID");
                RaisePropertyChanged("Label");
                RaisePropertyChanged("LabelGS1");
                RaisePropertyChanged("TraceGS1");
                RaisePropertyChanged("FlagLabel");
                RaisePropertyChanged("UniqueID");
            }
        }
        public int SerieLength
        {
            get { return _serielength; }
            set
            {
                _serielength = value;
                RaisePropertyChanged("SerieLength");
                RaisePropertyChanged("LabelGS1");
            }
        }
        public int SerialPackID
        {
            get { return _serialpackid; }
            set { _serialpackid = value; RaisePropertyChanged("SerialPackID"); }
        }
        public int UnitItem
        {
            get { return _unititem; }
            set { _unititem = value; RaisePropertyChanged("UnitItem"); }
        }
        public string TraceCode
        {
            get { return _tracecode; }
            set
            {
                _tracecode = value;
                RaisePropertyChanged("TraceCode");
                RaisePropertyChanged("TraceGS1");
            }
        }
        public string LabelCode
        {
            get { return _labelcode; }
            set
            {
                _labelcode = value;
                RaisePropertyChanged("LabelCode");
                RaisePropertyChanged("Label");
            }
        }

        public string Label
        {
            get
            {
                string RetVal = "";
                if (PackID != 0)
                    RetVal = _labelpack;
                else
                {
                    if (SerialID != 0)
                        RetVal = _labelcode;
                    else
                        RetVal = BarCode;
                }
                return RetVal;
            }
        }

        public string TraceGS1
        {
            get
            {
                string RetVal = "";
                if (SerialID != 0)
                    RetVal = Edl256.Helper.GS1Code(_tracecode);
                else
                {
                    if (PackID != 0)
                        RetVal = Edl256.Helper.GS1Code(_labelpack);
                    else
                        RetVal = BarCode;
                }
                return RetVal;
            }
        }
        public string LabelGS1
        {
            get
            {
                string RetVal = "";
                if (SerialID != 0)
                    RetVal = Edl256.Helper.GS1Code(_labelcode, SerieLength, BatchLength);
                else
                {
                    if (PackID != 0)
                        RetVal = Edl256.Helper.GS1Code(_labelpack);
                    else
                        RetVal = BarCode;
                }
                return RetVal;
            }
        }

        public int FlagLabel
        {
            get
            {
                int RetVal = 0;
                if (PackID != 0)
                    RetVal = 3;
                else
                {
                    if (SerialID != 0)
                        RetVal = 2;
                    else
                        RetVal = BarCode != "" ? 1 : 0;
                }
                return RetVal;
            }
        }
        public Int64 TransNum
        {
            get { return _transnum; }
            set { _transnum = value; RaisePropertyChanged("TransNum"); }
        }
        public string FlagSnt
        {
            get
            {
                string retval = "";
                if (SerialID > 0 || PackID > 0)
                {
                    if (!SNTInf)
                    {
                        retval = "lightgray";
                    }
                    else
                    {
                        if (_transnum > 0) retval = "green"; else retval = "red";
                    }
                }
                return retval;
            }
        }
        #endregion

        #region Pack
        private int _packid;
        private string _labelpack;
        public int PackID
        {
            get { return _packid; }
            set
            {
                _packid = value;
                RaisePropertyChanged("PackID");
                RaisePropertyChanged("Label");
                RaisePropertyChanged("LabelGS1");
                RaisePropertyChanged("TraceGS1");
                RaisePropertyChanged("FlagLabel");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string LabelPack
        {
            get { return _labelpack; }
            set
            {
                _labelpack = value;
                RaisePropertyChanged("LabelPack");
                RaisePropertyChanged("Label");
                RaisePropertyChanged("TraceGS1");
            }
        }
        #endregion
    }
    #endregion

    #region dgProductReEnt
    public class dgProductReEnt : EdlDRO.dgProdSerDetail
    {
        private int _quantity;

        #region Properties
        public int Quantity
        {
            get { return _quantity; }
            set { _quantity = value; RaisePropertyChanged("Quantity"); }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "ProductID":
                    if (ProductID == 0)
                        ErrorMsg = "DEBE SELECCIONAR EL PRODUCTO";
                    break;
                case "BatchID":
                    if (BatchID == 0 & ProductID != 0)
                        ErrorMsg = "DEBE ESPECIFICAR EL LOTE";
                    break;
            }
            return ErrorMsg;
        }
        #endregion

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return PackID.ToString() + "*" + ProductID.ToString() + "*" +
                    BatchID.ToString() + "*" + WarehID.ToString() + "*" + SerialID.ToString() + "*" + Item.ToString();
            }
        }
        #endregion

        #region Unique
        public string Unique
        {
            get
            {
                return PackID.ToString() + "*" + ProductID.ToString() + "*" +
                    BatchID.ToString() + "*" + WarehID.ToString() + "*" + SerialID.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region dgProdDocDetail
    public class dgProdDocDetail : dgProdStoDetail
    {
        #region UpdateBarcode
        public override void UpdateBarCode()
        {
            RaisePropertyChanged("Label");
            RaisePropertyChanged("LabelGS1");
            RaisePropertyChanged("TraceGS1");
            RaisePropertyChanged("FlagLabel");
        }
        #endregion

        #region Serie
        private int _serialid;
        private string _tracecode;
        private string _labelcode;
        private Int64 _transnum;
        private int _serielength;
        private int _unititem;
        public int SerialID
        {
            get { return _serialid; }
            set
            {
                _serialid = value;
                RaisePropertyChanged("SerialID");
                RaisePropertyChanged("Label");
                RaisePropertyChanged("LabelGS1");
                RaisePropertyChanged("TraceGS1");
                RaisePropertyChanged("FlagLabel");
                RaisePropertyChanged("UniqueID");
            }
        }
        public int SerieLength
        {
            get { return _serielength; }
            set
            {
                _serielength = value;
                RaisePropertyChanged("SerieLength");
                RaisePropertyChanged("LabelGS1");
            }
        }
        public int UnitItem
        {
            get { return _unititem; }
            set { _unititem = value; RaisePropertyChanged("UnitItem"); }
        }
        public string TraceCode
        {
            get { return _tracecode; }
            set
            {
                _tracecode = value;
                RaisePropertyChanged("TraceCode");
                RaisePropertyChanged("TraceGS1");
            }
        }
        public string LabelCode
        {
            get { return _labelcode; }
            set
            {
                _labelcode = value;
                RaisePropertyChanged("LabelCode");
                RaisePropertyChanged("Label");
            }
        }

        public string Label
        {
            get
            {
                string RetVal = "";
                if (PackID != 0)
                    RetVal = _labelpack;
                else
                {
                    if (SerialID != 0)
                        RetVal = _labelcode;
                    else
                        RetVal = BarCode;
                }
                return RetVal;
            }
        }

        public string TraceGS1
        {
            get
            {
                string RetVal = "";
                if (SerialID != 0)
                    RetVal = Edl256.Helper.GS1Code(_tracecode);
                else
                {
                    if (PackID != 0)
                        RetVal = Edl256.Helper.GS1Code(_labelpack);
                    else
                        RetVal = BarCode;
                }
                return RetVal;
            }
        }
        public string LabelGS1
        {
            get
            {
                string RetVal = "";
                if (SerialID != 0)
                    RetVal = Edl256.Helper.GS1Code(_labelcode, SerieLength, BatchLength);
                else
                {
                    if (PackID != 0)
                        RetVal = Edl256.Helper.GS1Code(_labelpack);
                    else
                        RetVal = BarCode;
                }
                return RetVal;
            }
        }

        public int FlagLabel
        {
            get
            {
                int RetVal = 0;
                if (PackID != 0)
                    RetVal = 3;
                else
                {
                    if (SerialID != 0)
                        RetVal = 2;
                    else
                        RetVal = BarCode != "" ? 1 : 0;
                }
                return RetVal;
            }
        }
        public Int64 TransNum
        {
            get { return _transnum; }
            set
            {
                _transnum = value; RaisePropertyChanged("TransNum");
                RaisePropertyChanged("FlagSnt");
            }
        }
        public string FlagSnt
        {
            get
            {
                string retval = "";
                if (SerialID > 0 || PackID > 0)
                {
                    if (!SNTInf)
                    {
                        retval = "lightgray";
                    }
                    else
                    {
                        if (_transnum > 0) retval = "green"; else retval = "red";
                    }
                }
                return retval;
            }
        }
        #endregion

        #region Pack
        private int _packid;
        private string _labelpack;
        public int PackID
        {
            get { return _packid; }
            set
            {
                _packid = value;
                RaisePropertyChanged("PackID");
                RaisePropertyChanged("Label");
                RaisePropertyChanged("LabelGS1");
                RaisePropertyChanged("TraceGS1");
                RaisePropertyChanged("FlagLabel");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string LabelPack
        {
            get { return _labelpack; }
            set
            {
                _labelpack = value;
                RaisePropertyChanged("LabelPack");
                RaisePropertyChanged("Label");
                RaisePropertyChanged("TraceGS1");
            }
        }
        #endregion

        #region Precio
        public bool IsTotalPrice;
        private int _decprice = 2;
        private bool _priceunit;
        private decimal _unitprice;
        private decimal _disc1;
        private decimal _disc2;
        private decimal _unitpcost;
        private decimal _averagecost;
        public decimal UnitPrice
        {
            get { return _unitprice; }
            set
            {
                _unitprice = value;
                RaisePropertyChanged("UnitPrice");
                RaisePropertyChanged("Price");
                UpdTotPrice();
            }
        }
        public decimal Disc1
        {
            get { return _disc1; }
            set
            {
                _disc1 = value;
                RaisePropertyChanged("Disc1");
                RaisePropertyChanged("Price");
                UpdTotPrice();
            }
        }
        public decimal Disc2
        {
            get { return _disc2; }
            set
            {
                _disc2 = value;
                RaisePropertyChanged("Disc2");
                RaisePropertyChanged("Price");
                UpdTotPrice();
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
                UpdTotPrice();
            }
        }
        public bool PriceUnit
        {
            get { return _priceunit; }
            set
            {
                _priceunit = value;
                RaisePropertyChanged("PriceUnit");
                RaisePropertyChanged("FlagUnd");
            }
        }
        public string FlagUnd
        {
            get
            {
                return PriceUnit ? "lightgray" : "";
            }
        }
        public decimal Price
        {
            get
            {
                return Edl256.Helper.GetDrogPriceByDiscs(UnitPrice, Disc1, Disc2, DecPrice);
            }
        }
        public virtual void UpdTotPrice() { }
        public decimal UnitPCost
        {
            get { return _unitpcost; }
            set { _unitpcost = value; RaisePropertyChanged("UnitPCost"); }
        }
        public decimal AverageCost
        {
            get { return _averagecost; }
            set { _averagecost = value; RaisePropertyChanged("AverageCost"); }
        }
        #endregion
    }
    #endregion

    #region dgProdInfDetail
    public class dgProdInfDetail : dgProductDetail
    {
        public Edl256.FullObservableCollection<dgProductSto> ProdSto = new Edl256.FullObservableCollection<dgProductSto>();
        public Edl256.FullObservableCollection<dgProductSto> ProdExp = new Edl256.FullObservableCollection<dgProductSto>();
        public Edl256.FullObservableCollection<dgProductAlt> ProdAlt = new Edl256.FullObservableCollection<dgProductAlt>();
        public Edl256.FullObservableCollection<dgProductStt> ProdStt = new Edl256.FullObservableCollection<dgProductStt>();

        private int _entityid;
        public int EntityID
        {
            get { return _entityid; }
            set
            {
                _entityid = value;
                RaisePropertyChanged("EntityID");
            }
        }

        private decimal _perutisug;
        private decimal _perutimin;
        public decimal PerUtiSug
        {
            get { return _perutisug; }
            set { _perutisug = value; RaisePropertyChanged("PerUtiSug"); }
        }
        public decimal PerUtiMin
        {
            get { return _perutimin; }
            set { _perutimin = value; RaisePropertyChanged("PerUtiMin"); }
        }

        #region Producto
        private string _htypename;
        private string _expdate = "";
        private bool _templack;
        private bool _fragile;
        private int _dosageid;
        private string _dosagename;
        private string _dosagecomp;
        private string _dosageunit;
        private string _power;
        private int _munitid;
        private string _munitname;
        private bool _priceunq;
        private int _pdrugid;
        private string _ctypename;
        private string _stypename;
        private int _utypeid;
        private string _utypename;
        private string _note = "";
        private int _qtysres;
        private int _qtysseg;
        //private int _qtydisp;
        //private int _rownum;

        //public override string ProdUnit
        //{
        //    get
        //    {
        //        string retval = "";
        //        if (!string.IsNullOrEmpty(ProductName)) retval = ProductName.TrimEnd();
        //        if (!string.IsNullOrEmpty(_power)) retval = retval + " " + _power.TrimEnd();
        //        if (!string.IsNullOrEmpty(_munitname)) retval = retval + " " + _munitname.TrimEnd();
        //        if (!string.IsNullOrEmpty(_dosageunit)) retval = retval + " " + _dosageunit.TrimEnd();
        //        return retval;
        //    }
        //}
        public string ExpDate
        {
            get { return _expdate; }
            set { _expdate = value; RaisePropertyChanged("ExpDate"); }
        }
        public bool TempLack
        {
            get { return _templack; }
            set { _templack = value; RaisePropertyChanged("TempLack"); }
        }
        public bool Fragile
        {
            get { return _fragile; }
            set { _fragile = value; RaisePropertyChanged("Fragile"); }
        }
        public string HTypeName
        {
            get { return _htypename; }
            set { _htypename = value; RaisePropertyChanged("HTypeName"); }
        }
        public int DosageID
        {
            get { return _dosageid; }
            set { _dosageid = value; RaisePropertyChanged("DosageID"); }
        }
        public string DosageName
        {
            get { return _dosagename; }
            set { _dosagename = value; RaisePropertyChanged("DosageName"); }
        }
        public string DosageComp
        {
            get { return _dosagecomp; }
            set { _dosagecomp = value; RaisePropertyChanged("DosageComp"); }
        }
        public string DosageUnit
        {
            get { return _dosageunit; }
            set
            {
                _dosageunit = value;
                RaisePropertyChanged("DosageUnit");
                //RaisePropertyChanged("ProdUnit");
            }
        }
        public string Power
        {
            get { return _power; }
            set
            {
                _power = value;
                RaisePropertyChanged("Power");
                RaisePropertyChanged("PowerName");
                //RaisePropertyChanged("ProdUnit");
            }
        }
        public int MUnitID
        {
            get { return _munitid; }
            set { _munitid = value; RaisePropertyChanged("MUnitID"); }
        }
        public string MUnitName
        {
            get { return _munitname; }
            set
            {
                _munitname = value;
                RaisePropertyChanged("MUnitName");
                RaisePropertyChanged("PowerName");
                //RaisePropertyChanged("ProdUnit");
            }
        }
        public bool PriceUnq
        {
            get { return _priceunq; }
            set
            {
                _priceunq = value; RaisePropertyChanged("PriceUnq");
                RaisePropertyChanged("Similar");
            }
        }
        public string PowerName
        {
            get
            {
                string RetVal = "";
                if (!String.IsNullOrEmpty(_power))
                    RetVal = _power.Trim();
                if (!String.IsNullOrEmpty(_munitname))
                    RetVal = RetVal + " " + _munitname.Trim();
                return RetVal;
            }
        }
        public int PDrugID
        {
            get { return _pdrugid; }
            set
            {
                _pdrugid = value;
                RaisePropertyChanged("PDrugID");
            }
        }
        public string CTypeName
        {
            get { return _ctypename; }
            set { _ctypename = value; RaisePropertyChanged("CTypeName"); }
        }
        public string STypeName
        {
            get { return _stypename; }
            set { _stypename = value; RaisePropertyChanged("STypeName"); }
        }

        public int UTypeID
        {
            get { return _utypeid; }
            set { _utypeid = value; RaisePropertyChanged("UTypeID"); }
        }
        public string UTypeName
        {
            get { return _utypename; }
            set { _utypename = value; RaisePropertyChanged("UTypeName"); }
        }
        public string Note
        {
            get { return _note; }
            set { _note = value; RaisePropertyChanged("Note"); }
        }
        public int QtySRes
        {
            get { return _qtysres; }
            set { _qtysres = value; RaisePropertyChanged("QtySRes"); }
        }
        public int QtySSeg
        {
            get { return _qtysseg; }
            set { _qtysseg = value; RaisePropertyChanged("QtySSeg"); }
        }
        //public int QtyDisp
        //{
        //    get { return _qtydisp; }
        //    set { _qtydisp = value; RaisePropertyChanged("QtyDisp"); }
        //}


        //public int RowNum
        //{
        //    get { return _rownum; }
        //    set { _rownum = value; RaisePropertyChanged("RowNum"); }
        //}
        #endregion

        //este campo tiene el mismo valor en todos los productos
        //hospitalarios o institucionales que contienen la misma
        //droga, forma farmaceutica, potencia y medida
        //sus costos y precios deben ser iguales salvo que la 
        //excepcion priceunq indique lo contrario
        public string Similar
        {
            get
            {
                return Edl256.Helper.GetSimilar(HTypeID, PriceUnq,
                    ProductID, DrugID, DosageComp, MUnitID, Power);
            }
        }
    }
    #endregion

    #region dgProdPreDetail
    public class dgProdPreDetail : dgProdInfDetail
    {

        #region Precio
        public bool IsTotalPrice;
        private string _costtype;
        private string _pricetype;
        private bool _pricecost;
        private bool _priceunit;
        private int _decprice;
        private decimal _unitprice;
        private decimal _unidprice;
        private decimal _unixprice;
        private decimal _disc1;
        private decimal _disc2;
        private decimal _unitpcost;
        private decimal _unidpcost;
        private decimal _unixpcost;
        private decimal _putil;
        private decimal _price;
        private decimal _priceunid;
        private decimal _priceunix;
        private decimal _averagecost;
        private bool _pbase;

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
                //UpdTotUnid();
            }
        }

        public string FlagUnd
        {
            get
            {
                return PriceUnit ? "gray" : "";
            }
        }
        public decimal UnitPrice
        {
            get { return _unitprice; }
            set { _unitprice = value; RaisePropertyChanged("UnitPrice"); }
        }
        public decimal UnidPrice
        {
            get
            {
                decimal RetVal = 0;
                if (Units > 0)
                    RetVal = Math.Round(UnitPrice / Units, DecPrice);
                _unidprice = RetVal;
                return RetVal;
            }
            set
            {
                _unidprice = value;
                _unitprice = Math.Round(_unidprice * Units, DecPrice);
                RaisePropertyChanged("UnidPrice");
                RaisePropertyChanged("UnitPrice");
            }
        }

        public decimal UnixPrice
        {
            get
            {
                decimal RetVal = 0;
                if (Units > 0)
                    RetVal = PriceUnit ? Math.Round(UnitPrice / Units, DecPrice) : UnitPrice;
                _unixprice = RetVal;
                return RetVal;
            }
            set
            {
                _unixprice = value;
                _unitprice = PriceUnit ? Math.Round(_unixprice * Units, DecPrice) : _unixprice;
                _unidprice = PriceUnit ? Math.Round(_unixprice / Units, DecPrice) : _unixprice;
                RaisePropertyChanged("UnixPrice");
                RaisePropertyChanged("UnitPrice");
                RaisePropertyChanged("UnidPrice");
            }
        }
        public decimal Disc1
        {
            get { return _disc1; }
            set
            {
                _disc1 = value;
                RaisePropertyChanged("Disc1");
                RaisePropertyChanged("Price");
                RaisePropertyChanged("PriceUnid");
                RaisePropertyChanged("PriceUnix");
                _putil = UnitPCost > 0 ? (100 * Price / UnitPCost) - 100 : 0;
                RaisePropertyChanged("PUtil");
                UpdTotPrice();
            }
        }
        public decimal Disc2
        {
            get { return _disc2; }
            set
            {
                _disc2 = value;
                RaisePropertyChanged("Disc2");
                RaisePropertyChanged("Price");
                RaisePropertyChanged("PriceUnid");
                RaisePropertyChanged("PriceUnix");
                _putil = UnitPCost > 0 ? (100 * Price / UnitPCost) - 100 : 0;
                RaisePropertyChanged("PUtil");
                UpdTotPrice();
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
        public decimal UnitPCost
        {
            get { return _unitpcost; }
            set
            {
                _unitpcost = value;
                RaisePropertyChanged("UnitPCost");
                RaisePropertyChanged("Price");
                RaisePropertyChanged("PriceUnid");
                RaisePropertyChanged("UnidPCost");
                UpdTotPrice();
            }
        }
        public decimal UnidPCost
        {
            get
            {
                decimal RetVal = 0;
                if (Units > 0)
                    RetVal = Math.Round(UnitPCost / Units, DecPrice);
                _unidpcost = RetVal;
                return RetVal;
            }
            set
            {
                _unidpcost = value;
                _unitpcost = Math.Round(_unidpcost * Units, DecPrice);
                RaisePropertyChanged("UnidPCost");
                RaisePropertyChanged("UnitPCost");
            }
        }

        public decimal UnixPCost
        {
            get
            {
                decimal RetVal = 0;
                if (Units > 0)
                    RetVal = PriceUnit ? Math.Round(UnitPCost / Units, DecPrice) : UnitPCost;
                _unixpcost = RetVal;
                return RetVal;
            }
            set
            {
                _unixpcost = value;
                _unitpcost = PriceUnit ? Math.Round(_unixpcost * Units, DecPrice) : _unixpcost;
                _unidpcost = PriceUnit ? Math.Round(_unixpcost / Units, DecPrice) : _unixpcost;
                RaisePropertyChanged("UnixPCost");
                RaisePropertyChanged("UnitPCost");
                RaisePropertyChanged("UnidPCost");
            }
        }
        public decimal PUtil
        {
            get { return _putil; }
            set
            {
                _putil = value;
                RaisePropertyChanged("PUtil");
                Price = Edl256.Helper.GetDrogPriceByPUtil(UnitPCost, PUtil, DecPrice);
                PriceUnid = Units > 0 ? Math.Round(Price / Units, DecPrice) : 0;
                RaisePropertyChanged("Price");
                RaisePropertyChanged("PriceUnid");
                RaisePropertyChanged("PriceUnix");
                _disc1 = UnitPrice > 0 ? Math.Round(((100 * Price / UnitPrice) - 100) * -1, 7) : 0;
                _disc2 = 0;
                RaisePropertyChanged("Disc1");
                RaisePropertyChanged("Disc2");
                UpdTotPrice();
            }
        }
        public decimal Price
        {
            get
            {
                decimal RetVal = 0;
                if (PriceCost)
                {
                    RetVal = Edl256.Helper.GetDrogPriceByPUtil(UnitPCost, PUtil, DecPrice);
                }
                else
                {
                    RetVal = Edl256.Helper.GetDrogPriceByDiscs(UnitPrice, Disc1, Disc2, DecPrice);
                }
                return RetVal;
            }
            set
            {
                _price = value;
                _disc1 = UnitPrice > 0 ? Math.Round(((100 * _price / UnitPrice) - 100) * -1, 7) : 0;
                _disc2 = 0;
                _priceunid = Units > 0 ? Math.Round(_price / Units, DecPrice) : 0;
                _putil = UnitPCost > 0 ? (100 * _price / UnitPCost) - 100 : 0;
                RaisePropertyChanged("Price");
                RaisePropertyChanged("Disc1");
                RaisePropertyChanged("Disc2");
                RaisePropertyChanged("PriceUnid");
                RaisePropertyChanged("PUtil");
            }
        }

        public decimal PriceUnid
        {
            get
            {
                decimal RetVal = 0;
                if (PriceCost)
                {
                    RetVal = Edl256.Helper.GetDrogPriceByPUtil(UnidPCost, PUtil, DecPrice);
                }
                else
                {
                    RetVal = Edl256.Helper.GetDrogPriceByDiscs(UnidPrice, Disc1, Disc2, DecPrice);
                }
                _priceunid = RetVal;
                return RetVal;
            }
            set
            {
                _priceunid = value;
                _disc1 = UnidPrice > 0 ? ((100 * _priceunid / UnidPrice) - 100) * -1 : 0;
                _disc2 = 0;
                _price = Units > 0 ? Math.Round(_priceunid * Units, DecPrice) : 0;
                _putil = UnitPCost > 0 ? (100 * _price / UnitPCost) - 100 : 0;
                RaisePropertyChanged("Price");
                RaisePropertyChanged("Disc1");
                RaisePropertyChanged("Disc2");
                RaisePropertyChanged("PriceUnid");
                RaisePropertyChanged("PUtil");
            }
        }

        public decimal PriceUnix
        {
            get
            {
                decimal RetVal = 0;
                if (PriceCost)
                {
                    RetVal = PriceUnit ? Edl256.Helper.GetDrogPriceByPUtil(UnidPCost, PUtil, DecPrice) :
                        Edl256.Helper.GetDrogPriceByPUtil(UnitPCost, PUtil, DecPrice);
                }
                else
                {
                    RetVal = PriceUnit ? Edl256.Helper.GetDrogPriceByDiscs(UnidPrice, Disc1, Disc2, DecPrice) :
                        Edl256.Helper.GetDrogPriceByDiscs(UnitPrice, Disc1, Disc2, DecPrice);
                }
                return RetVal;
            }
            set
            {
                _priceunix = value;
                if (PriceUnit)
                {
                    _priceunid = value;
                    _disc1 = UnidPrice > 0 ? ((100 * _priceunid / UnidPrice) - 100) * -1 : 0;
                    _disc2 = 0;
                    _price = Units > 0 ? Math.Round(_priceunid * Units, DecPrice) : 0;
                    _putil = UnitPCost > 0 ? (100 * _price / UnitPCost) - 100 : 0;
                }
                else
                {
                    _price = value;
                    _disc1 = UnitPrice > 0 ? ((100 * _price / UnitPrice) - 100) * -1 : 0;
                    _disc2 = 0;
                    _priceunid = Units > 0 ? Math.Round(_price / Units, DecPrice) : 0;
                    _putil = UnitPCost > 0 ? (100 * _price / UnitPCost) - 100 : 0;
                }
                RaisePropertyChanged("Price");
                RaisePropertyChanged("Disc1");
                RaisePropertyChanged("Disc2");
                RaisePropertyChanged("PriceUnid");
                RaisePropertyChanged("PUtil");
                RaisePropertyChanged("PriceUnix");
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
        public virtual void UpdTotPrice() { }

        public void UpdTotUnid()
        {
            PUtil = EdlDRO.DrogPricesHelper.GetPUtilByPrice(UnitPCost, Price, DecPrice);
            RaisePropertyChanged("PUtil");
            RaisePropertyChanged("Units");
            RaisePropertyChanged("PriceUnit");

            RaisePropertyChanged("UnixPrice");
            RaisePropertyChanged("UnixPCost");

            RaisePropertyChanged("Price");
            RaisePropertyChanged("PriceUnid");
            RaisePropertyChanged("PriceUnix");
            RaisePropertyChanged("FlagUnd");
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

        #region RaiseProperties
        public void RaiseProperties()
        {
            RaisePropertyChanged("SaleType");
            RaisePropertyChanged("CostType");
            RaisePropertyChanged("PriceType");
            RaisePropertyChanged("UnitPrice");
            RaisePropertyChanged("Disc1");
            RaisePropertyChanged("Disc2");
            RaisePropertyChanged("Price");
        }
        #endregion
    }
    #endregion

    #region dgProductCli
    public class dgProductCli : Edl256.dgRow
    {
        #region Fields
        private int _productid;
        private int _prodcliid;
        private string _productname;
        private string _laboratoryname;
        private string _drugname;
        private int _units;
        private decimal _unitprice;
        private decimal _lastcost;
        private decimal _averagecost;
        private decimal _basecost;
        private bool _ucostcli;
        private int _itemnum;
        #endregion

        #region Properties
        public int ProductID
        {
            get { return _productid; }
            set
            {
                _productid = value;
                RaisePropertyChanged("ProductID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public int ProdCliID
        {
            get { return _prodcliid; }
            set
            {
                _prodcliid = value;
                RaisePropertyChanged("ProdCliID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return ProductID.ToString() + "*" + ProdCliID.ToString();
            }
        }
        public string ProductName
        {
            get { return _productname; }
            set { _productname = value; RaisePropertyChanged("ProductName"); }
        }
        public string LaboratoryName
        {
            get { return _laboratoryname; }
            set { _laboratoryname = value; RaisePropertyChanged("LaboratoryName"); }
        }
        public string DrugName
        {
            get { return _drugname; }
            set { _drugname = value; RaisePropertyChanged("DrugName"); }
        }
        public int Units
        {
            get { return _units; }
            set { _units = value; RaisePropertyChanged("Units"); }
        }
        public decimal UnitPrice
        {
            get { return _unitprice; }
            set { _unitprice = value; RaisePropertyChanged("UnitPrice"); }
        }
        public decimal LastCost
        {
            get { return _lastcost; }
            set { _lastcost = value; RaisePropertyChanged("LastCost"); }
        }
        public decimal AverageCost
        {
            get { return _averagecost; }
            set { _averagecost = value; RaisePropertyChanged("AverageCost"); }
        }
        public decimal BaseCost
        {
            get { return _basecost; }
            set { _basecost = value; RaisePropertyChanged("BaseCost"); }
        }
        public bool UCostCli
        {
            get { return _ucostcli; }
            set { _ucostcli = value; RaisePropertyChanged("UCostCli"); }
        }
        public int ItemNum
        {
            get { return _itemnum; }
            set { _itemnum = value; RaisePropertyChanged("ItemNum"); }
        }
        #endregion
    }
    #endregion

    #region dgProductAlt
    public class dgProductAlt : EdlDRO.dgProdPreDetail
    {

    }
    #endregion

    #region dgProductStt
    public class dgProductStt : Edl256.dgRow
    {
        #region Comprobante
        private DateTime _docdate;
        private int _entityid;
        private string _entityname;
        private string _doc;
        private string _doclet;
        private int _docpto;
        private int _docnum;
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        public int EntityID
        {
            get { return _entityid; }
            set { _entityid = value; RaisePropertyChanged("EntityID"); }
        }
        public string EntityName
        {
            get { return _entityname; }
            set { _entityname = value; RaisePropertyChanged("EntityName"); }
        }
        public string Doc
        {
            get { return _doc; }
            set
            {
                _doc = value;
                RaisePropertyChanged("Doc");
                RaisePropertyChanged("DocDesc");
            }
        }
        public string DocLet
        {
            get { return _doclet; }
            set
            {
                _doclet = value;
                RaisePropertyChanged("DocLet");
                RaisePropertyChanged("DocDesc");
            }
        }
        public int DocPto
        {
            get { return _docpto; }
            set
            {
                _docpto = value;
                RaisePropertyChanged("DocPto");
                RaisePropertyChanged("DocDesc");
            }
        }
        public int DocNum
        {
            get { return _docnum; }
            set
            {
                _docnum = value;
                RaisePropertyChanged("DocNum");
                RaisePropertyChanged("DocDesc");
            }
        }
        public string DocDesc
        {
            get
            {
                return Doc + DocLet + Edl256.Helper.StrZero(DocPto, 5) + Edl256.Helper.StrZero(DocNum, 8);
            }
        }
        #endregion

        #region Producto
        public int ProductID;
        private string _productname;
        private string _detail;
        public string ProductName
        {
            get { return _productname; }
            set
            {
                _productname = value;
                RaisePropertyChanged("ProductName");
                RaisePropertyChanged("ProdDesc");
                //RaisePropertyChanged("ProdUnit");
            }
        }
        public string Detail
        {
            get { return _detail; }
            set
            {
                _detail = value;
                RaisePropertyChanged("Detail");
                RaisePropertyChanged("ProdDesc");
            }
        }
        public string ProdDesc
        {
            get
            {
                return (!String.IsNullOrEmpty(_productname) ? _productname.Trim() : "") +
                    (!String.IsNullOrEmpty(_detail) ? " " + _detail : "");
            }
        }
        #endregion

        #region Precio
        public int Units;
        private string _costtype;
        private string _pricetype = "";
        private int _decprice;
        private decimal _unitprice;
        private decimal _disc1;
        private decimal _disc2;
        private decimal _unitpcost;
        private decimal _averagecost;
        private int _quantity;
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
        public decimal UnitPrice
        {
            get { return _unitprice; }
            set
            {
                _unitprice = value;
                RaisePropertyChanged("UnitPrice");
                RaisePropertyChanged("Price");
                RaisePropertyChanged("PriceUnid");
            }
        }
        public decimal UnidPrice
        {
            get
            {
                decimal RetVal = 0;
                if (Units > 0)
                    RetVal = Math.Round(UnitPrice / Units, DecPrice);
                return RetVal;
            }
        }
        public decimal Disc1
        {
            get { return _disc1; }
            set
            {
                _disc1 = value;
                RaisePropertyChanged("Disc1");
                RaisePropertyChanged("Price");
                RaisePropertyChanged("PriceUnid");
            }
        }
        public decimal Disc2
        {
            get { return _disc2; }
            set
            {
                _disc2 = value;
                RaisePropertyChanged("Disc2");
                RaisePropertyChanged("Price");
                RaisePropertyChanged("PriceUnid");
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
            }
        }
        public decimal UnitPCost
        {
            get { return _unitpcost; }
            set
            {
                _unitpcost = value;
                RaisePropertyChanged("UnitPCost");
                RaisePropertyChanged("Price");
                RaisePropertyChanged("PriceUnid");
                RaisePropertyChanged("UnidPCost");
            }
        }
        public decimal UnidPCost
        {
            get
            {
                decimal RetVal = 0;
                if (Units > 0)
                    RetVal = Math.Round(UnitPCost / Units, DecPrice);
                return RetVal;
            }
        }
        public decimal Price
        {
            get
            {
                return Edl256.Helper.GetDrogPriceByDiscs(UnitPrice, Disc1, Disc2, DecPrice);
            }
        }
        public decimal PriceUnid
        {
            get
            {
                return Edl256.Helper.GetDrogPriceByDiscs(UnidPrice, Disc1, Disc2, DecPrice);
            }
        }
        public decimal AverageCost
        {
            get { return _averagecost; }
            set { _averagecost = value; RaisePropertyChanged("AverageCost"); }
        }
        public int Quantity
        {
            get { return _quantity; }
            set
            {
                _quantity = value;
                RaisePropertyChanged("Quantity");
                RaisePropertyChanged("Total");
                RaisePropertyChanged("TotalUnid");
            }
        }
        public decimal Total
        {
            get
            {
                return Math.Round(Edl256.Helper.GetDrogPriceByDiscs(UnitPrice, Disc1, Disc2, DecPrice) * _quantity, 2);
            }
        }
        public decimal TotalUnid
        {
            get
            {
                return Math.Round(Edl256.Helper.GetDrogPriceByDiscs(UnidPrice, Disc1, Disc2, DecPrice) * _quantity, 2);
            }
        }
        #endregion
    }
    #endregion

    #region rfProduct
    public class rfProduct : Edl256.cmReps
    {
        public int LaboratoryID { get; set; }
        public int DrugID { get; set; }
        public int PTypeID { get; set; }
        public int CTempID { get; set; }
    }
    #endregion

    #region rpProduct
    public class rpProduct : cmProduct
    {
        private string _ptypename;
        public string PTypeName
        {
            get { return _ptypename; }
            set { _ptypename = value; RaisePropertyChanged("PTypeName"); }
        }
    }
    #endregion
}
