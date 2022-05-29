using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    #region enWordkOrderDes
    public class enWorkOrderDes : Edl256.cmBaseINPC
    {
        public bool Proc;
        public int DocID;
        public DateTime DocDate;
        public int DocCauseID;
        public string DocCauseName;
        public int SupplierID;
        public string SupplierName;
        public string CityName;
        public string Address;
        public string PostalCode;
        public string Cuit;
        public string IvaName;
        public int StockID;
        public int Priority;
        public bool Recall;
        public int DOrdTypeID;
        public string DOrdTypeName;
        public int PackID;
        public string LabelPack;
        public int ProductID;
        public string ProductName;
        public string Detail;
        public int LaboratoryID;
        public string LaboratoryName;
        public string BarCode;
        public int BatchID;
        public string BatchName;
        public DateTime VtoDate;
        public int SerialID;
        public string TraceCode;
        public string LabelCode;
        public int SerieLength;
        public int UnitItem;
        public bool SNTInf;
        public int CTypeID;
        public int HTypeID;
        public int STypeID;
        public int QtyOrd;
        public int QtyDes;
        public int EventTypeID;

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
    }
    #endregion

    #region cmWorkOrdDes
    public class cmWorkOrderDev : enWorkOrderDes
    {
        public Edl256.FullObservableCollection<cmDocDestruction> Orders = new Edl256.FullObservableCollection<cmDocDestruction>();
    }
    #endregion

    #region dgDestruction
    public class dgDestruction : Edl256.dgRowDocPrn
    {
        #region Fields
        private int _stockid;
        private int _eventtypeid;
        private string _description;
        private int _priority;
        private int _coldtype;
        private int _qtyord;
        private int _qtydes;
        #endregion

        #region Properties
        public string Description
        {
            get { return _description; }
            set { _description = value; RaisePropertyChanged("Description"); }
        }
        public int EventTypeID
        {
            get { return _eventtypeid; }
            set { _eventtypeid = value; RaisePropertyChanged("EventTypeID"); }
        }
        public int StockID
        {
            get { return _stockid; }
            set { _stockid = value; RaisePropertyChanged("StockID"); }
        }
        public int ColdType
        {
            get { return _coldtype; }
            set { _coldtype = value; RaisePropertyChanged("ColdType"); }
        }
        public int Priority
        {
            get { return _priority; }
            set { _priority = value; RaisePropertyChanged("Priority"); }
        }
        public int QtyOrd
        {
            get { return _qtyord; }
            set
            {
                _qtyord = value;
                RaisePropertyChanged("QtyOrd");
                RaisePropertyChanged("QtyFal");
                RaisePropertyChanged("Flag");
            }
        }
        public int QtyDes
        {
            get { return _qtydes; }
            set
            {
                _qtydes = value;
                RaisePropertyChanged("QtyDes");
                RaisePropertyChanged("QtyFal");
                RaisePropertyChanged("Flag");
            }
        }
        public int QtyFal
        {
            get
            {
                int RetVal = _qtyord - _qtydes;
                return RetVal;
            }
        }

        public string Flag
        {
            get
            {
                string retval = "";
                retval = _qtyord > _qtydes ? _qtydes > 0 ? "yellow" : "red" : " ";
                return retval;
            }
        }
        #endregion
    }
    #endregion

    #region dgOrdDes
    public class dgOrdDes : Edl256.dgRow
    {
        private int _docid;
        private string _description;
        private bool _recall;
        private bool _proc;
        private int _qtyord;
        private int _qtydes;
        public int DocID
        {
            get { return _docid; }
            set
            {
                _docid = value;
                RaisePropertyChanged("DocID");
                RaisePropertyChanged("UniqueID");
            }
        }

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return DocID.ToString();
            }
        }
        #endregion
        public string Description
        {
            get { return _description; }
            set { _description = value; RaisePropertyChanged("Description"); }
        }
        public bool Recall
        {
            get { return _recall; }
            set { _recall = value; RaisePropertyChanged("Recall"); }
        }
        public bool Proc
        {
            get { return _proc; }
            set
            {
                _proc = value; RaisePropertyChanged("Proc");
                RaisePropertyChanged("QtyFal");
                RaisePropertyChanged("Flag");
            }
        }
        public int QtyOrd
        {
            get { return _qtyord; }
            set
            {
                _qtyord = value;
                RaisePropertyChanged("QtyOrd");
                RaisePropertyChanged("QtyFal");
                RaisePropertyChanged("Flag");
            }
        }
        public int QtyDes
        {
            get { return _qtydes; }
            set
            {
                _qtydes = value;
                RaisePropertyChanged("QtyDes");
                RaisePropertyChanged("QtyFal");
                RaisePropertyChanged("Flag");
            }
        }
        public int QtyFal
        {
            get
            {
                int RetVal = _proc ? _qtyord - _qtydes : 0;
                return RetVal;
            }
        }

        public string Flag
        {
            get
            {
                string retval = "";
                if (_proc)
                    retval = _qtyord > _qtydes ? _qtydes > 0 ? "yellow" : "red" : " ";
                else
                    retval = "gray";
                return retval;
            }
        }
    }
    #endregion

    #region dgProdOrdDes
    public class dgProdOrdDes : Edl256.dgRow
    {
        public int WarehID = 10;
        private int _qtyord;
        private int _qtydes;

        #region Products
        private int _productid;
        private string _productname;
        private string _detail;
        private string _barcode;
        public int ProductID
        {
            get { return _productid; }
            set { _productid = value; RaisePropertyChanged("ProductID"); }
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
                string RetVal = "";
                if (!String.IsNullOrEmpty(_productname))
                    RetVal = _productname.Trim() + (!String.IsNullOrEmpty(_detail) ? " " + _detail : "");
                return RetVal;
            }
        }

        public string BarCode
        {
            get { return _barcode; }
            set { _barcode = value; RaisePropertyChanged("BarCode"); }
        }
        #endregion

        #region Lote
        public bool AddNewBatch;
        private int _batchid;
        private string _batch = "";
        private DateTime _vtodate;
        private string _expdate = "";
        public int BatchID
        {
            get { return _batchid; }
            set
            {
                _batchid = value;
                RaisePropertyChanged("BatchID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string Batch
        {
            get { return _batch; }
            set
            {
                _batch = value;
                RaisePropertyChanged("Batch");
                RaisePropertyChanged("BatchLength");
                RaisePropertyChanged("LabelGS1");
            }
        }
        public int BatchLength
        {
            get
            {
                int RetVal = 0;
                if (!String.IsNullOrEmpty(_batch))
                {
                    RetVal = _batch.Length;
                }
                return RetVal;
            }
        }
        public DateTime VtoDate
        {
            get { return _vtodate; }
            set
            {
                _vtodate = value;
                RaisePropertyChanged("VtoDate");
                RaisePropertyChanged("ExpDate");
            }
        }
        public string ExpDate
        {
            get
            {
                if (_vtodate != null && _vtodate.ToString("dd/MM/yy") != "01/01/01")
                {
                    _expdate = Edl256.Helper.DateToYYMM(_vtodate);
                }
                return _expdate;
            }
            set
            {
                _expdate = value;
                RaisePropertyChanged("ExpDate");
            }
        }
        #endregion

        #region Serie
        private int _serialid;
        private string _tracecode;
        private string _labelcode;
        private int _serielength;
        private int _unititem;
        public int SerialID
        {
            get { return _serialid; }
            set
            {
                _serialid = value;
                RaisePropertyChanged("SerialID");
                RaisePropertyChanged("Label");
                RaisePropertyChanged("LabelGS1");
                RaisePropertyChanged("TraceGS1");
                RaisePropertyChanged("FlagLabel");
                RaisePropertyChanged("UniqueID");
            }
        }
        public int SerieLength
        {
            get { return _serielength; }
            set
            {
                _serielength = value;
                RaisePropertyChanged("SerieLength");
                RaisePropertyChanged("LabelGS1");
            }
        }
        public int UnitItem
        {
            get { return _unititem; }
            set { _unititem = value; RaisePropertyChanged("UnitItem"); }
        }
        public string TraceCode
        {
            get { return _tracecode; }
            set
            {
                _tracecode = value;
                RaisePropertyChanged("TraceCode");
                RaisePropertyChanged("TraceGS1");
            }
        }
        public string LabelCode
        {
            get { return _labelcode; }
            set
            {
                _labelcode = value;
                RaisePropertyChanged("LabelCode");
                RaisePropertyChanged("Label");
            }
        }

        public string Label
        {
            get
            {
                string RetVal = "";
                if (PackID != 0)
                    RetVal = _labelpack;
                else
                {
                    if (SerialID != 0)
                        RetVal = _labelcode;
                    else
                        RetVal = BarCode;
                }
                return RetVal;
            }
        }

        public string TraceGS1
        {
            get
            {
                string RetVal = "";
                if (PackID != 0)
                    RetVal = Edl256.Helper.GS1Code(_labelpack);
                else
                {
                    if (SerialID != 0)
                        RetVal = Edl256.Helper.GS1Code(_tracecode);
                    else
                        RetVal = BarCode;
                }
                return RetVal;
            }
        }
        public string LabelGS1
        {
            get
            {
                string RetVal = "";
                if (PackID != 0)
                    RetVal = Edl256.Helper.GS1Code(_labelpack);
                else
                {
                    if (SerialID != 0)
                        RetVal = Edl256.Helper.GS1Code(_labelcode, SerieLength, BatchLength);
                    else
                        RetVal = BarCode;
                }
                return RetVal;
            }
        }

        public int FlagLabel
        {
            get
            {
                int RetVal = 0;
                if (PackID != 0)
                    RetVal = 3;
                else
                {
                    if (SerialID != 0)
                        RetVal = 2;
                    else
                        RetVal = BarCode != "" ? 1 : 0;
                }
                return RetVal;
            }
        }
        #endregion

        #region Pack
        private int _packid;
        private string _labelpack;
        public int PackID
        {
            get { return _packid; }
            set
            {
                _packid = value;
                RaisePropertyChanged("PackID");
                RaisePropertyChanged("Label");
                RaisePropertyChanged("LabelGS1");
                RaisePropertyChanged("TraceGS1");
                RaisePropertyChanged("FlagLabel");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string LabelPack
        {
            get { return _labelpack; }
            set
            {
                _labelpack = value;
                RaisePropertyChanged("LabelPack");
                RaisePropertyChanged("Label");
                RaisePropertyChanged("TraceGS1");
            }
        }
        #endregion

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return PackID.ToString() + "*" + ProductID.ToString() + "*" +
                    BatchID.ToString() + "*" + WarehID.ToString() + "*" + SerialID.ToString();
            }
        }
        #endregion

        #region Temp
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
        #endregion
        public int QtyOrd
        {
            get { return _qtyord; }
            set
            {
                _qtyord = value;
                RaisePropertyChanged("QtyOrd");
                RaisePropertyChanged("QtyFal");
                RaisePropertyChanged("Flag");
            }
        }
        public int QtyDes
        {
            get { return _qtydes; }
            set
            {
                _qtydes = value;
                RaisePropertyChanged("QtyDes");
                RaisePropertyChanged("QtyFal");
                RaisePropertyChanged("Flag");
            }
        }
        public int QtyFal
        {
            get
            {
                int RetVal = _qtyord - _qtydes;
                return RetVal;
            }
        }

        public string Flag
        {
            get
            {
                string retval = "";
                retval = _qtyord > _qtydes ? _qtydes > 0 ? "yellow" : "red" : " ";
                return retval;
            }
        }
    }
    #endregion

    #region dgWorkOrdDesProduct
    public class dgWorkOrdDesProduct : EdlDRO.dgProdSerDetail
    {
        private int _quantity;
        private bool _approvedpro;
        private bool _approvedbat;
        private bool _approvedser;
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
        public bool ApprovedBat
        {
            get { return _approvedbat; }
            set { _approvedbat = value; RaisePropertyChanged("ApprovedBat"); }
        }
        public bool ApprovedSer
        {
            get { return _approvedser; }
            set { _approvedser = value; RaisePropertyChanged("ApprovedSer"); }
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
                    if (WarehID > 0 & WarehID != 11)
                        ErrorMsg = "DEBE PERTENECER AL DEPOSITO DE DEV.COMPRAS";
                    break;
                case "Quantity":
                    if (((ApprovedSer & SerialID > 0) || (ApprovedBat & SerialID == 0)) & (Quantity > QtyDisp || Quantity < 1))
                        ErrorMsg = "LA CANTIDAD DEBE SER MAYOR QUE CERO " + Environment.NewLine + "Y MENOR O IGUAL AL STOCK DISPONIBLE";
                    break;
                case "ApprovedPro":
                    if (!ApprovedPro & Quantity > 0)
                        ErrorMsg = "ESTE PRODUCTO NO FUE SOLICITADO";
                    break;
                case "ApprovedBat":
                    if (!ApprovedBat & Quantity > 0)
                        ErrorMsg = "ESTE LOTE NO FUE SOLICITADO";
                    break;
                case "ApprovedSer":
                    if ((!ApprovedSer & SerialID > 0) & Quantity > 0)
                        ErrorMsg = "ESTE SERIE NO FUE SOLICITADA";
                    break;
                case "ApprovedQty":
                    if (((ApprovedSer & SerialID > 0) || (ApprovedBat & SerialID == 0)) & QtyFocus & !ApprovedQty & Quantity > 0)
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

    #region rgDestruction
    public class rgDestruction : EdlDRO.cmDocsStock
    {
        public int Priority;
        public bool Fragile;
        public bool LargeVolumes;

        #region Fields
        private int _supplierid;
        private string _worknum;
        private int _workid;
        private int _agentid;
        private int _carrierid;
        private int _eventtypeid;
        private int _coldtype;
        private string _notedoc;
        private int _remcopies;
        private int _remcopdif;
        private int _rempto;
        private bool _notdispatch;
        #endregion

        #region Properties
        public int SupplierID
        {
            get { return _supplierid; }
            set { _supplierid = value; RaisePropertyChanged("SupplierID"); }
        }
        public string WorkNum
        {
            get { return _worknum; }
            set { _worknum = value; RaisePropertyChanged("WorkNum"); }
        }
        public int WorkID
        {
            get { return _workid; }
            set { _workid = value; RaisePropertyChanged("WorkID"); }
        }
        public int AgentID
        {
            get { return _agentid; }
            set { _agentid = value; RaisePropertyChanged("AgentID"); }
        }
        public int CarrierID
        {
            get { return _carrierid; }
            set { _carrierid = value; RaisePropertyChanged("CarrierID"); }
        }
        public int EventTypeID
        {
            get { return _eventtypeid; }
            set { _eventtypeid = value; RaisePropertyChanged("EventTypeID"); }
        }
        public int ColdType
        {
            get { return _coldtype; }
            set { _coldtype = value; RaisePropertyChanged("ColdType"); }
        }
        public string NoteDoc
        {
            get { return _notedoc; }
            set { _notedoc = value; RaisePropertyChanged("NoteDoc"); }
        }
        public int RemCopies
        {
            get { return _remcopies; }
            set { _remcopies = value; RaisePropertyChanged("RemCopies"); }
        }
        public int RemCopDif
        {
            get { return _remcopdif; }
            set { _remcopdif = value; RaisePropertyChanged("RemCopDif"); }
        }
        public int RemPto
        {
            get { return _rempto; }
            set { _rempto = value; RaisePropertyChanged("RemPto"); }
        }
        public bool NotDispatch
        {
            get { return _notdispatch; }
            set { _notdispatch = value; RaisePropertyChanged("NotDispatch"); }
        }
        #endregion

        #region Varios
        public string SupplierName;
        public string CityName;
        public string Address;
        public string ProvCode;
        public string PostalCode;
        public string Cuit;
        public string IvaName;
        public string AgentName;
        public int AgentCityID;
        public string AgentCityName;
        public string AgentAddress;
        public string AgentAddressNote;
        public string AgentPostalCode;
        public string AgentCuit;
        public string AgentGln;
        public string AgentProvCode;
        public string CarrierName;
        public int CarrierZoneID;
        public string CarrierZoneName;
        #endregion
    }
    #endregion

    #region cmRegDestruction
    public class cmRegDestruction : rgDestruction
    {
        public bool OrdProc;
        public int WarehID = 10;
        public int EventTypeIDDev = 7;
        public int EventTypeIDVto = 23;
        public int EventTypeIDPro = 22;
        public int ShipTypeID = 3;

        public List<enWorkOrderDes> DesOrders = new List<enWorkOrderDes>();
        public Edl256.FullObservableCollection<dgWorkOrdDesProduct> Products = new Edl256.FullObservableCollection<dgWorkOrdDesProduct>();
        public Edl256.FullObservableCollection<dgProductReEnt> ProdReEnt = new Edl256.FullObservableCollection<dgProductReEnt>();
        public Edl256.FullObservableCollection<dgDestruction> Destructions = new Edl256.FullObservableCollection<dgDestruction>();
        public Edl256.FullObservableCollection<dgOrdDes> Orders = new Edl256.FullObservableCollection<dgOrdDes>();
        public Edl256.FullObservableCollection<dgProdOrdDes> ProdOrders = new Edl256.FullObservableCollection<dgProdOrdDes>();
        public List<dgDestructionDetail> DestructionDetails = new List<dgDestructionDetail>();
        public Edl256.FullObservableCollection<dgBoxLabel> dgBoxLabel = new Edl256.FullObservableCollection<dgBoxLabel>();
        public rgPackage Package = new rgPackage();

        private string _printerdoc;
        public string PrinterDoc
        {
            get { return _printerdoc; }
            set { _printerdoc = value; RaisePropertyChanged("PrinterDoc"); }
        }

        private string _printerlab;
        public string PrinterLab
        {
            get { return _printerlab; }
            set { _printerlab = value; RaisePropertyChanged("PrinterLab"); }
        }

        private int _boxes;
        public int Boxes
        {
            get { return _boxes; }
            set { _boxes = value; RaisePropertyChanged("Boxes"); }
        }

        public cmRegDestruction()
        {
            Products.CollectionChanged += Products_CollectionChanged;
            ProdOrders.CollectionChanged += ProdOrders_CollectionChanged;
        }

        #region SetOrders
        public void SetOrders()
        {
            DesOrders.ToList().ForEach(x => x.Proc = false);
            DesOrders.ToList().ForEach(x => x.EventTypeID = 0);
            int QtyDev = 0;
            int QtyVto = 0;
            int QtyPro = 0;
            int PriDev = 0;
            int PriVto = 0;
            int PriPro = 0;
            foreach (dgOrdDes item in Orders.Where(x => x.Proc))
            {
                if (item.Recall)
                {
                    QtyPro += DesOrders.Where(x => x.DocID == item.DocID).Sum(x => x.QtyOrd);
                    DesOrders.Where(x => x.DocID == item.DocID).ToList().ForEach(x => x.Proc = true);
                    DesOrders.Where(x => x.DocID == item.DocID).ToList().ForEach(x => x.EventTypeID = EventTypeIDPro);
                }
                else
                {
                    QtyDev += DesOrders.Where(x => x.DocID == item.DocID && x.VtoDate > DateTime.Now).Sum(x => x.QtyOrd);
                    QtyVto += DesOrders.Where(x => x.DocID == item.DocID && x.VtoDate <= DateTime.Now).Sum(x => x.QtyOrd);
                    DesOrders.Where(x => x.DocID == item.DocID && x.VtoDate > DateTime.Now).ToList().ForEach(x => x.Proc = true);
                    DesOrders.Where(x => x.DocID == item.DocID && x.VtoDate <= DateTime.Now).ToList().ForEach(x => x.Proc = true);
                    DesOrders.Where(x => x.DocID == item.DocID && x.VtoDate > DateTime.Now).ToList().ForEach(x => x.EventTypeID = EventTypeIDDev);
                    DesOrders.Where(x => x.DocID == item.DocID && x.VtoDate <= DateTime.Now).ToList().ForEach(x => x.EventTypeID = EventTypeIDVto);
                }
                DesOrders.Where(x => x.DocID == item.DocID).ToList().ForEach(x => x.Proc = true);
            }
            foreach (enWorkOrderDes item in DesOrders.Where(x => x.Proc == true))
            {
                switch (item.EventTypeID)
                {
                    case 5:
                        if (PriDev == 0 || item.Priority < PriDev)
                            PriDev = item.Priority;
                        break;
                    case 18:
                        if (PriVto == 0 || item.Priority < PriVto)
                            PriVto = item.Priority;
                        break;
                    case 20:
                        if (PriPro == 0 || item.Priority < PriPro)
                            PriPro = item.Priority;
                        break;
                }
            }
            string[] CopList = Edl256.Helper.GetDocCopiesNames(RemCopies, RemCopDif, 0);
            string Copies = CopList[1].ToString();
            Destructions.Clear();
            if (QtyDev > 0) Destructions.Add(new dgDestruction
            {
                DocTip = "RD",
                DocLet = "R",
                StockID = StockID,
                DocPto = RemPto,
                MaxCopies = RemCopies,
                DifCopies = RemCopDif,
                Copies = Copies,
                DocID = 1,
                Description = "DESTRUCCION GENERAL",
                EventTypeID = EventTypeIDDev,
                ColdType = 1,
                Priority = PriDev,
                QtyOrd = QtyDev
            }); ; ;
            if (QtyVto > 0) Destructions.Add(new dgDestruction
            {
                DocTip = "RD",
                DocLet = "R",
                StockID = StockID,
                DocPto = RemPto,
                MaxCopies = RemCopies,
                DifCopies = RemCopDif,
                Copies = Copies,
                DocID = 2,
                Description = "DESTRUCCION POR VENCIMIENTO",
                EventTypeID = EventTypeIDVto,
                ColdType = 1,
                Priority = PriVto,
                QtyOrd = QtyVto
            });
            if (QtyPro > 0) Destructions.Add(new dgDestruction
            {
                DocTip = "RD",
                DocLet = "R",
                StockID = StockID,
                DocPto = RemPto,
                MaxCopies = RemCopies,
                DifCopies = RemCopDif,
                Copies = Copies,
                DocID = 3,
                Description = "DESTRUCCION POR PROHIBICION",
                EventTypeID = EventTypeIDPro,
                ColdType = 1,
                Priority = PriPro,
                QtyOrd = QtyPro
            });
            foreach (dgDestruction item in Destructions)
            {
                Priority = Priority == 0 || item.Priority < Priority ? item.Priority : Priority;
                ColdType = ColdType == 0 ? item.ColdType : (ColdType != item.ColdType ? 3 : ColdType);
            }
            DestructionDetails.Clear();
            List<dgDestructionDetail> oCol = DesOrders.Where(x => x.Proc == true).GroupBy(x => new { x.DocID, x.PackID, x.ProductID, x.BatchID, x.SerialID, x.SNTInf })
                .Select(y => new dgDestructionDetail
                {
                    DocID = y.First().EventTypeID == EventTypeIDDev ? 1 : (y.First().EventTypeID == EventTypeIDVto ? 2 : 3),
                    EventTypeID = y.First().EventTypeID,
                    WarehID = WarehID,
                    StockID = y.First().StockID,
                    PackID = y.First().PackID,
                    ProductID = y.First().ProductID,
                    ProductName = y.First().ProductName,
                    Detail = y.First().Detail,
                    LaboratoryName = y.First().LaboratoryName,
                    BatchID = y.First().BatchID,
                    Batch = y.First().BatchName,
                    VtoDate = y.First().VtoDate,
                    SerieLength = y.First().SerieLength,
                    UnitItem = y.First().UnitItem,
                    SerialID = y.First().SerialID,
                    LabelPack = y.First().LabelPack,
                    BarCode = y.First().BarCode,
                    TraceCode = y.First().TraceCode,
                    LabelCode = y.First().LabelCode,
                    OrdID = y.First().DocID,
                    SNTInf = y.First().SNTInf,
                    CTempID = y.First().CTempID,
                    CTempName = y.First().CTempName,
                    CTempNote = y.First().CTempNote,
                    Quantity = y.Sum(z => z.QtyOrd)
                }).ToList();
            DestructionDetails.AddRange(oCol);
            RaisePropertyChanged("SubQtyOrd");
            RaisePropertyChanged("SubQtyFal");
            RaisePropertyChanged("FlagOrd");
        }

        public int Remitos
        {
            get { return Destructions.Count(); }
        }
        public int SubQtyOrd
        {
            get { return Orders.Where(x => x.Proc).Select(x => x.QtyOrd).Sum(); }
        }
        public int SubQtyFal
        {
            get { return Orders.Where(x => x.Proc).Select(x => x.QtyFal).Sum(); }
        }
        public string FlagOrd
        {
            get
            {
                return Orders.Where(x => x.Proc).Select(x => x.QtyOrd).Sum() > Orders.Select(x => x.QtyDes).Sum() ?
                  Orders.Select(x => x.QtyDes).Sum() > 0 ? "y" : "r" : "";
            }
        }
        #endregion

        #region SetProdOrders
        public void SetProdOrders()
        {
            ProdOrders.Clear();
            ProdOrders.AddRange(DesOrders.Where(x => x.Proc).GroupBy(x => new { x.ProductID, x.BatchID, x.SerialID })
                .Select(y => new dgProdOrdDes
                {
                    PackID = y.First().PackID,
                    LabelPack = y.First().LabelPack,
                    ProductID = y.First().ProductID,
                    ProductName = y.First().ProductName,
                    Detail = y.First().Detail,
                    BarCode = y.First().BarCode,
                    CTempID = y.First().CTempID,
                    CTempName = y.First().CTempName,
                    CTempNote = y.First().CTempNote,
                    BatchID = y.First().BatchID,
                    Batch = y.First().BatchName,
                    VtoDate = y.First().VtoDate,
                    SerialID = y.First().SerialID,
                    LabelCode = y.First().LabelCode,
                    TraceCode = y.First().TraceCode,
                    SerieLength = y.First().SerieLength,
                    UnitItem = y.First().UnitItem,
                    QtyOrd = DesOrders.Where(x => x.ProductID == y.First().ProductID & x.BatchID == y.First().BatchID & x.SerialID == y.First().SerialID).Sum(x => x.QtyOrd)
                }).ToList().OrderBy(x => x.ProdDesc).ThenBy(x => x.Batch).ThenBy(x => x.TraceGS1));
        }
        #endregion

        #region SetWorkDocs
        public void SetWorkDocs()
        {
            Boxes = 1;
            for (int i = 0; i < Destructions.Count; i++)
            {
                if (Destructions[i].ColdType > 1 || Destructions[i].QtyFal == 0)
                {
                    Boxes = 2;
                }
            }
            dgBoxLabel.Clear();
            dgBoxLabel oLab = new dgBoxLabel();
            oLab.CarrierID = CarrierID;
            oLab.CarrierName = CarrierName;
            oLab.Boxes = Boxes;
            oLab.Print = true;
            dgBoxLabel.Add(oLab);

            int alternationindex = 0;
            int index = 0;
            foreach (dgDestruction item in Destructions)
            {
                index++;
                item.Item = index;
                item.AlternationIndex = alternationindex;
                alternationindex = alternationindex == 0 ? 1 : 0;
            }
            RaisePropertyChanged("SubQtyRem");
        }
        #endregion

        #region SetPackage
        public void SetPackage()
        {
            Package.Boxes = Boxes;
            Package.EntityID = SupplierID;
            Package.EntityName = SupplierName;
            Package.ShipTypeID = ShipTypeID;

            Package.CarrierID = CarrierID;
            Package.CarrierName = CarrierName;
            Package.CarrierZoneID = CarrierZoneID;
            Package.CarrierZoneName = CarrierZoneName;

            Package.Priority = Priority;
            Package.ColdType = ColdType;
            Package.Note = "";

            Package.AgentID = AgentID;
            Package.AgentName = AgentName;
            Package.Address = AgentAddress;
            Package.AddressNote = AgentAddressNote;
            Package.CityID = AgentCityID;
            Package.CityName = AgentCityName;
            Package.PostalCode = AgentPostalCode;
            Package.ProvCode = AgentProvCode;

            Package.Docs = "";
            foreach (dgDestruction item in Destructions.Where(x => x.DocNum > 0))
            {
                if (!String.IsNullOrEmpty(Package.Docs))
                    Package.Docs += ",";
                Package.Docs += item.DocLet + "-" +
                    Edl256.Helper.StrZero(item.DocPto, 2) + "-" +
                    Edl256.Helper.StrZero(item.DocNum, 8);
            }
        }
        #endregion

        #region ProdOrders_CollectionChanged
        private void ProdOrders_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SupQtyOrd");
            RaisePropertyChanged("SupQtyFal");
            RaisePropertyChanged("FlapOrd");
        }
        public int SupQtyOrd
        {
            get { return ProdOrders.Select(x => x.QtyOrd).Sum(); }
        }
        public int SupQtyFal
        {
            get { return ProdOrders.Select(x => x.QtyFal).Sum(); }
        }
        #endregion

        #region Products_CollectionChanged
        private void Products_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SubQuantity");
            ProdOrders.ToList().ForEach(x => x.QtyDes = 0);
            if (Products.Count != 0)
            {
                for (int i = 0; i < Products.Count; i++)
                {
                    if (String.IsNullOrEmpty(Products[i].Error) & Products[i].ApprovedPro &
                        Products[i].ApprovedBat & Products[i].ApprovedQty &
                        (Products[i].ApprovedSer || Products[i].SerialID == 0))
                    {
                        ProdOrders.Where(x => x.ProductID == Products[i].ProductID &
                            x.BatchID == Products[i].BatchID & x.SerialID == Products[i].SerialID).
                            ToList().ForEach(x => x.QtyDes = x.QtyDes + Products[i].Quantity);
                    }
                }
                RaisePropertyChanged("SupQtyOrd");
                RaisePropertyChanged("SupQtyFal");
                RaisePropertyChanged("FlapOrd");

                Orders.ToList().ForEach(x => x.QtyDes = 0);
                DesOrders.ToList().ForEach(x => x.QtyDes = 0);
                for (int i = 0; i < Products.Count; i++)
                {
                    if (String.IsNullOrEmpty(Products[i].Error) & Products[i].ApprovedPro &
                        Products[i].ApprovedBat & Products[i].ApprovedQty &
                        (Products[i].ApprovedSer || Products[i].SerialID == 0))
                    {
                        int Quantity = Products[i].Quantity;
                        foreach (enWorkOrderDes item in DesOrders.Where(x => x.Proc == true &
                            x.ProductID == Products[i].ProductID &
                            x.BatchID == Products[i].BatchID & x.SerialID == Products[i].SerialID &
                            x.QtyOrd > x.QtyDes))
                        {
                            int QtyDes = Quantity <= item.QtyOrd - item.QtyDes ? Quantity : item.QtyOrd - item.QtyDes;
                            item.QtyDes += QtyDes;
                            Quantity -= QtyDes;
                            Orders.Where(x => x.DocID == item.DocID).ToList().ForEach(x => x.QtyDes += QtyDes);
                            if (Quantity == 0) break;
                        }
                    }
                }
                int QtyDev = DesOrders.Where(x => x.Proc & x.EventTypeID == EventTypeIDDev).Select(x => x.QtyDes).Sum();
                int QtyVto = DesOrders.Where(x => x.Proc & x.EventTypeID == EventTypeIDVto).Select(x => x.QtyDes).Sum();
                int QtyPro = DesOrders.Where(x => x.Proc & x.EventTypeID == EventTypeIDPro).Select(x => x.QtyDes).Sum();
                Destructions.Where(x => x.EventTypeID == EventTypeIDDev).ToList().ForEach(x => x.QtyDes = QtyDev);
                Destructions.Where(x => x.EventTypeID == EventTypeIDVto).ToList().ForEach(x => x.QtyDes = QtyVto);
                Destructions.Where(x => x.EventTypeID == EventTypeIDPro).ToList().ForEach(x => x.QtyDes = QtyPro);
                RaisePropertyChanged("SubQtyOrd");
                RaisePropertyChanged("SubQtyFal");
                RaisePropertyChanged("FlagOrd");
            }
        }
        public int SubQuantity
        {
            get
            {
                return Products.Where(x => x.ApprovedPro & x.ApprovedBat & x.ApprovedQty).Select(x => x.Quantity).Sum();
            }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Destructions != null) Destructions.Clear();
            if (Orders != null) Orders.Clear();
            if (ProdOrders != null) ProdOrders.Clear();
            if (Products != null) Products.Clear();
            if (ProdReEnt != null) ProdReEnt.Clear();
        }
        #endregion

        #region ItemsList
        public override void ItemsList()
        {
            for (int i = 0; i < Products.Count; i++)
            {
                Products[i].Item = i + 1;
            }
            for (int i = 0; i < ProdReEnt.Count; i++)
            {
                ProdReEnt[i].Item = i + 1;
            }
        }
        #endregion
    }
    #endregion

    #region xmRegDestruction
    public class xmRegDestruction : rgDestruction
    {
        public int Remitos;
        public Edl256.FullObservableCollection<dgDestruction> Destructions = new Edl256.FullObservableCollection<dgDestruction>();
        public List<dgDestructionDetail> DestructionDetails = new List<dgDestructionDetail>();
        public Edl256.FullObservableCollection<dgProductReEnt> ProdReEnt = new Edl256.FullObservableCollection<dgProductReEnt>();
    }
    #endregion
}
