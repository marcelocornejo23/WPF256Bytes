using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    #region cmProdBatch
    public class cmProdBatch : Edl256.cmBaseINPC
    {
        #region Fields
        private int _productid;
        private string _productname;    
        private string _detail;
        private string _laboratoryname;
        private string _drugname;
        private string _stockname;
        private string _batch;
        private DateTime _vtodate;
        private int _quantity;
        #endregion

        #region Properties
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
        public string StockName
        {
            get { return _stockname; }
            set { _stockname = value; RaisePropertyChanged("StockName"); }
        }
        public string Batch
        {
            get { return _batch; }
            set { _batch = value; RaisePropertyChanged("Batch"); }
        }
        public DateTime VtoDate
        {
            get { return _vtodate; }
            set
            {
                _vtodate = value; RaisePropertyChanged("VtoDate");
                RaisePropertyChanged("ExpDate");
            }
        }
        public string ExpDate
        {
            get
            {
                string RetVal = "";
                if (_vtodate != null && _vtodate.ToString("dd/MM/yy") != "01/01/01")
                {
                    RetVal = Edl256.Helper.DateToMM_YYYY(_vtodate);
                }
                return RetVal;
            }
        }
        public int Quantity
        {
            get { return _quantity; }
            set { _quantity = value; RaisePropertyChanged("Quantity");
                RaisePropertyChanged("StrQty");
            }
        }
        public string StrQty
        {
            get
            {
                string RetVal = _quantity.ToString().Trim(); 
                if (RetVal.Length<4)
                {
                    RetVal = _quantity.ToString().Trim().PadLeft(4);
                }
                return RetVal;
            }
        }
        #endregion
    }
    #endregion

    #region dgSerReceiving
    public class dgSerReceiving : Edl256.dgRow
    {
        #region Fields
        private DateTime _credate;
        private string _doctyp;
        private int _docid;
        private string _doc;
        private string _doclet;
        private int _docpto;
        private int _docnum;
        private int _qtyrem;
        private int _qtying;
        private int _qtyapt;
        private int _qtyret;
        #endregion

        #region Properties
        public DateTime CreDate
        {
            get { return _credate; }
            set { _credate = value; RaisePropertyChanged("CreDate"); }
        }
        public string DocTyp
        {
            get { return _doctyp; }
            set { _doctyp = value; RaisePropertyChanged("DocTyp"); }
        }
        public int DocID
        {
            get { return _docid; }
            set { _docid = value; RaisePropertyChanged("DocID"); }
        }
        public string Doc
        {
            get { return _doc; }
            set { _doc = value; RaisePropertyChanged("Doc"); }
        }
        public string DocLet
        {
            get { return _doclet; }
            set { _doclet = value; RaisePropertyChanged("DocLet"); }
        }
        public int DocPto
        {
            get { return _docpto; }
            set { _docpto = value; RaisePropertyChanged("DocPto"); }
        }
        public int DocNum
        {
            get { return _docnum; }
            set
            {
                _docnum = value; RaisePropertyChanged("DocNum");
                RaisePropertyChanged("DocFull");
            }
        }
        public string DocFull
        {
            get
            {
                string RetVal = "";
                if (!String.IsNullOrEmpty(_doc) & !String.IsNullOrEmpty(_doclet))
                {
                    RetVal = _doc + _doclet + Edl256.Helper.StrZero(_docpto, 5) + Edl256.Helper.StrZero(_docnum, 8);
                }
                return RetVal;
            }
        }
        public int QtyRem
        {
            get { return _qtyrem; }
            set
            {
                _qtyrem = value; RaisePropertyChanged("QtyRem");
                RaisePropertyChanged("QtyPen");
                RaisePropertyChanged("QtyFal");
            }
        }
        public int QtyIng
        {
            get { return _qtying; }
            set
            {
                _qtying = value; RaisePropertyChanged("QtyIng");
                RaisePropertyChanged("QtyPen");
                RaisePropertyChanged("QtyFal");
            }
        }
        public int QtyPen
        {
            get
            {
                int RetVal = _qtyrem - _qtying;
                return RetVal;
            }
        }
        public int QtyApt
        {
            get { return _qtyapt; }
            set
            {
                _qtyapt = value; RaisePropertyChanged("QtyApt");
                RaisePropertyChanged("QtyFal");
                RaisePropertyChanged("Flag");
            }
        }
        public int QtyRet
        {
            get { return _qtyret; }
            set
            {
                _qtyret = value; RaisePropertyChanged("QtyRet");
                RaisePropertyChanged("QtyFal");
                RaisePropertyChanged("Flag");
            }
        }
        public int QtyFal
        {
            get
            {
                int RetVal = _qtyrem - _qtying - _qtyapt - _qtyret;
                return RetVal;
            }
        }

        public string Flag
        {
            get
            {
                string retval = "";
                retval = _qtyrem - _qtying > _qtyapt + _qtyret ? _qtyapt + _qtyret > 0 ? "yellow" : "red" : " ";
                return retval;
            }
        }
        #endregion

        public int ProductID;
        public int BatchID;
    }
    #endregion

    #region dgSerProduct
    public class dgSerProduct : Edl256.dgDocDetail
    {
        #region Fields
        private string _productbatch;
        private string _productserie;
        private string _labelcode = "";
        private int _serialid;
        private int _packid;
        private int _quantity;
        private bool _retained;
        #endregion

        #region Properties
        public string LabelCode
        {
            get { return _labelcode; }
            set
            {
                _labelcode = value; RaisePropertyChanged("LabelCode");
                RaisePropertyChanged("TraceCode");
                RaisePropertyChanged("LabelGS1");
            }
        }
        public string ProductBatch
        {
            get { return _productbatch; }
            set
            {
                _productbatch = value; RaisePropertyChanged("ProductBatch");
                RaisePropertyChanged("TraceCode");
                RaisePropertyChanged("LabelGS1");
            }
        }
        public string ProductSerie
        {
            get { return _productserie; }
            set
            {
                _productserie = value; RaisePropertyChanged("ProductSerie");
                RaisePropertyChanged("TraceCode");
                RaisePropertyChanged("LabelGS1");
            }
        }
        public string LabelGS1
        {
            get
            {
                string RetVal = "";
                if (!String.IsNullOrEmpty(ProductBatch) & !String.IsNullOrEmpty(ProductSerie))
                    RetVal = Edl256.Helper.GS1Code(_labelcode, ProductSerie.Length, ProductBatch.Length);
                return RetVal;
            }
        }
        public string TraceCode
        {
            get
            {
                string RetVal = "";
                if (!String.IsNullOrEmpty(ProductBatch) & !String.IsNullOrEmpty(ProductSerie))
                    RetVal = Edl256.Helper.TraceCode(_labelcode, ProductSerie.Length, ProductBatch.Length);
                return RetVal;
            }
        }
        public int SerialID
        {
            get { return _serialid; }
            set { _serialid = value; RaisePropertyChanged("SerialID"); }
        }
        public int PackID
        {
            get { return _packid; }
            set { _packid = value; RaisePropertyChanged("PackID"); }
        }
        public int Quantity
        {
            get { return _quantity; }
            set { _quantity = value; RaisePropertyChanged("Quantity"); }
        }
        public bool Retained
        {
            get { return _retained; }
            set { _retained = value; RaisePropertyChanged("Retained");
                RaisePropertyChanged("Flag");
            }
        }
        public string Flag
        {
            get
            {
                return _retained ? "orange" : "";
            }
        }
        #endregion

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return LabelCode.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {

            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "LabelCode":
                    if (string.IsNullOrEmpty(LabelCode))
                        ErrorMsg = "LA LECTURA DE LA ETIQUETA NO PUEDE QUEDAR VACIA";
                    break;
                case "IsInvalid":
                    if (IsInvalid)
                        ErrorMsg = MsgInvalid;
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region rgProdSerial
    public class rgProdSerial : Edl256.cmRegs
    {
        #region Fields
        private bool _retained;
        private int _doccauseid;
        private string _note;
        private int _stockid;
        private int _warehid;
        private int _productid;
        private string _detail;
        private string _gtin;
        private string _gln;
        private string _barcode;
        private string _troquel;
        private int _batchid;
        private string _batch;
        private DateTime _vtodate;
        private DateTime _eladate;
        private bool _serialized;
        private bool _sntinf;
        private bool _labelled;
        private bool _genbatch;
        private bool _genpack;
        private bool _setpack;
        private int _unititem;
        private int _unitpack;
        private string _labelgs1;
        private string _serie;
        private string _ing;
        private int _ingid;
        #endregion

        #region Properties
        public bool Retained
        {
            get { return _retained; }
            set { _retained = value; RaisePropertyChanged("Retained"); }
        }
        public int DocCauseID
        {
            get { return _doccauseid; }
            set { _doccauseid = value; RaisePropertyChanged("DocCauseID"); }
        }
        public string Note
        {
            get { return _note; }
            set { _note = value; RaisePropertyChanged("Note"); }
        }
        public int StockID
        {
            get { return _stockid; }
            set { _stockid = value; RaisePropertyChanged("StockID"); }
        }
        public int WarehID
        {
            get { return _warehid; }
            set { _warehid = value; RaisePropertyChanged("WarehID"); }
        }
        public int ProductID
        {
            get { return _productid; }
            set { _productid = value; RaisePropertyChanged("ProductID"); }
        }
        public string Detail
        {
            get { return _detail; }
            set { _detail = value; RaisePropertyChanged("Detail"); }
        }
        public string Gtin
        {
            get { return _gtin; }
            set { _gtin = value; RaisePropertyChanged("Gtin"); }
        }
        public string Gln
        {
            get { return _gln; }
            set { _gln = value; RaisePropertyChanged("Gln"); }
        }
        public string BarCode
        {
            get { return _barcode; }
            set { _barcode = value; RaisePropertyChanged("BarCode"); }
        }
        public string Troquel
        {
            get { return _troquel; }
            set { _troquel = value; RaisePropertyChanged("Troquel"); }
        }
        public string Batch
        {
            get { return _batch; }
            set { _batch = value; RaisePropertyChanged("Batch"); }
        }
        public int BatchID
        {
            get { return _batchid; }
            set { _batchid = value; RaisePropertyChanged("BatchID"); }
        }
        public DateTime VtoDate
        {
            get { return _vtodate; }
            set
            {
                _vtodate = value; RaisePropertyChanged("VtoDate");
                RaisePropertyChanged("ExpDate");
            }
        }
        public string ExpDate
        {
            get
            {
                string RetVal = "";
                if (_vtodate != null && _vtodate.ToString("dd/MM/yy") != "01/01/01")
                {
                    RetVal = Edl256.Helper.DateToYYMM(_vtodate);
                }
                return RetVal;
            }
        }
        public DateTime ElaDate
        {
            get { return _eladate; }
            set { _eladate = value; RaisePropertyChanged("ElaDate"); }
        }
        public bool Serialized
        {
            get { return _serialized; }
            set { _serialized = value; RaisePropertyChanged("Serialized"); }
        }
        public bool SNTInf
        {
            get { return _sntinf; }
            set { _sntinf = value; RaisePropertyChanged("SNTInf"); }
        }
        public bool Labelled
        {
            get { return _labelled; }
            set { _labelled = value; RaisePropertyChanged("Labelled"); }
        }
        public bool GenBatch
        {
            get { return _genbatch; }
            set { _genbatch = value; RaisePropertyChanged("GenBatch"); }
        }
        public bool GenPack
        {
            get { return _genpack; }
            set { _genpack = value; RaisePropertyChanged("GenPack"); }
        }
        public bool SetPack
        {
            get { return _setpack; }
            set { _setpack = value; RaisePropertyChanged("SetPack"); }
        }
        public int UnitItem
        {
            get { return _unititem; }
            set { _unititem = value; RaisePropertyChanged("UnitItem"); }
        }
        public int UnitPack
        {
            get { return _unitpack; }
            set { _unitpack = value; RaisePropertyChanged("UnitPack"); }
        }
        public string LabelGS1
        {
            get { return _labelgs1; }
            set { _labelgs1 = value; RaisePropertyChanged("LabelGS1"); }
        }
        public string Serie
        {
            get { return _serie; }
            set { _serie = value; RaisePropertyChanged("Serie");
                RaisePropertyChanged("SerieLength");
            }
        }
        public string Ing
        {
            get { return _ing; }
            set { _ing = value; RaisePropertyChanged("Ing"); }
        }
        public int IngID
        {
            get { return _ingid; }
            set { _ingid = value; RaisePropertyChanged("IngID"); }
        }

        public int SepUno;
        public int SepDos;
        #endregion

        #region Varios
        private int _htypeid;
        private int _ctypeid;
        private int _stypeid;
        private string _laboratoryname;
        private string _drugname;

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
        public string StockName { get; set; }
        public int HTypeID
        {
            get { return _htypeid; }
            set
            {
                _htypeid = value;
                RaisePropertyChanged("HTypeID");
                RaisePropertyChanged("SaleType");
            }
        }
        public string SaleType
        {
            get
            {
                return Edl256.Helper.GetSaleType(_htypeid);
            }
        }
        public int STypeID
        {
            get { return _stypeid; }
            set { _stypeid = value; RaisePropertyChanged("STypeID"); }
        }
        public int CTypeID
        {
            get { return _ctypeid; }
            set
            {
                _ctypeid = value;
                RaisePropertyChanged("CTypeID");
                RaisePropertyChanged("PscLet");
                RaisePropertyChanged("EstLet");
            }
        }
        public string PscLet
        {
            get
            {
                string RetVal = "";
                switch (_ctypeid)
                {
                    case 2:
                        RetVal = "II";
                        break;
                    case 3:
                        RetVal = "III";
                        break;
                    case 4:
                        RetVal = "IV";
                        break;
                }
                return RetVal;
            }
        }
        public string EstLet
        {
            get
            {
                string RetVal = "";
                switch (_ctypeid)
                {
                    case 5:
                        RetVal = "I";
                        break;
                    case 6:
                        RetVal = "II";
                        break;
                    case 7:
                        RetVal = "III";
                        break;
                }
                return RetVal;
            }
        }
        #endregion

        #region Temperatura
        private int _ctempid;
        private string _ctempname;
        private string _ctempnote;
        public int CTempID
        {
            get { return _ctempid; }
            set
            {
                _ctempid = value;
                RaisePropertyChanged("CTempID");
                RaisePropertyChanged("CTempLet");
            }
        }
        public string CTempName
        {
            get { return _ctempname; }
            set
            {
                _ctempname = value;
                RaisePropertyChanged("CTempName");
                RaisePropertyChanged("CTempLet");
            }
        }
        public string CTempLet
        {
            get
            {
                string RetVal = "";
                switch (_ctempid)
                {
                    case 1:
                        RetVal = "";
                        break;
                    case 2:
                        RetVal = "F";
                        break;
                    case 3:
                        RetVal = "C";
                        break;
                    default:
                        if (!String.IsNullOrEmpty(_ctempname))
                            RetVal = _ctempname.Substring(0, 1);
                        break;
                }
                return RetVal;
            }
        }
        public string CTempNote
        {
            get { return _ctempnote; }
            set
            {
                _ctempnote = value;
                RaisePropertyChanged("CTempNote");
            }
        }
        #endregion

        #region ProdBatch
        private int _batchcopies;
        private int _batchquantity;
        public int BatchCopies
        {
            get { return _batchcopies; }
            set { _batchcopies = value; RaisePropertyChanged("BatchCopies"); }
        }
        public int BatchQuantity
        {
            get { return _batchquantity; }
            set { _batchquantity = value; RaisePropertyChanged("BatchQuantity"); }
        }
        #endregion
    }
    #endregion

    #region cmRegProdSerial
    public class cmRegProdSerial : rgProdSerial
    {
        #region Product
        private string _productname = "";
        public string ProductName
        {
            get { return _productname; }
            set
            {
                _productname = value; RaisePropertyChanged("ProductName");
                if (String.IsNullOrEmpty(_productname))
                {
                    ProductID = 0;
                    Detail = "";
                    Gtin = "";
                    BarCode = "";
                    Troquel = "";
                    BatchID = 0;
                    Batch = "";
                    VtoDate = new DateTime(2001, 01, 01);
                    ElaDate = new DateTime(2001, 01, 01);
                    Labelled = false;
                    Serialized = false;
                    SNTInf = false;
                    GenBatch = false;
                    GenPack = false;
                    UnitPack = 0;
                    LabelGS1 = "";
                    Serie = "";
                    Gln = "";
                    SepUno = 0;
                    SepDos = 0;
                    HTypeID = 0;
                    CTypeID = 0;
                    CTempID = 0;
                    STypeID = 0;
                    WarehID = 0;
                    ResetList();
                }
            }
        }
        #endregion

        public bool AddIngreso { get; set; }

        public int PackCount = 0;

        public List<EdlDRO.enGS1Sep> GS1Separators = new List<EdlDRO.enGS1Sep>();
        public List<EdlDRO.enTraceCode> ActSerials = new List<EdlDRO.enTraceCode>();
        public Edl256.FullObservableCollection<dgSerReceiving> Receivings = new Edl256.FullObservableCollection<dgSerReceiving>();
        public Edl256.FullObservableCollection<dgSerProduct> Products = new Edl256.FullObservableCollection<dgSerProduct>();
        public EdlDRO.cmProdPack ProdPack = new cmProdPack();

        private string _printerlab;
        public string PrinterLab
        {
            get { return _printerlab; }
            set { _printerlab = value; RaisePropertyChanged("PrinterLab"); }
        }

        public cmRegProdSerial()
        {
            Receivings.CollectionChanged += Receivings_CollectionChanged;
            Products.CollectionChanged += Products_CollectionChanged;
        }

        #region Receivings_CollectionChanged
        private void Receivings_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQtyRem");
            RaisePropertyChanged("SumQtyIng");
            RaisePropertyChanged("SumQtyPen");
            UpdSumQtyIng();
        }

        public void UpdSumQtyIng()
        {
            RaisePropertyChanged("SumQtyApt");
            RaisePropertyChanged("SumQtyRet");
            RaisePropertyChanged("SumQtyFal");
            RaisePropertyChanged("FlagOrd");
        }
        public int SumQtyRem
        {
            get { return Receivings.Select(x => x.QtyRem).Sum(); }
        }
        public int SumQtyIng
        {
            get { return Receivings.Select(x => x.QtyIng).Sum(); }
        }
        public int SumQtyPen
        {
            get { return Receivings.Select(x => x.QtyPen).Sum(); }
        }
        public int SumQtyApt
        {
            get { return Receivings.Select(x => x.QtyApt).Sum(); }
        }
        public int SumQtyRet
        {
            get { return Receivings.Select(x => x.QtyRet).Sum(); }
        }
        public bool Incidence
        {
            get { return Receivings.Select(x => x.QtyRet).Sum() > 0 ? true : false; }
        }
        public int SumQtyFal
        {
            get { return Receivings.Select(x => x.QtyFal).Sum(); }
        }
        public string FlagOrd
        {
            get
            {
                return Receivings.Select(x => x.QtyApt + x.QtyRet).Sum() > 0 ?
                    (Receivings.Select(x => x.QtyFal).Sum() == 0 ? "r" : "y") : "";
            }
        }
        #endregion

        #region Products_CollectionChanged
        private void Products_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SupQuantity");
            RaisePropertyChanged("SumQuantity");
            if (Receivings.Count > 0 & Products.Count > 0)
            {
                RaisePropertyChanged("SumQtyApt");
                RaisePropertyChanged("SumQtyRet");
                RaisePropertyChanged("SumQtyFal");
                RaisePropertyChanged("FlagOrd");
            }
        }
        public int SupQuantity
        {
            get { return Products.Where(x => x.PackID != 0).GroupBy(x => x.PackID).ToList().Count; }
        }
        public int SumQuantity
        {
            get { return Products.Select(x => x.Quantity).Sum(); }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Receivings != null) Receivings.Clear();
            if (Products != null) Products.Clear();
            if (GS1Separators != null) GS1Separators.Clear();
            if (ActSerials != null) ActSerials.Clear();
        }
        #endregion

        #region ItemsList
        public override void ItemsList()
        {
            for (int i = 0; i < Products.Count; i++)
            {
                Products[i].Item = i + 1;
            }
        }
        #endregion
    }
    #endregion

    #region xmRegProdSerial
    public class enProdSeries
    {
        public string LabelCode { get; set; }
        public string TraceCode { get; set; }
        public string DocTyp { get; set; }
        public int DocID { get; set; }
        public bool Retained { get; set; }
    }
    public class xmRegProdSerial : rgProdSerial
    {
        public bool Incidence { get; set; }
        public new string ExpDate { get; set; }
        public List<dgSerReceiving> Receivings = new List<dgSerReceiving>();
        public List<enProdSeries> Products = new List<enProdSeries>();
    }
    #endregion
}
