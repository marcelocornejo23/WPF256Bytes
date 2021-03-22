using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Compras
{
    #region enWordkOrderDev
    public class enWorkOrderDev : Edl256.cmBaseINPC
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
        public int QtyOrd;
        public int QtyDes;
        public int EventTypeID;
    }
    #endregion

    #region cmWorkOrdDev
    public class cmWorkOrderDev : enWorkOrderDev
    {
        public Edl256.FullObservableCollection<cmDocDevolution> Orders = new Edl256.FullObservableCollection<cmDocDevolution>();
    }
    #endregion

    #region rgPDevolution
    public class rgPDevolution : EdlDRO.cmDocsStock
    {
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
        public string AgentCityName;
        public string AgentAddress;
        public string AgentPostalCode;
        public string AgentCuit;
        public string AgentGln;
        public string CarrierName;
        #endregion
    }
    #endregion

    #region dgDevolution
    public class dgDevolution : Edl256.dgRow
    {
        private int _docid;
        private int _eventtypeid;
        private string _description;
        private int _priority;
        private int _coldtype;
        private int _qtyord;
        private int _qtydes;

        #region Properties
        public int DocID
        {
            get { return _docid; }
            set { _docid = value; RaisePropertyChanged("DocID"); }
        }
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

        #region Doc
        private int _item;
        public int Item
        {
            get { return _item; }
            set { _item = value; RaisePropertyChanged("Item"); }
        }

        private string _doclet = "X";
        private string _doctip = "RD";
        private int _docpto;
        private int _docnum;
        private int _copies;
        private int _copdif;
        private bool _printcop1;
        private bool _printcop2;
        private bool _printcop3;
        private bool _printcop4;

        public string DocLet
        {
            get { return _doclet; }
            set { _doclet = value; RaisePropertyChanged("DocLet"); }
        }
        public string DocTip
        {
            get { return _doctip; }
            set { _doctip = value; RaisePropertyChanged("DocTip"); }
        }
        public int DocPto
        {
            get { return _docpto; }
            set { _docpto = value; RaisePropertyChanged("DocPto"); }
        }
        public int DocNum
        {
            get { return _docnum; }
            set { _docnum = value; RaisePropertyChanged("DocNum"); }
        }
        public int Copies
        {
            get { return _copies; }
            set
            {
                _copies = value;
                RaisePropertyChanged("Copies");
                RaisePropertyChanged("ReadOnlyCop1");
                RaisePropertyChanged("ReadOnlyCop2");
                RaisePropertyChanged("ReadOnlyCop3");
                RaisePropertyChanged("ReadOnlyCop4");
            }
        }
        public int CopDif
        {
            get { return _copdif; }
            set
            {
                _copdif = value;
                RaisePropertyChanged("CopDif");
                RaisePropertyChanged("ReadOnlyCop1");
                RaisePropertyChanged("ReadOnlyCop2");
                RaisePropertyChanged("ReadOnlyCop3");
                RaisePropertyChanged("ReadOnlyCop4");
            }
        }
        public bool ReadOnlyCop1
        {
            get
            {
                return _copdif == 1 || _copies < 1 ? true : false;
            }
        }
        public bool ReadOnlyCop2
        {
            get
            {
                return _copdif == 2 || _copies < 2 ? true : false;
            }
        }
        public bool ReadOnlyCop3
        {
            get
            {
                return _copdif == 3 || _copies < 3 ? true : false;
            }
        }
        public bool ReadOnlyCop4
        {
            get
            {
                return _copdif == 4 || _copies < 4 ? true : false;
            }
        }
        public bool PrintCop1
        {
            get { return _printcop1; }
            set { _printcop1 = value; RaisePropertyChanged("PrintCop1"); }
        }
        public bool PrintCop2
        {
            get { return _printcop2; }
            set { _printcop2 = value; RaisePropertyChanged("PrintCop2"); }
        }
        public bool PrintCop3
        {
            get { return _printcop3; }
            set { _printcop3 = value; RaisePropertyChanged("PrintCop3"); }
        }
        public bool PrintCop4
        {
            get { return _printcop4; }
            set { _printcop4 = value; RaisePropertyChanged("PrintCop4"); }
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

    #region dgProdOrdDev
    public class dgProdOrdDev : Edl256.dgRow
    {
        public int WarehID = 11;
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

    #region dgWorkOrdDevProduct
    public class dgWorkOrdDevProduct : EdlDRO.dgProdSerDetail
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

    #region cmRegPDevolution
    public class cmRegPDevolution : rgPDevolution
    {
        public int DCDocID;
        public bool OrdProc;
        public int WarehID = 11;
        public int EventTypeIDDev = 5;
        public int EventTypeIDVto = 18;
        public int EventTypeIDPro = 20;
        public List<enWorkOrderDev> DevOrders = new List<enWorkOrderDev>();
        public Edl256.FullObservableCollection<dgWorkOrdDevProduct> Products = new Edl256.FullObservableCollection<dgWorkOrdDevProduct>();
        public Edl256.FullObservableCollection<dgProductReEnt> ProdReEnt = new Edl256.FullObservableCollection<dgProductReEnt>();
        public Edl256.FullObservableCollection<dgDevolution> Devolutions = new Edl256.FullObservableCollection<dgDevolution>();
        public Edl256.FullObservableCollection<dgOrdDev> Orders = new Edl256.FullObservableCollection<dgOrdDev>();
        public Edl256.FullObservableCollection<dgProdOrdDev> ProdOrders = new Edl256.FullObservableCollection<dgProdOrdDev>();
        public List<dgDevolutionDetail> DevolutionDetails = new List<dgDevolutionDetail>();
        public Edl256.FullObservableCollection<dgBoxLabel> dgBoxLabel = new Edl256.FullObservableCollection<dgBoxLabel>();
        public cmPackage Package = new cmPackage();

        private int _boxes;
        public int Boxes
        {
            get { return _boxes; }
            set { _boxes = value; RaisePropertyChanged("Boxes"); }
        }

        public cmRegPDevolution()
        {
            Products.CollectionChanged += Products_CollectionChanged;
            ProdOrders.CollectionChanged += ProdOrders_CollectionChanged;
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
                    QtyPro += DevOrders.Where(x => x.DocID == item.DocID).Sum(x => x.QtyOrd);
                    NatPro += DevOrders.Where(x => x.DocID == item.DocID & x.CTempID == 1).Sum(x => x.QtyOrd);
                    ColPro += DevOrders.Where(x => x.DocID == item.DocID & x.CTempID != 1).Sum(x => x.QtyOrd);
                    DevOrders.Where(x => x.DocID == item.DocID).ToList().ForEach(x => x.Proc = true);
                    DevOrders.Where(x => x.DocID == item.DocID).ToList().ForEach(x => x.EventTypeID = EventTypeIDPro);
                }
                else
                {
                    QtyDev += DevOrders.Where(x => x.DocID == item.DocID && x.VtoDate > DateTime.Now).Sum(x => x.QtyOrd);
                    NatDev += DevOrders.Where(x => x.DocID == item.DocID && x.VtoDate > DateTime.Now & x.CTempID == 1).Sum(x => x.QtyOrd);
                    ColDev += DevOrders.Where(x => x.DocID == item.DocID && x.VtoDate > DateTime.Now & x.CTempID != 1).Sum(x => x.QtyOrd);
                    QtyVto += DevOrders.Where(x => x.DocID == item.DocID && x.VtoDate <= DateTime.Now).Sum(x => x.QtyOrd);
                    DevOrders.Where(x => x.DocID == item.DocID && x.VtoDate > DateTime.Now).ToList().ForEach(x => x.Proc = true);
                    DevOrders.Where(x => x.DocID == item.DocID && x.VtoDate <= DateTime.Now).ToList().ForEach(x => x.Proc = true);
                    DevOrders.Where(x => x.DocID == item.DocID && x.VtoDate > DateTime.Now).ToList().ForEach(x => x.EventTypeID = EventTypeIDDev);
                    DevOrders.Where(x => x.DocID == item.DocID && x.VtoDate <= DateTime.Now).ToList().ForEach(x => x.EventTypeID = EventTypeIDVto);
                }
                DevOrders.Where(x => x.DocID == item.DocID).ToList().ForEach(x => x.Proc = true);
            }
            foreach (enWorkOrderDev item in DevOrders.Where(x => x.Proc == true))
            {
                switch (EventTypeID)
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
                DocID = 1,
                Description = "DEVOLUCION GENERAL",
                EventTypeID = EventTypeIDDev,
                ColdType = NatDev > 0 & ColDev == 0 ? 1 : (NatDev > 0 ? 3 : 2),
                Priority = PriDev,
                QtyOrd = QtyDev
            }); ; ;
            if (QtyVto > 0) Devolutions.Add(new dgDevolution
            {
                DocID = 2,
                Description = "DEVOLUCION POR VENCIMIENTO",
                EventTypeID = EventTypeIDVto,
                ColdType = 1,
                Priority = PriVto,
                QtyOrd = QtyVto
            });
            if (QtyPro > 0) Devolutions.Add(new dgDevolution
            {
                DocID = 3,
                Description = "DEVOLUCION POR PROHIBICION",
                EventTypeID = EventTypeIDPro,
                ColdType = NatPro > 0 & ColDev == 0 ? 1 : (NatPro > 0 ? 3 : 2),
                Priority = PriPro,
                QtyOrd = QtyPro
            });
            DevolutionDetails.Clear();
            List<dgDevolutionDetail> oCol = DevOrders.Where(x => x.Proc == true).GroupBy(x => new { x.DocID, x.PackID, x.ProductID, x.BatchID, x.SerialID, x.SNTInf })
                .Select(y => new dgDevolutionDetail
                {
                    DocID = y.First().EventTypeID == EventTypeIDDev ? 1 : (y.First().EventTypeID == EventTypeIDVto ? 2 : 3),
                    WarehID = WarehID,
                    StockID = y.First().StockID,
                    PackID = y.First().PackID,
                    ProductID = y.First().ProductID,
                    BatchID = y.First().BatchID,
                    SerialID = y.First().SerialID,
                    OrdID = y.First().DocID,
                    SNTInf = y.First().SNTInf,
                    Quantity = y.Sum(z => z.QtyOrd)
                }).ToList();
            DevolutionDetails.AddRange(oCol);
            RaisePropertyChanged("SubQtyOrd");
            RaisePropertyChanged("SubQtyFal");
            RaisePropertyChanged("FlagOrd");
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
            ProdOrders.AddRange(DevOrders.Where(x => x.Proc).GroupBy(x => new { x.ProductID, x.BatchID, x.SerialID })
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
                    QtyOrd = DevOrders.Where(x => x.ProductID == y.First().ProductID & x.BatchID == y.First().BatchID & x.SerialID == y.First().SerialID).Sum(x => x.QtyOrd)
                }).ToList().OrderBy(x => x.ProdDesc).ThenBy(x => x.Batch).ThenBy(x => x.TraceGS1));
        }
        #endregion

        #region SetWorkDocs
        public void SetWorkDocs()
        {
            Boxes = 1;
            for (int i = 0; i < Devolutions.Count; i++)
            {
                if (Devolutions[i].ColdType > 1 || Devolutions[i].QtyFal == 0)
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
            foreach (dgDevolution item in Devolutions)
            {
                index++;
                item.Item = index;
                item.AlternationIndex = alternationindex;
                item.DocPto = RemPto;
                item.Copies = RemCopies;
                item.CopDif = RemCopDif;
                item.PrintCop1 = !item.ReadOnlyCop1;
                item.PrintCop2 = !item.ReadOnlyCop2;
                item.PrintCop3 = !item.ReadOnlyCop3;
                item.PrintCop4 = !item.ReadOnlyCop4;
                alternationindex = alternationindex == 0 ? 1 : 0;
            }
            RaisePropertyChanged("SubQtyRem");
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
                DevOrders.ToList().ForEach(x => x.QtyDes = 0);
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
                int QtyDev = DevOrders.Where(x => x.Proc & x.EventTypeID == EventTypeIDDev).Select(x => x.QtyDes).Sum();
                int QtyVto = DevOrders.Where(x => x.Proc & x.EventTypeID == EventTypeIDVto).Select(x => x.QtyDes).Sum();
                int QtyPro = DevOrders.Where(x => x.Proc & x.EventTypeID == EventTypeIDPro).Select(x => x.QtyDes).Sum();
                Devolutions.Where(x => x.EventTypeID == EventTypeIDDev).ToList().ForEach(x => x.QtyDes = QtyDev);
                Devolutions.Where(x => x.EventTypeID == EventTypeIDVto).ToList().ForEach(x => x.QtyDes = QtyVto);
                Devolutions.Where(x => x.EventTypeID == EventTypeIDPro).ToList().ForEach(x => x.QtyDes = QtyPro);
                RaisePropertyChanged("SubQtyOrd");
                RaisePropertyChanged("SubQtyFal");
                RaisePropertyChanged("FlagOrd");
            }
        }
        public int SubQuantity
        {
            get
            {
                return Products.Where(x => x.ApprovedPro & x.ApprovedBat & x.ApprovedSer & x.ApprovedQty).Select(x => x.Quantity).Sum();
            }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Devolutions != null) Devolutions.Clear();
            if (Orders != null) Orders.Clear();
            if (ProdOrders != null) ProdOrders.Clear();
            if (Products != null) Products.Clear();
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
}
