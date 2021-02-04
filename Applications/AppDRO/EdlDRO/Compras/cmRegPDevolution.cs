using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Compras
{
    #region enWordkOrderDev
    public class enWorkOrderDev
    {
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
        public int DOrdTypeID;
        public string DOrdTypeName;
        public int PackID;
        public string PackCode;
        public int ProductID;
        public string ProductName;
        public string Detail;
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

    #region rgPDevolution
    public class rgPDevolution : Edl256.cmRegs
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
        private int _workid;
        private int _orderid;
        private string _description;
        private int _qtyord;
        private int _qtydes;
        public int WorkID
        {
            get { return _workid; }
            set { _workid = value; RaisePropertyChanged("WorkID"); }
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
        public string OrderNum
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

    #region dgProdOrdDev
    public class dgProdOrdDev : Edl256.dgRow
    {
        private int _orderid;
        private int _productid;
        private string _proddesc;
        private string _expdate = "";
        private int _qtyord;
        private int _qtydes;
        private string _ctemplet;
        private string _ctempnote;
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
    }
    #endregion

    #region dgWorkOrdDevProduct
    public class dgWorkOrdDevProduct : EdlDRO.dgProdSerDetail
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
                    if (ProductID == 0 & Quantity > 0)
                        ErrorMsg = "DEBE SELECCIONAR EL PRODUCTO";
                    break;
                case "BatchID":
                    if (BatchID == 0 & ProductID != 0)
                        ErrorMsg = "DEBE ESPECIFICAR EL LOTE";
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
        public List<enWorkOrderDev> WorkOrders = new List<enWorkOrderDev>();
        public Edl256.FullObservableCollection<dgWorkOrdDevProduct> Products = new Edl256.FullObservableCollection<dgWorkOrdDevProduct>();
        public Edl256.FullObservableCollection<dgWorkOrdDev> dgWorkOrders = new Edl256.FullObservableCollection<dgWorkOrdDev>();
        public Edl256.FullObservableCollection<dgOrdDev> dgOrders = new Edl256.FullObservableCollection<dgOrdDev>();
        public Edl256.FullObservableCollection<dgProdOrdDev> dgProdOrders = new Edl256.FullObservableCollection<dgProdOrdDev>();
        private Edl256.FullObservableCollection<dgProdOrdDev> dxProdOrders = new Edl256.FullObservableCollection<dgProdOrdDev>();
        private Edl256.FullObservableCollection<dgProdOrdDev> dyProdOrders = new Edl256.FullObservableCollection<dgProdOrdDev>();
        public Edl256.FullObservableCollection<dgProdOrdDev> dzProdOrders = new Edl256.FullObservableCollection<dgProdOrdDev>();

        private int _boxes;
        public int Boxes
        {
            get { return _boxes; }
            set { _boxes = value; RaisePropertyChanged("Boxes"); }
        }

        public cmRegPDevolution()
        {
            dgOrders.CollectionChanged += dgOrders_CollectionChanged;
            Products.CollectionChanged += Products_CollectionChanged;
        }
        public void SetCollections()
        {
            dgWorkOrders.Clear();
            //dgWorkOrders.AddRange(WorkOrders.GroupBy(x => new { x.WorkID, x.NoteDoc, x.ColdType, x.SumQtyOrd })
            //    .Select(y => new dgWorkOrdDev
            //    {
            //        WorkID = y.First().WorkID,
            //        Description = y.First().FacTypeNamei,
            //        NoteDoc = y.First().NoteDoc,
            //        ColdType = y.First().ColdType,
            //        QtyOrd = y.First().SumQtyOrd
            //    }).ToList().OrderBy(x => x.WorkID));
            if (WorkOrders.Count > 0)
            {
                SupplierName = WorkOrders[0].SupplierName;
                Address = WorkOrders[0].Address;
                CityName = WorkOrders[0].CityName;
                PostalCode = WorkOrders[0].PostalCode;
                Cuit = WorkOrders[0].Cuit;
                IvaName = WorkOrders[0].IvaName;
            }
        }

        #region Products_CollectionChanged
        private void Products_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SubQuantity");
            if (Products.Count != 0)
            {
                // detalle orderid + productid + batchid + serialid
                dzProdOrders.Clear();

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
                                if (Quantity == 0)
                                    break;
                                // AGREGAR LA SERIA A dzProdOrders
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
    }
    #endregion
}
