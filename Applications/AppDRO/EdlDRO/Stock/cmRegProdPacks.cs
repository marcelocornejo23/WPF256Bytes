using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    #region dgSerProdSerial
    public class dgSerProdSerial : EdlDRO.dgProdSerDetail
    {
        private int _quantity;
        private bool _approvedpro;
        private bool _approvedexp;
        private bool _approvedqty;
        private bool _qtyfocus;
        private int _qtydes;

        #region Properties
        public int Quantity
        {
            get { return _quantity; }
            set { _quantity = value; RaisePropertyChanged("Quantity"); }
        }
        public int QtyDes
        {
            get { return _qtydes; }
            set { _qtydes = value; RaisePropertyChanged("QtyDes"); }
        }
        public bool ApprovedPro
        {
            get { return _approvedpro; }
            set { _approvedpro = value; RaisePropertyChanged("ApprovedPro"); }
        }
        public bool ApprovedExp
        {
            get { return _approvedexp; }
            set { _approvedexp = value; RaisePropertyChanged("ApprovedExp"); }
        }
        public bool ApprovedQty
        {
            get { return _approvedqty; }
            set { _approvedqty = value; RaisePropertyChanged("ApprovedQty"); }
        }
        public bool QtyFocus
        {
            get { return _qtyfocus; }
            set { _qtyfocus = value; RaisePropertyChanged("QtyFocus"); }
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
                case "BatchID":
                    if (BatchID == 0 & ProductID != 0)
                        ErrorMsg = "DEBE ESPECIFICAR EL LOTE";
                    break;
                case "WarehID":
                    if (WarehID > 0)
                    {
                        if (WarehID == 7 || WarehID == 8)
                        {
                            // distribucion y automatico
                        }
                        else
                            ErrorMsg = "DEBE PERTENECER AL DEPOSITO DE DISTRIBUCION";
                    }
                    break;
                case "Quantity":
                    if (ApprovedExp & QtyFocus & (Quantity > QtyDisp || Quantity < 1))
                        ErrorMsg = "LA CANTIDAD DEBE SER MAYOR QUE CERO " + Environment.NewLine + "Y MENOR O IGUAL AL STOCK DISPONIBLE";
                    break;
                case "ApprovedPro":
                    if (!ApprovedPro & Quantity > 0)
                        ErrorMsg = "ESTE PRODUCTO NO FUE SOLICITADO";
                    break;
                case "ApprovedExp":
                    if (!ApprovedExp & Quantity > 0)
                        ErrorMsg = "ESTE VENCIMIENTO NO FUE SOLICITADO";
                    break;
                case "ApprovedQty":
                    if (ApprovedExp & QtyFocus & !ApprovedQty & Quantity > 0)
                        ErrorMsg = QtyDes == 0 ? "ESTE PRODUCTO YA FUE COMPLETADO" :
                            "LAS CANTIDAD INGRESADA SUPERA A LAS UNIDADES PENDIENTES DE ESTE PRODUCTO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return PackID.ToString() + "*" + ProductID.ToString() + "*" +
                    BatchID.ToString() + "*" + WarehID.ToString() + "*" +
                    (SerialID != 0 ? SerialID.ToString() : Item.ToString());
            }
        }
        #endregion

        #region Unique
        public string Unique
        {
            get
            {
                return PackID.ToString() + "*" + ProductID.ToString() + "*" +
                    BatchID.ToString() + "*" + WarehID.ToString() + "*" + SerialID.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region rgProdSerial
    public class rgProdPack : Edl256.cmRegs
    {
        #region Fields
        private int _stockid;
        private int _warehid;
        private int _productid;
        private string _productname;
        private string _detail;
        private int _batchid;
        private string _batch;
        private DateTime _vtodate;
        private bool _genpack;
        private bool _setpack;
        private int _unitpack;
        #endregion

        #region Properties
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
        public int UnitPack
        {
            get { return _unitpack; }
            set { _unitpack = value; RaisePropertyChanged("UnitPack"); }
        }
        #endregion

        #region Varios
        private int _htypeid;
        private int _ctypeid;
        private int _stypeid;
        private int _ctempid;
        private string _ctempname;
        private string _ctempnote;
        public string LaboratoryName { get; set; }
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
                }
                return RetVal;
            }
        }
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
                        RetVal = "N";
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
            set { _ctempnote = value; RaisePropertyChanged("CTempNote"); }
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
    }
    #endregion

    #region cmRegProdSerial
    public class cmRegProdPack : rgProdPack
    {
        #region Serie
        private int _serialid;
        public int SerialID
        {
            get { return _serialid; }
            set
            {
                _serialid = value; RaisePropertyChanged("SerialID");
                if (SerialID==0)
                {
                    ProductID = 0;
                    Detail = "";
                    BatchID = 0;
                    Batch = "";
                    VtoDate = new DateTime(2001, 01, 01);
                    UnitPack = 0;
                    StockID = 0;
                    WarehID = 0;
                    ResetList();
                }
            }
        }
        #endregion

        public int PackCount = 0;

        public List<EdlDRO.enGS1Sep> GS1Separators = new List<EdlDRO.enGS1Sep>();
        public Edl256.FullObservableCollection<dgSerProdSerial> Products = new Edl256.FullObservableCollection<dgSerProdSerial>();
        public EdlDRO.enProdPack ProdPack = new enProdPack();

        private string _printerlab;
        public string PrinterLab
        {
            get { return _printerlab; }
            set { _printerlab = value; RaisePropertyChanged("PrinterLab"); }
        }

        public cmRegProdPack()
        {
            Products.CollectionChanged += Products_CollectionChanged;
        }

        #region Products_CollectionChanged
        private void Products_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SupQuantity");
            RaisePropertyChanged("SumQuantity");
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
            if (Products != null) Products.Clear();
            if (GS1Separators != null) GS1Separators.Clear();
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

    #region xmRegProdPack
    public class enProdPacks
    {
       public int SerialID { get; set; }
    }
    public class xmRegProdPack : rgProdPack
    {
        public List<enProdPacks> Products = new List<enProdPacks>();
    }
    #endregion
}
