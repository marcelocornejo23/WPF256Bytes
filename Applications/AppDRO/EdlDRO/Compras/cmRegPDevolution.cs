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
        //private int _workid;
        //public int WorkID
        //{
        //    get { return _workid; }
        //    set
        //    {
        //        _workid = value;
        //        RaisePropertyChanged("WorkID");
        //        WorkIDChanged();
        //    }
        //}
        //public virtual void WorkIDChanged() { }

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
        public int CTempID;
        public string CTempName;
        public string CTempNote;
        public int QtyOrd;
    }
    #endregion

    public class cmWorkOrderDev : enWorkOrderDev
    {
        public Edl256.FullObservableCollection<cmDocDevolution> Orders = new Edl256.FullObservableCollection<cmDocDevolution>();
    }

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

    #region dgWorkOrdDev
    public class dgWorkOrdDev : Edl256.dgRow
    {
        private int _workid;
        private string _description;
        private string _notedoc;
        private int _coldtype;
        private int _remcopies;
        private int _remcopdif;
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
                return WorkID == 0 ? "" : Edl256.Helper.StrZero(WorkID, 8);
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
                RaisePropertyChanged("OrderNum");
            }
        }
        public string OrderNum
        {
            get
            {
                return DocID == 0 ? "" : Edl256.Helper.StrZero(DocID, 8);
            }
        }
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
                    if (ProductID == 0 & Quantity > 0)
                        ErrorMsg = "DEBE SELECCIONAR EL PRODUCTO";
                    break;
                case "BatchID":
                    if (BatchID == 0 & ProductID != 0)
                        ErrorMsg = "DEBE ESPECIFICAR EL LOTE";
                    break;
                case "Quantity":
                    if (((ApprovedSer & SerialID > 0) || (ApprovedBat & SerialID == 0)) & QtyFocus & (Quantity > QtyDisp || Quantity < 1))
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
        public int EvenTypeIDDev = 5;
        public int EventTypeIDVto = 18;
        public int EventTypeIDPro = 20;
        public List<enWorkOrderDev> DevOrders = new List<enWorkOrderDev>();
        public Edl256.FullObservableCollection<dgWorkOrdDevProduct> Products = new Edl256.FullObservableCollection<dgWorkOrdDevProduct>();
        public Edl256.FullObservableCollection<dgWorkOrdDev> WorkOrders = new Edl256.FullObservableCollection<dgWorkOrdDev>();
        public Edl256.FullObservableCollection<dgOrdDev> Orders = new Edl256.FullObservableCollection<dgOrdDev>();
        public Edl256.FullObservableCollection<dgProdOrdDev> ProdOrders = new Edl256.FullObservableCollection<dgProdOrdDev>();

        public Edl256.FullObservableCollection<cmDocDevolution> Devolutions = new Edl256.FullObservableCollection<cmDocDevolution>();

        //private Edl256.FullObservableCollection<dgProdOrdDev> dxProdOrders = new Edl256.FullObservableCollection<dgProdOrdDev>();
        //private Edl256.FullObservableCollection<dgProdOrdDev> dyProdOrders = new Edl256.FullObservableCollection<dgProdOrdDev>();
        //public Edl256.FullObservableCollection<dgProdOrdDev> dzProdOrders = new Edl256.FullObservableCollection<dgProdOrdDev>();

        private int _boxes;
        public int Boxes
        {
            get { return _boxes; }
            set { _boxes = value; RaisePropertyChanged("Boxes"); }
        }

        public cmRegPDevolution()
        {
            Products.CollectionChanged += Products_CollectionChanged;
        }

        #region SetOrders
        public void SetOrders()
        {
            DevOrders.ToList().ForEach(x => x.Proc = false);
            int QtyDev = 0;
            int QtyVto = 0;
            int QtyPro = 0;
            foreach (dgOrdDev item in Orders.Where(x => x.Proc))
            {
                if (item.Recall)
                {
                    QtyPro += DevOrders.Where(x => x.DocID == item.DocID).Sum(x => x.QtyOrd);
                }
                else
                {
                    QtyDev += DevOrders.Where(x => x.DocID == item.DocID && x.VtoDate > DateTime.Now).Sum(x => x.QtyOrd);
                    QtyVto += DevOrders.Where(x => x.DocID == item.DocID && x.VtoDate <= DateTime.Now).Sum(x => x.QtyOrd);
                }
                DevOrders.Where(x => x.DocID == item.DocID).ToList().ForEach(x => x.Proc = true);
            }
            WorkOrders.Clear();
            if (QtyDev > 0) WorkOrders.Add(new dgWorkOrdDev
            {
                WorkID = 1,
                Description = "DEVOLUCION GENERAL",
                QtyOrd = QtyDev
            });
            if (QtyVto > 0) WorkOrders.Add(new dgWorkOrdDev
            {
                WorkID = 2,
                Description = "DEVOLUCION POR VENCIMIENTO",
                QtyOrd = QtyVto
            });
            if (QtyPro > 0) WorkOrders.Add(new dgWorkOrdDev
            {
                WorkID = 3,
                Description = "DEVOLUCION POR PROHIBICION",
                QtyOrd = QtyPro
            });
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
                return Orders.Select(x => x.QtyOrd).Sum() > Orders.Select(x => x.QtyDes).Sum() ?
                  Orders.Select(x => x.QtyDes).Sum() > 0 ? "y" : "r" : "";
            }
        }
        public void ZSetCollections()
        {
            //dgWorkOrders.Clear();
            //dgWorkOrders.AddRange(WorkOrders.GroupBy(x => new { x.DocCauseID })
            //    .Select(y => new dgWorkOrdDev
            //    {
            //        WorkID = y.First().DocCauseID,
            //        Description = y.First().DocCauseName,
            //        QtyOrd = WorkOrders.Where(x => x.DocCauseID == y.First().DocCauseID).Sum(x => x.QtyOrd)
            //    }).ToList().OrderBy(x => x.WorkID));
            //dgProdOrders.Clear();
            //dgProdOrders.AddRange(WorkOrders.GroupBy(x => new { x.ProductID, x.BatchID, x.SerialID })
            //    .Select(y => new dgProdOrdDev
            //    {
            //        PackID = y.First().PackID,
            //        LabelPack = y.First().LabelPack,
            //        ProductID = y.First().ProductID,
            //        ProductName = y.First().ProductName,
            //        Detail = y.First().Detail,
            //        BarCode = y.First().BarCode,
            //        CTempID = y.First().CTempID,
            //        CTempName = y.First().CTempName,
            //        CTempNote = y.First().CTempNote,
            //        BatchID = y.First().BatchID,
            //        Batch = y.First().BatchName,
            //        VtoDate = y.First().VtoDate,
            //        SerialID = y.First().SerialID,
            //        LabelCode = y.First().LabelCode,
            //        TraceCode = y.First().TraceCode,
            //        SerieLength = y.First().SerieLength,
            //        UnitItem = y.First().UnitItem,
            //        QtyOrd = WorkOrders.Where(x => x.ProductID == y.First().ProductID & x.BatchID == y.First().BatchID & x.SerialID == y.First().SerialID).Sum(x => x.QtyOrd)
            //    }).ToList().OrderBy(x => x.ProdDesc).ThenBy(x => x.Batch).ThenBy(x => x.TraceGS1));

            //Devolutions.Clear();
            //Devolutions.AddRange(WorkOrders.GroupBy(x => new { x.DocCauseID })
            //    .Select(y => new cmDocDevolution
            //    {
            //        DocID=y.First().DocCauseID
            //    }).ToList());

            //foreach (enWorkOrderDev item in WorkOrders.OrderBy(x=>x.DocCauseID))
            //{
            //    foreach (cmDocDevolution itex in Devolutions)
            //    {
            //        if(item.DocCauseID==itex.DocID)
            //        {
            //            itex.Detail.Add(new dgDevolutionDetail { 
            //                PackID=item.PackID,
            //                ProductID=item.ProductID,
            //                BatchID=item.BatchID,
            //                SerialID=item.SerialID,
            //                Quantity=item.QtyOrd
            //            });
            //        }
            //    }
            //}

            //if (WorkOrders.Count > 0)
            //{
            //    SupplierName = WorkOrders[0].SupplierName;
            //    Address = WorkOrders[0].Address;
            //    CityName = WorkOrders[0].CityName;
            //    PostalCode = WorkOrders[0].PostalCode;
            //    Cuit = WorkOrders[0].Cuit;
            //    IvaName = WorkOrders[0].IvaName;
            //}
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

        #region Products_CollectionChanged
        private void Products_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SubQuantity");
            if (Products.Count != 0)
            {
                // detalle orderid + productid + batchid + serialid
                //dzProdOrders.Clear();

                //// resumen orderid + productid + expdate
                //dyProdOrders.ToList().ForEach(x => x.QtyDes = 0);
                //for (int i = 0; i < Products.Count; i++)
                //{
                //    if (Products[i].ApprovedPro & Products[i].ApprovedExp & Products[i].ApprovedQty)
                //    {
                //        //Products[i].ApprovedQty = false;
                //        int Quantity = Products[i].Quantity;
                //        for (int j = 0; j < dyProdOrders.Count; j++)
                //        {
                //            if (dyProdOrders[j].ProductID == Products[i].ProductID &
                //                dyProdOrders[j].BatchID == Products[i].BatchID &
                //                dyProdOrders[j].SerialID == Products[i].SerialID &
                //                dyProdOrders[j].QtyOrd > dyProdOrders[j].QtyDes)
                //            {
                //                int QtyDes = dyProdOrders[j].QtyFal >= Quantity ? Quantity : dyProdOrders[j].QtyFal;
                //                dyProdOrders[j].QtyDes = dyProdOrders[j].QtyDes + QtyDes;
                //                Quantity = Quantity - QtyDes;
                //                if (Quantity == 0)
                //                    break;
                //                // AGREGAR LA SERIA A dzProdOrders
                //            }
                //        }
                //    }
                //}

                //resumen productid +expdate
                //dgProdOrders.ToList().ForEach(x => x.QtyDes = 0);
                //for (int i = 0; i < Products.Count; i++)
                //{
                //    if (Products[i].ApprovedPro & Products[i].ApprovedExp & Products[i].ApprovedQty)
                //    {
                //        int Quantity = Products[i].Quantity;
                //        for (int j = 0; j < dgProdOrders.Count; j++)
                //        {
                //            if (dgProdOrders[j].ProductID == Products[i].ProductID)
                //            {
                //                int a = 1;
                //            }
                //            if (dgProdOrders[j].ProductID == Products[i].ProductID &
                //                dgProdOrders[j].BatchID == Products[i].BatchID &
                //                dgProdOrders[j].SerialID == Products[i].SerialID &
                //                dgProdOrders[j].QtyOrd > dgProdOrders[j].QtyDes)
                //            {
                //                int QtyDes = dgProdOrders[j].QtyFal >= Quantity ? Quantity : dgProdOrders[j].QtyFal;
                //                dgProdOrders[j].QtyDes = dgProdOrders[j].QtyDes + QtyDes;
                //                Quantity = Quantity - QtyDes;
                //                if (Quantity == 0)
                //                    break;
                //            }
                //        }
                //    }
                //}

                //// resumen orderid
                //dgOrders.ToList().ForEach(x => x.QtyDes = 0);
                //for (int i = 0; i < dgProdOrders.Count; i++)
                //{
                //    int QtyDes = dgProdOrders[i].QtyDes;
                //    for (int j = 0; j < dgOrders.Count; j++)
                //    {
                //        if (dgOrders[j].OrderID == dgProdOrders[i].OrderID)
                //        {
                //            dgOrders[j].QtyDes = dgOrders[j].QtyDes + QtyDes;
                //        }
                //    }
                //}

                //// resumen workid
                //dgWorkOrders.Where(x => x.WorkID == WorkID).ToList().ForEach(x => x.QtyDes = 0);
                //for (int i = 0; i < dgOrders.Count; i++)
                //{
                //    int QtyDes = dgOrders[i].QtyDes;
                //    for (int j = 0; j < dgWorkOrders.Count; j++)
                //    {
                //        if (dgWorkOrders[j].WorkID == dgOrders[i].WorkID)
                //        {
                //            dgWorkOrders[j].QtyDes = dgWorkOrders[j].QtyDes + QtyDes;
                //        }
                //    }
                //}
            }
            //RaisePropertyChanged("SubQtyOrd");
            //RaisePropertyChanged("SubQtyFal");
            //RaisePropertyChanged("FlagOrd");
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
            if (WorkOrders != null) WorkOrders.Clear();
            if (Orders != null) Orders.Clear();
            if (ProdOrders != null) ProdOrders.Clear();
            if (Products != null) Products.Clear();
        }
        #endregion
    }
    #endregion
}
