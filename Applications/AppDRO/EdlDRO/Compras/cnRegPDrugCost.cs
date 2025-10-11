using EdlERP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Runtime.Remoting;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Compras
{
    #region rgDrugsCost
    public class rgDrugsCost : Edl256.cmBaseINPC
    {
        #region Fields
        private int _ctempid;
        private int _productid;
        private int _laboratoryid;
        private int _drugid;
        private int _ptypeid;
        private int _htypeid;
        private int _groupid;
        private int _costdesc;
        private int _active;
        private int _enabled;
        private int _ucostcli;
        private int _relerpcli;
        private int _upduprice;
        private int _updlprice;
        private int _updbasecost;
        private int _updreplcost;
        private int _updreplcosn;
        private int _clipstock;
        private int _inpricelist;
        private decimal _discdrog;
        #endregion

        #region Properties
        public int CTempID
        {
            get { return _ctempid; }
            set { _ctempid = value; RaisePropertyChanged("CTempID"); }
        }
        public int ProductID
        {
            get { return _productid; }
            set { _productid = value; RaisePropertyChanged("ProductID"); }
        }
        public int LaboratoryID
        {
            get { return _laboratoryid; }
            set { _laboratoryid = value; RaisePropertyChanged("LaboratoryID"); }
        }
        public int DrugID
        {
            get { return _drugid; }
            set { _drugid = value; RaisePropertyChanged("DrugID"); }
        }
        public int PTypeID
        {
            get { return _ptypeid; }
            set { _ptypeid = value; RaisePropertyChanged("PTypeID"); }
        }
        public int HTypeID
        {
            get { return _htypeid; }
            set { _htypeid = value; RaisePropertyChanged("HTypeID"); }
        }
        public int GroupID
        {
            get { return _groupid; }
            set { _groupid = value; RaisePropertyChanged("GroupID"); }
        }
        public int CostDesc
        {
            get { return _costdesc; }
            set { _costdesc = value; RaisePropertyChanged("CostDesc"); }
        }
        public int Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public int Enabled
        {
            get { return _enabled; }
            set { _enabled = value; RaisePropertyChanged("Enabled"); }
        }
        public int UCostCli
        {
            get { return _ucostcli; }
            set { _ucostcli = value; RaisePropertyChanged("UCostCli"); }
        }
        public int RelErpCli
        {
            get { return _relerpcli; }
            set { _relerpcli = value; RaisePropertyChanged("RelErpCli"); }
        }
        public int UpdUPrice
        {
            get { return _upduprice; }
            set { _upduprice = value; RaisePropertyChanged("UpdUPrice"); }
        }
        public int UpdLPrice
        {
            get { return _updlprice; }
            set { _updlprice = value; RaisePropertyChanged("UpdLPrice"); }
        }
        public int UpdBaseCost
        {
            get { return _updbasecost; }
            set { _updbasecost = value; RaisePropertyChanged("UpdBaseCost"); }
        }
        public int UpdReplCost
        {
            get { return _updreplcost; }
            set { _updreplcost = value; RaisePropertyChanged("UpdReplCost"); }
        }
        public int UpdReplCosN
        {
            get { return _updreplcosn; }
            set { _updreplcosn = value; RaisePropertyChanged("UpdReplCosN"); }
        }
        public int InPriceList
        {
            get { return _inpricelist; }
            set { _inpricelist = value; RaisePropertyChanged("InPriceList"); }
        }
        public int ClipStock
        {
            get { return _clipstock; }
            set { _clipstock = value; RaisePropertyChanged("ClipStock"); }
        }
        public decimal DiscDrog
        {
            get { return _discdrog; }
            set { _discdrog = value; RaisePropertyChanged("DiscDrog"); }
        }
        #endregion
    }
    #endregion

    #region dgDrugsCostProduct
    public class dgDrugsCostProduct : EdlDRO.dgProductDetail
    {
        #region Fields
        private bool _enabled;
        private string _ptypename;
        private bool _upduprice;
        private bool _updlprice;
        private bool _updreplcost;
        private bool _updreplcosn;
        private bool _updbasecost;
        private decimal _pdisc1;
        private decimal _pdisc2;
        private decimal _pdisc3;
        private DateTime _replcostdate;
        private DateTime _replcostdateprev;
        private string _replcostuser;
        private decimal _replcostedit;
        private int _replcostupdid;
        private decimal _uprice;
        private decimal _lprice;
        private decimal _basecostprev;
        private decimal _basecost;
        private decimal _averagecost;
        private DateTime _lpricedate;
        private DateTime _lpricedateprev;
        private string _costctrlnote;
        private int _costctrldays;
        private string _costctrluser;
        private DateTime _costctrldate;
        private string _costctrluserprev;
        private DateTime _costctrldateprev;
        private bool _ucostcli;
        private bool _ucostcliprev;
        private decimal _padjprec;
        private decimal _padjprecprev;
        private decimal _puticost;
        private decimal _puticostprev;
        private int _prodclipid;
        private string _prodclipname;
        private int _clipunits;
        private decimal _clipcost;
        private int _clipstock;
        private bool _updatecost;
        private bool _controlled;
        private bool _inpricelist;
        #endregion

        #region Properties
        public bool Enabled
        {
            get { return _enabled; }
            set { _enabled = value; RaisePropertyChanged("Enabled"); }
        }
        public string PTypeName
        {
            get { return _ptypename; }
            set { _ptypename = value; RaisePropertyChanged("PTypeName"); }
        }
        public override void UpdateProductID()
        {
            RaisePropertyChanged("UniqueID");
        }
        public decimal UPrice
        {
            get { return _uprice; }
            set { _uprice = value; RaisePropertyChanged("UPrice"); }
        }
        public decimal LPrice
        {
            get { return _lprice; }
            set
            {
                _lprice = value; RaisePropertyChanged("LPrice");
                RaisePropertyChanged("ReplCost");
                RaisePropertyChanged("ReplCostUnit");
            }
        }
        public DateTime LPriceDate
        {
            get { return _lpricedate; }
            set { _lpricedate = value; RaisePropertyChanged("LPriceDate"); }
        }
        public DateTime LPriceDatePrev
        {
            get { return _lpricedateprev; }
            set { _lpricedateprev = value; RaisePropertyChanged("LPriceDatePrev"); }
        }
        public bool UpdLPrice
        {
            get { return _updlprice; }
            set { _updlprice = value; RaisePropertyChanged("UpdLPrice"); }
        }
        public bool UpdUPrice
        {
            get { return _upduprice; }
            set { _upduprice = value; RaisePropertyChanged("UpdUPrice"); }
        }
        public bool UpdReplCost
        {
            get { return _updreplcost; }
            set
            {
                _updreplcost = value; RaisePropertyChanged("UpdReplCost");
                RaisePropertyChanged("FlagColor1");
                RaisePropertyChanged("FlagColor3");
            }
        }
        public bool UpdReplCosN
        {
            get { return _updreplcosn; }
            set
            {
                _updreplcosn = value; RaisePropertyChanged("UpdReplCosN");
                RaisePropertyChanged("FlagColor1");
                RaisePropertyChanged("FlagColor3");
            }
        }
        public bool UpdBaseCost
        {
            get { return _updbasecost; }
            set
            {
                _updbasecost = value; RaisePropertyChanged("UpdBaseCost");
                RaisePropertyChanged("FlagColor2");
            }
        }
        public decimal PDisc1
        {
            get { return _pdisc1; }
            set
            {
                _pdisc1 = value; RaisePropertyChanged("PDisc1");
                RaisePropertyChanged("ReplCost");
                RaisePropertyChanged("ReplCostUnit");
            }
        }
        public decimal PDisc2
        {
            get { return _pdisc2; }
            set
            {
                _pdisc2 = value; RaisePropertyChanged("PDisc2");
                RaisePropertyChanged("ReplCost");
                RaisePropertyChanged("ReplCostUnit");
            }
        }
        public decimal PDisc3
        {
            get { return _pdisc3; }
            set
            {
                _pdisc3 = value; RaisePropertyChanged("PDisc3");
                RaisePropertyChanged("ReplCost");
                RaisePropertyChanged("ReplCostUnit");
            }
        }

        public decimal ReplCostEdit
        {
            get { return _replcostedit; }
            set
            {
                _replcostedit = value; RaisePropertyChanged("ReplCostEdit");
                if (_replcostedit != ReplCost & _replcostedit != 0)
                {
                    PDisc2 = 0;
                    PDisc3 = 0;
                    if (PDisc1 != DiscDrog)
                        PDisc1 = Math.Round(100 - (100 * _replcostedit / LPrice), 7);
                    else
                    {
                        PDisc2 = Math.Round(100 - ((10000 * _replcostedit) / (LPrice * (100 - PDisc1))), 7);
                    }
                }
            }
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
                RetVal = Math.Round(RetVal / Units, 2);
                return RetVal;
            }
        }
        public DateTime ReplCostDate
        {
            get { return _replcostdate; }
            set { _replcostdate = value; RaisePropertyChanged("ReplCostDate"); }
        }
        public DateTime ReplCostDatePrev
        {
            get { return _replcostdateprev; }
            set { _replcostdateprev = value; RaisePropertyChanged("ReplCostDatePrev"); }
        }
        public string ReplCostUser
        {
            get { return _replcostuser; }
            set { _replcostuser = value; RaisePropertyChanged("ReplCostUser"); }
        }
        public int ReplCostUpdID
        {
            get { return _replcostupdid; }
            set { _replcostupdid = value; RaisePropertyChanged("ReplCostUpdID"); }
        }

        public decimal AverageCost
        {
            get { return _averagecost; }
            set { _averagecost = value; RaisePropertyChanged("AverageCost"); }
        }
        public decimal BaseCostPrev
        {
            get { return _basecostprev; }
            set { _basecostprev = value; RaisePropertyChanged("BaseCostPrev"); }
        }
        public decimal BaseCost
        {
            get { return _basecost; }
            set
            {
                _basecost = value; RaisePropertyChanged("BaseCost");
                RaisePropertyChanged("BaseCostUnit");
                RaisePropertyChanged("Similar");
                RaisePropertyChanged("FlagColor2");
            }
        }
        public decimal BaseCostUnit
        {
            get
            {
                return Math.Round(BaseCost / Units, 2);
            }
        }
        public string CostCtrlNote
        {
            get { return _costctrlnote; }
            set { _costctrlnote = value; RaisePropertyChanged("CostCtrlNote"); }
        }
        public int CostCtrlDays
        {
            get { return _costctrldays; }
            set
            {
                _costctrldays = value; RaisePropertyChanged("CostCtrlDays");
                RaisePropertyChanged("FlagColor1");
            }
        }
        public string CostCtrlUser
        {
            get { return _costctrluser; }
            set { _costctrluser = value; RaisePropertyChanged("CostCtrlUser"); }
        }
        public string CostCtrlUserPrev
        {
            get { return _costctrluserprev; }
            set { _costctrluserprev = value; RaisePropertyChanged("CostCtrlUserPrev"); }
        }
        public DateTime CostCtrlDate
        {
            get { return _costctrldate; }
            set
            {
                _costctrldate = value; RaisePropertyChanged("CostCtrlDate");
                RaisePropertyChanged("FlagColor1");
            }
        }
        public DateTime CostCtrlDatePrev
        {
            get { return _costctrldateprev; }
            set { _costctrldateprev = value; RaisePropertyChanged("CostCtrlDatePrev"); }
        }
        public decimal PAdjPrec
        {
            get { return _padjprec; }
            set { _padjprec = value; RaisePropertyChanged("PAdjPrec"); }
        }
        public decimal PAdjPrecPrev
        {
            get { return _padjprecprev; }
            set { _padjprecprev = value; RaisePropertyChanged("PAdjPrecPrev"); }
        }
        public decimal PUtiCost
        {
            get { return _puticost; }
            set { _puticost = value; RaisePropertyChanged("PUtiCost"); }
        }
        public decimal PUtiCostPrev
        {
            get { return _puticostprev; }
            set { _puticostprev = value; RaisePropertyChanged("PUtiCostPrev"); }
        }
        public int ProdClipID
        {
            get { return _prodclipid; }
            set { _prodclipid = value; RaisePropertyChanged("ProdClipID"); }
        }
        public string ProdClipName
        {
            get { return _prodclipname; }
            set { _prodclipname = value; RaisePropertyChanged("ProdClipName"); }
        }
        public int ClipUnits
        {
            get { return _clipunits; }
            set { _clipunits = value; RaisePropertyChanged("ClipUnits"); }
        }
        public decimal ClipCost
        {
            get { return _clipcost; }
            set { _clipcost = value; RaisePropertyChanged("ClipCost"); }
        }
        public int ClipStock
        {
            get { return _clipstock; }
            set { _clipstock = value; RaisePropertyChanged("ClipStock"); }
        }
        public bool UCostCli
        {
            get { return _ucostcli; }
            set
            {
                _ucostcli = value; RaisePropertyChanged("UCostCli");
                RaisePropertyChanged("FlagColor1");
                RaisePropertyChanged("FlagColor3");
            }
        }
        public bool UCostCliPrev
        {
            get { return _ucostcliprev; }
            set { _ucostcliprev = value; RaisePropertyChanged("UCostCliPrev"); }
        }
        public bool UpdateCost
        {
            get { return _updatecost; }
            set { _updatecost = value; RaisePropertyChanged("UpdateCost"); }
        }
        public bool Controlled
        {
            get { return _controlled; }
            set { _controlled = value; RaisePropertyChanged("Controlled"); }
        }
        public bool InPriceList
        {
            get { return _inpricelist; }
            set { _inpricelist = value; RaisePropertyChanged("InPriceList"); }
        }
        #endregion

        #region Flag
        public string FlagColor1
        {
            get
            {
                return EdlDRO.DrogPricesHelper.GetBaseCostColor(ProductID, Active, UpdReplCosN,
                        UCostCli, BaseCost, CostCtrlDate, CostCtrlDays, UpdBaseCost);
            }
        }
        public string FlagColor2
        {
            get
            {
                return !_updbasecost ? "gray" : (Math.Round(BaseCost, 0) != Math.Round(ReplCost, 0) & UCostCli ? "yellow" : "");
            }
        }
        public string FlagColor3
        {
            get
            {
                return UCostCli ? "green" : "";
            }
        }
        #endregion

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return ProductID.ToString() + "_" + ProdClipID.ToString();
            }
        }
        #endregion

        #region Fields Similar
        private int _dosageid;
        private string _dosagecomp;
        private int _munitid;
        private string _power;
        private bool _priceunq;
        #endregion

        #region Properties Similar
        public int DosageID
        {
            get { return _dosageid; }
            set
            {
                _dosageid = value; RaisePropertyChanged("DosageID");
                RaisePropertyChanged("Similar");
            }
        }
        public string DosageComp
        {
            get { return _dosagecomp; }
            set
            {
                _dosagecomp = value; RaisePropertyChanged("DosageComp");
                RaisePropertyChanged("Similar");
            }
        }
        public int MUnitID
        {
            get { return _munitid; }
            set
            {
                _munitid = value; RaisePropertyChanged("MUnitID");
                RaisePropertyChanged("Similar");
            }
        }
        public string Power
        {
            get { return _power; }
            set
            {
                _power = value; RaisePropertyChanged("Power");
                RaisePropertyChanged("Similar");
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
                    ProductID, DrugID, DosageComp, MUnitID, Power,
                    BaseCost);
            }
        }
        #endregion

        public decimal DiscDrog;
    }
    #endregion

    #region dgDrugsCostPliego
    public class dgDrugsCostPliego : Edl256.dgRow
    {
        #region Fields
        private int _drugid;
        private string _drugname;
        private string _power;
        private string _powername;
        private int _dosageid;
        private string _dosagename;
        private string _dosagecomp;
        private int _munitid;
        private string _munitname;
        #endregion

        #region Properties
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
        public string Power
        {
            get { return _power; }
            set { _power = value; RaisePropertyChanged("Power"); }
        }
        public string PowerName
        {
            get { return _powername; }
            set { _powername = value; RaisePropertyChanged("PowerName"); }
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
        #endregion
    }
    #endregion

    #region cmRegDrugsCost
    public class cmRegDrugsCost : rgPricesCost
    {
        public cmRegDrugsCost()
        {
            Products.CollectionChanged += Products_CollectionChanged;
            Pliego.Add(new dgDrugsCostPliego());
        }

        public Edl256.FullObservableCollection<dgDrugsCostPliego> Pliego = new Edl256.FullObservableCollection<dgDrugsCostPliego>();
        public Edl256.FullObservableCollection<dgDrugsCostProduct> Products = new Edl256.FullObservableCollection<dgDrugsCostProduct>();

        #region Products_CollectionChanged
        private void Products_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQtyReg");
        }
        public int SumQtyReg
        {
            get
            {
                return Products.Count();
            }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Pliego != null) Pliego.Clear();
            Pliego.Add(new dgDrugsCostPliego());
            if (Products != null) Products.Clear();
        }
        #endregion

        #region SetSimilar
        public void SetSimilar(int ProductID, string Similar)
        {
            foreach (dgDrugsCostProduct item in Products.Where(x => x.ProductID == ProductID))
            {
                foreach (dgDrugsCostProduct itep in Products.Where(x => x.ProductID != ProductID & x.Similar == Similar))
                {
                    itep.PDisc1 = item.PDisc1;
                    itep.PDisc2 = item.PDisc2;
                    itep.PDisc3 = item.PDisc3;
                }
            }
        }
        #endregion

        #region UpdateCost
        public void UpdateCost(EdlDRO.Compras.dgDrugsCostProduct item, string UserLog)
        {
            if (item.UpdateCost & item.Active)
            {
                if (item.UpdBaseCost)
                {
                    item.BaseCost = item.ReplCost;
                }
                item.UCostCli = true;
                item.Controlled = true;
                item.CostCtrlUser = UserLog;
                item.CostCtrlDate = DateTime.Now;
                if (item.LPriceDate == DateTime.ParseExact("20010101", "yyyyMMdd", null))
                {
                    item.LPriceDate = item.CostCtrlDate;
                }
                if (item.ReplCostDate == DateTime.ParseExact("20010101", "yyyyMMdd", null))
                {
                    item.ReplCostDate = item.LPriceDate;
                }
                if (item.UpdUPrice)
                {
                    item.PAdjPrec = item.BaseCost > 0 ? (100 * item.UPrice / item.BaseCost) - 100 : 0;
                }
            }
            else
            {
                item.BaseCost = item.BaseCostPrev;
                item.UCostCli = item.UCostCliPrev;
                item.CostCtrlUser = item.CostCtrlUserPrev;
                item.CostCtrlDate = item.CostCtrlDatePrev;
                item.LPriceDate = item.LPriceDatePrev;
                item.ReplCostDate = item.ReplCostDatePrev;
                item.PAdjPrec = item.PAdjPrecPrev;
                item.PUtiCost = item.PUtiCostPrev;
            }
            item.UpdReplCost = item.UCostCli;
            item.ReplCostEdit = item.ReplCost;
            foreach (dgDrugsCostProduct itep in Products.Where(x => x.ProductID == item.ProductID))
            {
                if (item.ProductID == itep.ProductID & item.ProdClipID != itep.ProdClipID)
                {
                    itep.Active = item.Active;
                    itep.Enabled = item.Enabled;
                    itep.UpdateCost = item.UpdateCost;
                    itep.UpdLPrice = item.UpdLPrice;
                    itep.UpdUPrice = item.UpdUPrice;
                    itep.InPriceList = item.InPriceList;
                    itep.PDisc1 = item.PDisc1;
                    itep.PDisc2 = item.PDisc2;
                    itep.PDisc3 = item.PDisc3;
                    itep.BaseCost = item.BaseCost;
                    itep.UCostCli = item.UCostCli;
                    itep.CostCtrlUser = item.CostCtrlUser;
                    itep.CostCtrlDate = item.CostCtrlDate;
                    itep.LPriceDate = item.LPriceDate;
                    itep.LPrice = item.LPrice;
                    itep.ReplCostEdit = item.ReplCostEdit;
                    itep.ReplCostDate = item.ReplCostDate;
                    itep.PAdjPrec = item.PAdjPrec;
                }
            }
        }
        #endregion
    }
    #endregion
}