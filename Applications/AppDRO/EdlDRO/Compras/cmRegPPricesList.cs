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
        private string _labproduct;
        private string _labdetail;
        public decimal _pprice;
        private bool _upduprice;
        private decimal _uprice;
        private DateTime _upricedate;
        private string _upriceuser;
        private int _upriceupdid;
        private string _upricetype;
        private decimal _lprice;
        private DateTime _lpricedate;
        private string _replcostuser;
        private int _replcostupdid;
        private string _replcostupdtype;
        private decimal _padjcost;
        private decimal _padjprec;
        private bool _ivaexento;
        private decimal _pdisc1;
        private decimal _pdisc2;
        private decimal _pdisc3;
        private bool _updpprice;
        private bool _updreplcost;
        private bool _upddata;
        private bool _ucostcli;
        private bool _nocontrolar;
        #endregion

        #region Properties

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
        public decimal PPrice
        {
            get { return _pprice; }
            set { _pprice = value; RaisePropertyChanged("PPrice"); }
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
        public bool IvaExento
        {
            get { return _ivaexento; }
            set { _ivaexento = value; RaisePropertyChanged("IvaExento"); }
        }
        public decimal PDisc1
        {
            get { return _pdisc1; }
            set
            {
                _pdisc1 = value; RaisePropertyChanged("PDisc1");
                RaisePropertyChanged("ReplCost");
            }
        }
        public decimal PDisc2
        {
            get { return _pdisc2; }
            set
            {
                _pdisc2 = value; RaisePropertyChanged("PDisc2");
                RaisePropertyChanged("ReplCost");
            }
        }
        public decimal PDisc3
        {
            get { return _pdisc3; }
            set
            {
                _pdisc3 = value; RaisePropertyChanged("PDisc3");
                RaisePropertyChanged("ReplCost");
            }
        }
        public decimal ReplCost
        {
            get
            {
                decimal retval = 0;
                retval = LPrice - Math.Round(LPrice * PDisc1 / 100, 2);
                retval = retval - Math.Round(retval * PDisc2 / 100, 2);
                retval = retval - Math.Round(retval * PDisc3 / 100, 2);
                return retval;
            }
        }
        public bool UpdData
        {
            get { return _upddata; }
            set { _upddata = value; RaisePropertyChanged("UpdData"); }
        }
        public bool UCostCli
        {
            get { return _ucostcli; }
            set
            {
                _ucostcli = value; RaisePropertyChanged("UCostCli");
                RaisePropertyChanged("Flag");
            }
        }
        public bool NoControlar
        {
            get { return _nocontrolar; }
            set { _nocontrolar = value; RaisePropertyChanged("NoControlar");
                RaisePropertyChanged("UpdReplCost");
            }
        }
        #endregion

        #region LPrice
        private DateTime _docdate;
        private int _alfabetaid;
        public DateTime _ppricedate;
        private bool _preciopub;
        private DateTime _replcostdate;
        private decimal _lpricebase;
        private decimal _ldisc1;
        private decimal _ldisc2;
        private decimal _ldisc3;
        private decimal _lreplcost;
        private decimal _pervarprice;
        private int _dayvarprice;
        public DateTime DocDate
        {
            get { return _docdate; }
            set
            {
                _docdate = value; RaisePropertyChanged("DocDate");
                RaisePropertyChanged("UpdPPrice");
                RaisePropertyChanged("UpdReplCost");
                RaisePropertyChanged("PerPPrice");
                RaisePropertyChanged("PerReplCost");
                RaisePropertyChanged("FlagColor1");
                RaisePropertyChanged("FlagColor2");
                RaisePropertyChanged("Flag");
            }
        }
        public int AlfaBetaID
        {
            get { return _alfabetaid; }
            set
            {
                _alfabetaid = value; RaisePropertyChanged("AlfaBetaID");
                RaisePropertyChanged("UpdPPrice");
                RaisePropertyChanged("UpdReplCost");
                RaisePropertyChanged("PerPPrice");
                RaisePropertyChanged("PerReplCost");
                RaisePropertyChanged("FlagColor1");
                RaisePropertyChanged("FlagColor2");
                RaisePropertyChanged("Flag");
            }
        }
        public DateTime LPriceDate
        {
            get { return _lpricedate; }
            set { _lpricedate = value; RaisePropertyChanged("LPriceDate"); }
        }
        public decimal LPrice
        {
            get { return _lprice; }
            set
            {
                _lprice = value; RaisePropertyChanged("LPrice");
                RaisePropertyChanged("ReplCost");
            }
        }
        public DateTime PPriceDate
        {
            get { return _ppricedate; }
            set
            {
                _ppricedate = value; RaisePropertyChanged("PPriceDate");
                RaisePropertyChanged("UpdPPrice");
                RaisePropertyChanged("UpdReplCost");
                RaisePropertyChanged("PerPPrice");
                RaisePropertyChanged("PerReplCost");
                RaisePropertyChanged("FlagColor1");
                RaisePropertyChanged("FlagColor2");
                RaisePropertyChanged("Flag");
            }
        }
        public bool PrecioPub
        {
            get { return _preciopub; }
            set
            {
                _preciopub = value; RaisePropertyChanged("PrecioPub");
                RaisePropertyChanged("UpdPPrice");
                RaisePropertyChanged("UpdReplCost");
                RaisePropertyChanged("PerPPrice");
                RaisePropertyChanged("PerReplCost");
                RaisePropertyChanged("FlagColor1");
                RaisePropertyChanged("FlagColor2");
                RaisePropertyChanged("Flag");
            }
        }
        public DateTime ReplCostDate
        {
            get { return _replcostdate; }
            set
            {
                _replcostdate = value; RaisePropertyChanged("ReplCostDate");
                RaisePropertyChanged("UpdReplCost");
                RaisePropertyChanged("PerReplCost");
            }
        }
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
                RaisePropertyChanged("UpdPPrice");
                RaisePropertyChanged("UpdReplCost");
                RaisePropertyChanged("PerPPrice");
                RaisePropertyChanged("PerReplCost");
                RaisePropertyChanged("FlagColor1");
                RaisePropertyChanged("FlagColor2");
                RaisePropertyChanged("Flag");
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
                RaisePropertyChanged("UpdReplCost");
                RaisePropertyChanged("PerPPrice");
                RaisePropertyChanged("PerReplCost");
                RaisePropertyChanged("FlagColor1");
                RaisePropertyChanged("FlagColor2");
                RaisePropertyChanged("Flag");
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
                RaisePropertyChanged("UpdReplCost");
                RaisePropertyChanged("PerPPrice");
                RaisePropertyChanged("PerReplCost");
                RaisePropertyChanged("FlagColor1");
                RaisePropertyChanged("FlagColor2");
                RaisePropertyChanged("Flag");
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
                RaisePropertyChanged("UpdReplCost");
                RaisePropertyChanged("PerPPrice");
                RaisePropertyChanged("PerReplCost");
                RaisePropertyChanged("FlagColor1");
                RaisePropertyChanged("FlagColor2");
                RaisePropertyChanged("Flag");
            }
        }

        public decimal PerVarPrice
        {
            get { return _pervarprice; }
            set
            {
                _pervarprice = value; RaisePropertyChanged("PerVarPrice");
                RaisePropertyChanged("UpdPPrice");
                RaisePropertyChanged("UpdReplCost");
                RaisePropertyChanged("FlagColor1");
                RaisePropertyChanged("FlagColor2");
                RaisePropertyChanged("FlagColor1");
                RaisePropertyChanged("FlagColor2");
                RaisePropertyChanged("Flag");
            }
        }

        public int DayVarPrice
        {
            get { return _dayvarprice; }
            set
            {
                _dayvarprice = value; RaisePropertyChanged("DayVarPrice");
                RaisePropertyChanged("UpdPPrice");
                RaisePropertyChanged("UpdReplCost");
                RaisePropertyChanged("FlagColor1");
                RaisePropertyChanged("FlagColor2");
                RaisePropertyChanged("Flag");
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
            set
            {
                decimal retval = 0;
                retval = LPriceBase - Math.Round(LPriceBase * LDisc1 / 100, 2);
                retval = retval - Math.Round(retval * LDisc2 / 100, 2);
                retval = retval - Math.Round(retval * LDisc3 / 100, 2);
                _lreplcost = retval;
                RaisePropertyChanged("LReplCost");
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
                if (Units > 0)
                    retval = Math.Round(retval / Units, 2);
                return retval;
            }
        }

        public decimal PerPPrice
        {
            get
            {
                decimal retval = 0;
                if (AlfaBetaID > 0 & PrecioPub & DocDate > PPriceDate & PPrice > 0)
                {
                    retval = (LPriceBase * 100 / PPrice) - 100;
                }
                return retval;
            }
        }

        public bool UpdPPrice
        {
            get
            {
                bool retval = false;
                if (AlfaBetaID > 0 & PrecioPub & DocDate > PPriceDate)
                {
                    decimal PerVar = PPrice == 0 ? 0 : (LPriceBase * 100 / PPrice) - 100;
                    PerVar = PerVar < 0 ? PerVar * -1 : PerVar;
                    retval = PerVar > PerVarPrice ? false : true;
                    if (!retval & DocDate > PPriceDate.AddDays(DayVarPrice))
                        retval = true;
                }
                return retval;
            }
            set
            {
                bool retval = false;
                if (AlfaBetaID > 0 & PrecioPub & DocDate > PPriceDate)
                {
                    decimal PerVar = PPrice == 0 ? 0 : (LPriceBase * 100 / PPrice) - 100;
                    PerVar = PerVar < 0 ? PerVar * -1 : PerVar;
                    retval = PerVar > PerVarPrice ? false : true;
                    if (!retval & DocDate > PPriceDate.AddDays(DayVarPrice))
                        retval = true;
                }
                _updpprice = retval;
                RaisePropertyChanged("UpdPPrice");
            }
        }

        public decimal PerReplCost
        {
            get
            {
                decimal retval = 0;
                if ((AlfaBetaID > 0 & PrecioPub & DocDate > PPriceDate) || (DocDate > ReplCostDate) & ReplCost > 0)
                {
                    retval = (LReplCost * 100 / ReplCost) - 100;
                }
                return retval;
            }
        }
        public bool UpdReplCost
        {
            get
            {
                bool retval = false;
                if (NoControlar)
                    retval = true;
                else
                {
                    if (AlfaBetaID > 0 & PrecioPub & DocDate < PPriceDate)
                    { }
                    else
                    {
                        if (DocDate > ReplCostDate)
                        {
                            decimal PerVar = ReplCost == 0 ? 0 : (LReplCost * 100 / ReplCost) - 100;
                            PerVar = PerVar < 0 ? PerVar * -1 : PerVar;
                            retval = PerVar > PerVarPrice ? false : true;
                            if (!retval & DocDate > ReplCostDate.AddDays(DayVarPrice))
                                retval = true;
                        }
                    }
                }
                return retval;
            }
            set
            {
                bool retval = false;
                if (NoControlar)
                    retval = true;
                else
                {
                    if (AlfaBetaID > 0 & PrecioPub & DocDate < PPriceDate)
                    { }
                    else
                    {
                        if (DocDate > ReplCostDate)
                        {
                            decimal PerVar = ReplCost == 0 ? 0 : (LReplCost * 100 / ReplCost) - 100;
                            PerVar = PerVar < 0 ? PerVar * -1 : PerVar;
                            retval = PerVar > PerVarPrice ? false : true;
                            if (!retval & DocDate > ReplCostDate.AddDays(DayVarPrice))
                                retval = true;
                        }
                    }
                }
                _updreplcost = retval;
                RaisePropertyChanged("UpdReplCost");
            }
        }
        #endregion

        #region Flag
        public string FlagColor1
        {
            get
            {
                if (ProductID == 57009 || ProductID == 52599)
                {
                    int toto = 1;
                }
                bool retval = false;
                if (AlfaBetaID > 0 & PrecioPub & DocDate > PPriceDate)
                {
                    decimal PerVar = PPrice == 0 ? 0 : (LPriceBase * 100 / PPrice) - 100;
                    PerVar = PerVar < 0 ? PerVar * -1 : PerVar;
                    retval = PerVar > PerVarPrice ? false : true;
                    if (!retval & DocDate >= PPriceDate.AddDays(DayVarPrice))
                        retval = true;
                }
                return retval ? "green" : "";
            }
        }
        public string FlagColor2
        {
            get
            {
                if (ProductID == 57009 || ProductID == 52599)
                {
                    int toto = 1;
                }
                bool retval = false;
                if (AlfaBetaID > 0 & PrecioPub & DocDate < PPriceDate)
                { }
                else
                {
                    if (DocDate > ReplCostDate)
                    {
                        decimal PerVar = ReplCost == 0 ? 0 : (LReplCost * 100 / ReplCost) - 100;
                        PerVar = PerVar < 0 ? PerVar * -1 : PerVar;
                        retval = PerVar > PerVarPrice ? false : true;
                        if (!retval & DocDate >= ReplCostDate.AddDays(DayVarPrice))
                            retval = true;
                    }
                }
                return retval ? "green" : "";
            }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                decimal PerVar = 0;
                if (AlfaBetaID > 0 & PrecioPub & DocDate < PPriceDate)
                {
                    retval = "red";
                }
                else
                {
                    if (AlfaBetaID > 0 & PrecioPub & DocDate > PPriceDate)
                    {
                        PerVar = PPrice == 0 ? 0 : (LPriceBase * 100 / PPrice) - 100;
                        PerVar = PerVar < 0 ? PerVar * -1 : PerVar;
                        retval = PerVar > PerVarPrice ? "red" : "";
                        if (retval == "red" & DocDate > PPriceDate.AddDays(DayVarPrice))
                            retval = "yellow";
                    }
                    if (string.IsNullOrEmpty(retval))
                    {
                        if (LReplCost > 0 && ((AlfaBetaID > 0 & PrecioPub & DocDate > PPriceDate) || (DocDate > ReplCostDate)))
                        {
                            PerVar = ReplCost == 0 ? 0 : (ReplCost * 100 / LReplCost) - 100;
                            PerVar = PerVar < 0 ? PerVar * -1 : PerVar;
                            retval = PerVar > PerVarPrice ? "red" : "";
                            if (retval == "red" & DocDate > ReplCostDate.AddDays(DayVarPrice))
                                retval = "yellow";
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
        private bool _preciouni;
        private decimal _pervarprice;
        private int _dayvarprice;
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
            set
            {
                _pricedrosi = value; RaisePropertyChanged("PriceDroSI");
                RaisePropertyChanged("PrecioPub");
            }
        }
        public bool PriceDroCI
        {
            get { return _pricedroci; }
            set
            {
                _pricedroci = value; RaisePropertyChanged("PriceDroCI");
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
        [Edl256.Help(HelpText = "NotQuery")]
        public bool PrecioUni
        {
            get { return PriceUniSI || PriceUniCI ? true : false; }
            set { _preciouni = value; RaisePropertyChanged("PrecioUni"); }
        }
        public decimal PerVarPrice
        {
            get { return _pervarprice; }
            set { _pervarprice = value; RaisePropertyChanged("PerVarPrice"); }
        }
        public int DayVarPrice
        {
            get { return _dayvarprice; }
            set { _dayvarprice = value; RaisePropertyChanged("DayVarPrice"); }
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
