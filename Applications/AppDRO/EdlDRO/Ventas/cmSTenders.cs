using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Ventas
{
    #region enTender
    public class enTender : Edl256.enDocs
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string ProvinceID { get; set; }
        public string CityName { get; set; }
    }
    #endregion

    #region cmTender
    public class cmTender : EdlDRO.Ventas.cmDocSal
    {
        #region Properties
        private int _eventtypeid;
        public string Doc = "PV";
        private int _custinvid;
        private int _custpayid;
        private int _logagentid;
        private int _paytypeid;
        private int _daysexp;
        private int _daysfin;
        private int _priority;
        private string _purchaseorder;
        private int _templateid;
        private int _coldtype;
        private int _carrierid;
        private bool _fixcarrier;
        private bool _fragile;
        private bool _signdispatchnotes;
        private bool _deliverypayment;
        private bool _notdispatch;
        private bool _largevolume;
        private int _preptype;
        private bool _prepman;
        private bool _pordman;
        private int _resid;
        private int _workid;
        private string _filename;

        public int EventTypeID
        {
            get { return _eventtypeid; }
            set { _eventtypeid = value; RaisePropertyChanged("EventTypeID"); }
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
        public int PrepType
        {
            get { return _preptype; }
            set { _preptype = value; RaisePropertyChanged("PrepType"); }
        }
        public bool PrepMan
        {
            get { return _prepman; }
            set { _prepman = value; RaisePropertyChanged("PrepMan"); }
        }
        public bool POrdMan
        {
            get { return _pordman; }
            set { _pordman = value; RaisePropertyChanged("POrdMan"); }
        }
        public int ResID
        {
            get { return _resid; }
            set { _resid = value; RaisePropertyChanged("ResID"); }
        }
        public int WorkID
        {
            get { return _workid; }
            set { _workid = value; RaisePropertyChanged("WorkID"); }
        }
        public string FileName
        {
            get { return _filename; }
            set { _filename = value; RaisePropertyChanged("FileName"); }
        }
        #endregion

        public string FacTypeName;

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
        public int FixPrice;
        public bool FinPrice;

        #region Properties
        private int _decprice;
        private bool _rowautomatic;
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
        public bool RowAutomatic
        {
            get { return _rowautomatic; }
            set { _rowautomatic = value; RaisePropertyChanged("RowAutomatic"); }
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

    #region dgTenderDetail
    public class dgTenderDetail : EdlDRO.dgProdInfDetail
    {
        private int _qtyord;
        private int _qtyten;
        private bool _fixprice;
        private decimal _averagecost;
        private decimal _lastcost;

        #region Properties
        public int QtyOrd
        {
            get { return _qtyord; }
            set
            {
                _qtyord = value;
                RaisePropertyChanged("QtyOrd");
                RaisePropertyChanged("Flag");
                RaisePropertyChanged("TotOrd");
            }
        }
        public int QtyTen
        {
            get { return _qtyten; }
            set
            {
                _qtyten = value;
                RaisePropertyChanged("QtyTen");
                RaisePropertyChanged("Flag");
                RaisePropertyChanged("TotTen");
            }
        }

        public bool FixPrice
        {
            get { return _fixprice; }
            set { _fixprice = value; RaisePropertyChanged("FixPrice"); }
        }
        public decimal AverageCost
        {
            get { return _averagecost; }
            set { _averagecost = value; RaisePropertyChanged("AverageCost"); }
        }
        public decimal LastCost
        {
            get { return _lastcost; }
            set { _lastcost = value; RaisePropertyChanged("LastCost"); }
        }
        public override void UpdTotPrice()
        {
            RaisePropertyChanged("TotOrd");
            RaisePropertyChanged("TotTen");
        }
        public decimal TotOrd
        {
            get
            {
                decimal RetVal = Math.Round(UnitPrice * QtyOrd, DecPrice);
                return RetVal;
            }
        }
        public decimal TotTen
        {
            get
            {
                decimal RetVal = Math.Round(UnitPrice * QtyTen, DecPrice);
                return RetVal;
            }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (DocID > 0 & ProductID != 0 & QtyOrd != QtyTen)
                {
                    if (QtyTen > 0) retval = "yellow"; else retval = "red";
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
                case "RowNum":
                    if (RowNum == 0 & QtyOrd > 0)
                        ErrorMsg = "DEBE INGRESAR EL NUMERO DE RENGLON";
                    break;
                case "DrugID":
                    if (DrugID == 0 & QtyOrd > 0)
                        ErrorMsg = "DEBE SELECCIONAR LA DROGA";
                    break;
                case "MUnitID":
                    if (MUnitID == 0 & QtyOrd > 0)
                        ErrorMsg = "DEBE ESPECIFICAR LA UNIDAD DE MEDIDA";
                    break;
                case "DosageID":
                    if (DosageID == 0 & QtyOrd > 0)
                        ErrorMsg = "DEBE SELECCIONAR LA FORMA FARAMCEUTICA";
                    break;
                case "QtyOrd":
                    if (QtyOrd <= 0 & DrugID != 0)
                        ErrorMsg = "DEBE INGRESAR LA CANTIDAD PEDIDA";
                    break;
                case "QtyTen":
                    if (ProductID != 0 & QtyOrd > 0)
                    {
                        if (QtyTen == 0)
                            ErrorMsg = "DEBE INGRESAR LA CANTIDAD OFRECIDA";
                        else
                        {
                            if (!Edl256.Helper.IsDivisbleAndApproximate(QtyTen, QtyOrd, Units))
                            {
                                ErrorMsg = "LA CANTIDAD OFRECIDA DEBE SER MULTIPLO DE LAS UNIDADES DEL PRODUCTO"
                                    + Environment.NewLine + "EN CASO DE QUE LA CANTIDAD PEDIDA NO LO SEA"
                                    + Environment.NewLine + "SE PERMITIRA UNA CANTIDAD APROXIMADA";
                            }
                        }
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
                return DrugID.ToString() + "*" + (string.IsNullOrEmpty(Power) ? "" : Power.ToString()) + "*" +
                    MUnitID.ToString() + "*" + DosageID.ToString() + "*" + ProductID.ToString();
            }
        }
        #endregion
    }

    #endregion

    #region cmDocTender
    public class cmDocTender : cmTender
    {
        #region Detail
        public Edl256.FullObservableCollection<dgTenderDetail> Detail = new Edl256.FullObservableCollection<dgTenderDetail>();
        public cmDocTender()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
        }
        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQtyOrd");
            RaisePropertyChanged("SumQtyTen");
            RaisePropertyChanged("SumTotOrd");
            RaisePropertyChanged("SumTotTen");
        }
        #endregion

        #region SubTotales
        public int SumQtyOrd
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtyOrd).Sum(); }
        }
        public decimal SumTotOrd
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.TotOrd).Sum(); }
        }
        public int SumQtyTen
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtyTen).Sum(); }
        }
        public decimal SumTotTen
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.TotTen).Sum(); }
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
