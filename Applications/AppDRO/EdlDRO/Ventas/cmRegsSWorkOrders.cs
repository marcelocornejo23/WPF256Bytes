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

        public string PrnUser;
        public DateTime PrnDate;
        public int PrepType;
        public string PreUser;
        public string UpdUser;
        public DateTime UpdDate;
        public int Orders;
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
        private int _docformid;
        private int _qtyord;
        private int _qtydes;
        private int _priority;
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
        public int DocFormID
        {
            get { return _docformid; }
            set { _docformid = value; RaisePropertyChanged("DocFormID"); }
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

        #region Varios
        public string DesTyp;
        public int DesID;
        public int Item;
        public string ProductName;
        public string Detail;
        public string Certificate;
        public decimal UnitPrice;
        public decimal Disc1;
        public decimal Disc2;
        public decimal UnitPCost;
        public decimal AverageCost;
        public int DecPrice;
        public bool FixPrice;
        public int CTypeID;
        public int HTypeID;
        public int CTempID;
        public string CTempName;
        public string LaboratoryName;
        public string DrugName;
        public string Note;
        public int Units;
        public string Power;
        public string MUnitName;
        public string DosageName;
        public string DosageUnit;
        #endregion
    }
    #endregion

    #region enProdOrder
    public class enProdOrder : dgProdDocDetail
    {
        public int OrdID;
        public int Quantity;
        public string DesTyp;
        public int DesID;
        public bool FixPrice;
        public string Note;
        public string Power;
        public string MUnitName;
        public string DosageName;
        public string DosageUnit;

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
                        if (WarehID == 5 || WarehID == 6)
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
        public int WorkID;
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
        private int _doctypeid;
        private int _customerid;
        private int _agentid;
        private int _priority;
        private int _coldtype;
        private int _shiptypeid;
        private bool _deliverypayment;
        private int _carrierid;
        private int _packid;
        private int _preptype;
        private string _preuser;
        private DateTime _predate;
        private string _notedoc;
        private int _remcopies;
        private int _remcopdif;
        private int _invcopies;
        private int _invcopdif;
        private int _docformid;
        private int _rempto;
        private string _remcai;
        private DateTime _remcaiexp;
        private int _invpto;
        private string _invlet;
        private bool _stopfacturas;
        private string _remitos;
        private int _doccopies;
        #endregion

        #region Properties
        public int InvTypeID
        {
            get { return _invtypeid; }
            set { _invtypeid = value; RaisePropertyChanged("InvTypeID"); }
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
        public int PrepType
        {
            get { return _preptype; }
            set { _preptype = value; RaisePropertyChanged("PrepType"); }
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

        public bool StopFacturas
        {
            get { return _stopfacturas; }
            set
            {
                _stopfacturas = value;
                RaisePropertyChanged("InvPrn");
                RaisePropertyChanged("InvOrd");
                RaisePropertyChanged("InvRem");
            }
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
                if (!StopFacturas)
                {
                    if (DocTypeID == 11 || DocTypeID == 12 || DocTypeID == 14 || DocTypeID == 16 || DocTypeID == 18)
                        RetVal = true;
                }
                return RetVal;
            }
        }
        public bool InvOrd  // imprime una factura por cada pedido
        {
            get
            {
                bool RetVal = false;
                if (!StopFacturas)
                {
                    if (DocTypeID == 11)
                        RetVal = true;
                }
                return RetVal;
            }
        }
        public bool InvRem  // imprime una factura por cada remito
        {
            get
            {
                bool RetVal = false;
                if (!StopFacturas)
                {
                    if (DocTypeID == 15 || DocTypeID == 16 || DocTypeID == 17 || DocTypeID == 18)
                        RetVal = true;
                }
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
        public int DocFormID
        {
            get { return _docformid; }
            set { _docformid = value; RaisePropertyChanged("DocFormID"); }
        }
        public int RemPto
        {
            get { return _rempto; }
            set { _rempto = value; RaisePropertyChanged("RemPto"); }
        }
        public string RemCai
        {
            get { return _remcai; }
            set { _remcai = value; RaisePropertyChanged("RemCai"); }
        }
        public DateTime RemCaiExp
        {
            get { return _remcaiexp; }
            set { _remcaiexp = value; RaisePropertyChanged("RemCaiExp"); }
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
        public string Remitos
        {
            get { return _remitos; }
            set { _remitos = value; RaisePropertyChanged("Remitos"); }
        }
        public int DocCopies
        {
            get { return _doccopies; }
            set { _doccopies = value; RaisePropertyChanged("DocCopies"); }
        }
        #endregion

        #region Varios
        public string CustomerName;
        public string CustAddress;
        public string CustCityName;
        public string CustProvCode;
        public string CustProvinceName;
        public string CustPostalCode;
        public string CustCuit;
        public int CustIvaID;
        public string CustIvaName;
        public string InvCustomerName;
        public string InvAddress;
        public string InvCityName;
        public string InvProvCode;
        public string InvProvinceName;
        public string InvPostalCode;
        public string InvCuit;
        public int InvIvaID;
        public string InvIvaName;
        public bool FCE;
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
        public string ShipNote;
        #endregion
    }
    #endregion

    #region cmWorkOrder
    public class cmWorkOrder : rgWorkOrder
    {
        #region Varios
        public string InvTypeName;
        public int FacTypeID;
        public string FacTypeName;
        public int FacItemID;
        public string FacItemName;
        public int CustInvID;
        public int CustPayID;
        public int DecPrice;
        public int FixPrice;
        public int TemplateID;
        public string AccDeuID;
        public string AccAcrID;
        public int ConceptoID;
        public int PayTypeID;
        public string PayTypeName;
        public int DaysDue;
        public int PayMethID;
        public string PayMethName;
        public int DaysVal;
        public decimal DiscountG;
        public bool FDiscount;
        public int SPersonID;
        public decimal PerSale;
        public decimal PerPaid;
        public bool FinPrice;
        #endregion

        #region Observaciones
        public string RemObsAdicionales1;
        public string RemObsAdicionales2;
        public string RemObsAdicionales3;
        public string RemObsAdicionales4;
        public string InvObsAdicionales1;
        public string InvObsAdicionales2;
        public string InvObsAdicionales3;
        public string InvObsAdicionales4;
        public string InvObsAdicionales5;
        public string InvObsAdicionales6;
        #endregion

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

        public Edl256.FullObservableCollection<rgDocDispatchNote> DispatchNotes = new Edl256.FullObservableCollection<rgDocDispatchNote>();
        public Edl256.FullObservableCollection<rgDocInvoice> Invoices = new Edl256.FullObservableCollection<rgDocInvoice>();

        public Edl256.FullObservableCollection<dgFacType> dgFacTypes = new Edl256.FullObservableCollection<dgFacType>();
        public Edl256.FullObservableCollection<dgWorkDoc> dgWorkDocs = new Edl256.FullObservableCollection<dgWorkDoc>();
        public Edl256.FullObservableCollection<dgBoxLabel> dgBoxLabel = new Edl256.FullObservableCollection<dgBoxLabel>();

        public rgPackage Package = new rgPackage();

        public int CustInvID;
        public int FacTypeID;
        public bool GenInvoices = false;
        public bool wsAfipFElect = false;
        public int SubDiaID = 3;
        public int IvaTasaID = 0;
        public int IvaTaxID = 1;   // Iva Debito Fiscal
        public List<EdlERP.enTaxes> Taxes;
        public List<EdlERP.enTaxBook> TaxBook;
        public string AccDeuID;
        public string AccDeuName;
        public string AccAcrID;
        public string AccAcrName;
        public string AccNgrID;
        public string AccNgrName;
        public List<EdlERP.dgPercepcionesIBCust> PerIBCust = new List<EdlERP.dgPercepcionesIBCust>();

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
                    Priority = y.First().Priority,
                    QtyOrd = y.First().SumQtyOrd
                }).ToList().OrderBy(x => x.WorkID == WorkOrders[0].WorkID ? 0 : 1).ThenBy(x => x.WorkID));
                CustomerName = WorkOrders[0].CustomerName;
                CustAddress = WorkOrders[0].CustAddress;
                CustCityName = WorkOrders[0].CustCityName;
                CustPostalCode = WorkOrders[0].CustPostalCode;
                CustProvCode = WorkOrders[0].CustProvCode;
                CustCuit = WorkOrders[0].CustCuit;
                CustIvaName = WorkOrders[0].CustIvaName;
                AgentName = WorkOrders[0].AgentName;
                AgentAddress = WorkOrders[0].AgentAddress;
                AgentAddressNote = WorkOrders[0].AgentAddressNote;
                AgentCityID = WorkOrders[0].AgentCityID;
                AgentCityName = WorkOrders[0].AgentCityName;
                AgentPostalCode = WorkOrders[0].AgentPostalCode;
                AgentProvCode = WorkOrders[0].AgentProvCode;
                AgentCuit = WorkOrders[0].AgentCuit;
                AgentGln = WorkOrders[0].AgentGln;
                CarrierID = WorkOrders[0].CarrierID;
                CarrierName = WorkOrders[0].CarrierName;
            }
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
            dgFacTypes.Clear();
            dgFacTypes.AddRange(WorkOrders.GroupBy(x => new { x.FacTypeID, x.FacTypeName, x.NoteDoc })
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
            int QtyNat = 0;
            int QtyCol = 0;
            dgWorkDocs.Clear();
            foreach (rgDocDispatchNote item in DispatchNotes)
            {
                foreach (dgDispatchNoteDetail itep in item.Detail)
                {
                    if (itep.CTempID == 1)
                        QtyNat += itep.Quantity;
                    else
                        QtyCol += itep.Quantity;
                }
                string[] RCopList = Edl256.Helper.GetDocCopiesNames(item.Copies, item.CopDif, 0);
                string RCopies = RCopList[1].ToString();
                index++;
                dgWorkDoc obj = new dgWorkDoc();
                obj.Item = index;
                obj.FacTypeID = item.FacTypeID;
                obj.DocTip = "RV";
                obj.DocLet = "R";
                obj.DocID = item.DocID;
                obj.DocPto = item.DocPto;
                obj.DocNum = item.DocNum;
                obj.MaxCopies = RemCopies;
                obj.DifCopies = RemCopDif;
                obj.Copies = RCopies;
                obj.AlternationIndex = alternationindex;
                dgWorkDocs.Add(obj);
            }

            alternationindex = alternationindex == 0 ? 1 : 0;
            foreach (rgDocInvoice item in Invoices)
            {
                foreach (dgInvoiceDetail itep in item.Detail)
                {
                    if (itep.CTempID == 1)
                        QtyNat += itep.Quantity;
                    else
                        QtyCol += itep.Quantity;
                }
                string[] ICopList = Edl256.Helper.GetDocCopiesNames(item.Copies, item.CopDif, 0);
                string ICopies = ICopList[1].ToString();
                index++;
                dgWorkDoc obj = new dgWorkDoc();
                obj.Item = index;
                obj.FacTypeID = item.FacTypeID;
                obj.DocTip = "FC";
                obj.DocLet = "C";
                obj.DocID = item.DocID;
                obj.DocPto = item.DocPto;
                obj.DocNum = item.DocNum;
                obj.Copies = ICopies;
                obj.MaxCopies = InvCopies;
                obj.DifCopies = InvCopDif;
                obj.AlternationIndex = alternationindex;
                dgWorkDocs.Add(obj);
            }

            RaisePropertyChanged("SubQtyRem");
            RaisePropertyChanged("SubQtyInv");

            Boxes = QtyNat > 0 & QtyCol > 0 ? 2 : 1;
            dgBoxLabel.Clear();
            dgBoxLabel oLab = new dgBoxLabel();
            oLab.CarrierID = CarrierID;
            oLab.CarrierName = CarrierName;
            oLab.Boxes = Boxes;
            oLab.Print = true;
            dgBoxLabel.Add(oLab);
        }
        #endregion

        #region SetPackage
        public void SetPackage()
        {
            Package.Boxes = dgBoxLabel[0].Boxes;
            Package.EntityID = CustomerID;
            Package.EntityName = CustomerName;
            Package.ShipTypeID = ShipTypeID;
            Package.CarrierID = CarrierID;
            Package.CarrierName = CarrierName;
            Package.AgentID = AgentID;
            Package.AgentName = AgentName;
            Package.Address = AgentAddress;
            Package.AddressNote = AgentAddressNote;
            Package.CityID = AgentCityID;
            Package.CityName = AgentCityName;
            Package.PostalCode = AgentPostalCode;
            Package.ProvCode = AgentProvCode;
            Package.Note = "";
            Package.Detail.Clear();
            foreach (dgWorkOrder item in dgWorkOrders.Where(x => x.QtyFal == 0))
            {
                Package.Detail.Add(new enPackageDetail() { SendID = item.WorkID });
                Package.Priority = Package.Priority == 0 || item.Priority < Package.Priority ? item.Priority : Package.Priority;
                Package.ColdType = Package.ColdType == 0 ? item.ColdType : Package.ColdType != item.ColdType ? 3 : item.ColdType;
                foreach (cmWorkOrder itew in WorkOrders.Where(x => x.WorkID == item.WorkID))
                {
                    foreach (cmDocOrder itex in itew.Orders)
                    {
                        if (!String.IsNullOrEmpty(itex.ShipNote))
                        {
                            if (!String.IsNullOrEmpty(Package.Note))
                                Package.Note += ",";
                            Package.Note += itex.ShipNote;
                        }
                    }
                }
            }
            Package.Urgent = Package.Priority == 1 ? true : false;
            Package.Docs = "";
            foreach (dgWorkDoc item in dgWorkDocs.Where(x => x.DocNum > 0))
            {
                if (!String.IsNullOrEmpty(Package.Docs))
                    Package.Docs += ",";
                Package.Docs += item.DocLet + "-" +
                    Edl256.Helper.StrZero(item.DocPto, 2) + "-" +
                    Edl256.Helper.StrZero(item.DocNum, 8);
            }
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
                                Edl256.Helper.ConvertToInt32(dyProdOrders[j].ExpDate) ==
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
                                    if (item.OrdID == dyProdOrders[j].OrderID &
                                        item.PackID == Products[i].PackID &
                                        item.ProductID == Products[i].ProductID &
                                        item.BatchID == Products[i].BatchID &
                                        item.WarehID == Products[i].WarehID &
                                        item.SerialID == Products[i].SerialID)
                                    {
                                        item.Quantity += QtyDes;
                                        IsFound = true;
                                        break;
                                    }
                                }
                                if (!IsFound)
                                {
                                    ProdOrders.Add(new enProdOrder()
                                    {
                                        OrdID = dyProdOrders[j].OrderID,
                                        DesTyp = dyProdOrders[j].DesTyp,
                                        DesID = dyProdOrders[j].DesID,
                                        ProductName = dyProdOrders[j].ProductName,
                                        Detail = dyProdOrders[j].Detail,
                                        LaboratoryName = dyProdOrders[j].LaboratoryName,
                                        DrugName = dyProdOrders[j].DrugName,
                                        Certificate = dyProdOrders[j].Certificate,
                                        CTypeID = dyProdOrders[j].CTypeID,
                                        HTypeID = dyProdOrders[j].HTypeID,
                                        CTempID = dyProdOrders[j].CTempID,
                                        CTempName = dyProdOrders[j].CTempName,
                                        CTempNote = dyProdOrders[j].CTempNote,
                                        Units = dyProdOrders[j].Units,
                                        Power = dyProdOrders[j].Power,
                                        MUnitName = dyProdOrders[j].MUnitName,
                                        DosageName = dyProdOrders[j].DosageName,
                                        DosageUnit = dyProdOrders[j].DosageUnit,
                                        UnitPrice = dyProdOrders[j].UnitPrice,
                                        Disc1 = dyProdOrders[j].Disc1,
                                        Disc2 = dyProdOrders[j].Disc2,
                                        UnitPCost = dyProdOrders[j].UnitPCost,
                                        AverageCost = dyProdOrders[j].AverageCost,
                                        DecPrice = dyProdOrders[j].DecPrice,
                                        FixPrice = dyProdOrders[j].FixPrice,
                                        Note = dyProdOrders[j].Note,

                                        PackID = Products[i].PackID,
                                        LabelPack = Products[i].LabelPack,
                                        WarehID = Products[i].WarehID,
                                        ProductID = Products[i].ProductID,
                                        Troquel = Products[i].Troquel,
                                        BarCode = Products[i].BarCode,
                                        BatchID = Products[i].BatchID,
                                        SerialID = Products[i].SerialID,
                                        SNTInf = Products[i].SNTInf,
                                        Quantity = QtyDes,
                                        Batch = Products[i].Batch,
                                        VtoDate = Products[i].VtoDate,
                                        TraceCode = Products[i].TraceCode,
                                        LabelCode = Products[i].LabelCode,
                                        SerieLength = Products[i].SerieLength,
                                        UnitItem = Products[i].UnitItem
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
                                Edl256.Helper.ConvertToInt32(dgProdOrders[j].ExpDate) ==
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
                        dyProdOrders.AddRange(WorkOrders[i].Orders[j].Detail.
                            GroupBy(x => new { x.DocID, x.ProductID, x.ProdDesc, x.ExpDate, x.CTempLet, x.CTempNote, x.QtyOrd })
                            .Select(y => new dgProdOrder
                            {
                                OrderID = y.First().DocID,
                                DesTyp = y.First().DesTyp,
                                DesID = y.First().DesID,
                                Item = y.First().Item,
                                ProductID = y.First().ProductID,
                                ProductName = y.First().ProductName,
                                Detail = y.First().Detail,
                                ProdDesc = y.First().ProdDesc,
                                Certificate = y.First().Certificate,
                                ExpDate = y.First().ExpDate,
                                CTypeID = y.First().CTypeID,
                                HTypeID = y.First().HTypeID,
                                CTempID = y.First().CTempID,
                                CTempLet = y.First().CTempLet,
                                CTempName = y.First().CTempName,
                                CTempNote = y.First().CTempNote,
                                Note = y.First().Note,
                                DecPrice = y.First().DecPrice,
                                FixPrice = y.First().FixPrice,
                                UnitPrice = y.First().UnitPrice,
                                Disc1 = y.First().Disc1,
                                Disc2 = y.First().Disc2,
                                UnitPCost = y.First().UnitPCost,
                                AverageCost = y.First().AverageCost,
                                LaboratoryName = y.First().LaboratoryName,
                                DrugName = y.First().DrugName,
                                Units = y.First().Units,
                                Power = y.First().Power,
                                MUnitName = y.First().MUnitName,
                                DosageName = y.First().DosageName,
                                DosageUnit = y.First().DosageUnit,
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
            if (DispatchNotes != null) DispatchNotes.Clear();
            if (Invoices != null) Invoices.Clear();
            if (dgWorkDocs != null) dgWorkDocs.Clear();
            if (dgFacTypes != null) dgFacTypes.Clear();
            if (dgBoxLabel != null) dgBoxLabel.Clear();
            if (PerIBCust != null) PerIBCust.Clear();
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

        #region SetDispatchNotes
        public void SetDispacthNotes()
        {
            int DocID = 0;
            DispatchNotes.Where(x => x.WorkID == WorkID).ToList().Clear();
            if (WorkOrders.Where(x => x.WorkID == WorkID).First().RemPrn)
            {
                if (WorkOrders.Where(x => x.WorkID == WorkID).First().RemOrd == false)
                {
                    rgDocDispatchNote Remito = new rgDocDispatchNote();
                    foreach (cmDocOrder item in (WorkOrders.Where(x => x.WorkID == WorkID & x.RemPrn).First().Orders))
                    {
                        if (DocID == 0)
                        {
                            DocID++;
                            GetRemito(Remito, WorkOrders.Where(x => x.WorkID == WorkID).First(), item, DocID, true);
                        }
                        GetRemitoDetail(Remito, item, DocID);
                    }
                    DispatchNotes.Add(Remito);
                }
                else
                {
                    foreach (cmDocOrder item in (WorkOrders.Where(x => x.WorkID == WorkID & x.RemPrn).First().Orders))
                    {
                        rgDocDispatchNote Remito = new rgDocDispatchNote();
                        DocID++;
                        GetRemito(Remito, WorkOrders.Where(x => x.WorkID == WorkID).First(), item, DocID, false);
                        GetRemitoDetail(Remito, item, DocID);
                        DispatchNotes.Add(Remito);
                    }
                }
            }
        }
        private void GetRemito(rgDocDispatchNote Remito, cmWorkOrder work, cmDocOrder item, int DocID, bool Global)
        {
            Remito.DocID = DocID;
            Remito.DocTyp = "RV";
            Remito.DocLet = "R";
            Remito.DocPto = RemPto;
            Remito.Cai = RemCai;
            Remito.CaiExp = RemCaiExp;
            Remito.WorkID = work.WorkID;
            Remito.CustomerID = work.CustomerID;
            Remito.CustInvID = work.CustInvID;
            Remito.CustPayID = work.CustPayID;
            Remito.CustomerName = work.CustomerName;
            Remito.Address = work.CustAddress;
            Remito.CityName = work.CustCityName;
            Remito.ProvCode = work.CustProvCode;
            Remito.PostalCode = work.CustPostalCode;
            Remito.Cuit = work.CustCuit;
            Remito.IvaName = work.CustIvaName;
            Remito.AgentID = work.AgentID;
            Remito.AgentName = work.AgentName;
            Remito.AgentAddress = work.AgentAddress;
            Remito.AgentAddressNote = work.AgentAddressNote;
            Remito.AgentCityName = work.AgentCityName;
            Remito.AgentProvCode = work.AgentProvCode;
            Remito.AgentPostalCode = work.AgentPostalCode;
            Remito.AgentCuit = work.AgentCuit;
            Remito.AgentGln = work.AgentGln;
            Remito.CarrierID = work.CarrierID;
            Remito.CarrierName = work.CarrierName;
            Remito.InvTypeID = work.InvTypeID;
            Remito.FacTypeID = work.FacTypeID;
            Remito.FacItemID = work.FacItemID;
            Remito.DocTypeID = work.DocTypeID;
            Remito.StockID = work.StockID;
            Remito.CustInvID = work.CustInvID;
            Remito.CustPayID = work.CustPayID;
            Remito.SPersonID = work.SPersonID;
            Remito.PayTypeID = work.PayTypeID;
            Remito.PayTypeName = work.PayTypeName;
            Remito.DaysDue = work.DaysDue;
            Remito.PayMethID = work.PayMethID;
            Remito.PayMethName = work.PayMethName;
            Remito.DaysVal = work.DaysVal;
            Remito.FDiscount = work.FDiscount;
            Remito.DiscountG = work.DiscountG;
            Remito.FixPrice = work.FixPrice;
            Remito.DecPrice = work.DecPrice;
            Remito.TemplateID = work.TemplateID;
            Remito.Copies = work.RemCopies;
            Remito.ObsAdicionales1 = work.RemObsAdicionales1;
            Remito.ObsAdicionales2 = work.RemObsAdicionales2;
            Remito.ObsAdicionales3 = work.RemObsAdicionales3;
            Remito.ObsAdicionales4 = work.RemObsAdicionales4;
            if (!Global)
            {
                Remito.PurchaseOrder = item.PurchaseOrder;
                Remito.Note = item.Note;
                Remito.NoteHeader = item.NoteHeader;
                Remito.NoteFooter = item.NoteFooter;
            }
            else
            {
                Remito.PurchaseOrder = "";
                Remito.Note = "";
                Remito.NoteHeader = "";
                Remito.NoteFooter = "";
            }
        }
        private void GetRemitoDetail(rgDocDispatchNote Remito, cmDocOrder item, int DocID)
        {
            foreach (enProdOrder itep in ProdOrders.Where(x => x.OrdID == item.DocID))
            {
                Remito.Detail.Add(new dgDispatchNoteDetail()
                {
                    DocID = DocID,
                    OrdID = itep.OrdID,
                    DesTyp = itep.DesTyp,
                    DesID = itep.DesID,
                    Item = itep.Item,
                    ProductID = itep.ProductID,
                    UnitPrice = itep.UnitPrice,
                    Disc1 = itep.Disc1,
                    Disc2 = itep.Disc2,
                    DecPrice = itep.DecPrice,
                    FixPrice = itep.FixPrice,
                    UnitPCost = itep.UnitPCost,
                    AverageCost = itep.AverageCost,
                    Note = itep.Note,
                    ProductName = itep.ProductName,
                    Detail = itep.Detail,
                    Certificate = itep.Certificate,
                    CTypeID = itep.CTypeID,
                    HTypeID = itep.HTypeID,
                    CTempID = itep.CTempID,
                    CTempName = itep.CTempName,
                    CTempNote = itep.CTempNote,
                    LaboratoryName = itep.LaboratoryName,
                    DrugName = itep.DrugName,
                    Units = itep.Units,

                    PackID = itep.PackID,
                    BatchID = itep.BatchID,
                    SerialID = itep.SerialID,
                    WarehID = itep.WarehID,
                    Batch = itep.Batch,
                    VtoDate = itep.VtoDate,
                    BarCode = itep.BarCode,
                    Troquel = itep.Troquel,
                    Quantity = itep.Quantity,
                    SNTInf = itep.SNTInf,
                    TraceCode = itep.TraceCode,
                    SerieLength = itep.SerieLength,
                    UnitItem = itep.UnitItem
                });
            }
            Remito.ItemsList();
        }
        #endregion

        #region SetInvoices
        public void SetInvoices()
        {
            Invoices.Where(x => x.WorkID == WorkID).ToList().Clear();
            SetInvOrders();
            SetInvDispatch();
            SetInvAmounts();
        }
        #endregion

        #region SetInvOrders
        private void SetInvOrders()
        {
            if (!WorkOrders.Where(x => x.WorkID == WorkID).First().InvRem)
            {
                int DocID = 0;
                if (WorkOrders.Where(x => x.WorkID == WorkID).First().InvPrn)
                {
                    if (WorkOrders.Where(x => x.WorkID == WorkID).First().InvOrd == false)
                    {
                        rgDocInvoice Invoice = new rgDocInvoice();
                        foreach (cmDocOrder item in (WorkOrders.Where(x => x.WorkID == WorkID & x.InvPrn).First().Orders))
                        {
                            if (DocID == 0)
                            {
                                DocID++;
                                GetInvOrder(Invoice, WorkOrders.Where(x => x.WorkID == WorkID).First(), item, DocID, true);
                            }
                            GetInvOrderDetail(Invoice, item, DocID);
                        }
                        Invoices.Add(Invoice);
                    }
                    else
                    {
                        foreach (cmDocOrder item in (WorkOrders.Where(x => x.WorkID == WorkID & x.InvPrn).First().Orders))
                        {
                            rgDocInvoice Invoice = new rgDocInvoice();
                            DocID++;
                            GetInvOrder(Invoice, WorkOrders.Where(x => x.WorkID == WorkID).First(), item, DocID, false);
                            GetInvOrderDetail(Invoice, item, DocID);
                            Invoices.Add(Invoice);
                        }
                    }
                }
            }
        }
        private void GetInvOrder(rgDocInvoice Invoice, cmWorkOrder work, cmDocOrder item, int DocID, bool Global)
        {
            GetInvoice(Invoice, work, DocID);
            if (!Global)
            {
                Invoice.PurchaseOrder = item.PurchaseOrder;
                Invoice.Note = item.Note;
                Invoice.NoteHeader = item.NoteHeader;
                Invoice.NoteFooter = item.NoteFooter;
                Invoice.DocSource = "PVX" + Edl256.Helper.StrZero(item.DocID, 8);
            }
            else
            {
                Invoice.PurchaseOrder = "";
                Invoice.Note = "";
                Invoice.NoteHeader = "";
                Invoice.NoteFooter = "";
                Invoice.DocSource = "";
            }
        }
        private void GetInvOrderDetail(rgDocInvoice Invoice, cmDocOrder item, int DocID)
        {
            foreach (enProdOrder itep in ProdOrders.Where(x => x.OrdID == item.DocID))
            {
                Invoice.Detail.Add(new dgInvoiceDetail()
                {
                    DocID = DocID,
                    OrdID = itep.OrdID,
                    DesTyp = itep.DesTyp,
                    DesID = itep.DesID,
                    Item = itep.Item,
                    ProductID = itep.ProductID,
                    UnitPrice = itep.UnitPrice,
                    Disc1 = itep.Disc1,
                    Disc2 = itep.Disc2,
                    DecPrice = itep.DecPrice,
                    UnitPCost = itep.UnitPCost,
                    AverageCost = itep.AverageCost,
                    Note = itep.Note,
                    ProductName = itep.ProductName,
                    Detail = itep.Detail,
                    Certificate = itep.Certificate,
                    CTypeID = itep.CTypeID,
                    HTypeID = itep.HTypeID,
                    CTempID = itep.CTempID,
                    CTempName = itep.CTempName,
                    CTempNote = itep.CTempNote,
                    LaboratoryName = itep.LaboratoryName,
                    DrugName = itep.DrugName,
                    Units = itep.Units,

                    PackID = itep.PackID,
                    BatchID = itep.BatchID,
                    SerialID = itep.SerialID,
                    WarehID = itep.WarehID,
                    Batch = itep.Batch,
                    VtoDate = itep.VtoDate,
                    BarCode = itep.BarCode,
                    Troquel = itep.Troquel,
                    Quantity = itep.Quantity,
                    SNTInf = itep.SNTInf,
                    TraceCode = itep.TraceCode,
                    SerieLength = itep.SerieLength,
                    UnitItem = itep.UnitItem
                });
            }
        }
        #endregion

        #region SetInvDispatch
        private void SetInvDispatch()
        {
            if (WorkOrders.Where(x => x.WorkID == WorkID).First().InvPrn & WorkOrders.Where(x => x.WorkID == WorkID).First().InvRem)
            {
                int DocID = 0;
                if (WorkOrders.Where(x => x.WorkID == WorkID).First().RemOrd == false)
                {
                    rgDocInvoice Invoice = new rgDocInvoice();
                    foreach (rgDocDispatchNote item in DispatchNotes)
                    {
                        if (DocID == 0)
                        {
                            DocID++;
                            GetInvDispatch(Invoice, WorkOrders.Where(x => x.WorkID == WorkID).First(), item, DocID, true);
                        }
                        GetInvDispatchDetail(Invoice, item, DocID);
                    }
                    Invoices.Add(Invoice);
                }
                else
                {
                    foreach (rgDocDispatchNote item in DispatchNotes)
                    {
                        rgDocInvoice Invoice = new rgDocInvoice();
                        DocID++;
                        GetInvDispatch(Invoice, WorkOrders.Where(x => x.WorkID == WorkID).First(), item, DocID, false);
                        GetInvDispatchDetail(Invoice, item, DocID);
                        Invoices.Add(Invoice);
                    }
                }
            }
        }

        private void GetInvDispatch(rgDocInvoice Invoice, cmWorkOrder work, rgDocDispatchNote item, int DocID, bool Global)
        {
            GetInvoice(Invoice, work, DocID);
            if (!Global)
            {
                Invoice.PurchaseOrder = item.PurchaseOrder;
                Invoice.Note = item.Note;
                Invoice.NoteHeader = item.NoteHeader;
                Invoice.NoteFooter = item.NoteFooter;
                Invoice.DocSource = "RVX" + Edl256.Helper.StrZero(item.DocPto, 5) + Edl256.Helper.StrZero(item.DocNum, 8);
            }
            else
            {
                Invoice.PurchaseOrder = "";
                Invoice.Note = "";
                Invoice.NoteHeader = "";
                Invoice.NoteFooter = "";
                Invoice.DocSource = "";
            }
        }

        private void GetInvoice(rgDocInvoice Invoice, cmWorkOrder work, int DocID)
        {
            Invoice.DocID = DocID;
            Invoice.DocTyp = "FV";
            Invoice.Doc = "FC";
            Invoice.DocLet = "C";
            Invoice.DocPto = InvPto;
            Invoice.DocDate = DateTime.Now;
            Invoice.WorkID = work.WorkID;
            Invoice.CustomerID = work.CustInvID;
            Invoice.CustPayID = work.CustPayID;
            Invoice.CustomerName = work.InvCustomerName;
            Invoice.Address = work.InvAddress;
            Invoice.CityName = work.InvCityName;
            Invoice.ProvCode = work.InvProvCode;
            Invoice.ProvinceName = work.InvProvinceName;
            Invoice.PostalCode = work.InvPostalCode;
            Invoice.Cuit = work.InvCuit;
            Invoice.IvaID = work.InvIvaID;
            Invoice.IvaName = work.InvIvaName;
            Invoice.FCE = work.FCE;
            Invoice.AgentID = work.AgentID;
            Invoice.AgentName = work.AgentName;
            Invoice.AgentAddress = work.AgentAddress;
            Invoice.AgentCityName = work.AgentCityName;
            Invoice.AgentProvCode = work.AgentProvCode;
            Invoice.AgentPostalCode = work.AgentPostalCode;
            Invoice.AgentCuit = work.AgentCuit;
            Invoice.AgentGln = work.AgentGln;
            Invoice.CarrierID = work.CarrierID;
            Invoice.CarrierName = work.CarrierName;
            Invoice.InvTypeID = work.InvTypeID;
            Invoice.FacTypeID = work.FacTypeID;
            Invoice.FacItemID = work.FacItemID;
            Invoice.DocTypeID = work.DocTypeID;
            Invoice.StockID = work.StockID;
            Invoice.CustPayID = work.CustPayID;
            Invoice.SPersonID = work.SPersonID;
            Invoice.PerSale = work.PerSale;
            Invoice.PerPaid = work.PerPaid;
            Invoice.PayTypeID = work.PayTypeID;
            Invoice.PayTypeName = work.PayTypeName;
            Invoice.DaysDue = work.DaysDue;
            Invoice.PayMethID = work.PayMethID;
            Invoice.PayMethName = work.PayMethName;
            Invoice.DaysVal = work.DaysVal;
            Invoice.FDiscount = work.FDiscount;
            Invoice.DiscountG = work.DiscountG;
            Invoice.TemplateID = work.TemplateID;
            Invoice.AccAcrID = work.AccAcrID;
            Invoice.AccDeuID = work.AccDeuID;
            Invoice.Concepto = work.ConceptoID;
            Invoice.Copies = work.InvCopies;
            Invoice.ObsAdicionales1 = work.InvObsAdicionales1;
            Invoice.ObsAdicionales2 = work.InvObsAdicionales2;
            Invoice.ObsAdicionales3 = work.InvObsAdicionales3;
            Invoice.ObsAdicionales4 = work.InvObsAdicionales4;
            Invoice.ObsAdicionales5 = work.InvObsAdicionales5;
            Invoice.ObsAdicionales6 = work.InvObsAdicionales6;
        }

        private void GetInvDispatchDetail(rgDocInvoice Invoice, rgDocDispatchNote item, int DocID)
        {
            foreach (dgDispatchNoteDetail itep in item.Detail)
            {
                Invoice.Detail.Add(new dgInvoiceDetail()
                {
                    DocID = DocID,
                    DisID = itep.DocID,
                    OrdID = itep.OrdID,
                    DesTyp = itep.DesTyp,
                    DesID = itep.DesID,
                    RemPto = item.DocPto,
                    RemNum = item.DocNum,
                    RemDate = item.DocDate,

                    Item = itep.Item,
                    ProductID = itep.ProductID,
                    UnitPrice = itep.UnitPrice,
                    Disc1 = itep.Disc1,
                    Disc2 = itep.Disc2,
                    DecPrice = itep.DecPrice,
                    UnitPCost = itep.UnitPCost,
                    AverageCost = itep.AverageCost,
                    Note = itep.Note,
                    ProductName = itep.ProductName,
                    Detail = itep.Detail,
                    Certificate = itep.Certificate,
                    CTypeID = itep.CTypeID,
                    HTypeID = itep.HTypeID,
                    CTempID = itep.CTempID,
                    CTempName = itep.CTempName,
                    CTempNote = itep.CTempNote,
                    LaboratoryName = itep.LaboratoryName,
                    DrugName = itep.DrugName,
                    Units = itep.Units,

                    PackID = itep.PackID,
                    BatchID = itep.BatchID,
                    SerialID = itep.SerialID,
                    WarehID = itep.WarehID,
                    Batch = itep.Batch,
                    VtoDate = itep.VtoDate,
                    BarCode = itep.BarCode,
                    Troquel = itep.Troquel,
                    Quantity = itep.Quantity,
                    SNTInf = itep.SNTInf,
                    TraceCode = itep.TraceCode,
                    SerieLength = itep.SerieLength,
                    UnitItem = itep.UnitItem
                });
            }
        }
        #endregion

        #region SetInvAmounts
        private void SetInvAmounts()
        {
            foreach (rgDocInvoice item in Invoices.Where(x => x.WorkID == WorkID))
            {
                item.InEdition = true;
                item.Taxes = Taxes;
                item.SetTotal();
            }
        }
        #endregion
    }
    #endregion
}
