using EdlDRO.Compras;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace EdlDRO.Ventas
{
    #region rgPricesBase
    public class rgPricesBase : Edl256.cmRegs
    {
        public bool ValidPList;
        public bool ValidBList;

        #region Fields
        private int _plisttypeid;
        private int _gplistid;
        private int _plistid;
        private int _plistid1;
        private int _plistid2;
        private int _laboratoryid;
        private int _drugid;
        private int _ptypeid;
        private int _htypeid;
        private int _groupid;
        private decimal _perutisug;
        private decimal _perutiadj;
        private decimal _perutimin;
        private decimal _perutimis;
        private decimal _desctotro;
        private decimal _perhossug;
        private decimal _perhosadj;
        private decimal _perhosmin;
        private decimal _perhosmis;
        private decimal _desctohos;
        #endregion

        #region Properties
        public int PListTypeID
        {
            get { return _plisttypeid; }
            set { _plisttypeid = value; RaisePropertyChanged("PListTypeID"); }
        }
        public int GPListID
        {
            get { return _gplistid; }
            set { _gplistid = value; RaisePropertyChanged("GPListID"); }
        }
        public int PListID
        {
            get { return _plistid; }
            set { _plistid = value; RaisePropertyChanged("PListID"); }
        }
        public int PListID1
        {
            get { return _plistid1; }
            set { _plistid1 = value; RaisePropertyChanged("PListID1"); }
        }
        public int PListID2
        {
            get { return _plistid2; }
            set { _plistid2 = value; RaisePropertyChanged("PListID2"); }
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
        public decimal PerUtiMin
        {
            get { return _perutimin; }
            set { _perutimin = value; RaisePropertyChanged("PerUtiMin"); }
        }
        public decimal PerUtiMis
        {
            get { return _perutimis; }
            set { _perutimis = value; RaisePropertyChanged("PerUtiMis"); }
        }
        public decimal PerUtiSug
        {
            get { return _perutisug; }
            set { _perutisug = value; RaisePropertyChanged("PerUtiSug"); }
        }
        public decimal PerUtiAdj
        {
            get { return _perutiadj; }
            set { _perutiadj = value; RaisePropertyChanged("PerUtiAdj"); }
        }
        public decimal DesctoTro
        {
            get { return _desctotro; }
            set { _desctotro = value; RaisePropertyChanged("DesctoTro"); }
        }
        public decimal PerHosMin
        {
            get { return _perhosmin; }
            set { _perhosmin = value; RaisePropertyChanged("PerHosMin"); }
        }
        public decimal PerHosMis
        {
            get { return _perhosmis; }
            set { _perhosmis = value; RaisePropertyChanged("PerHosMis"); }
        }
        public decimal PerHosSug
        {
            get { return _perhossug; }
            set { _perhossug = value; RaisePropertyChanged("PerHosSug"); }
        }
        public decimal PerHosAdj
        {
            get { return _perhosadj; }
            set { _perhosadj = value; RaisePropertyChanged("PerHosAdj"); }
        }
        public decimal DesctoHos
        {
            get { return _desctohos; }
            set { _desctohos = value; RaisePropertyChanged("DesctoHos"); }
        }
        #endregion
    }
    #endregion

    #region enProductPricesBase
    public class enProductPricesBase
    {
        public int Decimals = 2;

        #region Producto
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string Detail { get; set; }
        public string LaboratoryName { get; set; }
        public string DrugName { get; set; }
        public string PTypeName { get; set; }
        public int HTypeID { get; set; }
        public int DrugID { get; set; }
        public int DosageID { get; set; }
        public string DosageComp { get; set; }
        public int MUnitID { get; set; }
        public string Power { get; set; }
        public bool PriceUnq { get; set; }
        public int Units { get; set; }
        public decimal PAdjCost { get; set; }
        public decimal PAdjPrec { get; set; }
        public bool UpdBaseCost { get; set; }
        public bool Active { get; set; }
        public bool Discontinued { get; set; }
        public bool InPriceList { get; set; }
        public decimal BaseCost { get; set; }
        public DateTime ReplCostDate { get; set; }
        public string InfNote { get; set; }
        public string SaleType { get; set; }
        public DateTime CostCtrlDate { get; set; }
        public int CostCtrlDays { get; set; }
        public bool UCostCli { get; set; }
        public bool UpdReplCosN { get; set; }
        #endregion

        #region ProdClipper
        public int ProdClipID { get; set; }
        public string ProdClipName { get; set; }
        public int ClipUnits { get; set; }
        public int ClipStock { get; set; }
        #endregion

        #region Lista
        public int PListID { get; set; }
        public int DaysDue { get; set; }
        public int BasListID { get; set; }
        public int PurListID { get; set; }
        public decimal PerUtiSug { get; set; }
        public decimal PerHosSug { get; set; }
        public bool ApplyPTope { get; set; }
        public decimal UPrice { get; set; }
        public DateTime UPriceDate { get; set; }
        public decimal Disc1 { get; set; }
        public decimal Disc2 { get; set; }
        public decimal PTope { get; set; }
        public decimal LPrice { get; set; }
        public decimal PDisc1 { get; set; }
        public decimal PDisc2 { get; set; }
        public decimal PDisc3 { get; set; }
        #endregion
    }
    #endregion

    #region dgProductPricesBase
    public class dgProductPricesBase : Edl256.dgRow
    {
        #region Fields Producto
        public bool ValidList;
        public int Decimals = 2;
        private int _productid;
        private string _productname;
        private string _detail;
        private string _laboratoryname;
        private string _drugname;
        private string _ptypename;
        private decimal _basecost;
        private decimal _lprice;
        private decimal _pdisc1;
        private decimal _pdisc2;
        private decimal _pdisc3;
        private DateTime _replcostdate;
        private string _infnote;
        private bool _updbasecost;
        private bool _active;
        private bool _discontinued;
        private bool _inpricelist;
        private string _saletype;
        private DateTime _costctrldate;
        private int _costctrldays;
        private bool _ucostcli;
        private bool _updreplcosn;
        #endregion

        #region Fields Similar
        private int _htypeid;
        private int _drugid;
        private int _dosageid;
        private string _dosagecomp;
        private int _munitid;
        private string _power;
        private bool _priceunq;
        private int _units;
        #endregion

        #region Fields Listas
        private int _l1purlistid;
        private decimal _l1peruti;
        private decimal _l1padjprec;
        private decimal _l1utiprice;
        private decimal _l1uprice;
        private DateTime _l1upricedate;
        private decimal _l1disc1;
        private decimal _l1disc2;
        private decimal _l1price;
        private decimal _l1priceuni;
        private bool _l1applyptope;
        private decimal _l1ptope;
        #endregion

        #region Fields ProdClipper
        private int _prodclipid;
        private string _prodclipname;
        private int _clipunits;
        private int _clipstock;
        #endregion

        #region Properties Productos
        public int ProductID
        {
            get { return _productid; }
            set
            {
                _productid = value; RaisePropertyChanged("ProductID");
                RaisePropertyChanged("UniqueID");
                RaisePropertyChanged("Similar");
            }
        }
        public string ProductName
        {
            get { return _productname; }
            set
            {
                _productname = value;
                RaisePropertyChanged("ProductName");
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
        public string ProdDesc
        {
            get
            {
                return (!String.IsNullOrEmpty(_productname) ? _productname.Trim() : "") +
                    (!String.IsNullOrEmpty(_detail) ? " " + _detail : "");
            }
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
        public string PTypeName
        {
            get { return _ptypename; }
            set { _ptypename = value; RaisePropertyChanged("PTypeName"); }
        }
        public decimal BaseCost
        {
            get { return _basecost; }
            set { _basecost = value; RaisePropertyChanged("BaseCost");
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
        public decimal LPrice
        {
            get { return _lprice; }
            set { _lprice = value; RaisePropertyChanged("LPrice");
                RaisePropertyChanged("ReplCost");
            }
        }
        public decimal PDisc1
        {
            get { return _pdisc1; }
            set { _pdisc1 = value; RaisePropertyChanged("PDisc1");
                RaisePropertyChanged("ReplCost");
            }
        }
        public decimal PDisc2
        {
            get { return _pdisc2; }
            set { _pdisc2 = value; RaisePropertyChanged("PDisc2");
                RaisePropertyChanged("ReplCost");
            }
        }
        public decimal PDisc3
        {
            get { return _pdisc3; }
            set { _pdisc3 = value; RaisePropertyChanged("PDisc3");
                RaisePropertyChanged("ReplCost");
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
        public DateTime ReplCostDate
        {
            get { return _replcostdate; }
            set { _replcostdate = value; RaisePropertyChanged("ReplCostDate");}
        }
        public bool UpdBaseCost
        {
            get { return _updbasecost; }
            set { _updbasecost = value; RaisePropertyChanged("UpdBaseCost");
                RaisePropertyChanged("FlagColor1");
            }
        }
        public bool Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active");
                RaisePropertyChanged("FlagColor1");
            }
        }
        public bool Discontinued
        {
            get { return _discontinued; }
            set { _discontinued = value; RaisePropertyChanged("Discontinued");
                RaisePropertyChanged("FlagColor1");
            }
        }
        public bool InPriceList
        {
            get { return _inpricelist; }
            set { _inpricelist = value; RaisePropertyChanged("InPriceList"); }
        }
        public string InfNote
        {
            get { return _infnote; }
            set { _infnote = value; RaisePropertyChanged("InfNote"); }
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
        public int CostCtrlDays
        {
            get { return _costctrldays; }
            set { _costctrldays = value; RaisePropertyChanged("CostCtrlDays");
                RaisePropertyChanged("FlagColor1");
            }
        }
        #endregion

        #region Properties Similar
        public int HTypeID
        {
            get { return _htypeid; }
            set
            {
                _htypeid = value;
                RaisePropertyChanged("HTypeID");
                RaisePropertyChanged("Similar");
            }
        }
        public int DrugID
        {
            get { return _drugid; }
            set
            {
                _drugid = value; RaisePropertyChanged("DrugID");
                RaisePropertyChanged("Similar");
            }
        }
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
        //droga, forma farmaceutica, potencia y medida y costos
        //sus precios deben ser iguales salvo que la 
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
        public string SaleType
        {
            get { return _saletype; }
            set { _saletype = value; RaisePropertyChanged("SaleType"); }
        }
        public int Units
        {
            get { return _units; }
            set { _units = value; RaisePropertyChanged("Units"); }
        }
        #endregion

        #region Properties L1
        public int L1PurListID
        {
            get { return _l1purlistid; }
            set { _l1purlistid = value; RaisePropertyChanged("L1PurListID"); }
        }
        public decimal L1PerUti
        {
            get { return _l1peruti; }
            set
            {
                _l1peruti = value; RaisePropertyChanged("L1PerUti");
                RaisePropertyChanged("L1Flag");
                RaisePropertyChanged("L1LisDisc1");
                RaisePropertyChanged("L1LisPrice");
                RaisePropertyChanged("L1LisPriceUni");
            }
        }
        public decimal L1UPrice
        {
            get { return _l1uprice; }
            set { _l1uprice = value; RaisePropertyChanged("L1UPrice"); }
        }
        public DateTime L1UPriceDate
        {
            get { return _l1upricedate; }
            set { _l1upricedate = value; RaisePropertyChanged("L1UPriceDate"); }
        }
        public decimal L1PTope
        {
            get { return _l1ptope; }
            set { _l1ptope = value; RaisePropertyChanged("L1PTope"); }
        }
        public bool L1ApplyPTope
        {
            get { return _l1applyptope; }
            set { _l1applyptope = value; RaisePropertyChanged("L1ApplyPTope"); }
        }
        public decimal L1PAdjPrec
        {
            get { return _l1padjprec; }
            set { _l1padjprec = value; RaisePropertyChanged("L1PAdjPrec"); }
        }
        public decimal L1UtiPrice
        {
            get { return _l1utiprice; }
            set { _l1utiprice = value; RaisePropertyChanged("L1UtiPrice");
                RaisePropertyChanged("UtiPrice");
            }
        }
        public string UtiPrice
        {
            get
            {
                decimal utiprice = Math.Round(_l1utiprice, 2);
                return utiprice.ToString();
            }
        }
        public decimal L1Disc1
        {
            get { return _l1disc1; }
            set { _l1disc1 = value; RaisePropertyChanged("L1Disc1"); }
        }
        public decimal L1Disc2
        {
            get { return _l1disc2; }
            set { _l1disc2 = value; RaisePropertyChanged("L1Disc2"); }
        }
        public decimal L1Price
        {
            get { return _l1price; }
            set { _l1price = value; RaisePropertyChanged("L1Price"); }
        }
        public decimal L1PriceUni
        {
            get { return _l1priceuni; }
            set { _l1priceuni = value; RaisePropertyChanged("L1PriceUni"); }
        }
        public string L1Flag
        {
            get
            {
                string retval = "";
                if (L1Price > 0)
                    retval = L1Disc1 != ((L1UPrice - (BaseCost + Math.Round(BaseCost * L1PerUti / 100, Decimals))) / L1UPrice) * 100 ? "red" : "";
                return retval;
            }
        }
        public decimal L1LisDisc1
        {
            get
            {
                //F = P - (P*D/100)
                //D = ((P - F) / P) * 100
                decimal retval = 0;
                if (L1Price > 0)
                    retval = ((L1UPrice - (BaseCost + Math.Round(BaseCost * L1PerUti / 100, Decimals))) / L1UPrice) * 100;
                return retval;
            }
        }
        public decimal L1LisPrice
        {
            get
            {
                decimal retval = 0;
                retval = BaseCost + Math.Round(BaseCost * L1PerUti / 100, Decimals);
                return retval;
            }
        }
        public decimal L1LisPriceUni
        {
            get
            {
                decimal retval = 0;
                retval = Math.Round((BaseCost + Math.Round(BaseCost * L1PerUti / 100, Decimals)) / Units, Decimals);
                return retval;
            }
        }
        #endregion

        #region Properties ProdClipper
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
        public int ClipStock
        {
            get { return _clipstock; }
            set { _clipstock = value; RaisePropertyChanged("ClipStock"); }
        }
        #endregion

        #region Flag
        public string Flag
        {
            get
            {
                string MsgRent = "";
                string MsgPrec = "";
                MsgInvalid = "";
                if (BaseCost == 0)
                    MsgRent = "COSTO CERO";
                MsgInvalid = MsgRent + (String.IsNullOrEmpty(MsgRent) || String.IsNullOrEmpty(MsgPrec) ? "" : ", ") + MsgPrec;
                return string.IsNullOrEmpty(MsgInvalid) ? "" : "red";
            }
        }

        public bool UCostCli
        {
            get { return _ucostcli; }
            set
            {
                _ucostcli = value; RaisePropertyChanged("UCostCli");
                RaisePropertyChanged("FlagColor1");
                RaisePropertyChanged("FlagColor2");
            }
        }

        public bool UpdReplCosN
        {
            get { return _updreplcosn; }
            set
            {
                _updreplcosn = value; RaisePropertyChanged("UpdReplCosN");
                RaisePropertyChanged("FlagColor1");
            }
        }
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
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region cmRegPricesBase
    public class cmRegPricesBase : rgPricesBase
    {
        #region Properties
        private bool _setbaslist;
        private bool _setuticost;
        private bool _setpreunit;
        public bool SetUtiCost
        {
            get { return _setuticost; }
            set { _setuticost = value; RaisePropertyChanged("SetUtiCost"); }
        }
        public bool SetBasList
        {
            get { return _setbaslist; }
            set { _setbaslist = value; RaisePropertyChanged("SetBasList"); }
        }
        public bool SetPreUnit
        {
            get { return _setpreunit; }
            set { _setpreunit = value; RaisePropertyChanged("SetPreUnit"); }
        }
        #endregion

        public List<enProductPricesBase> Details = new List<enProductPricesBase>();
        public Edl256.FullObservableCollection<dgProductPricesBase> Products = new Edl256.FullObservableCollection<dgProductPricesBase>();
        public Edl256.FullObservableCollection<dgProductPricesBase> Producto = new Edl256.FullObservableCollection<dgProductPricesBase>();
        public Edl256.FullObservableCollection<dgProductPricesBase> Productx = new Edl256.FullObservableCollection<dgProductPricesBase>();

        public cmRegPricesBase()
        {
            Products.CollectionChanged += Products_CollectionChanged;
        }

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

        #region SetProducts
        public void SetProducts()
        {
            Products.Clear();
            Productx.Clear();
            if (Details.Count > 0)
            {
                int PurListID = Details[0].PurListID;
                int BasListID = Details[0].BasListID;
                ValidPList = true;
                ValidBList = true;
                Productx.AddRange(Details.GroupBy(x => new { x.ProductID, x.ProductName, x.Detail, x.LaboratoryName, x.DrugName, x.PTypeName, x.HTypeID })
                    .Select(y => new dgProductPricesBase
                    {
                        ProductID = y.First().ProductID,
                        ProductName = y.First().ProductName,
                        Detail = y.First().Detail,
                        LaboratoryName = y.First().LaboratoryName,
                        DrugName = y.First().DrugName,
                        PTypeName = y.First().PTypeName,
                        HTypeID = y.First().HTypeID,
                        DrugID = y.First().DrugID,
                        DosageID = y.First().DosageID,
                        DosageComp = y.First().DosageComp,
                        MUnitID = y.First().MUnitID,
                        Power = y.First().Power,
                        PriceUnq = y.First().PriceUnq,
                        Units = y.First().Units,
                        LPrice = y.First().LPrice,
                        PDisc1 = y.First().PDisc1,
                        PDisc2 = y.First().PDisc2,
                        PDisc3 = y.First().PDisc3,
                        UpdBaseCost = y.First().UpdBaseCost,
                        ReplCostDate = y.First().ReplCostDate,
                        InfNote = y.First().InfNote,
                        SaleType = y.First().SaleType,
                        BaseCost = y.First().BaseCost,
                        CostCtrlDays = y.First().CostCtrlDays,
                        CostCtrlDate = y.First().CostCtrlDate,
                        Active = y.First().Active,
                        UCostCli = y.First().UCostCli,
                        UpdReplCosN = y.First().UpdReplCosN,
                        Discontinued = y.First().Discontinued,
                        InPriceList = y.First().InPriceList,
                        ProdClipID = y.First().ProdClipID,
                        ProdClipName = y.First().ProdClipName,
                        ClipUnits = y.First().ClipUnits,
                        ClipStock = y.First().ClipStock,
                        ValidList = ValidBList
                    }
                    ).OrderBy(x => x.ProductName).ThenBy(x => x.Detail).ToList());
                foreach (enProductPricesBase item in Details.OrderBy(x => x.DaysDue))
                {
                    if (PurListID != item.PurListID) ValidPList = false;
                    if (BasListID != item.BasListID) ValidBList = false;
                    foreach (dgProductPricesBase itep in Productx.Where(x => x.ProductID == item.ProductID))
                    {
                        itep.L1PurListID = item.PurListID;
                        itep.L1UPrice = item.UPrice;
                        itep.L1PAdjPrec = item.PAdjPrec;
                        itep.L1UPriceDate = item.UPriceDate;
                        itep.L1Disc1 = item.Disc1;
                        itep.L1Disc2 = item.Disc2;
                        itep.L1PTope = item.PTope;
                        itep.L1ApplyPTope = item.ApplyPTope;
                        itep.L1Price = item.UPrice - Math.Round(item.UPrice * item.Disc1 / 100, item.Decimals) -
                          Math.Round((item.UPrice - Math.Round(item.UPrice * item.Disc1 / 100, 2)) * item.Disc2 / 100, item.Decimals);
                        itep.L1PriceUni = Math.Round(itep.L1Price / item.Units, item.Decimals);
                        itep.L1UtiPrice = itep.BaseCost > 0 ? (itep.L1Price * 100 / itep.BaseCost) - 100 : 0;
                        itep.L1PerUti = itep.HTypeID == 1 ? item.PerUtiSug : item.PerHosSug;
                    }
                }
            }
            Products.AddRange(Productx.OrderBy(x=>x.L1Disc1).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ToList());
        }
        #endregion

        #region SetDetails
        public void SetDetails()
        {
            foreach (dgProductPricesBase item in Products)
            {
                foreach (enProductPricesBase ited in Details.Where(x => x.ProductID == item.ProductID))
                {
                    ited.PAdjPrec = item.L1PAdjPrec;
                    ited.UPrice = item.L1UPrice;
                    ited.Disc1 = item.L1Disc1;
                    ited.Disc2 = item.L1Disc2;
                    ited.SaleType = item.SaleType;
                    ited.InPriceList = item.InPriceList;    
                    ited.InfNote = item.InfNote;
                }
            }
        }
        #endregion

        #region SetSimilar
        public void SetSimilar(int ProductID, string Similar)
        {
            foreach (dgProductPricesBase item in Products.Where(x => x.ProductID == ProductID))
            {
                foreach (dgProductPricesBase itep in Products.Where(x => x.ProductID != ProductID & x.Similar == Similar))
                {
                    if (itep.L1UPrice > 0)
                    {
                        itep.L1PAdjPrec = item.L1PAdjPrec;
                        itep.L1Disc1 = item.L1Disc1;
                        itep.L1Disc2 = item.L1Disc2;
                        itep.L1Price = itep.L1UPrice - Math.Round(itep.L1UPrice * itep.L1Disc1 / 100, itep.Decimals) -
                            Math.Round((itep.L1UPrice - Math.Round(itep.L1UPrice * itep.L1Disc1 / 100, 2)) * itep.L1Disc2 / 100, itep.Decimals);
                        itep.L1PriceUni = Math.Round(itep.L1Price / itep.Units, itep.Decimals);
                        itep.L1UtiPrice = itep.BaseCost > 0 ? 100 + (itep.L1Price * 100 / itep.BaseCost) : 0;
                    }
                }
            }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Details != null) Details.Clear();
            if (Products != null) Products.Clear();
        }
        #endregion
    }
    #endregion
}
