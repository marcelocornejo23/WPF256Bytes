using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace EdlDRO.Ventas
{
    #region rgPricesBids
    public class rgPricesBids : Edl256.cmRegs
    {
        public bool ValidPList;
        public bool ValidBList;

        #region Fields
        private int _plisttypeid;
        private int _gplistid;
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
        #endregion
    }
    #endregion

    #region enProductPricesBids
    public class enProductPricesBids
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
        public bool UpdUPrice { get; set; }
        public bool UpdReplCost { get; set; }
        public DateTime InfDate { get; set; }
        public string InfNote { get; set; }
        #endregion

        #region Lista
        public int PListID { get; set; }
        public int DaysDue { get; set; }
        public int BasListID { get; set; }
        public int PurListID { get; set; }
        public decimal PerUtiSug { get; set; }
        public decimal PerUtiAdj { get; set; }
        public bool ApplyPTope { get; set; }
        public decimal Cost { get; set; }
        public decimal UPrice { get; set; }
        public DateTime UPriceDate { get; set; }
        public decimal Disc1 { get; set; }
        public decimal Disc2 { get; set; }
        public decimal PTope { get; set; }
        public decimal PDisc1 { get; set; }
        public decimal PDisc2 { get; set; }
        #endregion
    }
    #endregion

    #region dgProductPricesBids
    public class dgProductPricesBids : Edl256.dgRow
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
        private decimal _pdisc1;
        private decimal _pdisc2;
        private DateTime _infdate;
        private bool _upduprice;
        private string _infnote;
        private bool _updreplcost;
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
        private decimal _l1cost;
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

        private int _l2purlistid;
        private int _l2productid;
        private decimal _l2peruti;
        private decimal _l2cost;
        private decimal _l2padjprec;
        private decimal _l2utiprice;
        private decimal _l2uprice;
        private DateTime _l2upricedate;
        private decimal _l2disc1;
        private decimal _l2disc2;
        private decimal _l2price;
        private decimal _l2priceuni;
        private bool _l2applyptope;
        private decimal _l2ptope;

        private int _l3purlistid;
        private int _l3productid;
        private decimal _l3peruti;
        private decimal _l3cost;
        private decimal _l3padjprec;
        private decimal _l3utiprice;
        private decimal _l3uprice;
        private DateTime _l3upricedate;
        private decimal _l3disc1;
        private decimal _l3disc2;
        private decimal _l3price;
        private decimal _l3priceuni;
        private bool _l3applyptope;
        private decimal _l3ptope;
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
        public decimal PDisc1
        {
            get { return _pdisc1; }
            set { _pdisc1 = value; RaisePropertyChanged("PDisc1"); }
        }
        public decimal PDisc2
        {
            get { return _pdisc2; }
            set { _pdisc2 = value; RaisePropertyChanged("PDisc2"); }
        }
        public DateTime InfDate
        {
            get { return _infdate; }
            set { _infdate = value; RaisePropertyChanged("InfDate"); }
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
        public string InfNote
        {
            get { return _infnote; }
            set { _infnote = value; RaisePropertyChanged("InfNote"); }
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
                RaisePropertyChanged("SaleType");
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
        public string SaleType
        {
            get
            {
                string RetVal = "";
                switch (_htypeid)
                {
                    case 1:
                        RetVal = "E";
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
        public decimal L1Cost
        {
            get { return _l1cost; }
            set { _l1cost = value; RaisePropertyChanged("L1Cost"); }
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
            set
            {
                _l1utiprice = value; RaisePropertyChanged("L1UtiPrice");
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
                    retval = L1Disc1 != ((L1UPrice - (L1Cost + Math.Round(L1Cost * L1PerUti / 100, Decimals))) / L1UPrice) * 100 ? "red" : "";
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
                    retval = ((L1UPrice - (L1Cost + Math.Round(L1Cost * L1PerUti / 100, Decimals))) / L1UPrice) * 100;
                return retval;
            }
        }
        public decimal L1LisPrice
        {
            get
            {
                decimal retval = 0;
                retval = L1Cost + Math.Round(L1Cost * L1PerUti / 100, Decimals);
                return retval;
            }
        }
        public decimal L1LisPriceUni
        {
            get
            {
                decimal retval = 0;
                retval = Math.Round((L1Cost + Math.Round(L1Cost * L1PerUti / 100, Decimals)) / Units, Decimals);
                return retval;
            }
        }
        #endregion

        #region Properties L2
        public int L2PurListID
        {
            get { return _l2purlistid; }
            set { _l2purlistid = value; RaisePropertyChanged("L2PurListID"); }
        }
        public int L2ProductID
        {
            get { return _l2productid; }
            set { _l2productid = value; RaisePropertyChanged("L2ProductID"); }
        }
        public decimal L2PerUti
        {
            get { return _l2peruti; }
            set
            {
                _l2peruti = value; RaisePropertyChanged("L2PerUti");
                RaisePropertyChanged("L2Flag");
                RaisePropertyChanged("L2LisDisc1");
                RaisePropertyChanged("L2LisPrice");
                RaisePropertyChanged("L2LisPriceUni");
            }
        }
        public decimal L2Cost
        {
            get { return _l2cost; }
            set { _l2cost = value; RaisePropertyChanged("L2Cost"); }
        }
        public decimal L2UPrice
        {
            get { return _l2uprice; }
            set { _l2uprice = value; RaisePropertyChanged("L2UPrice"); }
        }
        public DateTime L2UPriceDate
        {
            get { return _l2upricedate; }
            set { _l2upricedate = value; RaisePropertyChanged("L2UPriceDate"); }
        }
        public decimal L2PTope
        {
            get { return _l2ptope; }
            set { _l2ptope = value; RaisePropertyChanged("L2PTope"); }
        }
        public bool L2ApplyPTope
        {
            get { return _l2applyptope; }
            set { _l2applyptope = value; RaisePropertyChanged("L2ApplyPTope"); }
        }
        public decimal L2PAdjPrec
        {
            get { return _l2padjprec; }
            set { _l2padjprec = value; RaisePropertyChanged("L2PAdjPrec"); }
        }
        public decimal L2UtiPrice
        {
            get { return _l2utiprice; }
            set { _l2utiprice = value; RaisePropertyChanged("L2UtiPrice"); }
        }
        public decimal L2Disc1
        {
            get { return _l2disc1; }
            set { _l2disc1 = value; RaisePropertyChanged("L2Disc1"); }
        }
        public decimal L2Disc2
        {
            get { return _l2disc2; }
            set { _l2disc2 = value; RaisePropertyChanged("L2Disc2"); }
        }
        public decimal L2Price
        {
            get { return _l2price; }
            set { _l2price = value; RaisePropertyChanged("L2Price"); }
        }
        public decimal L2PriceUni
        {
            get { return _l2priceuni; }
            set { _l2priceuni = value; RaisePropertyChanged("L2PriceUni"); }
        }
        public bool L2IsInvalid
        {
            get
            {
                return ValidList && L2ProductID > 0 && L2Price < L1Price ? true : false;
            }
        }
        public string L2Flag
        {
            get
            {
                string retval = "";
                if (L2Price > 0)
                    retval = L2Disc1 != ((L2UPrice - (L2Cost + Math.Round(L2Cost * L2PerUti / 100, Decimals))) / L2UPrice) * 100 ? "red" : "";
                return retval;
            }
        }
        public decimal L2LisDisc1
        {
            get
            {
                decimal retval = 0;
                if (L2Price > 0)
                    retval = ((L2UPrice - (L2Cost + Math.Round(L2Cost * L2PerUti / 100, Decimals))) / L2UPrice) * 100;
                return retval;
            }
        }
        public decimal L2LisPrice
        {
            get
            {
                decimal retval = 0;
                retval = L2Cost + Math.Round(L2Cost * L2PerUti / 100, Decimals);
                return retval;
            }
        }
        public decimal L2LisPriceUni
        {
            get
            {
                decimal retval = 0;
                retval = Math.Round((L2Cost + Math.Round(L2Cost * L2PerUti / 100, Decimals)) / Units, Decimals);
                return retval;
            }
        }
        #endregion

        #region Properties L3
        public int L3PurListID
        {
            get { return _l3purlistid; }
            set { _l3purlistid = value; RaisePropertyChanged("L3PurListID"); }
        }
        public int L3ProductID
        {
            get { return _l3productid; }
            set { _l3productid = value; RaisePropertyChanged("L3ProductID"); }
        }
        public decimal L3PerUti
        {
            get { return _l3peruti; }
            set
            {
                _l3peruti = value; RaisePropertyChanged("L3PerUti");
                RaisePropertyChanged("L3Flag");
                RaisePropertyChanged("L3LisDisc1");
                RaisePropertyChanged("L3LisPrice");
                RaisePropertyChanged("L3LisPriceUni");
            }
        }
        public decimal L3Cost
        {
            get { return _l3cost; }
            set { _l3cost = value; RaisePropertyChanged("L3Cost"); }
        }
        public decimal L3UPrice
        {
            get { return _l3uprice; }
            set { _l3uprice = value; RaisePropertyChanged("L3UPrice"); }
        }
        public DateTime L3UPriceDate
        {
            get { return _l3upricedate; }
            set { _l3upricedate = value; RaisePropertyChanged("L3UPriceDate"); }
        }
        public decimal L3PTope
        {
            get { return _l3ptope; }
            set { _l3ptope = value; RaisePropertyChanged("L3PTope"); }
        }
        public bool L3ApplyPTope
        {
            get { return _l3applyptope; }
            set { _l3applyptope = value; RaisePropertyChanged("L3ApplyPTope"); }
        }
        public decimal L3PAdjPrec
        {
            get { return _l3padjprec; }
            set { _l3padjprec = value; RaisePropertyChanged("L3PAdjPrec"); }
        }
        public decimal L3UtiPrice
        {
            get { return _l3utiprice; }
            set { _l3utiprice = value; RaisePropertyChanged("L3UtiPrice"); }
        }
        public decimal L3Disc1
        {
            get { return _l3disc1; }
            set { _l3disc1 = value; RaisePropertyChanged("L3Disc1"); }
        }
        public decimal L3Disc2
        {
            get { return _l3disc2; }
            set { _l3disc2 = value; RaisePropertyChanged("L3Disc2"); }
        }
        public decimal L3Price
        {
            get { return _l3price; }
            set { _l3price = value; RaisePropertyChanged("L3Price"); }
        }
        public decimal L3PriceUni
        {
            get { return _l3priceuni; }
            set { _l3priceuni = value; RaisePropertyChanged("L3PriceUni"); }
        }
        public bool L3IsInvalid
        {
            get
            {
                return ValidList && L3ProductID > 0 && (L3Price < L1Price || L3Price < L2Price) ? true : false;
            }
        }
        public string L3Flag
        {
            get
            {
                string retval = "";
                if (L3Price > 0)
                    retval = L3Disc1 != ((L3UPrice - (L3Cost + Math.Round(L3Cost * L3PerUti / 100, Decimals))) / L3UPrice) * 100 ? "red" : "";
                return retval;
            }
        }
        public decimal L3LisDisc1
        {
            get
            {
                decimal retval = 0;
                if (L3Price > 0)
                    retval = ((L3UPrice - (L3Cost + Math.Round(L3Cost * L3PerUti / 100, Decimals))) / L3UPrice) * 100;
                return retval;
            }
        }
        public decimal L3LisPrice
        {
            get
            {
                decimal retval = 0;
                retval = L3Cost + Math.Round(L3Cost * L3PerUti / 100, Decimals);
                return retval;
            }
        }
        public decimal L3LisPriceUni
        {
            get
            {
                decimal retval = 0;
                retval = Math.Round((L3Cost + Math.Round(L3Cost * L3PerUti / 100, Decimals)) / Units, Decimals);
                return retval;
            }
        }
        #endregion
        public string Flag
        {
            get
            {
                string MsgRent = "";
                string MsgPrec = "";
                MsgInvalid = "";
                if (L2Disc1 > L3Disc1 + 1 || L3Disc1 > L2Disc1 + 1)
                    MsgRent = "MENOR DESCUENTO";
                MsgInvalid = MsgRent + (String.IsNullOrEmpty(MsgRent) || String.IsNullOrEmpty(MsgPrec) ? "" : ", ") + MsgPrec;
                return string.IsNullOrEmpty(MsgInvalid) ? "" : "red";
            }
        }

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

    #region cmRegPricesBids
    public class cmRegPricesBids : rgPricesBids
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

        public List<enProductPricesBids> Details = new List<enProductPricesBids>();
        public Edl256.FullObservableCollection<dgProductPricesBids> Products = new Edl256.FullObservableCollection<dgProductPricesBids>();
        public Edl256.FullObservableCollection<dgProductPricesBids> Producto = new Edl256.FullObservableCollection<dgProductPricesBids>();

        #region SetProducts
        public void SetProducts()
        {
            Products.Clear();
            if (Details.Count > 0)
            {
                int PurListID = Details[0].PurListID;
                int BasListID = Details[0].BasListID;
                ValidPList = true;
                ValidBList = true;
                Products.AddRange(Details.GroupBy(x => new { x.ProductID, x.ProductName, x.Detail, x.LaboratoryName, x.DrugName, x.PTypeName, x.HTypeID })
                    .Select(y => new dgProductPricesBids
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
                        PDisc1 = y.First().PDisc1,
                        PDisc2 = y.First().PDisc2,
                        UpdReplCost = y.First().UpdReplCost,
                        UpdUPrice = y.First().UpdUPrice,
                        InfDate = y.First().InfDate,
                        InfNote = y.First().InfNote,
                        ValidList = ValidBList
                    }
                    ).OrderBy(x => x.ProductName).ThenBy(x => x.Detail).ToList());
                foreach (enProductPricesBids item in Details.OrderBy(x => x.DaysDue))
                {
                    if (PurListID != item.PurListID) ValidPList = false;
                    if (BasListID != item.BasListID) ValidBList = false;
                    foreach (dgProductPricesBids itep in Products.Where(x => x.ProductID == item.ProductID))
                    {
                        if (item.PListID == PListID2)
                        {
                            itep.L1PurListID = item.PurListID;
                            itep.L1Cost = item.Cost;
                            itep.L1UPrice = item.UPrice;
                            itep.L1PAdjPrec = item.PAdjPrec;
                            itep.L1UPriceDate = item.UPriceDate;
                            itep.L1Disc1 = item.Disc1;
                            itep.L1Disc2 = item.Disc2;
                            itep.L1PTope = item.PTope;
                            itep.L1ApplyPTope = item.ApplyPTope;

                            if (item.UPrice > 0)
                            {
                                itep.L1Price = item.UPrice - Math.Round(item.UPrice * item.Disc1 / 100, item.Decimals) -
                              Math.Round((item.UPrice - Math.Round(item.UPrice * item.Disc1 / 100, 2)) * item.Disc2 / 100, item.Decimals);
                                itep.L1PriceUni = Math.Round(itep.L1Price / item.Units, item.Decimals);
                                itep.L1UtiPrice = itep.L1Cost > 0 ? (itep.L1Price * 100 / itep.L1Cost) - 100 : 0;
                                itep.L1PerUti = item.PerUtiSug;

                                itep.L2PurListID = item.PurListID;
                                itep.L2Cost = item.Cost;
                                itep.L2UPrice = item.UPrice;
                                itep.L2PAdjPrec = item.PAdjPrec;
                                itep.L2UPriceDate = item.UPriceDate;
                                itep.L2PTope = item.PTope;
                                itep.L2ApplyPTope = item.ApplyPTope;

                                itep.L2Price = itep.L2Cost + Math.Round(itep.L2Cost * PerUtiSug / 100, item.Decimals);
                                itep.L2Disc1 = Math.Round(((itep.L2UPrice - itep.L2Price) / itep.L2UPrice) * 100, 5);
                                itep.L2Disc2 = 0;
                                itep.L2Price = item.UPrice - Math.Round(item.UPrice * itep.L2Disc1 / 100, item.Decimals) -
                                  Math.Round((item.UPrice - Math.Round(item.UPrice * itep.L2Disc1 / 100, 2)) * itep.L2Disc2 / 100, item.Decimals);

                                itep.L2PriceUni = Math.Round(itep.L2Price / item.Units, item.Decimals);
                                itep.L2UtiPrice = itep.L2Cost > 0 ? (itep.L2Price * 100 / itep.L2Cost) - 100 : 0;
                                itep.L2PerUti = item.PerUtiSug;
                            }
                            break;
                        }
                        if (item.PListID == PListID1)
                        {
                            itep.L3PurListID = item.PurListID;
                            itep.L3ProductID = item.ProductID;
                            itep.L3Cost = item.Cost;
                            itep.L3UPrice = item.UPrice;
                            itep.L3PAdjPrec = item.PAdjPrec;
                            itep.L3UPriceDate = item.UPriceDate;
                            itep.L3Disc1 = item.Disc1;
                            itep.L3Disc2 = item.Disc2;
                            itep.L3PTope = item.PTope;
                            itep.L3ApplyPTope = item.ApplyPTope;
                            if (item.UPrice > 0)
                            {
                                itep.L3Price = item.UPrice - Math.Round(item.UPrice * item.Disc1 / 100, item.Decimals) -
                                Math.Round((item.UPrice - Math.Round(item.UPrice * item.Disc1 / 100, 2)) * item.Disc2 / 100, item.Decimals);
                                itep.L3PriceUni = Math.Round(itep.L3Price / item.Units, item.Decimals);
                                itep.L3UtiPrice = itep.L3Cost > 0 ? (itep.L3Price * 100 / itep.L3Cost) - 100 : 0;
                                itep.L3PerUti = item.PerUtiSug;
                            }
                            break;
                        }
                    }
                }
                foreach (dgProductPricesBids itep in Products)
                {
                    if(itep.L3ProductID==0)
                    {
                        itep.L3PurListID = itep.L2PurListID;
                        itep.L3ProductID = itep.L2ProductID;
                        itep.L3Cost = itep.L2Cost;
                        itep.L3UPrice = itep.L2UPrice;
                        itep.L3PAdjPrec = itep.L2PAdjPrec;
                        itep.L3UPriceDate = itep.L2UPriceDate;
                        itep.L3Disc1 = itep.L2Disc1;
                        itep.L3Disc2 = itep.L2Disc2;
                        itep.L3PTope = itep.L2PTope;
                        itep.L3ApplyPTope = itep.L2ApplyPTope;
                        itep.L3Price = itep.L2Price;
                        itep.L3PriceUni = itep.L2PriceUni;
                        itep.L3UtiPrice = itep.L2UtiPrice;
                        itep.L3PerUti = itep.L2PerUti;
                    }
                }
            }
        }
        #endregion

        #region SetDetails
        public void SetDetails()
        {
            Details.Clear();
            foreach (dgProductPricesBids item in Products)
            {
                enProductPricesBids ited = new enProductPricesBids();
                ited.PListID = PListID1;
                ited.ProductID = item.ProductID;
                ited.Disc1 = item.L3Disc1;
                ited.Disc2 = item.L3Disc2;
                Details.Add(ited);
            }
        }
        #endregion

        #region SetSimilar
        public void SetSimilar(int ProductID, string Similar)
        {
            foreach (dgProductPricesBids item in Products.Where(x => x.ProductID == ProductID))
            {
                foreach (dgProductPricesBids itep in Products.Where(x => x.ProductID != ProductID & x.Similar == Similar))
                {
                    if (itep.L1UPrice > 0)
                    {
                        itep.L1PAdjPrec = item.L1PAdjPrec;
                        itep.L1Disc1 = item.L1Disc1;
                        itep.L1Disc2 = item.L1Disc2;
                        itep.L1Price = itep.L1UPrice - Math.Round(itep.L1UPrice * itep.L1Disc1 / 100, itep.Decimals) -
                            Math.Round((itep.L1UPrice - Math.Round(itep.L1UPrice * itep.L1Disc1 / 100, 2)) * itep.L1Disc2 / 100, itep.Decimals);
                        itep.L1PriceUni = Math.Round(itep.L1Price / itep.Units, itep.Decimals);
                        itep.L1UtiPrice = itep.L1Cost > 0 ? 100 + (itep.L1Price * 100 / itep.L1Cost) : 0;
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
