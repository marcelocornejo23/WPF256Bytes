using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Ventas
{
    #region enDevOrder
    public class enDevOrder : Edl256.enDocs
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string ProvCode { get; set; }
        public string CityName { get; set; }
    }
    #endregion

    #region cmDevOrder
    public class cmDevOrder : EdlDRO.cmDocsStock
    {
        public override void Init()
        {
            DocTyp = "PD";
        }

        #region Properties
        private int _customerid;
        private int _agentid;
        private int _carrierid;
        private int _priority;
        private int _dordtypeid;
        private int _doccauseid;
        private int _eventtypeid;
        private bool _docserial;
        private string _filename;

        public int EventTypeID
        {
            get { return _eventtypeid; }
            set { _eventtypeid = value; RaisePropertyChanged("EventTypeID"); }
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
        public int CarrierID
        {
            get { return _carrierid; }
            set { _carrierid = value; RaisePropertyChanged("CarrierID"); }
        }
        public int Priority
        {
            get { return _priority; }
            set { _priority = value; RaisePropertyChanged("Priority"); }
        }
        public int DOrdTypeID
        {
            get { return _dordtypeid; }
            set { _dordtypeid = value; RaisePropertyChanged("DOrdTypeID"); }
        }
        public int DocCauseID
        {
            get { return _doccauseid; }
            set { _doccauseid = value; RaisePropertyChanged("DocCauseID"); }
        }

        public bool DocSerial
        {
            get { return _docserial; }
            set { _docserial = value; RaisePropertyChanged("DocSerial"); }
        }
        public string FileName
        {
            get { return _filename; }
            set { _filename = value; RaisePropertyChanged("FileName"); }
        }
        #endregion

        #region Properties
        private int _decprice;
        private bool _druprice;
        private bool _uniprice;
        private bool _utiprice;
        private bool _enabledpbase;
        private bool _enableddisc1;
        private bool _enableddisc2;
        private bool _enabledprice;
        private bool _enabledpcost;
        private bool _enabledputil;

        public int DecPrice
        {
            get { return _decprice; }
            set { _decprice = value; RaisePropertyChanged("DecPrice"); }
        }
        public bool DruPrice
        {
            get { return _druprice; }
            set { _druprice = value; RaisePropertyChanged("DruPrice"); }
        }
        public bool UniPrice
        {
            get { return _uniprice; }
            set { _uniprice = value; RaisePropertyChanged("UniPrice"); }
        }
        public bool UtiPrice
        {
            get { return _utiprice; }
            set { _utiprice = value; RaisePropertyChanged("UtiPrice"); }
        }
        public bool EnabledPBase
        {
            get { return _enabledpbase; }
            set { _enabledpbase = value; RaisePropertyChanged("EnabledPBase"); }
        }
        public bool EnabledDisc1
        {
            get { return _enableddisc1; }
            set { _enableddisc1 = value; RaisePropertyChanged("EnabledDisc1"); }
        }
        public bool EnabledDisc2
        {
            get { return _enableddisc2; }
            set { _enableddisc2 = value; RaisePropertyChanged("EnabledDisc2"); }
        }
        public bool EnabledPrice
        {
            get { return _enabledprice; }
            set { _enabledprice = value; RaisePropertyChanged("EnabledPrice"); }
        }
        public bool EnabledPCost
        {
            get { return _enabledpcost; }
            set { _enabledpcost = value; RaisePropertyChanged("EnabledPCost"); }
        }
        public bool EnabledPUtil
        {
            get { return _enabledputil; }
            set { _enabledputil = value; RaisePropertyChanged("EnabledPUtil"); }
        }
        #endregion
    }
    #endregion

    #region dgDevOrderDetail
    public class dgDevOrderDetail : EdlDRO.dgProdSerDetail
    {
        private int _qtydoc;
        private int _qtydev;
        private int _qtyord;
        private int _qtying;

        #region Properties
        public int QtyDoc
        {
            get { return _qtydoc; }
            set
            {
                _qtydoc = value;
                RaisePropertyChanged("QtyDoc");
                RaisePropertyChanged("QtyDis");
            }
        }
        public int QtyDev
        {
            get { return _qtydev; }
            set
            {
                _qtydev = value;
                RaisePropertyChanged("QtyDev");
                RaisePropertyChanged("QtyDis");
            }
        }

        public int QtyDis
        {
            get
            {
                int RetVal = QtyDoc - QtyDev;
                return RetVal;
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
                int RetVal = QtyOrd - QtyIng;
                return RetVal;
            }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (DocID > 0 & ProductID != 0 & QtyOrd > 0)
                {
                    if (QtyIng > 0) retval = "yellow"; else retval = "red";
                }
                return retval;
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "QtyOrd":
                    if (QtyOrd > QtyDis)
                        ErrorMsg = "NO SE PUEDE SUPERAR LA CANTIDAD DISPONIBLE";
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
                    BatchID.ToString() + "*" + SerialID.ToString();
            }
        }
        #endregion
    }

    #endregion

    #region cmDocDevOrder
    public class cmDocDevOrder : cmDevOrder
    {
        #region Detail
        public Edl256.FullObservableCollection<dgDevOrderDetail> Detail = new Edl256.FullObservableCollection<dgDevOrderDetail>();
        public Edl256.FullObservableCollection<dgDevOrderDetail> PGroup = new Edl256.FullObservableCollection<dgDevOrderDetail>();
        public cmDocDevOrder()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
        }
        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQtyDoc");
            RaisePropertyChanged("SumQtyDev");
            RaisePropertyChanged("SumQtyDis");
            RaisePropertyChanged("SumQtyOrd");
            RaisePropertyChanged("SumQtyIng");
            RaisePropertyChanged("SumQtyFal");
        }
        #endregion

        #region SubTotales
        public int SumQtyDoc
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtyDoc).Sum(); }
        }
        public int SumQtyDev
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtyDev).Sum(); }
        }
        public int SumQtyDis
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtyDis).Sum(); }
        }
        public int SumQtyOrd
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtyOrd).Sum(); }
        }
        public int SumQtyIng
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtyIng).Sum(); }
        }
        public int SumQtyFal
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtyFal).Sum(); }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Detail != null) Detail.Clear();
            if (PGroup != null) PGroup.Clear();
        }
        #endregion
    }
    #endregion
}
