using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Compras
{
    #region dgPricesListProduct
    public class dgPricesListProduct : EdlDRO.dgProductDetail
    {
        #region Fields
        private bool _enabled;
        private string _ptypename;
        private decimal _discount1;
        private decimal _discount2;
        private decimal _discount3;
        private decimal _replcost;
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
        private string _infnote;
        private int _infdays;
        private string _infuser;
        private DateTime _infdate;
        private bool _lablistrel;
        private bool _clipperrel;
        private bool _clippercost;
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
        public decimal Discount3
        {
            get { return _discount3; }
            set { _discount3 = value; RaisePropertyChanged("Discount3"); }
        }
        public decimal ReplCost
        {
            get { return _replcost; }
            set { _replcost = value; RaisePropertyChanged("ReplCost"); }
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
        public decimal CostBase
        {
            get 
            {
                return ReplCost + Math.Round(ReplCost * PAdjCost / 100, 2);
            }
        }
        public decimal CostUnit
        {
            get
            {
                return Math.Round((ReplCost + Math.Round(ReplCost * PAdjCost / 100, 2)) / Units, 2);
            }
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
            set { _infdays = value; RaisePropertyChanged("InfDays"); }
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
        public bool ClipperCost
        {
            get { return _clippercost; }
            set { _clippercost = value; RaisePropertyChanged("ClipperCost"); }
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
                if (HTypeID == 1 || PriceUnq)
                    return ProductID.ToString();
                else
                    return DrugID.ToString() + "*" +
                        (string.IsNullOrEmpty(DosageComp) ? "" : DosageComp.ToString()) + "*" +
                        MUnitID.ToString() + "*" +
                        Power;
            }
        }
        #endregion
    }
    #endregion

    #region cmRegPricesList
    public class cmRegPricesList : cmPLabPricesList
    {
        public Edl256.FullObservableCollection<dgPricesListProduct> Products = new Edl256.FullObservableCollection<dgPricesListProduct>();

        #region ResetList
        public override void ResetList()
        {
            if (Products != null) Products.Clear();
        }
        #endregion

        #region SetSimilar
        public void SetSimilar(int ProductID, string Similar)
        {
            foreach (dgPricesListProduct item in Products.Where(x => x.ProductID == ProductID))
            {
                foreach (dgPricesListProduct itep in Products.Where(x => x.ProductID != ProductID & x.Similar == Similar))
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
