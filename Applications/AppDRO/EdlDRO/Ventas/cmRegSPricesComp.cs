using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace EdlDRO.Ventas
{
    #region rgPricesComp
    public class rgPricesComp : Edl256.cmRegs
    {
        public bool ValidPList;
        public bool ValidBList;

        #region Fields
        private int _plisttypeid;
        private int _gplistid;
        private int _plistid1;
        private int _plistid2;
        private int _plistid3;
        private int _plistid4;
        private int _plistid5;
        private int _laboratoryid;
        private int _drugid;
        private int _ptypeid;
        private int _htypeid;
        private int _groupid;
        private bool _isvisiblel1;
        private bool _isvisiblel2;
        private bool _isvisiblel3;
        private bool _isvisiblel4;
        private bool _isvisiblel5;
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
        public int PListID3
        {
            get { return _plistid3; }
            set { _plistid3 = value; RaisePropertyChanged("PListID3"); }
        }
        public int PListID4
        {
            get { return _plistid4; }
            set { _plistid4 = value; RaisePropertyChanged("PListID4"); }
        }
        public int PListID5
        {
            get { return _plistid5; }
            set { _plistid5 = value; RaisePropertyChanged("PListID5"); }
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
        public bool IsVisibleL1
        {
            get { return _isvisiblel1; }
            set { _isvisiblel1 = value; RaisePropertyChanged("IsVisibleL1"); }
        }
        public bool IsVisibleL2
        {
            get { return _isvisiblel2; }
            set { _isvisiblel2 = value; RaisePropertyChanged("IsVisibleL2"); }
        }
        public bool IsVisibleL3
        {
            get { return _isvisiblel3; }
            set { _isvisiblel3 = value; RaisePropertyChanged("IsVisibleL3"); }
        }
        public bool IsVisibleL4
        {
            get { return _isvisiblel4; }
            set { _isvisiblel4 = value; RaisePropertyChanged("IsVisibleL4"); }
        }
        public bool IsVisibleL5
        {
            get { return _isvisiblel5; }
            set { _isvisiblel5 = value; RaisePropertyChanged("IsVisibleL5"); }
        }
        #endregion
    }
    #endregion

    #region enProductPricesComp
    public class enProductPricesComp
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
        #endregion

        #region Lista
        public int PListID { get; set; }
        public int DaysDue { get; set; }
        public int BasListID { get; set; }
        public int PurListID { get; set; }
        public decimal PerUtiSug { get; set; }
        public bool ApplyPTope { get; set; }
        public decimal Cost { get; set; }
        public decimal UPrice { get; set; }
        public DateTime UPriceDate { get; set; }
        public decimal Disc1 { get; set; }
        public decimal Disc2 { get; set; }
        public decimal PTope { get; set; }
        #endregion
    }
    #endregion

    #region dgProductPricesComp
    public class dgProductPricesComp : Edl256.dgRow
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

        private int _l4purlistid;
        private int _l4productid;
        private decimal _l4peruti;
        private decimal _l4cost;
        private decimal _l4padjprec;
        private decimal _l4utiprice;
        private decimal _l4uprice;
        private DateTime _l4upricedate;
        private decimal _l4disc1;
        private decimal _l4disc2;
        private decimal _l4price;
        private decimal _l4priceuni;
        private bool _l4applyptope;
        private decimal _l4ptope;

        private int _l5purlistid;
        private int _l5productid;
        private decimal _l5peruti;
        private decimal _l5cost;
        private decimal _l5padjprec;
        private decimal _l5utiprice;
        private decimal _l5uprice;
        private DateTime _l5upricedate;
        private decimal _l5disc1;
        private decimal _l5disc2;
        private decimal _l5price;
        private decimal _l5priceuni;
        private bool _l5applyptope;
        private decimal _l5ptope;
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
            set { _l1utiprice = value; RaisePropertyChanged("L1UtiPrice"); }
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

        #region Properties L4
        public int L4PurListID
        {
            get { return _l4purlistid; }
            set { _l4purlistid = value; RaisePropertyChanged("L4PurListID"); }
        }
        public int L4ProductID
        {
            get { return _l4productid; }
            set { _l4productid = value; RaisePropertyChanged("L4ProductID"); }
        }
        public decimal L4PerUti
        {
            get { return _l4peruti; }
            set
            {
                _l4peruti = value; RaisePropertyChanged("L4PerUti");
                RaisePropertyChanged("L4Flag");
                RaisePropertyChanged("L4LisDisc1");
                RaisePropertyChanged("L4LisPrice");
                RaisePropertyChanged("L4LisPriceUni");
            }
        }
        public decimal L4Cost
        {
            get { return _l4cost; }
            set { _l4cost = value; RaisePropertyChanged("L4Cost"); }
        }
        public decimal L4UPrice
        {
            get { return _l4uprice; }
            set { _l4uprice = value; RaisePropertyChanged("L4UPrice"); }
        }
        public DateTime L4UPriceDate
        {
            get { return _l4upricedate; }
            set { _l4upricedate = value; RaisePropertyChanged("L4UPriceDate"); }
        }
        public decimal L4PTope
        {
            get { return _l4ptope; }
            set { _l4ptope = value; RaisePropertyChanged("L4PTope"); }
        }
        public bool L4ApplyPTope
        {
            get { return _l4applyptope; }
            set { _l4applyptope = value; RaisePropertyChanged("L4ApplyPTope"); }
        }
        public decimal L4PAdjPrec
        {
            get { return _l4padjprec; }
            set { _l4padjprec = value; RaisePropertyChanged("L4PAdjPrec"); }
        }
        public decimal L4UtiPrice
        {
            get { return _l4utiprice; }
            set { _l4utiprice = value; RaisePropertyChanged("L4UtiPrice"); }
        }
        public decimal L4Disc1
        {
            get { return _l4disc1; }
            set { _l4disc1 = value; RaisePropertyChanged("L4Disc1"); }
        }
        public decimal L4Disc2
        {
            get { return _l4disc2; }
            set { _l4disc2 = value; RaisePropertyChanged("L4Disc2"); }
        }
        public decimal L4Price
        {
            get { return _l4price; }
            set { _l4price = value; RaisePropertyChanged("L4Price"); }
        }
        public decimal L4PriceUni
        {
            get { return _l4priceuni; }
            set { _l4priceuni = value; RaisePropertyChanged("L4PriceUni"); }
        }
        public bool L4IsInvalid
        {
            get
            {
                return ValidList && L4ProductID > 0 && (L4Price < L1Price || L4Price < L2Price || L4Price < L3Price) ? true : false;
            }
        }
        public string L4Flag
        {
            get
            {
                string retval = "";
                if (L4Price > 0)
                    retval = L4Disc1 != ((L4UPrice - (L4Cost + Math.Round(L4Cost * L4PerUti / 100, Decimals))) / L4UPrice) * 100 ? "red" : "";
                return retval;
            }
        }
        public decimal L4LisDisc1
        {
            get
            {
                decimal retval = 0;
                if (L4Price > 0)
                    retval = ((L4UPrice - (L4Cost + Math.Round(L4Cost * L4PerUti / 100, Decimals))) / L4UPrice) * 100;
                return retval;
            }
        }
        public decimal L4LisPrice
        {
            get
            {
                decimal retval = 0;
                retval = L4Cost + Math.Round(L4Cost * L4PerUti / 100, Decimals);
                return retval;
            }
        }
        public decimal L4LisPriceUni
        {
            get
            {
                decimal retval = 0;
                retval = Math.Round((L4Cost + Math.Round(L4Cost * L4PerUti / 100, Decimals)) / Units, Decimals);
                return retval;
            }
        }
        #endregion

        #region Properties L5
        public int L5PurListID
        {
            get { return _l5purlistid; }
            set { _l5purlistid = value; RaisePropertyChanged("L5PurListID"); }
        }
        public int L5ProductID
        {
            get { return _l5productid; }
            set { _l5productid = value; RaisePropertyChanged("L5ProductID"); }
        }
        public decimal L5PerUti
        {
            get { return _l5peruti; }
            set
            {
                _l5peruti = value; RaisePropertyChanged("L5PerUti");
                RaisePropertyChanged("L5Flag");
                RaisePropertyChanged("L5LisDisc1");
                RaisePropertyChanged("L5LisPrice");
                RaisePropertyChanged("L5LisPriceUni");
            }
        }
        public decimal L5Cost
        {
            get { return _l5cost; }
            set { _l5cost = value; RaisePropertyChanged("L5Cost"); }
        }
        public decimal L5UPrice
        {
            get { return _l5uprice; }
            set { _l5uprice = value; RaisePropertyChanged("L5UPrice"); }
        }
        public DateTime L5UPriceDate
        {
            get { return _l5upricedate; }
            set { _l5upricedate = value; RaisePropertyChanged("L5UPriceDate"); }
        }
        public decimal L5PTope
        {
            get { return _l5ptope; }
            set { _l5ptope = value; RaisePropertyChanged("L5PTope"); }
        }
        public bool L5ApplyPTope
        {
            get { return _l5applyptope; }
            set { _l5applyptope = value; RaisePropertyChanged("L5ApplyPTope"); }
        }
        public decimal L5PAdjPrec
        {
            get { return _l5padjprec; }
            set { _l5padjprec = value; RaisePropertyChanged("L5PAdjPrec"); }
        }
        public decimal L5UtiPrice
        {
            get { return _l5utiprice; }
            set { _l5utiprice = value; RaisePropertyChanged("L5UtiPrice"); }
        }
        public decimal L5Disc1
        {
            get { return _l5disc1; }
            set { _l5disc1 = value; RaisePropertyChanged("L5Disc1"); }
        }
        public decimal L5Disc2
        {
            get { return _l5disc2; }
            set { _l5disc2 = value; RaisePropertyChanged("L5Disc2"); }
        }
        public decimal L5Price
        {
            get { return _l5price; }
            set { _l5price = value; RaisePropertyChanged("L5Price"); }
        }
        public decimal L5PriceUni
        {
            get { return _l5priceuni; }
            set { _l5priceuni = value; RaisePropertyChanged("L5PriceUni"); }
        }
        public bool L5IsInvalid
        {
            get
            {
                return ValidList && L5ProductID > 0 && (L5Price < L1Price || L5Price < L2Price || L5Price < L3Price || L5Price < L4Price) ? true : false;
            }
        }
        public string L5Flag
        {
            get
            {
                string retval = "";
                if (L5Price > 0)
                    retval = L5Disc1 != ((L5UPrice - (L5Cost + Math.Round(L5Cost * L5PerUti / 100, Decimals))) / L5UPrice) * 100 ? "red" : "";
                return retval;
            }
        }
        public decimal L5LisDisc1
        {
            get
            {
                decimal retval = 0;
                if (L5Price > 0)
                    retval = ((L5UPrice - (L5Cost + Math.Round(L5Cost * L5PerUti / 100, Decimals))) / L5UPrice) * 100;
                return retval;
            }
        }
        public decimal L5LisPrice
        {
            get
            {
                decimal retval = 0;
                retval = L5Cost + Math.Round(L5Cost * L5PerUti / 100, Decimals);
                return retval;
            }
        }
        public decimal L5LisPriceUni
        {
            get
            {
                decimal retval = 0;
                retval = Math.Round((L5Cost + Math.Round(L5Cost * L5PerUti / 100, Decimals)) / Units, Decimals);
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
                if (L1Cost == 0)
                    MsgRent = "COSTO CERO";
                else
                {
                    if (Math.Round(L1UtiPrice, 2) < Math.Round(L1PerUti, 2) || Math.Round(L2UtiPrice, 2) < Math.Round(L2PerUti, 2) ||
                        Math.Round(L3UtiPrice, 2) < Math.Round(L3PerUti, 2) || Math.Round(L4UtiPrice, 2) < Math.Round(L4PerUti, 2) ||
                        Math.Round(L5UtiPrice, 2) < Math.Round(L5PerUti, 2))
                    {
                        decimal l1 = Math.Round(L1UtiPrice, 2);
                        decimal l2 = Math.Round(L2UtiPrice, 2);
                        decimal l3 = Math.Round(L3UtiPrice, 2);
                        decimal l4 = Math.Round(L4UtiPrice, 2);
                        decimal l5 = Math.Round(L5UtiPrice, 2);
                        decimal p1 = Math.Round(L1PerUti, 2);
                        decimal p2 = Math.Round(L2PerUti, 2);
                        decimal p3 = Math.Round(L3PerUti, 2);
                        decimal p4 = Math.Round(L4PerUti, 2);
                        decimal p5 = Math.Round(L5PerUti, 2);
                        MsgRent = "RENTABILIDAD INFERIOR";
                    }
                }
                if ((L2ProductID > 0 && L2Price < L1Price) || (L3ProductID > 0 && (L3Price < L1Price || L3Price < L2Price)) ||
                    (L4ProductID > 0 && (L4Price < L1Price || L4Price < L2Price || L4Price < L3Price)) ||
                    (L5ProductID > 0 && (L5Price < L1Price || L5Price < L2Price || L5Price < L3Price || L5Price < L4Price)))
                {
                    MsgPrec = "PRECIO INFERIOR A LISTA DE MAYOR RENTABILIDAD";
                }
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
                    //case "L2PAdjPrec":
                    //case "L2Disc1":
                    //case "L2Disc2":
                    //    if (ValidList && L2ProductID > 0 && L2Price < L1Price)
                    //        ErrorMsg = "EL PRECIO DE VENTA NO PUEDE SER MENOR AL DE LA LISTA UNO";
                    //    break;
                    //case "L3PAdjPrec":
                    //case "L3Disc1":
                    //case "L3Disc2":
                    //    if (ValidList && L3ProductID > 0 && (L3Price < L1Price || L3Price < L2Price))
                    //        ErrorMsg = "EL PRECIO DE VENTA NO PUEDE SER MENOR AL DE LA LISTA DOS";
                    //    break;
                    //case "L4PAdjPrec":
                    //case "L4Disc1":
                    //case "L4Disc2":
                    //    if (ValidList && L4ProductID > 0 && (L4Price < L1Price || L4Price < L2Price || L4Price < L3Price))
                    //        ErrorMsg = "EL PRECIO DE VENTA NO PUEDE SER MENOR AL DE LA LISTA TRES";
                    //    break;
                    //case "L5PAdjPrec":
                    //case "L5Disc1":
                    //case "L5Disc2":
                    //    if (ValidList && L5ProductID > 0 && (L5Price < L1Price || L5Price < L2Price || L5Price < L3Price || L5Price < L4Price))
                    //        ErrorMsg = "EL PRECIO DE VENTA NO PUEDE SER MENOR AL DE LA LISTA CUATRO";
                    //    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region cmRegPricesComp
    public class cmRegPricesComp : rgPricesComp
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

        public List<enProductPricesComp> Details = new List<enProductPricesComp>();
        public Edl256.FullObservableCollection<dgProductPricesComp> Products = new Edl256.FullObservableCollection<dgProductPricesComp>();
        public Edl256.FullObservableCollection<dgProductPricesComp> Producto = new Edl256.FullObservableCollection<dgProductPricesComp>();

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
                    .Select(y => new dgProductPricesComp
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
                        ValidList = ValidBList
                    }
                    ).OrderBy(x => x.ProductName).ThenBy(x => x.Detail).ToList());
                foreach (enProductPricesComp item in Details.OrderBy(x => x.DaysDue))
                {
                    if (PurListID != item.PurListID) ValidPList = false;
                    if (BasListID != item.BasListID) ValidBList = false;
                    foreach (dgProductPricesComp itep in Products.Where(x => x.ProductID == item.ProductID))
                    {
                        if (item.PListID == PListID1)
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
                            itep.L1Price = item.UPrice - Math.Round(item.UPrice * item.Disc1 / 100, item.Decimals) -
                              Math.Round((item.UPrice - Math.Round(item.UPrice * item.Disc1 / 100, 2)) * item.Disc2 / 100, item.Decimals);
                            itep.L1PriceUni = Math.Round(itep.L1Price / item.Units, item.Decimals);
                            itep.L1UtiPrice = itep.L1Cost > 0 ? (itep.L1Price * 100 / itep.L1Cost) - 100 : 0;
                            itep.L1PerUti = item.PerUtiSug;
                            break;
                        }
                        if (item.PListID == PListID2)
                        {
                            itep.L2PurListID = item.PurListID;
                            itep.L2ProductID = item.ProductID;
                            itep.L2Cost = item.Cost;
                            itep.L2UPrice = item.UPrice;
                            itep.L2PAdjPrec = item.PAdjPrec;
                            itep.L2UPriceDate = item.UPriceDate;
                            itep.L2Disc1 = item.Disc1;
                            itep.L2Disc2 = item.Disc2;
                            itep.L2PTope = item.PTope;
                            itep.L2ApplyPTope = item.ApplyPTope;
                            itep.L2Price = item.UPrice - Math.Round(item.UPrice * item.Disc1 / 100, item.Decimals) -
                                Math.Round((item.UPrice - Math.Round(item.UPrice * item.Disc1 / 100, 2)) * item.Disc2 / 100, item.Decimals);
                            itep.L2PriceUni = Math.Round(itep.L2Price / item.Units, item.Decimals);
                            itep.L2UtiPrice = itep.L2Cost > 0 ? (itep.L2Price * 100 / itep.L2Cost) - 100 : 0;
                            itep.L2PerUti = item.PerUtiSug;
                            break;
                        }
                        if (item.PListID == PListID3)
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
                            itep.L3Price = item.UPrice - Math.Round(item.UPrice * item.Disc1 / 100, item.Decimals) -
                                Math.Round((item.UPrice - Math.Round(item.UPrice * item.Disc1 / 100, 2)) * item.Disc2 / 100, item.Decimals);
                            itep.L3PriceUni = Math.Round(itep.L3Price / item.Units, item.Decimals);
                            itep.L3UtiPrice = itep.L3Cost > 0 ? (itep.L3Price * 100 / itep.L3Cost) - 100 : 0;
                            itep.L3PerUti = item.PerUtiSug;
                            break;
                        }
                        if (item.PListID == PListID4)
                        {
                            itep.L4PurListID = item.PurListID;
                            itep.L4ProductID = item.ProductID;
                            itep.L4Cost = item.Cost;
                            itep.L4UPrice = item.UPrice;
                            itep.L4PAdjPrec = item.PAdjPrec;
                            itep.L4UPriceDate = item.UPriceDate;
                            itep.L4Disc1 = item.Disc1;
                            itep.L4Disc2 = item.Disc2;
                            itep.L4PTope = item.PTope;
                            itep.L4ApplyPTope = item.ApplyPTope;
                            itep.L4Price = item.UPrice - Math.Round(item.UPrice * item.Disc1 / 100, item.Decimals) -
                                Math.Round((item.UPrice - Math.Round(item.UPrice * item.Disc1 / 100, 2)) * item.Disc2 / 100, item.Decimals);
                            itep.L4PriceUni = Math.Round(itep.L4Price / item.Units, item.Decimals);
                            itep.L4UtiPrice = itep.L4Cost > 0 ? (itep.L4Price * 100 / itep.L4Cost) - 100 : 0;
                            itep.L4PerUti = item.PerUtiSug;
                            break;
                        }
                        if (item.PListID == PListID5)
                        {
                            itep.L5PurListID = item.PurListID;
                            itep.L5ProductID = item.ProductID;
                            itep.L5Cost = item.Cost;
                            itep.L5UPrice = item.UPrice;
                            itep.L5PAdjPrec = item.PAdjPrec;
                            itep.L5UPriceDate = item.UPriceDate;
                            itep.L5Disc1 = item.Disc1;
                            itep.L5Disc2 = item.Disc2;
                            itep.L5PTope = item.PTope;
                            itep.L5ApplyPTope = item.ApplyPTope;
                            itep.L5Price = item.UPrice - Math.Round(item.UPrice * item.Disc1 / 100, item.Decimals) -
                                Math.Round((item.UPrice - Math.Round(item.UPrice * item.Disc1 / 100, 2)) * item.Disc2 / 100, item.Decimals);
                            itep.L5PriceUni = Math.Round(itep.L5Price / item.Units, item.Decimals);
                            itep.L5UtiPrice = itep.L5Cost > 0 ? (itep.L5Price * 100 / itep.L5Cost) - 100 : 0;
                            itep.L5PerUti = item.PerUtiSug;
                            break;
                        }
                    }
                }
            }
        }
        #endregion

        #region SetDetails
        public void SetDetails()
        {
            foreach (dgProductPricesComp item in Products)
            {
                foreach (enProductPricesComp ited in Details.Where(x => x.ProductID == item.ProductID))
                {
                    if (ited.PListID == PListID1)
                    {
                        ited.PAdjPrec = item.L1PAdjPrec;
                        ited.UPrice = item.L1UPrice;
                        ited.Disc1 = item.L1Disc1;
                        ited.Disc2 = item.L1Disc2;
                    }
                    if (ited.PListID == PListID2)
                    {
                        ited.Disc1 = item.L2Disc1;
                        ited.Disc2 = item.L2Disc2;
                    }
                    if (ited.PListID == PListID3)
                    {
                        ited.Disc1 = item.L3Disc1;
                        ited.Disc2 = item.L3Disc2;
                    }
                    if (ited.PListID == PListID4)
                    {
                        ited.Disc1 = item.L4Disc1;
                        ited.Disc2 = item.L4Disc2;
                    }
                    if (ited.PListID == PListID5)
                    {
                        ited.Disc1 = item.L5Disc1;
                        ited.Disc2 = item.L5Disc2;
                    }
                }
            }
        }
        #endregion

        #region SetSimilar
        public void SetSimilar(int ProductID, string Similar)
        {
            foreach (dgProductPricesComp item in Products.Where(x => x.ProductID == ProductID))
            {
                foreach (dgProductPricesComp itep in Products.Where(x => x.ProductID != ProductID & x.Similar == Similar))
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
                    if (itep.L2UPrice > 0)
                    {
                        itep.L2PAdjPrec = item.L2PAdjPrec;
                        itep.L2Disc1 = item.L2Disc1;
                        itep.L2Disc2 = item.L2Disc2;
                        itep.L2Price = itep.L2UPrice - Math.Round(itep.L2UPrice * itep.L2Disc1 / 100, itep.Decimals) -
                            Math.Round((itep.L2UPrice - Math.Round(itep.L2UPrice * itep.L2Disc1 / 100, 2)) * itep.L2Disc2 / 100, itep.Decimals);
                        itep.L2PriceUni = Math.Round(itep.L2Price / itep.Units, itep.Decimals);
                        itep.L2UtiPrice = itep.L2Cost > 0 ? 100 + (itep.L2Price * 100 / itep.L2Cost) : 0;
                    }
                    if (itep.L3UPrice > 0)
                    {
                        itep.L3PAdjPrec = item.L3PAdjPrec;
                        itep.L3Disc1 = item.L3Disc1;
                        itep.L3Disc2 = item.L3Disc2;
                        itep.L3Price = itep.L3UPrice - Math.Round(itep.L3UPrice * itep.L3Disc1 / 100, itep.Decimals) -
                            Math.Round((itep.L3UPrice - Math.Round(itep.L3UPrice * itep.L3Disc1 / 100, 2)) * itep.L3Disc2 / 100, itep.Decimals);
                        itep.L3PriceUni = Math.Round(itep.L3Price / itep.Units, itep.Decimals);
                        itep.L3UtiPrice = itep.L3Cost > 0 ? 100 + (itep.L3Price * 100 / itep.L3Cost) : 0;
                    }
                    if (itep.L4UPrice > 0)
                    {
                        itep.L4PAdjPrec = item.L4PAdjPrec;
                        itep.L4Disc1 = item.L4Disc1;
                        itep.L4Disc2 = item.L4Disc2;
                        itep.L4Price = itep.L4UPrice - Math.Round(itep.L4UPrice * itep.L4Disc1 / 100, itep.Decimals) -
                            Math.Round((itep.L4UPrice - Math.Round(itep.L4UPrice * itep.L4Disc1 / 100, 2)) * itep.L4Disc2 / 100, itep.Decimals);
                        itep.L4PriceUni = Math.Round(itep.L4Price / itep.Units, itep.Decimals);
                        itep.L4UtiPrice = itep.L4Cost > 0 ? 100 + (itep.L4Price * 100 / itep.L4Cost) : 0;
                    }
                    if (itep.L5UPrice > 0)
                    {
                        itep.L5PAdjPrec = item.L5PAdjPrec;
                        itep.L5Disc1 = item.L5Disc1;
                        itep.L5Disc2 = item.L5Disc2;
                        itep.L5Price = itep.L5UPrice - Math.Round(itep.L5UPrice * itep.L5Disc1 / 100, itep.Decimals) -
                            Math.Round((itep.L5UPrice - Math.Round(itep.L5UPrice * itep.L5Disc1 / 100, 2)) * itep.L5Disc2 / 100, itep.Decimals);
                        itep.L5PriceUni = Math.Round(itep.L5Price / itep.Units, itep.Decimals);
                        itep.L5UtiPrice = itep.L5Cost > 0 ? 100 + (itep.L5Price * 100 / itep.L5Cost) : 0;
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
