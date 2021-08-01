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
        private DateTime _docdate;
        private int _priority;
        private int _dordtypeid;
        private int _doccauseid;
        private bool? _recall;
        private bool? _sntcancel;
        private bool? _intransit;
        private string _filename;

        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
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
        public bool? Recall
        {
            get { return _recall; }
            set { _recall = value; RaisePropertyChanged("Recall"); }
        }
        public bool? SNTCancel
        {
            get { return _sntcancel; }
            set { _sntcancel = value; RaisePropertyChanged("SNTCancel"); }
        }
        public bool? InTransit
        {
            get { return _intransit; }
            set { _intransit = value; RaisePropertyChanged("InTransit"); }
        }
        public string FileName
        {
            get { return _filename; }
            set { _filename = value; RaisePropertyChanged("FileName"); }
        }
        #endregion

        #region Customer
        private int _customerid;
        private string _customername;
        private string _provcode;
        private string _cityname;
        private string _cuit;
        public int CustomerID
        {
            get { return _customerid; }
            set { _customerid = value; RaisePropertyChanged("CustomerID"); }
        }
        public string CustomerName
        {
            get { return _customername; }
            set { _customername = value; RaisePropertyChanged("CustomerName"); }
        }
        public string CityName
        {
            get { return _cityname; }
            set { _cityname = value; RaisePropertyChanged("CityName"); }
        }
        public string ProvCode
        {
            get { return _provcode; }
            set { _provcode = value; RaisePropertyChanged("ProvCode"); }
        }
        public string Cuit
        {
            get { return _cuit; }
            set { _cuit = value; RaisePropertyChanged("Cuit"); }
        }
        #endregion

        #region DevDoc
        private int _devid;
        private string _devlet;
        private string _devdoc;
        private bool? _devfce;
        private int _devpto;
        private int _devnum;
        public int DevID
        {
            get { return _devid; }
            set { _devid = value; RaisePropertyChanged("DevID"); }
        }
        public string DevLet
        {
            get { return _devlet; }
            set
            {
                _devlet = value;
                if (String.IsNullOrEmpty(_devdoc) & !String.IsNullOrEmpty(_devlet))
                {
                    switch (_devlet)
                    {
                        case "R":
                            _devdoc = "RV";
                            break;
                        case "X":
                            _devdoc = "AN";
                            break;
                        default:
                            _devdoc = "FC";
                            break;
                    }
                }
                RaisePropertyChanged("DevLet");
                RaisePropertyChanged("DevDoc");
            }
        }
        public string DevDoc
        {
            get { return _devdoc; }
            set
            {
                _devdoc = value;
                if (String.IsNullOrEmpty(_devlet) & !String.IsNullOrEmpty(_devdoc))
                {
                    switch (_devdoc)
                    {
                        case "RV":
                            _devlet = "R";
                            break;
                        case "AN":
                            _devlet = "X";
                            break;
                        default:
                            _devlet = "C";
                            break;
                    }
                }
                RaisePropertyChanged("DevDoc");
                RaisePropertyChanged("DevLet");
            }
        }
        public bool? DevFCE
        {
            get { return _devfce; }
            set { _devfce = value; RaisePropertyChanged("DevFCE"); }
        }
        public int DevPto
        {
            get { return _devpto; }
            set { _devpto = value; RaisePropertyChanged("DevPto"); }
        }
        public int DevNum
        {
            get { return _devnum; }
            set { _devnum = value; RaisePropertyChanged("DevNum"); }
        }
        #endregion

        #region Agente
        private int _agentid;
        public int AgentID
        {
            get { return _agentid; }
            set { _agentid = value; RaisePropertyChanged("AgentID"); }
        }
        private string _agentname;
        public string AgentName
        {
            get { return _agentname; }
            set { _agentname = value; RaisePropertyChanged("AgentName"); }
        }
        private string _agentcuit;
        public string AgentCuit
        {
            get { return _agentcuit; }
            set { _agentcuit = value; RaisePropertyChanged("AgentCuit"); }
        }

        private string _agentgln;
        public string AgentGln
        {
            get { return _agentgln; }
            set { _agentgln = value; RaisePropertyChanged("AgentGln"); }
        }
        private string _agenttypename;
        public string AgentTypeName
        {
            get { return _agenttypename; }
            set { _agenttypename = value; RaisePropertyChanged("AgentTypeName"); }
        }
        private string _agentaddress;
        public string AgentAddress
        {
            get { return _agentaddress; }
            set { _agentaddress = value; RaisePropertyChanged("AgentAddress"); }
        }
        private string _agentaddressnote;
        public string AgentAddressNote
        {
            get { return _agentaddressnote; }
            set { _agentaddressnote = value; RaisePropertyChanged("AgentAddressNote"); }
        }
        private string _agentcityname;
        public string AgentCityName
        {
            get { return _agentcityname; }
            set { _agentcityname = value; RaisePropertyChanged("AgentCityName"); }
        }

        private string _agentprovcode;
        public string AgentProvCode
        {
            get { return _agentprovcode; }
            set { _agentprovcode = value; RaisePropertyChanged("AgentProvCode"); }
        }

        private string _agentpostalcode;
        public string AgentPostalCode
        {
            get { return _agentpostalcode; }
            set { _agentpostalcode = value; RaisePropertyChanged("AgentPostalCode"); }
        }
        #endregion

        #region Carrier
        private int _carrierid;
        private string _carriername;
        public int CarrierID
        {
            get { return _carrierid; }
            set { _carrierid = value; RaisePropertyChanged("CarrierID"); }
        }
        public string CarrierName
        {
            get { return _carriername; }
            set { _carriername = value; RaisePropertyChanged("CarrierName"); }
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
                if (DocID > 0 & ProductID != 0 & QtyOrd > 0 & QtyIng < QtyOrd)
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
                case "ProductID":
                    if (ProductID == 0)
                        ErrorMsg = "DEBE SELECCIONAR EL PRODUCTO";
                    break;
                case "QtyOrd":
                    if (QtyOrd > QtyDis)
                        ErrorMsg = "NO SE PUEDE SUPERAR LA CANTIDAD DISPONIBLE";
                    else
                    {
                        if (QtyOrd < QtyIng)
                            ErrorMsg = "LA CANTIDAD PEDIDA NO PUEDE SER MENOR A LA YA INGRESADA";
                    }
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
        public Edl256.FullObservableCollection<dgDevOrderDetail> Series = new Edl256.FullObservableCollection<dgDevOrderDetail>();
        public Edl256.FullObservableCollection<dgDevOrderDetail> DetSav = new Edl256.FullObservableCollection<dgDevOrderDetail>();
        public cmDocDevOrder()
        {
            PGroup.CollectionChanged += PGroup_CollectionChanged;
        }
        private void PGroup_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQtyDoc");
            RaisePropertyChanged("SumQtyDev");
            RaisePropertyChanged("SumQtyDis");
            RaisePropertyChanged("SumQtyOrd");
            RaisePropertyChanged("SumQtyIng");
            RaisePropertyChanged("SumQtyFal");
            DetSav.Clear();
            foreach (dgDevOrderDetail item in PGroup.Where(x => x.QtyOrd > 0))
            {
                int Series = Detail.Where(x => x.ProductID == item.ProductID & x.BatchID == item.BatchID).Sum(x => x.QtyOrd);
                if (Series == 0)
                    DetSav.Add(item);
                else
                    DetSav.AddRange(Detail.Where(x => x.ProductID == item.ProductID & x.BatchID == item.BatchID & x.QtyOrd > 0));
            }
        }
        #endregion

        #region SetPGroup
        public void SetPGroup()
        {
            List<dgDevOrderDetail> oCollection = new List<dgDevOrderDetail>();
            oCollection.AddRange(Detail.GroupBy(x => new { x.ProductID, x.ProductName, x.Detail, x.BatchID, x.Batch, x.VtoDate, x.NotExpand })
                    .Select(y => new dgDevOrderDetail
                    {
                        DocID = y.First().DocID,
                        Item = y.First().Item,
                        ProductID = y.First().ProductID,
                        ProductName = y.First().ProductName,
                        Detail = y.First().Detail,
                        BatchID = y.First().BatchID,
                        Batch = y.First().Batch,
                        VtoDate = y.First().VtoDate,
                        NotExpand = y.First().NotExpand,
                        QtyDoc = y.Sum(z => z.QtyDoc),
                        QtyDev = y.Sum(z => z.QtyDev),
                        QtyOrd = y.Sum(z => z.QtyOrd),
                        QtyIng = y.Sum(z => z.QtyIng)
                    }));
            foreach (dgDevOrderDetail item in oCollection)
            {
                PGroup.Add(new EdlDRO.Ventas.dgDevOrderDetail()
                {
                    DocID = item.DocID,
                    Item = item.Item,
                    ProductID = item.ProductID,
                    ProductName = item.ProductName,
                    Detail = item.Detail,
                    BatchID = item.BatchID,
                    Batch = item.Batch,
                    VtoDate = item.VtoDate,
                    NotExpand = item.NotExpand,
                    QtyDoc = item.QtyDoc,
                    QtyDev = item.QtyDev,
                    QtyOrd = item.QtyOrd,
                    QtyIng = item.QtyIng
                });
            }
        }
        #endregion

        #region SubTotales
        public int SumQtyDoc
        {
            get { return PGroup.Where(x => x.ProductID != 0).Select(x => x.QtyDoc).Sum(); }
        }
        public int SumQtyDev
        {
            get { return PGroup.Where(x => x.ProductID != 0).Select(x => x.QtyDev).Sum(); }
        }
        public int SumQtyDis
        {
            get { return PGroup.Where(x => x.ProductID != 0).Select(x => x.QtyDis).Sum(); }
        }
        public int SumQtyOrd
        {
            get { return PGroup.Where(x => x.ProductID != 0).Select(x => x.QtyOrd).Sum(); }
        }
        public int SumQtyIng
        {
            get { return PGroup.Where(x => x.ProductID != 0).Select(x => x.QtyIng).Sum(); }
        }
        public int SumQtyFal
        {
            get { return PGroup.Where(x => x.ProductID != 0).Select(x => x.QtyFal).Sum(); }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Detail != null) Detail.Clear();
            if (PGroup != null) PGroup.Clear();
            if (Series != null) PGroup.Clear();
            if (DetSav != null) DetSav.Clear();
        }
        #endregion
    }
    #endregion
}
