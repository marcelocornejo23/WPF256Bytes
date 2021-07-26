using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Ventas
{
    #region enWordkOrderDev
    public class enWorkOrderDev : Edl256.cmBaseINPC
    {
        public bool Proc;
        public int DocID;
        public DateTime DocDate;
        public int DocCauseID;
        public string DocCauseName;
        public int CustomerID;
        public string CustomerName;
        public string CityName;
        public string ProvCode;
        public int AgentID;
        public string AgentName;
        public string AgentAddress;
        public int AgentCityID;
        public string AgentCityName;
        public string AgentProvCode;
        public string AgentCuit;
        public string AgentGln;
        public int CarrierID;
        public string CarrierName;
        public int StockID;
        public int Priority;
        public bool Recall;
        public bool SNTCancel;
        public bool InTransit;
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
        public int CTempID;
        public string CTempName;
        public string CTempNote;
        public int CTypeID;
        public int HTypeID;
        public int STypeID;
        public int QtyDoc;
        public int QtyOrd;
        public int QtpOrd;
        public int QtyDev;
        public int QtpDev;
        public int QtyIng;
        public int EventTypeID;
    }
    #endregion

    #region cmWorkOrdDev
    public class cmWorkOrderDev : enWorkOrderDev
    {
        public Edl256.FullObservableCollection<cmDocDevolution> Orders = new Edl256.FullObservableCollection<cmDocDevolution>();
    }
    #endregion

    #region dgDevolution
    public class dgDevolution : Edl256.dgRowDoc
    {
        #region Fields
        private int _stockid;
        private int _eventtypeid;
        private string _description;
        private int _priority;
        private int _coldtype;
        private int _qtyord;
        private int _qtying;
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
        public int QtyIng
        {
            get { return _qtying; }
            set
            {
                _qtying = value;
                RaisePropertyChanged("QtyIng");
                RaisePropertyChanged("QtyFal");
                RaisePropertyChanged("Flag");
            }
        }
        public int QtyFal
        {
            get
            {
                int RetVal = _qtyord - _qtying;
                return RetVal;
            }
        }

        public string Flag
        {
            get
            {
                string retval = "";
                retval = _qtyord > _qtying ? _qtying > 0 ? "yellow" : "red" : " ";
                return retval;
            }
        }
        #endregion
    }
    #endregion

    #region dgOrdDev
    public class dgOrdDev : Edl256.dgRow
    {
        private int _docid;
        private string _description;
        private bool _recall;
        private bool _proc;
        private int _qtyord;
        private int _qtying;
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
        public int QtyIng
        {
            get { return _qtying; }
            set
            {
                _qtying = value;
                RaisePropertyChanged("QtyIng");
                RaisePropertyChanged("QtyFal");
                RaisePropertyChanged("Flag");
            }
        }
        public int QtyFal
        {
            get
            {
                int RetVal = _proc ? _qtyord - _qtying : 0;
                return RetVal;
            }
        }

        public string Flag
        {
            get
            {
                string retval = "";
                if (_proc)
                    retval = _qtyord > _qtying ? _qtying > 0 ? "yellow" : "red" : " ";
                else
                    retval = "gray";
                return retval;
            }
        }
    }
    #endregion

    #region dgProdOrdDev
    public class dgProdOrdDev : Edl256.dgRow
    {
        public int WarehID = 9;
        public bool SerieOrder = false;
        private int _qtyord;
        private int _qtying;
        private int _quantity;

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
        public string LaboratoryName;
        public int CTypeID;
        public int HTypeID;
        public int STypeID;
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
        public int QtyIng
        {
            get { return _qtying; }
            set
            {
                _qtying = value;
                RaisePropertyChanged("QtyIng");
                RaisePropertyChanged("QtyFal");
                RaisePropertyChanged("Flag");
            }
        }
        public int Quantity
        {
            get { return _quantity; }
            set
            {
                _quantity = value;
                RaisePropertyChanged("Quantity");
                RaisePropertyChanged("Flag");
            }
        }
        public int QtyFal
        {
            get
            {
                int RetVal = _qtyord > 0 ? _qtyord - _qtying : 0;
                return RetVal;
            }
        }

        public string Flag
        {
            get
            {
                string retval = "";
                retval = _qtyord == 0 & _quantity > 0 ? "yellow" : (_qtyord > _qtying ? _qtying > 0 ? "yellow" : "red" : " ");
                return retval;
            }
        }
    }
    #endregion

    #region dgWorkOrdDevProduct
    public class dgWorkOrdDevProduct : EdlDRO.dgProdSerDetail
    {
        private int _quantity;
        private bool _approvedpro;
        private bool _approvedbat;
        private bool _approvedser;
        private bool _approvedqty;
        private bool _qtyfocus;
        private int _qtying;
        private string _alertmsg;
        private string _note;

        #region Properties
        public int Quantity
        {
            get { return _quantity; }
            set { _quantity = value; RaisePropertyChanged("Quantity"); }
        }
        public int QtyIng
        {
            get { return _qtying; }
            set { _qtying = value; RaisePropertyChanged("QtyIng"); }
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
        public string AlertMsg
        {
            get { return _alertmsg; }
            set
            {
                _alertmsg = value; RaisePropertyChanged("AlertMsg");
                RaisePropertyChanged("Flag");
            }
        }
        public string Note
        {
            get { return _note; }
            set { _note = value; RaisePropertyChanged("Note"); }
        }
        public string Flag
        {
            get
            {
                return String.IsNullOrEmpty(AlertMsg) ? "" : "yellow";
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
                case "BatchID":
                    if (BatchID == 0 & ProductID != 0)
                        ErrorMsg = "DEBE ESPECIFICAR EL LOTE";
                    break;
                case "ApprovedPro":
                    if ((!ApprovedPro & Quantity > 0) & String.IsNullOrEmpty(AlertMsg))
                        ErrorMsg = "ESTE PRODUCTO NO FUE SOLICITADO";
                    break;
                case "ApprovedBat":
                    if ((!ApprovedBat & Quantity > 0) & String.IsNullOrEmpty(AlertMsg))
                        ErrorMsg = "ESTE LOTE NO FUE SOLICITADO";
                    break;
                case "ApprovedSer":
                    if (((!ApprovedSer & SerialID > 0) & Quantity > 0) & String.IsNullOrEmpty(AlertMsg))
                        ErrorMsg = "ESTE SERIE NO FUE SOLICITADA";
                    break;
                case "ApprovedQty":
                    if ((((ApprovedSer & SerialID > 0) || (ApprovedBat & SerialID == 0)) & QtyFocus & !ApprovedQty & Quantity > 0) & String.IsNullOrEmpty(AlertMsg))
                        ErrorMsg = QtyIng == 0 ? "ESTE PRODUCTO YA FUE COMPLETADO" :
                            "LAS CANTIDAD INGRESADA SUPERA A LAS UNIDADES PENDIENTES DE ESTE PRODUCTO";
                    break;
            }
            return ErrorMsg;
        }

        public override StringBuilder CompareColumns(StringBuilder error)
        {
            if (Quantity < 1 & ProductID != 0 & BatchID != 0 & SerialID == 0)
            {
                error.Append((error.Length != 0 ? Environment.NewLine : "") +
                    "DEBE INGRESAR LA CANTIDAD DE UNIDADES");
            }
            return error;
        }
        #endregion

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                //return PackID.ToString() + "*" + ProductID.ToString() + "*" +
                //    BatchID.ToString() + "*" + WarehID.ToString() + "*" +
                //    (SerialID != 0 ? SerialID.ToString() : Item.ToString());
                return PackID.ToString() + "*" + ProductID.ToString() + "*" +
                    BatchID.ToString() + "*" + WarehID.ToString() + "*" + SerialID.ToString();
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

        #region AlertMsg
        public void CheckAlert(int QtyOrd)
        {
            AlertMsg = "";
            if (!ApprovedPro & Quantity > 0)
                AlertMsg = "ESTE PRODUCTO NO FUE SOLICITADO";
            else
            {
                if (!ApprovedBat & Quantity > 0)
                    AlertMsg = "ESTE LOTE NO FUE SOLICITADO";
                else
                {
                    if ((!ApprovedSer & SerialID > 0) & Quantity > 0)
                        AlertMsg = "ESTE SERIE NO FUE SOLICITADA";
                    else
                    {
                        if (((ApprovedSer & SerialID > 0) || (ApprovedBat & SerialID == 0)) & QtyFocus & !ApprovedQty & Quantity > 0)
                            AlertMsg = QtyIng == 0 ? "ESTE PRODUCTO YA FUE COMPLETADO" :
                                "LAS CANTIDAD INGRESADA SUPERA A LAS UNIDADES PENDIENTES DE ESTE PRODUCTO";
                        else
                        {
                            if (ApprovedSer & SerialID > 0 & Quantity > QtyOrd)
                                AlertMsg = "ESTA SERIE ESTA INCLUIDA EN ESTA VENTA, PERO NO FUE SOLICITADA";
                        }
                    }
                }
            }
        }
        #endregion
    }
    #endregion

    #region dgDevReceivingDetail
    public class dgDevReceivingDetail : EdlDRO.dgProdSerDetail
    {
        public int EventTypeID;
        private int _quantity;
        private int _ordid;
        private string _alertmsg;
        private string _note;

        #region Properties
        public int Quantity
        {
            get { return _quantity; }
            set { _quantity = value; RaisePropertyChanged("Quantity"); }
        }
        public int OrdID
        {
            get { return _ordid; }
            set { _ordid = value; RaisePropertyChanged("OrdID"); }
        }
        public string AlertMsg
        {
            get { return _alertmsg; }
            set { _alertmsg = value; RaisePropertyChanged("AlertMsg"); }
        }
        public string Note
        {
            get { return _note; }
            set { _note = value; RaisePropertyChanged("Note"); }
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
                case "Quantity":
                    if ((Quantity > QtyDisp || Quantity < 1) & ProductID != 0)
                        ErrorMsg = "LA CANTIDAD DEBE SER MAYOR QUE CERO Y MENOR O IGUAL AL STOCK DISPONIBLE";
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
                return OrdID.ToString() + "*" + PackID.ToString() + "*" + ProductID.ToString() + "*" +
                    BatchID.ToString() + "*" + WarehID.ToString() + "*" + SerialID.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region rgDevolution
    public class rgDevolution : EdlDRO.cmDocsStock
    {
        public override void Init()
        {
            DocTyp = "ID";
        }

        public int Priority;
        public bool Fragile;
        public bool LargeVolumes;

        #region Fields
        private int _customerid;
        private string _worknum;
        private int _workid;
        private int _agentid;
        private int _carrierid;
        private int _eventtypeid;
        private int _coldtype;
        private string _notedoc;
        #endregion

        #region Properties
        public int CustomerID
        {
            get { return _customerid; }
            set { _customerid = value; RaisePropertyChanged("CustomerID"); }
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
        #endregion

        #region Varios
        public string CustomerName;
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
        #endregion
    }
    #endregion

    #region cmRegDevolution
    public class cmRegDevolution : rgDevolution
    {
        public bool OrdProc;
        public int WarehID = 9;
        public int EventTypeIDDev = 6;
        public int EventTypeIDVto = 19;
        public int EventTypeIDPro = 21;

        public List<enWorkOrderDev> DevOrders = new List<enWorkOrderDev>();
        public List<enWorkOrderDev> DevQtpOrd = new List<enWorkOrderDev>();
        public Edl256.FullObservableCollection<dgWorkOrdDevProduct> Products = new Edl256.FullObservableCollection<dgWorkOrdDevProduct>();
        public Edl256.FullObservableCollection<dgProductReEnt> ProdReEnt = new Edl256.FullObservableCollection<dgProductReEnt>();
        public Edl256.FullObservableCollection<dgDevolution> Devolutions = new Edl256.FullObservableCollection<dgDevolution>();
        public Edl256.FullObservableCollection<dgOrdDev> Orders = new Edl256.FullObservableCollection<dgOrdDev>();
        public Edl256.FullObservableCollection<dgProdOrdDev> ProductOrders = new Edl256.FullObservableCollection<dgProdOrdDev>();
        public Edl256.FullObservableCollection<dgProdOrdDev> ProdSerOrders = new Edl256.FullObservableCollection<dgProdOrdDev>();
        public Edl256.FullObservableCollection<dgProdOrdDev> ProdOrders = new Edl256.FullObservableCollection<dgProdOrdDev>();
        public List<dgDevReceivingDetail> DevolutionDetails = new List<dgDevReceivingDetail>();

        public cmRegDevolution()
        {
            Products.CollectionChanged += Products_CollectionChanged;
            ProductOrders.CollectionChanged += ProductOrders_CollectionChanged;
        }

        #region SetOrders
        public void SetOrders()
        {
            DevOrders.ToList().ForEach(x => x.Proc = false);
            DevOrders.ToList().ForEach(x => x.EventTypeID = 0);
            int QtyDev = 0;
            int NatDev = 0;
            int ColDev = 0;
            int QtyVto = 0;
            int QtyPro = 0;
            int NatPro = 0;
            int ColPro = 0;
            int PriDev = 0;
            int PriVto = 0;
            int PriPro = 0;
            foreach (dgOrdDev item in Orders.Where(x => x.Proc))
            {
                if (item.Recall)
                {
                    QtyPro += DevOrders.Where(x => x.DocID == item.DocID).Sum(x => x.QtyOrd) +
                        DevQtpOrd.Where(x => x.DocID == item.DocID).Sum(x => x.QtpOrd);
                    NatPro += DevOrders.Where(x => x.DocID == item.DocID & x.CTempID == 1).Sum(x => x.QtyOrd) +
                         DevQtpOrd.Where(x => x.DocID == item.DocID & x.CTempID == 1).Sum(x => x.QtpOrd);
                    ColPro += DevOrders.Where(x => x.DocID == item.DocID & x.CTempID != 1).Sum(x => x.QtyOrd) +
                         DevQtpOrd.Where(x => x.DocID == item.DocID & x.CTempID != 1).Sum(x => x.QtpOrd);
                    DevOrders.Where(x => x.DocID == item.DocID).ToList().ForEach(x => x.Proc = true);
                    DevOrders.Where(x => x.DocID == item.DocID).ToList().ForEach(x => x.EventTypeID = EventTypeIDPro);
                }
                else
                {
                    QtyDev += DevOrders.Where(x => x.DocID == item.DocID && x.VtoDate > DateTime.Now).Sum(x => x.QtyOrd) +
                        DevQtpOrd.Where(x => x.DocID == item.DocID && x.VtoDate > DateTime.Now).Sum(x => x.QtpOrd);
                    NatDev += DevOrders.Where(x => x.DocID == item.DocID && x.VtoDate > DateTime.Now & x.CTempID == 1).Sum(x => x.QtyOrd) +
                        DevQtpOrd.Where(x => x.DocID == item.DocID && x.VtoDate > DateTime.Now & x.CTempID == 1).Sum(x => x.QtpOrd); ;
                    ColDev += DevOrders.Where(x => x.DocID == item.DocID && x.VtoDate > DateTime.Now & x.CTempID != 1).Sum(x => x.QtyOrd) +
                        DevQtpOrd.Where(x => x.DocID == item.DocID && x.VtoDate > DateTime.Now & x.CTempID != 1).Sum(x => x.QtpOrd);
                    QtyVto += DevOrders.Where(x => x.DocID == item.DocID && x.VtoDate <= DateTime.Now).Sum(x => x.QtyOrd) +
                        DevQtpOrd.Where(x => x.DocID == item.DocID && x.VtoDate <= DateTime.Now).Sum(x => x.QtpOrd);
                    DevOrders.Where(x => x.DocID == item.DocID && x.VtoDate > DateTime.Now).ToList().ForEach(x => x.Proc = true);
                    DevOrders.Where(x => x.DocID == item.DocID && x.VtoDate <= DateTime.Now).ToList().ForEach(x => x.Proc = true);
                    DevOrders.Where(x => x.DocID == item.DocID && x.VtoDate > DateTime.Now).ToList().ForEach(x => x.EventTypeID = EventTypeIDDev);
                    DevOrders.Where(x => x.DocID == item.DocID && x.VtoDate <= DateTime.Now).ToList().ForEach(x => x.EventTypeID = EventTypeIDVto);
                }
                DevOrders.Where(x => x.DocID == item.DocID).ToList().ForEach(x => x.Proc = true);
            }
            foreach (enWorkOrderDev item in DevOrders.Where(x => x.Proc == true))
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
            Devolutions.Clear();
            if (QtyDev > 0) Devolutions.Add(new dgDevolution
            {
                StockID = StockID,
                DocID = 1,
                Description = "DEVOLUCION GENERAL",
                EventTypeID = EventTypeIDDev,
                ColdType = NatDev > 0 & ColDev == 0 ? 1 : (NatDev > 0 ? 3 : 2),
                Priority = PriDev,
                QtyOrd = QtyDev
            }); ; ;
            if (QtyVto > 0) Devolutions.Add(new dgDevolution
            {
                StockID = StockID,
                DocID = 2,
                Description = "DEVOLUCION POR VENCIMIENTO",
                EventTypeID = EventTypeIDVto,
                ColdType = 1,
                Priority = PriVto,
                QtyOrd = QtyVto
            });
            if (QtyPro > 0) Devolutions.Add(new dgDevolution
            {
                StockID = StockID,
                DocID = 3,
                Description = "DEVOLUCION POR PROHIBICION",
                EventTypeID = EventTypeIDPro,
                ColdType = NatPro > 0 & ColDev == 0 ? 1 : (NatPro > 0 ? 3 : 2),
                Priority = PriPro,
                QtyOrd = QtyPro
            });
            foreach (dgDevolution item in Devolutions)
            {
                Priority = Priority == 0 || item.Priority < Priority ? item.Priority : Priority;
                ColdType = ColdType == 0 ? item.ColdType : (ColdType != item.ColdType ? 3 : ColdType);
            }
            //DevolutionDetails.Clear();
            //List<dgDevolutionDetail> oCol = DevOrders.Where(x => x.Proc == true).GroupBy(x => new { x.DocID, x.PackID, x.ProductID, x.BatchID, x.SerialID, x.SNTInf })
            //    .Select(y => new dgDevolutionDetail
            //    {
            //        DocID = y.First().EventTypeID == EventTypeIDDev ? 1 : (y.First().EventTypeID == EventTypeIDVto ? 2 : 3),
            //        EventTypeID = y.First().EventTypeID,
            //        WarehID = WarehID,
            //        StockID = y.First().StockID,
            //        PackID = y.First().PackID,
            //        ProductID = y.First().ProductID,
            //        ProductName = y.First().ProductName,
            //        Detail = y.First().Detail,
            //        LaboratoryName = y.First().LaboratoryName,
            //        BatchID = y.First().BatchID,
            //        Batch = y.First().BatchName,
            //        VtoDate = y.First().VtoDate,
            //        SerieLength = y.First().SerieLength,
            //        UnitItem = y.First().UnitItem,
            //        SerialID = y.First().SerialID,
            //        LabelPack = y.First().LabelPack,
            //        BarCode = y.First().BarCode,
            //        TraceCode = y.First().TraceCode,
            //        LabelCode = y.First().LabelCode,
            //        OrdID = y.First().DocID,
            //        SNTInf = y.First().SNTInf,
            //        CTempID = y.First().CTempID,
            //        CTempName = y.First().CTempName,
            //        CTempNote = y.First().CTempNote,
            //        Quantity = y.Sum(z => z.QtyOrd)
            //    }).ToList();
            //DevolutionDetails.AddRange(oCol);
            RaisePropertyChanged("SubQtyOrd");
            RaisePropertyChanged("SubQtyFal");
            RaisePropertyChanged("FlagOrd");
        }

        public int Remitos
        {
            get { return Devolutions.Count(); }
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
                return Orders.Where(x => x.Proc).Select(x => x.QtyOrd).Sum() > Orders.Select(x => x.QtyIng).Sum() ?
                  Orders.Select(x => x.QtyIng).Sum() > 0 ? "y" : "r" : "";
            }
        }
        #endregion

        #region SetProdOrders
        public void SetProdOrders()
        {
            ProductOrders.Clear();
            ProductOrders.AddRange(DevOrders.Where(x => x.Proc).GroupBy(x => new { x.ProductID, x.BatchID })
                .Select(y => new dgProdOrdDev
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
                    CTypeID = y.First().CTypeID,
                    STypeID = y.First().STypeID,
                    HTypeID = y.First().HTypeID,
                    NotExpand = DevOrders.Where(x => x.ProductID == y.First().ProductID & x.BatchID == y.First().BatchID & x.SerialID != 0).ToList().Count == 0 ? true : false,
                    QtyOrd = DevOrders.Where(x => x.ProductID == y.First().ProductID & x.BatchID == y.First().BatchID).Sum(x => x.QtyOrd) +
                        DevOrders.Where(x => x.ProductID == y.First().ProductID & x.BatchID == y.First().BatchID).ToList().First().QtpOrd
                }).ToList().OrderBy(x => x.ProdDesc).ThenBy(x => x.Batch));
            ProdSerOrders.Clear();
            ProdSerOrders.AddRange(DevOrders.Where(x => x.Proc).GroupBy(x => new { x.ProductID, x.BatchID, x.SerialID })
                .Select(y => new dgProdOrdDev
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
                    CTypeID = y.First().CTypeID,
                    STypeID = y.First().STypeID,
                    HTypeID = y.First().HTypeID,
                    QtyOrd = DevOrders.Where(x => x.ProductID == y.First().ProductID & x.BatchID == y.First().BatchID & x.SerialID == y.First().SerialID).Sum(x => x.QtyOrd),
                    SerieOrder = DevOrders.Where(x => x.ProductID == y.First().ProductID & x.BatchID == y.First().BatchID & x.SerialID == y.First().SerialID).Sum(x => x.QtyOrd) > 0 ? true : false
                }).ToList().OrderBy(x => x.ProdDesc).ThenBy(x => x.Batch).ThenBy(x => x.TraceGS1));
        }
        #endregion

        #region ProductOrders_CollectionChanged
        private void ProductOrders_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SupQtyOrd");
            RaisePropertyChanged("SupQtyFal");
            RaisePropertyChanged("FlapOrd");
        }
        public int SupQtyOrd
        {
            get { return ProductOrders.Select(x => x.QtyOrd).Sum(); }
        }
        public int SupQtyFal
        {
            get { return ProductOrders.Select(x => x.QtyFal).Sum(); }
        }
        #endregion

        #region Products_CollectionChanged
        private void Products_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SubQuantity");
            ProductOrders.ToList().ForEach(x => x.QtyIng = 0);
            ProdSerOrders.ToList().ForEach(x => x.QtyIng = 0);
            RaisePropertyChanged("SupQtyOrd");
            RaisePropertyChanged("SupQtyFal");
            RaisePropertyChanged("FlapOrd");
            if (Products.Count != 0)
            {
                // detalle ordid + productid + batchid + serialid
                ProdOrders.Clear();

                for (int i = 0; i < Products.Count; i++)
                {
                    if (String.IsNullOrEmpty(Products[i].Error) & Products[i].ApprovedPro &
                        Products[i].ApprovedBat & Products[i].ApprovedQty &
                        (Products[i].ApprovedSer || Products[i].SerialID == 0))
                    {
                        ProdSerOrders.Where(x => x.ProductID == Products[i].ProductID &
                            x.BatchID == Products[i].BatchID & x.SerialID == Products[i].SerialID).
                            ToList().ForEach(x => x.Quantity = Products[i].Quantity);
                        ProdSerOrders.Where(x => x.ProductID == Products[i].ProductID &
                            x.BatchID == Products[i].BatchID & x.SerialID == Products[i].SerialID).
                            ToList().ForEach(x => x.QtyIng = Products[i].QtyIng);
                        ProductOrders.Where(x => x.ProductID == Products[i].ProductID &
                            x.BatchID == Products[i].BatchID).
                            ToList().ForEach(x => x.QtyIng = x.QtyIng + Products[i].QtyIng);


                    }
                }
                RaisePropertyChanged("SupQtyOrd");
                RaisePropertyChanged("SupQtyFal");
                RaisePropertyChanged("FlapOrd");

                Orders.ToList().ForEach(x => x.QtyIng = 0);
                DevOrders.ToList().ForEach(x => x.QtyIng = 0);
                DevolutionDetails.Clear();
                for (int i = 0; i < Products.Count; i++)
                {
                    if (String.IsNullOrEmpty(Products[i].Error) & Products[i].ApprovedPro &
                        Products[i].ApprovedBat & Products[i].ApprovedQty &
                        (Products[i].ApprovedSer || Products[i].SerialID == 0))
                    {
                        int Quantity = Products[i].Quantity;
                        foreach (enWorkOrderDev item in DevOrders.Where(x => x.Proc == true &
                            x.ProductID == Products[i].ProductID &
                            x.BatchID == Products[i].BatchID & x.SerialID == Products[i].SerialID &
                            x.QtyOrd > x.QtyIng))
                        {
                            int QtyIng = Quantity <= item.QtyOrd - item.QtyIng ? Quantity : item.QtyOrd - item.QtyIng;
                            item.QtyIng += QtyIng;
                            Quantity -= QtyIng;
                            Orders.Where(x => x.DocID == item.DocID).ToList().ForEach(x => x.QtyIng += QtyIng);
                            DevolutionDetails.Add(new dgDevReceivingDetail
                            {
                                DocID = item.EventTypeID == EventTypeIDDev ? 1 : (item.EventTypeID == EventTypeIDVto ? 2 : 3),
                                OrdID = item.DocID,
                                PackID = Products[i].PackID,
                                ProductID = Products[i].ProductID,
                                BatchID = Products[i].BatchID,
                                SerialID = Products[i].SerialID,
                                Quantity = QtyIng,
                                AlertMsg = String.IsNullOrEmpty(Products[i].AlertMsg) ? "" : Products[i].AlertMsg,
                                Note = String.IsNullOrEmpty(Products[i].Note) ? "" : Products[i].Note,
                                SNTInf = item.InTransit || item.SNTCancel ? false : Products[i].SNTInf
                            });
                            if (Quantity == 0) break;
                        }
                    }
                }
                int QtyDev = DevOrders.Where(x => x.Proc & x.EventTypeID == EventTypeIDDev).Select(x => x.QtyIng).Sum();
                int QtyVto = DevOrders.Where(x => x.Proc & x.EventTypeID == EventTypeIDVto).Select(x => x.QtyIng).Sum();
                int QtyPro = DevOrders.Where(x => x.Proc & x.EventTypeID == EventTypeIDPro).Select(x => x.QtyIng).Sum();
                Devolutions.Where(x => x.EventTypeID == EventTypeIDDev).ToList().ForEach(x => x.QtyIng = QtyDev);
                Devolutions.Where(x => x.EventTypeID == EventTypeIDVto).ToList().ForEach(x => x.QtyIng = QtyVto);
                Devolutions.Where(x => x.EventTypeID == EventTypeIDPro).ToList().ForEach(x => x.QtyIng = QtyPro);
            }
            foreach (dgProdOrdDev item in ProdSerOrders.Where(x => !x.SerieOrder))
            {
                bool isfound = false;
                foreach (dgWorkOrdDevProduct itep in Products.Where(x => x.SerialID == item.SerialID))
                {
                    isfound = true;
                }
                if (!isfound)
                {
                    item.QtyOrd = 0;
                    item.QtyIng = 0;
                }
            }
            RaisePropertyChanged("SubQuantity");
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
            if (Devolutions != null) Devolutions.Clear();
            if (Orders != null) Orders.Clear();
            if (ProductOrders != null) ProductOrders.Clear();
            if (ProdSerOrders != null) ProdSerOrders.Clear();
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

    #region xmRegDevolution
    public class xmRegDevolution : rgDevolution
    {
        public int Remitos;
        public Edl256.FullObservableCollection<dgDevolution> Devolutions = new Edl256.FullObservableCollection<dgDevolution>();
        public List<dgDevReceivingDetail> DevolutionDetails = new List<dgDevReceivingDetail>();
        public Edl256.FullObservableCollection<dgProductReEnt> ProdReEnt = new Edl256.FullObservableCollection<dgProductReEnt>();
    }
    #endregion
}
