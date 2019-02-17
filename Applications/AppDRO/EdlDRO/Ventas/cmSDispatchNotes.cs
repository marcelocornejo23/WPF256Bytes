using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Ventas
{
    #region enDispatchNote
    public class enDispatchNote : Edl256.enDocs
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string ProvinceID { get; set; }
        public string CityName { get; set; }
    }
    #endregion

    #region cmDispatchNote
    public class cmDispatchNote : EdlDRO.cmDroDocs
    {
        #region Properties
        public int EventTypeID = 1;
        public string Doc = "RV";
        private int _invtypeid;
        private int _factypeid;
        private int _customerid;
        private int _custinvid;
        private int _custpayid;
        private int _logagentid;
        private int _paytypeid;
        private int _daysexp;
        private int _daysfin;
        private int _priority;
        private string _purchaseorder;
        private int _templateid;
        private int _desid;
        private int _coldtype;
        private int _carrierid;
        private bool _fixcarrier;
        private bool _fragile;
        private bool _signdispatchnotes;
        private bool _deliverypayment;
        private bool _notdispatch;
        private bool _largevolume;
        private int _workid;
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
        public int CustInvID
        {
            get { return _custinvid; }
            set { _custinvid = value; RaisePropertyChanged("CustInvID"); }
        }
        public int CustPayID
        {
            get { return _custpayid; }
            set { _custpayid = value; RaisePropertyChanged("CustPayID"); }
        }
        public int LogAgentID
        {
            get { return _logagentid; }
            set { _logagentid = value; RaisePropertyChanged("LogAgentID"); }
        }
        public int PayTypeID
        {
            get { return _paytypeid; }
            set { _paytypeid = value; RaisePropertyChanged("PayTypeID"); }
        }
        public int DaysExp
        {
            get { return _daysexp; }
            set
            {
                _daysexp = value; RaisePropertyChanged("DaysExp");
            }
        }
        public int DaysFin
        {
            get { return _daysfin; }
            set
            {
                _daysfin = value; RaisePropertyChanged("DaysFin");
            }
        }
        public int Priority
        {
            get { return _priority; }
            set { _priority = value; RaisePropertyChanged("Priority"); }
        }
        public string PurchaseOrder
        {
            get { return _purchaseorder; }
            set { _purchaseorder = value; RaisePropertyChanged("PurchaseOrder"); }
        }
        public int TemplateID
        {
            get { return _templateid; }
            set { _templateid = value; RaisePropertyChanged("TemplateID"); }
        }
        public int DesID
        {
            get { return _desid; }
            set { _desid = value; RaisePropertyChanged("DesID"); }
        }
        public int ColdType
        {
            get { return _coldtype; }
            set { _coldtype = value; RaisePropertyChanged("ColdType"); }
        }
        public int CarrierID
        {
            get { return _carrierid; }
            set { _carrierid = value; RaisePropertyChanged("CarrierID"); }
        }
        public bool FixCarrier
        {
            get { return _fixcarrier; }
            set { _fixcarrier = value; RaisePropertyChanged("FixCarrier"); }
        }
        public bool SignDispatchNotes
        {
            get { return _signdispatchnotes; }
            set { _signdispatchnotes = value; RaisePropertyChanged("SignDispatchNotes"); }
        }
        public bool DeliveryPayment
        {
            get { return _deliverypayment; }
            set { _deliverypayment = value; RaisePropertyChanged("DeliveryPayment"); }
        }
        public bool NotDispatch
        {
            get { return _notdispatch; }
            set { _notdispatch = value; RaisePropertyChanged("NotDispatch"); }
        }
        public bool LargeVolume
        {
            get { return _largevolume; }
            set { _largevolume = value; RaisePropertyChanged("LargeVolume"); }
        }
        public bool Fragile
        {
            get { return _fragile; }
            set { _fragile = value; RaisePropertyChanged("Fragile"); }
        }
        public int WorkID
        {
            get { return _workid; }
            set { _workid = value; RaisePropertyChanged("WorkID"); }
        }
        #endregion

        public string FacTypeName;

        public string CustomerName;
        public string CusCityName;
        public string CusAddress;
        public string CusPostalCode;
        public string CusCuit;
        public string CusIvaName;

        public string LogAgentName;
        public string LogCityName;
        public string LogAddress;
        public string LogPostalCode;
        public string LogCuit;
        public string LogGln;

        public string CarrierName;

        public string NoteInv;
        public string NoteDoc;
        public int RemCopies;
        public int InvCopies;
        public int RemCopDif;
        public int InvCopDif;
        public bool FinPrice;
        public int FixPrice;
        public int DecPrice;
    }
    #endregion

    #region dgDispatchNoteDetail
    public class dgDispatchNoteDetail : EdlDRO.dgProdFulDetail
    {
        private int _quantity;
        private bool _fixprice;

        #region Properties
        public int Quantity
        {
            get { return _quantity; }
            set { _quantity = value; RaisePropertyChanged("Quantity"); }
        }
        public bool FixPrice
        {
            get { return _fixprice; }
            set { _fixprice = value; RaisePropertyChanged("FixPrice"); }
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
                    if (BatchID == 0)
                        ErrorMsg = "DEBE ESPECIFICAR EL LOTE";
                    break;
                case "Quantity":
                    if (Quantity > QtyDisp || Quantity < 1)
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
                return PackID.ToString() + "*" + ProductID.ToString() + "*" +
                    BatchID.ToString() + "*" + WareHID.ToString() + "*" + SerialID.ToString();
            }
        }
        #endregion
    }

    #endregion

    #region cmDocDispatchNote
    public class cmDocDispatchNote : cmDispatchNote
    {
        #region Detail
        public Edl256.FullObservableCollection<dgDispatchNoteDetail> Detail = new Edl256.FullObservableCollection<dgDispatchNoteDetail>();
        public cmDocDispatchNote()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
        }
        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQuantity");
        }
        #endregion

        #region SubTotales
        public int SumQuantity
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.Quantity).Sum(); }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Detail != null) Detail.Clear();
        }
        #endregion

        #region RemoveInvalidItems
        public override void RemoveInvalidItems()
        {
            List<Edl256.dgRow> dgRow = new List<Edl256.dgRow>();
            dgRow.AddRange(Detail.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            int j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    Detail.RemoveAt(j);
                    j--;
                }
                j++;
            }
        }
        #endregion

        #region ItemsList
        public override void ItemsList()
        {
            if (Edl256.Helper.ConvertToBool(InEdition))
            {
                for (int i = 0; i < Detail.Count; i++)
                {
                    Detail[i].Item = i + 1;
                }
            }
        }
        #endregion

        #region ChildrenQueryCondition
        public override string ChildrenQueryCondition()
        {
            string retval = "";
            for (int i = 0; i < Detail.Count; i++)
            {
                if (Detail[i].ProductID != 0)
                {
                    retval = "ProductID=" + Detail[i].ProductID.ToString();
                    break;
                }

            }
            return retval;
        }
        #endregion
    }
    #endregion
}
