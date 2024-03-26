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
        private DateTime _docdate;
        private string _labproduct;
        private string _labdetail;
        public decimal _pricebase;
        private int _alfabetaid;
        public decimal _pprice;
        public DateTime _ppricedate;
        private bool _upduprice;
        private decimal _uprice;
        private DateTime _upricedate;
        private string _upriceuser;
        private int _upriceupdid;
        private string _upricetype;
        private decimal _replcost;
        private DateTime _replcostdate;
        private string _replcostuser;
        private int _replcostupdid;
        private string _replcostupdtype;
        private decimal _padjcost;
        private decimal _padjprec;
        private bool _preciopub;
        private bool _ivaexento;
        private decimal _discount1;
        private decimal _discount2;
        private decimal _discount3;
        #endregion

        #region Properties
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        public string LabProduct
        {
            get { return _labproduct; }
            set { _labproduct = value; RaisePropertyChanged("LabProduct"); }
        }
        public string LabDetail
        {
            get { return _labdetail; }
            set { _labdetail = value; RaisePropertyChanged("LabDetail"); }
        }
        public int AlfaBetaID
        {
            get { return _alfabetaid; }
            set { _alfabetaid = value; RaisePropertyChanged("AlfaBetaID"); }
        }
        public decimal PPrice
        {
            get { return _pprice; }
            set { _pprice = value; RaisePropertyChanged("PPrice"); }
        }
        public DateTime PPriceDate
        {
            get { return _ppricedate; }
            set { _ppricedate = value; RaisePropertyChanged("PPriceDate"); }
        }
        public bool UpdUPrice
        {
            get { return _upduprice; }
            set { _upduprice = value; RaisePropertyChanged("UpdUPrice"); }
        }
        public decimal UPrice
        {
            get { return _uprice; }
            set { _uprice = value; RaisePropertyChanged("UPrice"); }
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
        public string UPriceType
        {
            get { return _upricetype; }
            set { _upricetype = value; RaisePropertyChanged("UPriceType"); }
        }
        public int UPriceUpdID
        {
            get { return _upriceupdid; }
            set { _upriceupdid = value; RaisePropertyChanged("UPriceUpdID"); }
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
        public string ReplCostUpdType
        {
            get { return _replcostupdtype; }
            set { _replcostupdtype = value; RaisePropertyChanged("ReplCostUpdType"); }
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
        public bool PrecioPub
        {
            get { return _preciopub; }
            set { _preciopub = value; RaisePropertyChanged("PrecioPub"); }
        }
        public bool IvaExento
        {
            get { return _ivaexento; }
            set { _ivaexento = value; RaisePropertyChanged("IvaExento"); }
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
        #endregion

        #region LPrice
        private decimal _lpricebase;
        private decimal _ldisc1;
        private decimal _ldisc2;
        private decimal _ldisc3;
        public decimal LPriceBase
        {
            get { return _lpricebase; }
            set
            {
                _lpricebase = value; RaisePropertyChanged("LPriceBase");
                RaisePropertyChanged("LPPrice");
                RaisePropertyChanged("LPriceUpd");
                RaisePropertyChanged("LReplCost");
                RaisePropertyChanged("LReplCostUnit");
                RaisePropertyChanged("LReplCostUpd");
                RaisePropertyChanged("LUPrice");
                RaisePropertyChanged("LUPriceUnit");
                RaisePropertyChanged("LUPriceUpd");
            }
        }
        public decimal LDisc1
        {
            get { return _ldisc1; }
            set
            {
                _ldisc1 = value; RaisePropertyChanged("LDisc1");
                RaisePropertyChanged("LPPrice");
                RaisePropertyChanged("LPriceUpd");
                RaisePropertyChanged("LReplCost");
                RaisePropertyChanged("LReplCostUnit");
                RaisePropertyChanged("LReplCostUpd");
                RaisePropertyChanged("LUPrice");
                RaisePropertyChanged("LUPriceUnit");
                RaisePropertyChanged("LUPriceUpd");
            }
        }
        public decimal LDisc2
        {
            get { return _ldisc2; }
            set
            {
                _ldisc2 = value; RaisePropertyChanged("LDisc2");
                RaisePropertyChanged("LPPrice");
                RaisePropertyChanged("LPriceUpd");
                RaisePropertyChanged("LReplCost");
                RaisePropertyChanged("LReplCostUnit");
                RaisePropertyChanged("LReplCostUpd");
                RaisePropertyChanged("LUPrice");
                RaisePropertyChanged("LUPriceUnit");
                RaisePropertyChanged("LUPriceUpd");
            }
        }
        public decimal LDisc3
        {
            get { return _ldisc3; }
            set
            {
                _ldisc3 = value; RaisePropertyChanged("LDisc3");
                RaisePropertyChanged("LPPrice");
                RaisePropertyChanged("LPriceUpd");
                RaisePropertyChanged("LReplCost");
                RaisePropertyChanged("LReplCostUnit");
                RaisePropertyChanged("LReplCostUpd");
                RaisePropertyChanged("LUPrice");
                RaisePropertyChanged("LUPriceUnit");
                RaisePropertyChanged("LUPriceUpd");
            }
        }

        public decimal LReplCost
        {
            get
            {
                decimal retval = 0;
                retval = LPriceBase - Math.Round(LPriceBase * LDisc1 / 100, 2);
                retval = retval - Math.Round(retval * LDisc2 / 100, 2);
                retval = retval - Math.Round(retval * LDisc3 / 100, 2);
                return retval;
            }
        }
        public decimal LReplCostUnit
        {
            get
            {
                decimal retval = 0;
                retval = LPriceBase - Math.Round(LPriceBase * LDisc1 / 100, 2);
                retval = retval - Math.Round(retval * LDisc2 / 100, 2);
                retval = retval - Math.Round(retval * LDisc3 / 100, 2);
                retval = Math.Round(retval / Units, 2);
                return retval;
            }
        }
        #endregion

        #region Flag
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
    }
    #endregion

    #region cmRLabPricesList
    public class cmRLabPricesList : cmPLabPricesList
    {
        #region Fields
        private bool _pricepubsi;
        private bool _pricepubci;
        private bool _pricedrosi;
        private bool _pricedroci;
        private bool _pricepursi;
        private bool _pricepurci;
        private bool _priceunisi;
        private bool _priceunici;
        private bool _priceunlsi;
        private bool _priceunlci;
        private bool _ldisc1;
        private bool _ldisc2;
        private bool _ldisc3;
        private bool _preciopub;
        #endregion

        #region Properties
        public bool PricePubSI
        {
            get { return _pricepubsi; }
            set { _pricepubsi = value; RaisePropertyChanged("PricePubSI"); }
        }
        public bool PricePubCI
        {
            get { return _pricepubci; }
            set { _pricepubci = value; RaisePropertyChanged("PricePubCI"); }
        }
        public bool PriceDroSI
        {
            get { return _pricedrosi; }
            set { _pricedrosi = value; RaisePropertyChanged("PriceDroSI");
                RaisePropertyChanged("PrecioPub");
            }
        }
        public bool PriceDroCI
        {
            get { return _pricedroci; }
            set { _pricedroci = value; RaisePropertyChanged("PriceDroCI");
                RaisePropertyChanged("PrecioPub");
            }
        }
        public bool PricePurSI
        {
            get { return _pricepursi; }
            set { _pricepursi = value; RaisePropertyChanged("PricePurSI"); }
        }
        public bool PricePurCI
        {
            get { return _pricepurci; }
            set { _pricepurci = value; RaisePropertyChanged("PricePurCI"); }
        }
        public bool PriceUniSI
        {
            get { return _priceunisi; }
            set { _priceunisi = value; RaisePropertyChanged("PriceUniSI"); }
        }
        public bool PriceUniCI
        {
            get { return _priceunici; }
            set { _priceunici = value; RaisePropertyChanged("PriceUniCI"); }
        }
        public bool PriceUnlSI
        {
            get { return _priceunlsi; }
            set { _priceunlsi = value; RaisePropertyChanged("PriceUnlSI"); }
        }
        public bool PriceUnlCI
        {
            get { return _priceunlci; }
            set { _priceunlci = value; RaisePropertyChanged("PriceUnlCI"); }
        }
        public bool LDisc1
        {
            get { return _ldisc1; }
            set { _ldisc1 = value; RaisePropertyChanged("LDisc1"); }
        }
        public bool LDisc2
        {
            get { return _ldisc2; }
            set { _ldisc2 = value; RaisePropertyChanged("LDisc2"); }
        }
        public bool LDisc3
        {
            get { return _ldisc3; }
            set { _ldisc3 = value; RaisePropertyChanged("LDisc3"); }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public bool PrecioPub
        {
            get { return PricePubSI || PricePubCI ? true : false; }
            set { _preciopub = value; RaisePropertyChanged("PrecioPub"); }
        }
        #endregion
    }
    #endregion

    #region cmRegPricesList
    public class cmRegPricesList : cmRLabPricesList
    {
        public Edl256.FullObservableCollection<dgPricesListProduct> Products = new Edl256.FullObservableCollection<dgPricesListProduct>();

        #region ResetList
        public override void ResetList()
        {
            if (Products != null) Products.Clear();
        }
        #endregion
    }
    #endregion
}
