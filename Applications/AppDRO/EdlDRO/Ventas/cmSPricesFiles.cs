using Edl256;
using EdlDRO.Compras;
using EdlERP.Contabilidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Ventas
{
    #region dgFiles
    public class dgFiles : Edl256.dgRow
    {
        private string _filetypename;
        private string _filename;
        private bool _process;
        public string FileTypeName
        {
            get { return _filetypename; }
            set { _filetypename = value; RaisePropertyChanged("FileTypeName"); }
        }
        public string FileName
        {
            get { return _filename; }
            set { _filename = value; RaisePropertyChanged("FileName"); }
        }
        public bool Process
        {
            get { return _process; }
            set { _process = value; RaisePropertyChanged("Process"); }
        }
        public string Flag { get; set; }
        public string ErrorMsg { get; set; }
    }
    #endregion

    #region dgFileTypes
    public class dgFileTypes : Edl256.dgRow
    {
        private int _filetypeid;
        private string _filetypename;
        private string _filename;
        private bool _process;
        public int FileTypeID
        {
            get { return _filetypeid; }
            set { _filetypeid = value; RaisePropertyChanged("FileTypeID"); }
        }
        public string FileTypeName
        {
            get { return _filetypename; }
            set { _filetypename = value; RaisePropertyChanged("FileTypeName"); }
        }
        public string FileName
        {
            get { return _filename; }
            set { _filename = value; RaisePropertyChanged("FileName"); }
        }
        public bool Process
        {
            get { return _process; }
            set { _process = value; RaisePropertyChanged("Process"); }
        }
    }
    #endregion

    #region cmPricesListCust
    public class cmPricesListCust : Edl256.cmBaseINPC
    {
        private string _filename;
        private int _plistid;
        private int _customerid;
        private string _customername;
        private decimal _dtotro;
        private decimal _dtohos;
        public string FileName
        {
            get { return _filename; }
            set { _filename = value; RaisePropertyChanged("FileName"); }
        }
        public int PListID
        {
            get { return _plistid; }
            set { _plistid = value; RaisePropertyChanged("PListID"); }
        }
        public int CustomerID
        {
            get { return _customerid; }
            set { _customerid = value; RaisePropertyChanged("CustomerID"); }
        }
        public string CustomerName
        {
            get { return _customername; }
            set { _customername = value; RaisePropertyChanged("CustomerName"); }
        }
        public decimal DtoTro
        {
            get { return _dtotro; }
            set { _dtotro = value; RaisePropertyChanged("DtoTro"); }
        }
        public decimal DtoHos
        {
            get { return _dtohos; }
            set { _dtohos = value; RaisePropertyChanged("DtoHos"); }
        }
    }
    #endregion

    #region cmPricesListProd
    public class cmPricesListProd : Edl256.cmBaseINPC
    {
        private string _filename;
        private int _plistid;
        private int _productid;
        private string _productname;
        private string _detail;
        private int _prodclipid;
        private string _prodclipname;
        private int _units;
        private decimal _basecost;
        private decimal _padjprec;
        private decimal _unitprice;
        private decimal _disc1;
        private decimal _disc2;
        private int _decimals = 2;
        public string FileName
        {
            get { return _filename; }
            set { _filename = value; RaisePropertyChanged("FileName"); }
        }
        public int PListID
        {
            get { return _plistid; }
            set { _plistid = value; RaisePropertyChanged("PListID"); }
        }
        public int ProductID
        {
            get { return _productid; }
            set { _productid = value; RaisePropertyChanged("ProductID"); }
        }
        public string ProductName
        {
            get { return _productname; }
            set { _productname = value; RaisePropertyChanged("ProductName"); }
        }
        public string Detail
        {
            get { return _detail; }
            set { _detail = value; RaisePropertyChanged("Detail"); }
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
        public int Units
        {
            get { return _units; }
            set { _units = value; RaisePropertyChanged("Units"); }
        }
        public decimal PAdjPrec
        {
            get { return _padjprec; }
            set { _padjprec = value; RaisePropertyChanged("PAdjPrec"); }
        }
        public decimal UnitPrice
        {
            get { return _unitprice; }
            set { _unitprice = value; RaisePropertyChanged("UnitPrice"); }
        }
        public decimal BaseCost
        {
            get { return _basecost; }
            set { _basecost = value; RaisePropertyChanged("BaseCost"); }
        }
        public decimal Disc1
        {
            get { return _disc1; }
            set { _disc1 = value; RaisePropertyChanged("Disc1"); }
        }
        public decimal Disc2
        {
            get { return _disc2; }
            set
            {
                _disc2 = value; RaisePropertyChanged("Disc2");
                RaisePropertyChanged("Price");
                RaisePropertyChanged("PriceUnid");
                RaisePropertyChanged("PUtiCost");
            }
        }
        public int Decimals
        {
            get { return _decimals; }
            set { _decimals = value; RaisePropertyChanged("Decimals"); }
        }
        public decimal Price
        {
            get
            {
                decimal price = UnitPrice - Math.Round(UnitPrice * Disc1 / 100, Decimals) -
                    Math.Round((UnitPrice - Math.Round(UnitPrice * Disc1 / 100, 2)) * Disc2 / 100, Decimals);
                return price;
            }
        }
        public decimal PriceUnid
        {
            get
            {
                decimal price = UnitPrice - Math.Round(UnitPrice * Disc1 / 100, Decimals) -
                    Math.Round((UnitPrice - Math.Round(UnitPrice * Disc1 / 100, 2)) * Disc2 / 100, Decimals);
                return Math.Round(price / Units, Decimals);
            }
        }
        public decimal PUtiCost
        {
            get
            {
                decimal price = UnitPrice - Math.Round(UnitPrice * Disc1 / 100, Decimals) -
                    Math.Round((UnitPrice - Math.Round(UnitPrice * Disc1 / 100, 2)) * Disc2 / 100, Decimals);
                return BaseCost > 0 ? Math.Round((price * 100 / BaseCost) - 100, Decimals) : 0;
            }
        }
    }
    #endregion

    #region cmProductData
    public class cmProductData : Edl256.cmBaseINPC
    {
        private string _filename;
        private bool _active;
        private int _costctrldays;
        private int _productid;
        private string _productname;
        private string _detail;
        private int _prodclipid;
        private string _prodclipname;
        private int _units;
        private string _updunits;
        private int _htypeid;
        private string _upduprice;
        private string _updlprice;
        private DateTime _lpricedate;
        private decimal _lprice;
        private decimal _pdisc1;
        private decimal _pdisc2;    
        private decimal _pdisc3;
        private DateTime _pdiscdate;
        private decimal _padjprec;
        private string _updbasecost;
        private DateTime _basecostdate;
        private decimal _basecost;
        private DateTime _replcostdate;
        private DateTime _costctrldate;
        private bool _ucostcli;
        public string FileName
        {
            get { return _filename; }
            set { _filename = value; RaisePropertyChanged("FileName"); }
        }
        public int ProductID
        {
            get { return _productid; }
            set { _productid = value; RaisePropertyChanged("ProductID");
                RaisePropertyChanged("ErpCos");
                RaisePropertyChanged("UpdUnits");
            }
        }
        public string ProductName
        {
            get { return _productname; }
            set { _productname = value; RaisePropertyChanged("ProductName"); }
        }
        public string Detail
        {
            get { return _detail; }
            set { _detail = value; RaisePropertyChanged("Detail"); }
        }
        public int ProdClipID
        {
            get { return _prodclipid; }
            set { _prodclipid = value; RaisePropertyChanged("ProdClipID");
                RaisePropertyChanged("UpdUnits");
            }
        }
        public string ProdClipName
        {
            get { return _prodclipname; }
            set { _prodclipname = value; RaisePropertyChanged("ProdClipName"); }
        }
        public int Units
        {
            get { return _units; }
            set { _units = value; RaisePropertyChanged("Units"); }
        }
        public int HTypeID
        {
            get { return _htypeid; }
            set { _htypeid = value; RaisePropertyChanged("HTypeID"); }
        }
        public string UpdUPrice
        {
            get { return _upduprice; }
            set { _upduprice = value; RaisePropertyChanged("UpdUPrice"); }
        }
        public string UpdLPrice
        {
            get { return _updlprice; }
            set { _updlprice = value; RaisePropertyChanged("UpdLPrice"); }
        }
        public decimal LPrice
        {
            get { return _lprice; }
            set { _lprice = value; RaisePropertyChanged("LPrice"); }
        }
        public DateTime LPriceDate
        {
            get { return _lpricedate; }
            set { _lpricedate = value; RaisePropertyChanged("LPriceDate"); }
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
        public decimal PDisc3
        {
            get { return _pdisc3; }
            set { _pdisc3 = value; RaisePropertyChanged("PDisc3"); }
        }
        public DateTime PDiscDate
        {
            get { return _pdiscdate; }
            set { _pdiscdate = value; RaisePropertyChanged("PDiscDate"); }
        }
        public string UpdBaseCost
        {
            get { return _updbasecost; }
            set { _updbasecost = value; RaisePropertyChanged("UpdBaseCost");
                RaisePropertyChanged("ErpCos");
            }
        }
        public decimal BaseCost
        {
            get { return _basecost; }
            set { _basecost = value; RaisePropertyChanged("BaseCost"); }
        }
        public DateTime BaseCostDate
        {
            get { return _basecostdate; }
            set { _basecostdate = value; RaisePropertyChanged("BaseCostDate"); }
        }
        public decimal PAdjPrec
        {
            get { return _padjprec; }
            set { _padjprec = value; RaisePropertyChanged("PAdjPrec"); }
        }
        public bool Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active");
                RaisePropertyChanged("ErpCos");
            }
        }
        public DateTime ReplCostDate
        {
            get { return _replcostdate; }
            set { _replcostdate = value; RaisePropertyChanged("ReplCostDate");
                RaisePropertyChanged("FecCos");
            }
        }
        public DateTime CostCtrlDate
        {
            get { return _costctrldate; }
            set
            {
                _costctrldate = value; RaisePropertyChanged("CostCtrDate");
                RaisePropertyChanged("ErpCos");
            }
        }
        public bool UCostCli
        {
            get { return _ucostcli; }
            set { _ucostcli = value; RaisePropertyChanged("UCostCli");
                RaisePropertyChanged("ErpCos");
            }
        }
        public int CostCtrlDays
        {
            get { return _costctrldays; }
            set
            {
                _costctrldays = value; RaisePropertyChanged("CostCtrlDays");
                RaisePropertyChanged("ErpCos");
            }
        }

        public string UpdUnits
        {
            get
            {
                return ProductID == ProdClipID ? "S" : "N";
            }
        }

        public string ErpCos
        {
            get
            {
                string retval = "N";
                if (ProductID != 0 & UCostCli)
                {
                    DateTime Hoy = DateTime.Today;
                    if (!Active)
                        retval = "G";
                    else
                    {
                        if (BaseCost <= 0) retval = "R";
                        else
                        {
                            if (CostCtrlDate.AddDays(CostCtrlDays) >= Hoy)
                            {
                                if(UpdBaseCost=="S")
                                    retval = "V";
                                else
                                    retval = "L";
                            }
                            else
                            {
                                if (CostCtrlDate.AddDays(CostCtrlDays + CostCtrlDays) <= Hoy)
                                    retval = "R";
                                else
                                    retval = "A";
                            }
                        }
                    }
                }
                return retval;
            }
        }
    }
    #endregion

    #region cmProductAlfa
    public class cmProductAlfa : Edl256.cmBaseINPC
    {
        private string _filename;
        private int _alfabetaid;
        private string _ppricedate;
        private decimal _pprice;
        public string FileName
        {
            get { return _filename; }
            set { _filename = value; RaisePropertyChanged("FileName"); }
        }
        public int AlfaBetaID
        {
            get { return _alfabetaid; }
            set { _alfabetaid = value; RaisePropertyChanged("AlfaBetaID"); }
        }
        public string PPriceDate
        {
            get { return _ppricedate; }
            set { _ppricedate = value; RaisePropertyChanged("PPriceDate"); }
        }
        public decimal PPrice
        {
            get { return _pprice; }
            set { _pprice = value; RaisePropertyChanged("PPrice"); }
        }
    }
    #endregion

    public class cmPricesFile : Edl256.cmProc
    {
        private bool _writeschema;
        public bool WriteSchema
        {
            get { return _writeschema; }
            set { _writeschema = value; RaisePropertyChanged("WriteSchema"); }
        }

        #region Collections
        public Edl256.FullObservableCollection<dgFileTypes> FileTypes = new Edl256.FullObservableCollection<dgFileTypes>();
        public Edl256.FullObservableCollection<dgFiles> Files = new Edl256.FullObservableCollection<dgFiles>();
        public List<cmPricesListProd> PricesListProd = new List<cmPricesListProd>();
        public List<cmPricesListCust> PricesListCust = new List<cmPricesListCust>();
        public List<cmProductData> ProductsData = new List<cmProductData>();
        public List<cmProductAlfa> ProductsAlfa = new List<cmProductAlfa>();
        #endregion

        #region Constructor
        public cmPricesFile()
        {
            Files.CollectionChanged += Files_CollectionChanged;
            FileTypes.Add(new dgFileTypes()
            {
                FileTypeID = 0,
                FileTypeName = "LISTA DE PRECIOS PRODUCTOS",
                FileName = "UpdPList",
                Process = false
            }); 
            FileTypes.Add(new dgFileTypes()
            {
                FileTypeID = 1,
                FileTypeName = "LISTA DE PRECIOS CLIENTES",
                FileName="UpdCList",
                Process = false
            });
            FileTypes.Add(new dgFileTypes()
            {
                FileTypeID = 2,
                FileTypeName = "DATOS DE PRODUCTOS",
                FileName = "UpdPData",
                Process = false
            });
            FileTypes.Add(new dgFileTypes()
            {
                FileTypeID = 3,
                FileTypeName = "ALFABETA PRECIOS",
                FileName = "UpdPAlfa",
                Process = false
            });
        }
        #endregion

        #region Totales
        private void Files_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("QtyFiles");
        }
        public int QtyFiles
        {
            get { return Files.Count(); }
        }
        #endregion

        #region SetCollection
        public void SetCollection()
        {
            Files.Clear();
            Files.AddRange(from p in PricesListProd
                           group p by new { p.FileName } into grupo
                           select new dgFiles()
                           {
                               FileName = grupo.Key.FileName,
                           });
            Files.AddRange(from p in PricesListCust
                           group p by new { p.FileName } into grupo
                           select new dgFiles()
                           {
                               FileName = grupo.Key.FileName,
                           });
            Files.AddRange(from p in ProductsData
                           group p by new { p.FileName } into grupo
                           select new dgFiles()
                           {
                               FileName = grupo.Key.FileName,
                           });
            Files.AddRange(from p in ProductsAlfa
                           group p by new { p.FileName } into grupo
                           select new dgFiles()
                           {
                               FileName = grupo.Key.FileName,
                           });
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Files != null) Files.Clear();
            if (PricesListProd != null) PricesListProd.Clear();
            if (PricesListCust != null) PricesListCust.Clear();
        }
        #endregion
    }

    #region ffPricesProd
    public class ffPricesProd : Edl256.dtFileFormat
    {
        public ffPricesProd()
        {
            DateFolderType = "";
            DecimalSeparator = ".";
            Separator = ",";
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "PListID", MaxLength = 3, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ProductID", MaxLength = 5, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ProdClipID", MaxLength = 5, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "Units", MaxLength = 5, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "UnitPrice", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "BaseCost", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "PAdjPrec", MaxLength = 12, DecimalPrecision = 7, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "Disc1", MaxLength = 10, DecimalPrecision = 7, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "Disc2", MaxLength = 6, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "Price", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "PriceUnid", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "PUtiCost", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
        }
    }
    #endregion

    #region ffPricesCust
    public class ffPricesCust : Edl256.dtFileFormat
    {
        public ffPricesCust()
        {
            DateFolderType = "";
            DecimalSeparator = ".";
            Separator = ",";
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "PListID", MaxLength = 3, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "CustomerID", MaxLength = 5, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "DtoTro", MaxLength = 6, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "DtoHos", MaxLength = 6, DecimalPrecision = 2, Format = "Z" });
        }
    }
    #endregion

    #region ffProductsData
    public class ffProductsData : Edl256.dtFileFormat
    {
        public ffProductsData()
        {
            DateFolderType = "";
            DecimalSeparator = ".";
            Separator = ",";
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ProductID", MaxLength = 5, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "ProdClipID", MaxLength = 5, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "Units", MaxLength = 5, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "HTypeID", MaxLength = 2, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "LPrice", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "PDisc1", MaxLength = 12, DecimalPrecision = 7, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "PDisc2", MaxLength = 12, DecimalPrecision = 7, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "PDisc3", MaxLength = 12, DecimalPrecision = 7, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "BaseCost", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "PAdjPrec", MaxLength = 12, DecimalPrecision = 7, Format = "Z" });
        }
    }
    #endregion

    #region ffProductsAlfa
    public class ffProductsAlfa : Edl256.dtFileFormat
    {
        public ffProductsAlfa()
        {
            DateFolderType = "";
            DecimalSeparator = ".";
            Separator = ",";
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "AlfaBetaID", MaxLength = 5, DecimalPrecision = 0, Format = "Z" });
            ColumnsFormat.Add(new Edl256.dtColumnFormat() { Caption = "PPrice", MaxLength = 15, DecimalPrecision = 2, Format = "Z" });
        }
    }
    #endregion

}
