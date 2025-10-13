using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Compras
{
    #region rgPricesProd
    public class rgPricesProd : Edl256.cmBaseINPC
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
        private bool _infnote;
        private bool _stockcri;
        private bool _discontinued;
        private bool _templack;
        private bool _allowchg;
        private bool _allowdev;
        private bool _quotereq;
        private bool _marketed;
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
        public bool InfNote
        {
            get { return _infnote; }
            set { _infnote = value; RaisePropertyChanged("InfNote"); }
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
        public bool Marketed
        {
            get { return _marketed; }
            set { _marketed = value; RaisePropertyChanged("Marketed"); }
        }
        public bool AlfaBeta
        {
            get { return _alfabeta; }
            set { _alfabeta = value; RaisePropertyChanged("AlfaBeta"); }
        }
        #endregion
    }
    #endregion

    #region dgPricesProdProduct
    public class dgPricesProdProduct : EdlDRO.dgProductDetail
    {
        #region Fields
        private bool _enabled;
        private string _ptypename;
        private decimal _lprice;
        private decimal _pdisc1;
        private decimal _pdisc2;
        private decimal _pdisc3;
        private decimal _basecost;
        private DateTime _replcostdate;
        private string _replcostuser;
        private int _replcostupdid;
        private decimal _uprice;
        private DateTime _upricedate;
        private string _upriceuser;
        private int _upriceupdid;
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
        private bool _marketed;
        private string _infnote;
        private string _infuser;
        private DateTime _infdate;
        private bool _lablistrel;
        private bool _clipperrel;
        private bool _ucostcli;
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
        public decimal BaseCost
        {
            get { return _basecost; }
            set { _basecost = value; RaisePropertyChanged("BaseCost"); }
        }
        public decimal BaseCostUnit
        {
            get
            {
                return Math.Round(BaseCost / Units, 2);
            }
        }
        public DateTime ReplCostDate
        {
            get { return _replcostdate; }
            set { _replcostdate = value; RaisePropertyChanged("ReplCostDate"); }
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
        public decimal UPrice
        {
            get { return _uprice; }
            set { _uprice= value; RaisePropertyChanged("UPrice"); }
        }
        public DateTime UPriceDate
        {
            get { return _upricedate; }
            set { _upricedate = value; RaisePropertyChanged("UPriceDate"); }
        }
        public string UPriceUser
        {
            get { return _upriceuser; }
            set { _upriceuser = value; RaisePropertyChanged("UPriceUser"); }
        }
        public int UPriceUpdID
        {
            get { return _upriceupdid; }
            set { _upriceupdid = value; RaisePropertyChanged("UPriceUpdID"); }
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
        public bool Marketed
        {
            get { return _marketed; }
            set { _marketed = value; RaisePropertyChanged("Marketed"); }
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
        public bool LabListRel
        {
            get { return _lablistrel; }
            set { _lablistrel = value; RaisePropertyChanged("LabListRel"); }
        }
        public bool ClipperRel
        {
            get { return _clipperrel; }
            set { _clipperrel = value; RaisePropertyChanged("ClipperRel"); }
        }
        public bool UCostCli
        {
            get { return _ucostcli; }
            set { _ucostcli = value; RaisePropertyChanged("UCostCli"); }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                //if (Item != 0)
                //{
                //    if (ProductID == 0)
                //        retval = "red";
                //    else
                //    {
                //        if (LabProdID == 0)
                //        {
                //            retval = "green";
                //        }
                //    }
                //}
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

    #region cmRegPricesProd
    public class cmRegPricesProd : rgPricesProd
    {
        public cmRegPricesProd()
        {
            Products.CollectionChanged += Products_CollectionChanged;
        }

        public Edl256.FullObservableCollection<dgPricesProdProduct> Products = new Edl256.FullObservableCollection<dgPricesProdProduct>();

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
            if (Products != null) Products.Clear();
        }
        #endregion

        #region SetSimilar
        public void SetSimilar(int ProductID, string Similar)
        {
            foreach (dgPricesProdProduct item in Products.Where(x => x.ProductID == ProductID))
            {
                foreach (dgPricesProdProduct itep in Products.Where(x => x.ProductID != ProductID & x.Similar == Similar))
                {
                    itep.PAdjCost = item.PAdjCost;
                    itep.PDisc1 = item.PDisc1;
                    itep.PDisc2 = item.PDisc2;
                    itep.PDisc3 = item.PDisc3;
                }
            }
        }
        #endregion
    }
    #endregion
}
