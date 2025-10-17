using EdlERP;
using Microsoft.Win32;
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
        private int _drugid;
        private string _power;
        private int _munitid;
        private int _dosageid;
        private int _laboratoryid;
        private int _groupid;
        private int _htypeid;
        private int _active;
        private int _enabled;
        #endregion

        #region Properties
        public int DrugID
        {
            get { return _drugid; }
            set { _drugid = value; RaisePropertyChanged("DrugID"); }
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
        public int DosageID
        {
            get { return _dosageid; }
            set { _dosageid = value; RaisePropertyChanged("DosageID"); }
        }
        public int LaboratoryID
        {
            get { return _laboratoryid; }
            set { _laboratoryid = value; RaisePropertyChanged("LaboratoryID"); }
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
        #endregion
    }
    #endregion

    #region dgDrugsCostProduct
    public class dgDrugsCostProduct : EdlDRO.dgProductDetail
    {
        #region Fields
        private bool _enabled;
        private bool _marketed;
        private bool _quotereq;
        private decimal _basecost;
        private int _prodclipid;
        private string _prodclipname;
        private int _clipunits;
        private decimal _clipcost;
        private int _clipstock;
        private int _supplierid;
        private string _suppliername;
        private int _daysdue;
        private decimal _uprice;
        private DateTime _upricedate;
        private decimal _lprice;
        private DateTime _lpricedate;
        private bool _upduprice;
        private bool _updlprice;
        private bool _updreplcost;
        private bool _updreplcosn;
        private bool _updbasecost;
        private decimal _pdisc1;
        private decimal _pdisc2;
        private decimal _pdisc3;
        private DateTime _replcostdate;
        private string _costctrlnote;
        private string _costctrluser;
        private DateTime _costctrldate;
        private int _costctrldays;
        private bool _ucostcli;
        private decimal _padjprec;
        private decimal _puticost;
        private decimal _averagecost;
        #endregion

        #region Properties
        public bool Enabled
        {
            get { return _enabled; }
            set { _enabled = value; RaisePropertyChanged("Enabled"); }
        }
        public override void UpdateProductID()
        {
            RaisePropertyChanged("UniqueID");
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
                return Math.Round(_basecost / Units, 2);
            }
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

        public int SupplierID
        {
            get { return _supplierid; }
            set { _supplierid = value; RaisePropertyChanged("SupplierID"); }
        }
        public string SupplierName
        {
            get { return _suppliername; }
            set { _suppliername = value; RaisePropertyChanged("SupplierName"); }
        }
        public int DaysDue
        {
            get { return _daysdue; }
            set { _daysdue = value; RaisePropertyChanged("DaysDue"); }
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
        public decimal AverageCost
        {
            get { return _averagecost; }
            set { _averagecost = value; RaisePropertyChanged("AverageCost"); }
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
        public DateTime CostCtrlDate
        {
            get { return _costctrldate; }
            set
            {
                _costctrldate = value; RaisePropertyChanged("CostCtrlDate");
                RaisePropertyChanged("FlagColor1");
            }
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
        private string _dosagename;
        private string _dosagecomp;
        private int _munitid;
        private string _munitname;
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
        public string DosageName
        {
            get { return _dosagename; }
            set { _dosagename = value; RaisePropertyChanged("DosageName"); }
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
        public string MUnitName
        {
            get { return _munitname; }
            set
            {
                _munitname = value;
                RaisePropertyChanged("MUnitName");
                RaisePropertyChanged("PowerName");
            }
        }
        public string Power
        {
            get { return _power; }
            set
            {
                _power = value; RaisePropertyChanged("Power");
                RaisePropertyChanged("PowerName");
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
    public class cmRegDrugsCost : rgDrugsCost
    {
        public cmRegDrugsCost()
        {
            Products.CollectionChanged += Products_CollectionChanged;
            Pliego.CollectionChanged += Pliego_CollectionChanged;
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

        #region Pliego_CollectionChanged
        private void Pliego_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (Pliego != null && Pliego.Count==1)
            {
                DrugID = Pliego[0].DrugID;
                Power = Pliego[0].Power;
                MUnitID= Pliego[0].MUnitID;
                DosageID = Pliego[0].DosageID;
            }
            else
            {
                Power = "";
                MUnitID = 0;
                DosageID = 0;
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

                }
            }
        }
        #endregion
    }
    #endregion
}