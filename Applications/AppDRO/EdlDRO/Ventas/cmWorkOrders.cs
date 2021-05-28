using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Ventas
{
    #region enWorkOrder
    public class enWorkOrder
    {
        public int WorkID { get; set; }
    }
    #endregion

    #region dgWorkOrder
    public class dgWorkOrder : Edl256.dgRow
    {
        private int _workid;
        private string _description;
        private string _notedoc;
        private int _coldtype;
        private int _remcopies;
        private int _remcopdif;
        private int _invcopies;
        private int _invcopdif;
        private int _qtyord;
        private int _qtydes;
        public int WorkID
        {
            get { return _workid; }
            set
            {
                _workid = value;
                RaisePropertyChanged("WorkID");
                RaisePropertyChanged("WorkNum");
            }
        }
        public string WorkNum
        {
            get
            {
                return WorkID == 0 ? "" : Edl256.Helper.StrZero(WorkID, 10);
            }
        }
        public string Description
        {
            get { return _description; }
            set { _description = value; RaisePropertyChanged("Description"); }
        }
        public string NoteDoc
        {
            get { return _notedoc; }
            set { _notedoc = value; RaisePropertyChanged("NoteDoc"); }
        }
        public int ColdType
        {
            get { return _coldtype; }
            set { _coldtype = value; RaisePropertyChanged("ColdType"); }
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
        public int InvCopies
        {
            get { return _invcopies; }
            set { _invcopies = value; RaisePropertyChanged("InvCopies"); }
        }
        public int InvCopDif
        {
            get { return _invcopdif; }
            set { _invcopdif = value; RaisePropertyChanged("InvCopDif"); }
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
    }
    #endregion

    #region dgOrder
    public class dgOrder : Edl256.dgRow
    {
        private int _workid;
        private int _factypeid;
        private string _factypename;
        private int _orderid;
        private string _description;
        private int _qtyord;
        private int _qtydes;
        public int WorkID
        {
            get { return _workid; }
            set { _workid = value; RaisePropertyChanged("WorkID"); }
        }
        public int FacTypeID
        {
            get { return _factypeid; }
            set { _factypeid = value; RaisePropertyChanged("FacTypeID"); }
        }
        public string FacTypeName
        {
            get { return _factypename; }
            set { _factypename = value; RaisePropertyChanged("FacTypeName"); }
        }
        public int OrderID
        {
            get { return _orderid; }
            set
            {
                _orderid = value;
                RaisePropertyChanged("OrderID");
                RaisePropertyChanged("OrdNum");
            }
        }
        public new string OrdNum
        {
            get
            {
                return OrderID == 0 ? "" : Edl256.Helper.StrZero(OrderID, 10);
            }
        }
        public string Description
        {
            get { return _description; }
            set { _description = value; RaisePropertyChanged("Description"); }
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
    }
    #endregion

    #region dgProdOrder
    public class dgProdOrder : Edl256.dgRow
    {
        #region Fields
        private int _orderid;
        private int _productid;
        private string _proddesc;
        private string _expdate = "";
        private int _qtyord;
        private int _qtydes;
        private string _ctemplet;
        private string _ctempnote;
        #endregion

        #region Properties
        public int OrderID
        {
            get { return _orderid; }
            set { _orderid = value; RaisePropertyChanged("OrderID"); }
        }
        public int ProductID
        {
            get { return _productid; }
            set { _productid = value; RaisePropertyChanged("ProductID"); }
        }
        public string ProdDesc
        {
            get { return _proddesc; }
            set { _proddesc = value; RaisePropertyChanged("ProdDesc"); }
        }
        public string ExpDate
        {
            get { return _expdate; }
            set { _expdate = value; RaisePropertyChanged("ExpDate"); }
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
        public string CTempLet
        {
            get { return _ctemplet; }
            set { _ctemplet = value; RaisePropertyChanged("CTempLet"); }
        }
        public string CTempNote
        {
            get { return _ctempnote; }
            set { _ctempnote = value; RaisePropertyChanged("CTempNote"); }
        }
        #endregion

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return ProductID.ToString() + "*" + ExpDate.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region enProdOrder
    public class enProdOrder: Edl256.dgRow
    {
        public int OrdID;
        public int WarehID;
        public int Quantity;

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
    }
    #endregion

    #region dgWorkOrderProduct
    public class dgWorkOrderProduct : EdlDRO.dgProdSerDetail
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

    #region dgFacType
    public class dgFacType : Edl256.dgRow
    {
        private int _factypeid;
        private string _description;
        private string _notedoc;
        private int _qtyrem;
        private int _qtyinv;
        public int FacTypeID
        {
            get { return _factypeid; }
            set { _factypeid = value; RaisePropertyChanged("FacTypeID"); }
        }
        public string Description
        {
            get { return _description; }
            set { _description = value; RaisePropertyChanged("Description"); }
        }
        public string NoteDoc
        {
            get { return _notedoc; }
            set { _notedoc = value; RaisePropertyChanged("NoteDoc"); }
        }
        public int QtyRem
        {
            get { return _qtyrem; }
            set { _qtyrem = value; RaisePropertyChanged("QtyRem"); }
        }
        public int QtyInv
        {
            get { return _qtyinv; }
            set { _qtyinv = value; RaisePropertyChanged("QtyInv"); }
        }
    }
    #endregion

    #region dgWorkDoc
    public class dgWorkDoc : Edl256.dgRowDocPrn
    {
        private int _factypeid;
        private string _description;
        public int FacTypeID
        {
            get { return _factypeid; }
            set { _factypeid = value; RaisePropertyChanged("FacTypeID"); }
        }
        public string Description
        {
            get { return _description; }
            set { _description = value; RaisePropertyChanged("Description"); }
        }
    }
    #endregion

    #region rgWorkOrder
    public class rgWorkOrder : EdlDRO.cmDocsStock
    {
        #region WorkID
        private int _workid;
        public int WorkID
        {
            get { return _workid; }
            set
            {
                _workid = value;
                RaisePropertyChanged("WorkID");
                WorkIDChanged();
            }
        }
        public virtual void WorkIDChanged() { }

        private string _worknum;
        public string WorkNum
        {
            get { return _worknum; }
            set { _worknum = value; RaisePropertyChanged("WorkNum"); }
        }
        #endregion

        #region Fields
        private int _invtypeid;
        private int _factypeid;
        private int _doctypeid;
        private int _customerid;
        private int _agentid;
        private int _pretype;
        private int _priority;
        private int _coldtype;
        private int _shiptypeid;
        private bool _deliverypayment;
        private int _carrierid;
        private int _packid;
        private string _preuser;
        private DateTime _predate;
        private string _notedoc;
        private int _remcopies;
        private int _remcopdif;
        private int _invcopies;
        private int _invcopdif;
        private int _rempto;
        private int _invpto;
        private string _invlet;
        #endregion

        #region Properties
        public int InvTypeID
        {
            get { return _invtypeid; }
            set { _invtypeid = value; RaisePropertyChanged("InvTypeID"); }
        }
        public int FacTypeID
        {
            get { return _factypeid; }
            set { _factypeid = value; RaisePropertyChanged("FacTypeID"); }
        }
        public int CustomerID
        {
            get { return _customerid; }
            set { _customerid = value; RaisePropertyChanged("CustomerID"); }
        }
        public int AgentID
        {
            get { return _agentid; }
            set { _agentid = value; RaisePropertyChanged("AgentID"); }
        }
        public int Priority
        {
            get { return _priority; }
            set { _priority = value; RaisePropertyChanged("Priority"); }
        }
        public int PreType
        {
            get { return _pretype; }
            set { _pretype = value; RaisePropertyChanged("PreType"); }
        }
        public int ColdType
        {
            get { return _coldtype; }
            set { _coldtype = value; RaisePropertyChanged("ColdType"); }
        }
        public int ShipTypeID
        {
            get { return _shiptypeid; }
            set { _shiptypeid = value; RaisePropertyChanged("ShipTypeID"); }
        }
        public bool DeliveryPayment
        {
            get { return _deliverypayment; }
            set { _deliverypayment = value; RaisePropertyChanged("DeliveryPayment"); }
        }

        public int CarrierID
        {
            get { return _carrierid; }
            set { _carrierid = value; RaisePropertyChanged("CarrierID"); }
        }
        public int PackID
        {
            get { return _packid; }
            set { _packid = value; RaisePropertyChanged("PackID"); }
        }
        public string PreUser
        {
            get { return _preuser; }
            set { _preuser = value; RaisePropertyChanged("PreUser"); }
        }
        public DateTime PreDate
        {
            get { return _predate; }
            set { _predate = value; RaisePropertyChanged("PreDate"); }
        }
        public string NoteDoc
        {
            get { return _notedoc; }
            set { _notedoc = value; RaisePropertyChanged("NoteDoc"); }
        }

        //11	SIN REMITO, FACTURA X PEDIDO  
        //12	SIN REMITO, FACTURA GLOBAL    
        //13	RTO X PED, FAC GLOBAL DIF     
        //14	RTO X PED, FAC GLOBAL DIR     
        //15	RTO X PED, FACT X RTO DIF     
        //16	RTO X PED, FACT X RTO DIR     
        //17	RTO GLOBAL, FAC X RTO DIF     
        //18	RTO GLOBAL, FAC X RTO DIR     
        //19	RTO X PED, FAC SERVICIO DIF
        public int DocTypeID
        {
            get { return _doctypeid; }
            set
            {
                _doctypeid = value;
                RaisePropertyChanged("DocTypeID");
                RaisePropertyChanged("RemPrn");
                RaisePropertyChanged("RemOrd");
                RaisePropertyChanged("InvPrn");
                RaisePropertyChanged("InvOrd");
                RaisePropertyChanged("InvRem");
            }
        }
        public bool RemPrn  // imprime remito
        {
            get
            {
                bool RetVal = false;
                if (DocTypeID > 12)
                    RetVal = true;
                return RetVal;
            }
        }
        public bool RemOrd  // imprime un remito por cada pedido
        {
            get
            {
                bool RetVal = false;
                if (DocTypeID == 13 || DocTypeID == 14 || DocTypeID == 15 || DocTypeID == 16 || DocTypeID == 19)
                    RetVal = true;
                return RetVal;
            }
        }
        public bool InvPrn  // imprime factura
        {
            get
            {
                bool RetVal = false;
                if (DocTypeID == 11 || DocTypeID == 12 || DocTypeID == 14 || DocTypeID == 16 || DocTypeID == 18)
                    RetVal = true;
                return RetVal;
            }
        }
        public bool InvOrd  // imprime una factura por cada pedido
        {
            get
            {
                bool RetVal = false;
                if (DocTypeID == 11)
                    RetVal = true;
                return RetVal;
            }
        }
        public bool InvRem  // imprime una factura por cada remito
        {
            get
            {
                bool RetVal = false;
                if (DocTypeID == 15 || DocTypeID == 16 || DocTypeID == 17 || DocTypeID == 18)
                    RetVal = true;
                return RetVal;
            }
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
        public int InvCopies
        {
            get { return _invcopies; }
            set { _invcopies = value; RaisePropertyChanged("InvCopies"); }
        }
        public int InvCopDif
        {
            get { return _invcopdif; }
            set { _invcopdif = value; RaisePropertyChanged("InvCopDif"); }
        }
        public int RemPto
        {
            get { return _rempto; }
            set { _rempto = value; RaisePropertyChanged("RemPto"); }
        }
        public int InvPto
        {
            get { return _invpto; }
            set { _invpto = value; RaisePropertyChanged("InvPto"); }
        }
        public string InvLet
        {
            get { return _invlet; }
            set { _invlet = value; RaisePropertyChanged("InvLet"); }
        }
        #endregion

        #region Varios
        public string InvTypeName;
        public string FacTypeName;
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
        public int CarrierZoneID;
        public string CarrierZoneName;
        #endregion
    }
    #endregion

    #region cmWorkOrder
    public class cmWorkOrder : rgWorkOrder
    {
        #region Orders
        public Edl256.FullObservableCollection<cmDocOrder> Orders = new Edl256.FullObservableCollection<cmDocOrder>();
        public cmWorkOrder()
        {
            Orders.CollectionChanged += Orders_CollectionChanged;
        }
        private void Orders_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQtyOrd");
            RaisePropertyChanged("QtyRem");
            RaisePropertyChanged("QtyInv");
        }
        public int SumQtyOrd
        {
            get { return Orders.Select(x => x.SumQtyOrd).Sum(); }
        }
        public int QtyRem
        {
            get
            {
                int RetVal = 0;
                if (RemPrn)
                    RetVal = RemOrd ? Orders.Count : 1;
                return RetVal;
            }
        }
        public int QtyInv
        {
            get
            {
                int RetVal = 0;
                if (InvPrn)
                {
                    if (QtyRem == 0)
                        RetVal = InvOrd ? Orders.Count : 1;
                    else
                        RetVal = InvRem ? QtyRem : 1;
                }
                return RetVal;
            }
        }
        #endregion
    }
    #endregion

    #region cmRegWorkOrder
    public class cmRegWorkOrder : rgWorkOrder
    {
        public Edl256.FullObservableCollection<cmWorkOrder> WorkOrders = new Edl256.FullObservableCollection<cmWorkOrder>();
        public Edl256.FullObservableCollection<dgWorkOrderProduct> Products = new Edl256.FullObservableCollection<dgWorkOrderProduct>();
        public Edl256.FullObservableCollection<dgProductReEnt> ProdReEnt = new Edl256.FullObservableCollection<dgProductReEnt>();

        public Edl256.FullObservableCollection<dgWorkOrder> dgWorkOrders = new Edl256.FullObservableCollection<dgWorkOrder>();
        public Edl256.FullObservableCollection<dgOrder> dgOrders = new Edl256.FullObservableCollection<dgOrder>();
        public Edl256.FullObservableCollection<dgProdOrder> dgProdOrders = new Edl256.FullObservableCollection<dgProdOrder>();
        private Edl256.FullObservableCollection<dgProdOrder> dyProdOrders = new Edl256.FullObservableCollection<dgProdOrder>();
        public List<enProdOrder> ProdOrders = new List<enProdOrder>();

        public Edl256.FullObservableCollection<cmDocDispatchNote> DispatchNotes = new Edl256.FullObservableCollection<cmDocDispatchNote>();
        public Edl256.FullObservableCollection<cmDocInvoice> Invoices = new Edl256.FullObservableCollection<cmDocInvoice>();

        public Edl256.FullObservableCollection<dgFacType> dgFacTypes = new Edl256.FullObservableCollection<dgFacType>();
        public Edl256.FullObservableCollection<dgWorkDoc> dgWorkDocs = new Edl256.FullObservableCollection<dgWorkDoc>();
        public Edl256.FullObservableCollection<dgBoxLabel> dgBoxLabel = new Edl256.FullObservableCollection<dgBoxLabel>();

        public rgPackage Package = new rgPackage();

        #region Printers
        private string _printerrem;
        public string PrinterRem
        {
            get { return _printerrem; }
            set { _printerrem = value; RaisePropertyChanged("PrinterRem"); }
        }
        private string _printerinv;
        public string PrinterInv
        {
            get { return _printerinv; }
            set { _printerinv = value; RaisePropertyChanged("PrinterInv"); }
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
        #endregion

        public cmRegWorkOrder()
        {
            WorkOrders.CollectionChanged += WorkOrders_CollectionChanged;
            dgOrders.CollectionChanged += dgOrders_CollectionChanged;
            Products.CollectionChanged += Products_CollectionChanged;
        }

        #region WorkOrders_CollectionChanged
        private void WorkOrders_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            dgWorkOrders.Clear();
            if (WorkOrders.Count > 0)
            {
                dgWorkOrders.AddRange(WorkOrders.GroupBy(x => new { x.WorkID, x.FacTypeName, x.NoteDoc, x.ColdType, x.SumQtyOrd })
                .Select(y => new dgWorkOrder
                {
                    WorkID = y.First().WorkID,
                    Description = y.First().FacTypeName,
                    NoteDoc = y.First().NoteDoc,
                    ColdType = y.First().ColdType,
                    QtyOrd = y.First().SumQtyOrd
                }).ToList().OrderBy(x => x.WorkID == WorkOrders[0].WorkID ? 0 : 1).ThenBy(x => x.WorkID));
                CustomerName = WorkOrders[0].CustomerName;
                Address = WorkOrders[0].Address;
                CityName = WorkOrders[0].CityName;
                PostalCode = WorkOrders[0].PostalCode;
                Cuit = WorkOrders[0].Cuit;
                IvaName = WorkOrders[0].IvaName;
                AgentName = WorkOrders[0].AgentName;
                AgentAddress = WorkOrders[0].AgentAddress;
                AgentCityName = WorkOrders[0].AgentCityName;
                AgentPostalCode = WorkOrders[0].AgentPostalCode;
                AgentCuit = WorkOrders[0].AgentCuit;
                AgentGln = WorkOrders[0].AgentGln;
                CarrierID = WorkOrders[0].CarrierID;
                CarrierName = WorkOrders[0].CarrierName;
            }
        }
        #endregion

        #region SetDispatchNotes
        public void SetDispacthNotes()
        {
            int DocID = 0;
            DispatchNotes.Clear();
            if (WorkOrders.Where(x => x.WorkID == WorkID).First().RemPrn)
            {
                if (WorkOrders.Where(x => x.WorkID == WorkID).First().RemOrd == false)
                {
                    cmDocDispatchNote Remito = new cmDocDispatchNote();
                    foreach (cmDocOrder item in (WorkOrders.Where(x => x.WorkID == WorkID & x.RemPrn).First().Orders))
                    {
                        if (DocID == 0)
                        {
                            DocID++;
                            GetRemito(Remito, item, DocID);
                        }
                        //foreach (dgProdOrder itep in dzProdOrders.Where(x=>x.OrderID==item.DocID))
                        //{
                        //    Remito.Detail.Add(new dgDispatchNoteDetail()
                        //    {
                        //        ProductID = itep.ProductID,
                        //        BatchID=itep.ba
                        //        Detail=item.Detail,

                        //    });
                        //}
                    }
                    DispatchNotes.Add(Remito);
                }
                else
                {
                    foreach (cmDocOrder item in (WorkOrders.Where(x => x.WorkID == WorkID & x.RemPrn).First().Orders))
                    {
                        cmDocDispatchNote Remito = new cmDocDispatchNote();
                        DocID++;
                        GetRemito(Remito, item, DocID);
                        DispatchNotes.Add(Remito);
                    }
                }
            }
            int a = 1;
        }
        private void GetRemito(cmDocDispatchNote Remito, cmDocOrder item, int DocID)
        {
            Remito.InvTypeID = item.InvTypeID;
            Remito.FacTypeID = item.FacTypeID;
            Remito.FacItemID = item.FacItemID;
            Remito.DocTypeID = item.DocTypeID;
            Remito.DocID = DocID;
            Remito.DocTyp = "RV";
            Remito.DocLet = "R";
            Remito.DocPto = RemPto;
            Remito.DocDate = DateTime.Now;
            Remito.CustomerID = item.CustomerID;
            Remito.CustInvID = item.CustInvID;
            Remito.CustPayID = item.CustPayID;
            Remito.SPersonID = item.SPersonID;
            Remito.PayTypeID = item.PayTypeID;
            Remito.DaysDue = item.DaysDue;
            Remito.PayMethID = item.PayMethID;
            Remito.DaysVal = item.DaysVal;
            Remito.FDiscount = item.FDiscount;
            Remito.DiscountG = item.DiscountG;
            Remito.FixPrice = item.FixPrice;
            Remito.DecPrice = item.DecPrice;
            Remito.WorkID = item.WorkID;
            Remito.StockID = item.StockID;
            Remito.AgentID = item.AgentID;
            Remito.TemplateID = item.TemplateID;
            Remito.PurchaseOrder = item.PurchaseOrder;
            Remito.Note = item.Note;
            Remito.Copies = item.RemCopies;
        }
        #endregion

        #region SetWorkDocs
        public int SubQtyRem
        {
            get
            {
                return dgFacTypes.Select(x => x.QtyRem).Sum();
            }
        }
        public int SubQtyInv
        {
            get
            {
                return dgFacTypes.Select(x => x.QtyInv).Sum();
            }
        }
        public void SetWorkDocs()
        {
            Boxes = 1;
            for (int i = 0; i < dgWorkOrders.Count; i++)
            {
                if (dgWorkOrders[i].ColdType > 1 || dgWorkOrders[i].QtyFal == 0)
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
            dgFacTypes.Clear();
            dgFacTypes.AddRange(WorkOrders.GroupBy(x => new { x.FacTypeID, x.FacTypeName, x.NoteDoc, x.QtyRem, x.QtyInv })
                .Select(y => new dgFacType
                {
                    FacTypeID = y.First().FacTypeID,
                    Description = y.First().FacTypeName,
                    NoteDoc = y.First().NoteDoc,
                    QtyRem = y.Sum(z => z.QtyRem),
                    QtyInv = y.Sum(z => z.QtyInv),
                }).ToList());
            int alternationindex = 0;
            int index = 0;
            string[] RCopList = Edl256.Helper.GetDocCopiesNames(RemCopies, RemCopDif, 0);
            string RCopies = RCopList[1].ToString();
            string[] ICopList = Edl256.Helper.GetDocCopiesNames(InvCopies, InvCopDif, 0);
            string ICopies = ICopList[1].ToString();
            dgWorkDocs.Clear();
            for (int i = 0; i < dgFacTypes.Count; i++)
            {
                for (int j = 0; j < dgFacTypes[i].QtyRem; j++)
                {
                    index++;
                    dgWorkDoc obj = new dgWorkDoc();
                    obj.Item = index;
                    obj.FacTypeID = dgFacTypes[i].FacTypeID;
                    obj.DocTip = "RV";
                    obj.DocLet = "R";
                    obj.DocPto = RemPto;
                    obj.MaxCopies = RemCopies;
                    obj.DifCopies = RemCopDif;
                    obj.Copies = RCopies;
                    obj.AlternationIndex = alternationindex;
                    dgWorkDocs.Add(obj);
                }
                for (int j = 0; j < dgFacTypes[i].QtyInv; j++)
                {
                    index++;
                    dgWorkDoc obj = new dgWorkDoc();
                    obj.Item = index;
                    obj.FacTypeID = dgFacTypes[i].FacTypeID;
                    obj.DocTip = "FC";
                    obj.DocLet = InvLet;
                    obj.DocPto = InvPto;
                    obj.Copies = ICopies;
                    obj.MaxCopies = InvCopies;
                    obj.DifCopies = InvCopDif;
                    obj.AlternationIndex = alternationindex;
                    dgWorkDocs.Add(obj);
                }
                alternationindex = alternationindex == 0 ? 1 : 0;
            }
            RaisePropertyChanged("SubQtyRem");
            RaisePropertyChanged("SubQtyInv");
        }
        #endregion

        #region SetPackage
        public void SetPackage()
        {
            Package.Boxes = Boxes;
            Package.EntityName = CustomerName;
            Package.ShipTypeID = ShipTypeID;

            Package.CarrierID = CarrierID;
            Package.CarrierName = CarrierName;
            Package.CarrierZoneID = CarrierZoneID;
            Package.CarrierZoneName = CarrierZoneName;

            Package.Priority = Priority;
            Package.ColdType = ColdType;
            Package.Note = Note;

            Package.AgentID = AgentID;
            Package.AgentName = AgentName;
            Package.Address = AgentAddress;
            Package.AddressNote = AgentAddressNote;
            Package.CityID = AgentCityID;
            Package.CityName = AgentCityName;
            Package.PostalCode = AgentPostalCode;
            Package.ProvCode = AgentProvCode;
        }
        #endregion

        #region Products_CollectionChanged
        private void Products_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SubQuantity");
            if (Products.Count != 0)
            {
                // detalle orderid + productid + batchid + serialid
                ProdOrders.Clear();

                // resumen orderid + productid + expdate
                dyProdOrders.ToList().ForEach(x => x.QtyDes = 0);
                for (int i = 0; i < Products.Count; i++)
                {
                    if (Products[i].ApprovedPro & Products[i].ApprovedExp & Products[i].ApprovedQty)
                    {
                        //Products[i].ApprovedQty = false;
                        int Quantity = Products[i].Quantity;
                        for (int j = 0; j < dyProdOrders.Count; j++)
                        {
                            if (dyProdOrders[j].ProductID == Products[i].ProductID &
                                Edl256.Helper.ConvertToInt32(dyProdOrders[j].ExpDate) <=
                                Edl256.Helper.ConvertToInt32(Products[i].ExpDate) &
                                dyProdOrders[j].QtyOrd > dyProdOrders[j].QtyDes)
                            {
                                int QtyDes = dyProdOrders[j].QtyFal >= Quantity ? Quantity : dyProdOrders[j].QtyFal;
                                dyProdOrders[j].QtyDes = dyProdOrders[j].QtyDes + QtyDes;
                                Quantity = Quantity - QtyDes;

                                // AGREGAR LA SERIA A dzProdOrders

                                bool IsFound = false;
                                foreach (enProdOrder item in ProdOrders)
                                {
                                    if(item.OrdID== dyProdOrders[j].OrderID & 
                                        item.ProductID==Products[i].ProductID & 
                                        item.BatchID==Products[i].BatchID & 
                                        item.WarehID==Products[i].WarehID &
                                        item.SerialID==Products[i].SerialID)
                                    {
                                        item.Quantity += QtyDes;
                                        IsFound = true;
                                        break;
                                    }
                                }
                                if(!IsFound)
                                {
                                    ProdOrders.Add(new enProdOrder() { 
                                        OrdID= dyProdOrders[j].OrderID,
                                        WarehID= Products[i].WarehID,
                                        ProductID = Products[i].ProductID,
                                        BatchID= Products[i].BatchID,
                                        SerialID= Products[i].SerialID,
                                        Quantity=QtyDes
                                    });
                                }

                                if (Quantity == 0)
                                    break;
                            }
                        }
                    }
                }

                //resumen productid +expdate
                dgProdOrders.ToList().ForEach(x => x.QtyDes = 0);
                for (int i = 0; i < Products.Count; i++)
                {
                    if (Products[i].ApprovedPro & Products[i].ApprovedExp & Products[i].ApprovedQty)
                    {
                        int Quantity = Products[i].Quantity;
                        for (int j = 0; j < dgProdOrders.Count; j++)
                        {
                            if (dgProdOrders[j].ProductID == Products[i].ProductID &
                                Edl256.Helper.ConvertToInt32(dgProdOrders[j].ExpDate) <=
                                Edl256.Helper.ConvertToInt32(Products[i].ExpDate) &
                                dgProdOrders[j].QtyOrd > dgProdOrders[j].QtyDes)
                            {
                                int QtyDes = dgProdOrders[j].QtyFal >= Quantity ? Quantity : dgProdOrders[j].QtyFal;
                                dgProdOrders[j].QtyDes = dgProdOrders[j].QtyDes + QtyDes;
                                Quantity = Quantity - QtyDes;
                                if (Quantity == 0)
                                    break;
                            }
                        }
                    }
                }

                // resumen orderid
                dgOrders.ToList().ForEach(x => x.QtyDes = 0);
                for (int i = 0; i < dyProdOrders.Count; i++)
                {
                    int QtyDes = dyProdOrders[i].QtyDes;
                    for (int j = 0; j < dgOrders.Count; j++)
                    {
                        if (dgOrders[j].OrderID == dyProdOrders[i].OrderID)
                        {
                            dgOrders[j].QtyDes = dgOrders[j].QtyDes + QtyDes;
                        }
                    }
                }

                // resumen workid
                dgWorkOrders.Where(x => x.WorkID == WorkID).ToList().ForEach(x => x.QtyDes = 0);
                for (int i = 0; i < dgOrders.Count; i++)
                {
                    int QtyDes = dgOrders[i].QtyDes;
                    for (int j = 0; j < dgWorkOrders.Count; j++)
                    {
                        if (dgWorkOrders[j].WorkID == dgOrders[i].WorkID)
                        {
                            dgWorkOrders[j].QtyDes = dgWorkOrders[j].QtyDes + QtyDes;
                        }
                    }
                }
            }
            RaisePropertyChanged("SubQtyOrd");
            RaisePropertyChanged("SubQtyFal");
            RaisePropertyChanged("FlagOrd");
        }
        public int SubQuantity
        {
            get
            {
                return Products.Where(x => x.ApprovedPro & x.ApprovedExp & x.ApprovedQty).Select(x => x.Quantity).Sum();
            }
        }
        #endregion

        #region dgOrders_CollectionChanged
        private void dgOrders_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SubQtyOrd");
            RaisePropertyChanged("SubQtyFal");
            RaisePropertyChanged("FlagOrd");
        }
        public int SubQtyOrd
        {
            get { return dgOrders.Select(x => x.QtyOrd).Sum(); }
        }
        public int SubQtyFal
        {
            get { return dgOrders.Select(x => x.QtyFal).Sum(); }
        }
        public string FlagOrd
        {
            get
            {
                return dgOrders.Select(x => x.QtyOrd).Sum() > dgOrders.Select(x => x.QtyDes).Sum() ?
                  dgOrders.Select(x => x.QtyDes).Sum() > 0 ? "y" : "r" : "";
            }
        }
        #endregion

        #region WorkIDChanged
        public override void WorkIDChanged()
        {
            Products.Clear();
            dgOrders.Clear();
            for (int i = 0; i < WorkOrders.Count; i++)
            {
                if (WorkOrders[i].WorkID == WorkID)
                {
                    dgOrders.AddRange(WorkOrders[i].Orders.GroupBy(x => new { x.WorkID, x.DocID, x.CustomerName, x.PurchaseOrder, x.SumQtyOrd })
                         .Select(y => new dgOrder
                         {
                             WorkID = y.First().WorkID,
                             FacTypeID = y.First().FacTypeID,
                             OrderID = y.First().DocID,
                             Description = y.First().CustomerName + " " + y.First().PurchaseOrder,
                             QtyOrd = y.First().SumQtyOrd
                         }).ToList().OrderBy(x => x.OrderID));
                    break;
                }
            }
            dyProdOrders.Clear();
            for (int i = 0; i < WorkOrders.Count; i++)
            {
                if (WorkOrders[i].WorkID == WorkID)
                {
                    for (int j = 0; j < WorkOrders[i].Orders.Count; j++)
                    {
                        dyProdOrders.AddRange(WorkOrders[i].Orders[j].Detail.GroupBy(x => new { x.DocID, x.ProductID, x.ProdDesc, x.ExpDate, x.QtyOrd })
                            .Select(y => new dgProdOrder
                            {
                                OrderID = y.First().DocID,
                                ProductID = y.First().ProductID,
                                ProdDesc = y.First().ProdDesc,
                                ExpDate = y.First().ExpDate,
                                QtyOrd = y.First().QtyOrd
                            }).ToList());
                    }
                    break;
                }
            }
            dgProdOrders.Clear();
            dgProdOrders.AddRange(dyProdOrders.GroupBy(x => new { x.ProductID, x.ProdDesc, x.ExpDate, x.CTempLet, x.CTempNote })
                .Select(y => new dgProdOrder
                {
                    ProductID = y.First().ProductID,
                    ProdDesc = y.First().ProdDesc,
                    ExpDate = y.First().ExpDate,
                    QtyOrd = y.Sum(z => z.QtyOrd),
                    CTempLet = y.First().CTempLet,
                    CTempNote = y.First().CTempNote
                }).ToList().OrderBy(x => x.CTempLet).ThenBy(x => x.ProdDesc).ThenBy(x => x.ExpDate));

        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (WorkOrders != null) WorkOrders.Clear();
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
        }
        #endregion
    }
    #endregion
}
