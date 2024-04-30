using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Compras
{
    #region rgPricesCost
    public class rgPricesCost : Edl256.cmBaseINPC
    {
        #region Fields
        private int _ctempid;
        private int _laboratoryid;
        private int _drugid;
        private int _ptypeid;
        private int _htypeid;
        private int _groupid;
        private int _lablistrel;
        private int _clipperrel;
        private int _upduprice;
        private int _updreplcost;
        private int _clippercost;
        private int _inpricelist;
        private int _active;
        private int _enabled;
        private bool _costdes;
        private bool _infnote;
        private bool _infdays;
        private bool _stockcri;
        private bool _discontinued;
        private bool _templack;
        private bool _allowchg;
        private bool _allowdev;
        private bool _quotereq;
        private bool _alfabeta;
        #endregion

        #region Properties
        public int CTempID
        {
            get { return _ctempid; }
            set { _ctempid = value; RaisePropertyChanged("CTempID"); }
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
        public int LabListRel
        {
            get { return _lablistrel; }
            set { _lablistrel = value; RaisePropertyChanged("LabListRel"); }
        }
        public int ClipperRel
        {
            get { return _clipperrel; }
            set { _clipperrel = value; RaisePropertyChanged("ClipperRel"); }
        }
        public int UpdUPrice
        {
            get { return _upduprice; }
            set { _upduprice = value; RaisePropertyChanged("UpdUPrice"); }
        }
        public int UpdReplCost
        {
            get { return _updreplcost; }
            set { _updreplcost = value; RaisePropertyChanged("UpdReplCost"); }
        }
        public int ClipperCost
        {
            get { return _clippercost; }
            set { _clippercost = value; RaisePropertyChanged("ClipperCost"); }
        }
        public int InPriceList
        {
            get { return _inpricelist; }
            set { _inpricelist = value; RaisePropertyChanged("InPriceList"); }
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
        public bool CostDes
        {
            get { return _costdes; }
            set { _costdes = value; RaisePropertyChanged("CostDes"); }
        }
        public bool InfNote
        {
            get { return _infnote; }
            set { _infnote = value; RaisePropertyChanged("InfNote"); }
        }
        public bool InfDays
        {
            get { return _infdays; }
            set { _infdays = value; RaisePropertyChanged("InfDays"); }
        }
        public bool StockCri
        {
            get { return _stockcri; }
            set { _stockcri = value; RaisePropertyChanged("StockCri"); }
        }
        public bool TempLack
        {
            get { return _templack; }
            set { _templack = value; RaisePropertyChanged("TempLack"); }
        }
        public bool AllowChg
        {
            get { return _allowchg; }
            set { _allowchg = value; RaisePropertyChanged("AllowChg"); }
        }
        public bool AllowDev
        {
            get { return _allowdev; }
            set { _allowdev = value; RaisePropertyChanged("AllowDev"); }
        }
        public bool Discontinued
        {
            get { return _discontinued; }
            set { _discontinued = value; RaisePropertyChanged("Discontinued"); }
        }
        public bool QuoteReq
        {
            get { return _quotereq; }
            set { _quotereq = value; RaisePropertyChanged("QuoteReq"); }
        }
        public bool AlfaBeta
        {
            get { return _alfabeta; }
            set { _alfabeta = value; RaisePropertyChanged("AlfaBeta"); }
        }
        #endregion
    }
    #endregion

    #region dgPricesCostProduct
    public class dgPricesCostProduct : EdlDRO.dgProductDetail
    {
        #region Fields
        private bool _enabled;
        private string _ptypename;
        private bool _upduprice;
        private bool _updlprice;
        private bool _updreplcost;
        private bool _updbasecost;
        private decimal _discount1;
        private decimal _discount2;
        private decimal _discount3;
        private DateTime _replcostdate;
        private string _replcostuser;
        private int _replcostupdid;
        private decimal _uprice;
        private decimal _lprice;
        private DateTime _lpricedate;
        private decimal _padjcost;
        private decimal _padjprec;
        private decimal _puticost;
        private int _stockmin;
        private int _stockcri;
        private int _stockdis;
        private bool _inpricelist;
        private bool _templack;
        private bool _allowchg;
        private bool _allowdev;
        private bool _quotereq;
        private string _infnote;
        private int _infdays;
        private string _infuser;
        private DateTime _infdate;
        private bool _clippercost;
        private int _prodclipid;
        private string _prodclipname;
        private int _clipunits;
        private decimal _clipcost;
        private int _clipstock;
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
            set { _updreplcost = value; RaisePropertyChanged("UpdReplCost"); }
        }
        public bool UpdBaseCost
        {
            get { return _updbasecost; }
            set { _updbasecost = value; RaisePropertyChanged("UpdBaseCost"); }
        }
        public decimal Discount1
        {
            get { return _discount1; }
            set
            {
                _discount1 = value; RaisePropertyChanged("Discount1");
                RaisePropertyChanged("ReplCost");
                RaisePropertyChanged("ReplCostUnit");
            }
        }
        public decimal Discount2
        {
            get { return _discount2; }
            set
            {
                _discount2 = value; RaisePropertyChanged("Discount2");
                RaisePropertyChanged("ReplCost");
                RaisePropertyChanged("ReplCostUnit");
            }
        }
        public decimal Discount3
        {
            get { return _discount3; }
            set
            {
                _discount3 = value; RaisePropertyChanged("Discount3");
                RaisePropertyChanged("ReplCost");
                RaisePropertyChanged("ReplCostUnit");
            }
        }

        public decimal ReplCost
        {
            get
            {
                decimal RetVal;
                RetVal = LPrice;
                RetVal -= Math.Round(RetVal * Discount1 / 100, 2);
                RetVal -= Math.Round(RetVal * Discount2 / 100, 2);
                RetVal -= Math.Round(RetVal * Discount3 / 100, 2);
                return RetVal;
            }
        }
        public decimal ReplCostUnit
        {
            get
            {
                decimal RetVal;
                RetVal = LPrice;
                RetVal -= Math.Round(RetVal * Discount1 / 100, 2);
                RetVal -= Math.Round(RetVal * Discount2 / 100, 2);
                RetVal -= Math.Round(RetVal * Discount3 / 100, 2);
                RetVal = Math.Round(RetVal / Units, 2);
                return RetVal;
            }
        }
        public DateTime ReplCostDate
        {
            get { return _replcostdate; }
            set { _replcostdate = value; RaisePropertyChanged("ReplCostDate");
                RaisePropertyChanged("Flag");
            }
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
        public decimal PAdjCost
        {
            get { return _padjcost; }
            set { _padjcost = value; RaisePropertyChanged("PAdjCost"); }
        }
        public decimal PAdjPrec
        {
            get { return _padjprec; }
            set { _padjprec = value; RaisePropertyChanged("PAdjPrec"); }
        }
        public decimal PUtiCost
        {
            get { return _puticost; }
            set { _puticost = value; RaisePropertyChanged("PUtiCost"); }
        }

        public int StockMin
        {
            get { return _stockmin; }
            set { _stockmin = value; RaisePropertyChanged("StockMin"); }
        }
        public int StockCri
        {
            get { return _stockcri; }
            set { _stockcri = value; RaisePropertyChanged("StockCri"); }
        }
        public int StockDis
        {
            get { return _stockdis; }
            set { _stockdis = value; RaisePropertyChanged("StockDis"); }
        }
        public bool InPriceList
        {
            get { return _inpricelist; }
            set { _inpricelist = value; RaisePropertyChanged("InPriceList"); }
        }
        public bool TempLack
        {
            get { return _templack; }
            set { _templack = value; RaisePropertyChanged("TempLack"); }
        }
        public bool AllowChg
        {
            get { return _allowchg; }
            set { _allowchg = value; RaisePropertyChanged("AllowChg"); }
        }
        public bool AllowDev
        {
            get { return _allowdev; }
            set { _allowdev = value; RaisePropertyChanged("AllowDev"); }
        }
        public bool QuoteReq
        {
            get { return _quotereq; }
            set { _quotereq = value; RaisePropertyChanged("QuoteReq"); }
        }
        public string InfNote
        {
            get { return _infnote; }
            set { _infnote = value; RaisePropertyChanged("InfNote"); }
        }
        public int InfDays
        {
            get { return _infdays; }
            set { _infdays = value; RaisePropertyChanged("InfDays");
                RaisePropertyChanged("Flag");
            }
        }
        public string InfUser
        {
            get { return _infuser; }
            set { _infuser = value; RaisePropertyChanged("InfUser"); }
        }
        public DateTime InfDate
        {
            get { return _infdate; }
            set { _infdate = value; RaisePropertyChanged("InfDate"); }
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
        public bool ClipperCost
        {
            get { return _clippercost; }
            set { _clippercost = value; RaisePropertyChanged("ClipperCost"); }
        }
        public string Flag
        {
            get
            {
                string retval = "white";
                if (ProductID != 0)
                {
                    DateTime Hoy = DateTime.Today;
                    if (!(bool)Active || (bool)Discontinued)
                        retval = "gray";
                    else
                    {
                        if (ReplCost <= 0) retval = "red";
                        else
                        {
                            if (ReplCostDate.AddDays(InfDays) >= Hoy)
                                retval = "green";
                            else
                            {
                                if (ReplCostDate.AddDays(InfDays + InfDays) <= Hoy)
                                    retval = "red";
                                else
                                    retval = "yellow";
                            }
                        }
                    }
                }
                return retval;
            }
        }
        #endregion

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return ProductID.ToString();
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
                    ProductID, DrugID, DosageComp, MUnitID, Power);
            }
        }
        #endregion
    }
    #endregion

    #region cmRegPricesCost
    public class cmRegPricesCost : rgPricesCost
    {
        public Edl256.FullObservableCollection<dgPricesCostProduct> Products = new Edl256.FullObservableCollection<dgPricesCostProduct>();

        #region ResetList
        public override void ResetList()
        {
            if (Products != null) Products.Clear();
        }
        #endregion

        #region SetSimilar
        public void SetSimilar(int ProductID, string Similar)
        {
            foreach (dgPricesCostProduct item in Products.Where(x => x.ProductID == ProductID))
            {
                foreach (dgPricesCostProduct itep in Products.Where(x => x.ProductID != ProductID & x.Similar == Similar))
                {
                    itep.PAdjCost = item.PAdjCost;
                    itep.Discount1 = item.Discount1;
                    itep.Discount2 = item.Discount2;
                    itep.Discount3 = item.Discount3;
                }
            }
        }
        #endregion
    }
    #endregion
}
