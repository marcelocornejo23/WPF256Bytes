using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Compras
{
    #region rgPricesList
    public class rgPricesList : Edl256.cmBaseINPC
    {
        #region Fields
        private int _plistid;
        private int _laboratoryid;
        private int _drugid;
        private int _ptypeid;
        private int _htypeid;
        private int _groupid;
        private bool _infnote;
        private bool _infdays;
        private bool _stockcri;
        private bool _templack;
        private bool _allowchg;
        private bool _quotereq;
        #endregion

        #region Properties
        public int PListID
        {
            get { return _plistid; }
            set { _plistid = value; RaisePropertyChanged("PListID"); }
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
        public bool QuoteReq
        {
            get { return _quotereq; }
            set { _quotereq = value; RaisePropertyChanged("QuoteReq"); }
        }
        #endregion
    }
    #endregion

    #region dgPricesListProduct
    public class dgPricesListProduct : EdlDRO.dgProductDetail
    {
        #region Fields
        private string _ptypename;
        private DateTime _pricedate;
        private decimal _pricelist;
        private decimal _disc1;
        private decimal _disc2;
        private decimal _disc3;
        private decimal _disc4;
        private decimal _replcost;
        private decimal _padjcost;
        private int _stockmin;
        private int _stockcri;
        private int _stockdis;
        //private bool _discontinued;
        private bool _templack;
        private bool _allowchg;
        private bool _quotereq;
        private string _infnote;
        private int _infdays;
        private string _infuser;
        private DateTime _infdate;
        #endregion

        #region Properties
        public string PTypeName
        {
            get { return _ptypename; }
            set { _ptypename = value; RaisePropertyChanged("PTypeName"); }
        }
        public override void UpdateProductID()
        {
            RaisePropertyChanged("UniqueID");
        }
        public DateTime PriceDate
        {
            get { return _pricedate; }
            set { _pricedate = value; RaisePropertyChanged("PriceDate"); }
        }
        public decimal PriceList
        {
            get { return _pricelist; }
            set { _pricelist = value; RaisePropertyChanged("PriceList"); }
        }
        public decimal Disc1
        {
            get { return _disc1; }
            set { _disc1 = value; RaisePropertyChanged("Disc"); }
        }
        public decimal Disc2
        {
            get { return _disc2; }
            set { _disc2 = value; RaisePropertyChanged("Disc2"); }
        }
        public decimal Disc3
        {
            get { return _disc3; }
            set { _disc3 = value; RaisePropertyChanged("Disc3"); }
        }
        public decimal Disc4
        {
            get { return _disc4; }
            set { _disc4 = value; RaisePropertyChanged("Disc4"); }
        }
        public decimal ReplCost
        {
            get { return _replcost; }
            set { _replcost = value; RaisePropertyChanged("ReplCost"); }
        }
        public decimal PAdjCost
        {
            get { return _padjcost; }
            set { _padjcost = value; RaisePropertyChanged("PAdjCost"); }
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
        //public bool Discontinued
        //{
        //    get { return _discontinued; }
        //    set { _discontinued = value; RaisePropertyChanged("Discontinued"); }
        //}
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
    public class cmRegPricesList : rgPricesList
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
                    itep.Disc1 = item.Disc1;
                    itep.Disc2 = item.Disc2;
                    itep.Disc3 = item.Disc3;
                    itep.Disc4 = item.Disc4;
                }
            }
        }
        #endregion
    }
    #endregion
}
