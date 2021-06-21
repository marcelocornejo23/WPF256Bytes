using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Ventas
{
    public class dgDispatchNote : Edl256.dgRow
    {
        #region Factura
        public bool _isselected;
        public bool IsSelected
        {
            get { return _isselected; }
            set { _isselected = value; RaisePropertyChanged("IsSelected"); }
        }

        private int _docnum;
        public int DocNum
        {
            get { return _docnum; }
            set { _docnum = value; RaisePropertyChanged("DocNum"); }
        }

        public int FacID;
        #endregion

        #region Comprobante
        public int RemID { get; set; }
        public int RemPto { get; set; }
        public int RemNum { get; set; }
        public DateTime RemDate { get; set; }
        public string RemNote { get; set; }
        public int DocTypeID { get; set; }
        public int StockID { get; set; }
        public int InvTypeID { get; set; }
        public string InvTypeName { get; set; }
        public int FacTypeID { get; set; }
        public string FacTypeName { get; set; }
        public int FacItemID { get; set; }
        public string FacItemName { get; set; }
        public int WorkID { get; set; }
        public int InvCopies { get; set; }
        public int InvCopDif { get; set; }
        public int ConceptoID { get; set; }
        public int TemplateID { get; set; }
        public string AccDeuID { get; set; }
        public string AccAcrID { get; set; }
        #endregion

        #region Cliente
        public int CustomerID { get; set; }
        public int CustInvID { get; set; }
        public int CustPayID { get; set; }
        public string CustomerName { get; set; }
        public string InvCustomerName { get; set; }
        public string InvCuit { get; set; }
        public int InvIvaID { get; set; }
        public string InvIvaName { get; set; }
        public string InvAddress { get; set; }
        private string _invcityname;
        private string _invprovcode;
        public string InvCityName
        {
            get { return _invcityname; }
            set
            {
                _invcityname = value; RaisePropertyChanged("InvCityName");
                RaisePropertyChanged("InvCity");
            }
        }
        public string InvProvCode
        {
            get { return _invprovcode; }
            set
            {
                _invprovcode = value; RaisePropertyChanged("InvProvCode");
                RaisePropertyChanged("InvCity");
            }
        }
        public string InvCity
        {
            get
            {
                string RetVal = "";
                if (!String.IsNullOrEmpty(_invcityname) & !String.IsNullOrEmpty(_invprovcode))
                    RetVal = "(" + _invprovcode + ") " + _invcityname;
                return RetVal;
            }
        }
        public bool FCE { get; set; }
        #endregion

        #region Agente
        public int AgentID { get; set; }
        public string AgentProvinceID { get; set; }
        public string AgentName { get; set; }
        public string AgentAddress { get; set; }
        public string AgentAddressNote { get; set; }
        public string AgentPostalCode { get; set; }
        public string AgentCuit { get; set; }
        public string AgentGln { get; set; }
        private string _agentcityname;
        private string _agentprovcode;
        public string AgentCityName
        {
            get { return _agentcityname; }
            set
            {
                _agentcityname = value; RaisePropertyChanged("AgentCityName");
                RaisePropertyChanged("AgentCity");
            }
        }
        public string AgentProvCode
        {
            get { return _agentprovcode; }
            set
            {
                _agentprovcode = value; RaisePropertyChanged("AgentProvCode");
                RaisePropertyChanged("AgentCity");
            }
        }
        public string AgentCity
        {
            get
            {
                string RetVal = "";
                if (!String.IsNullOrEmpty(_agentcityname) & !String.IsNullOrEmpty(_agentprovcode))
                    RetVal = "(" + _agentprovcode + ") " + _agentcityname;
                return RetVal;
            }
        }
        #endregion

        #region Vendedor, Forma de Pago
        public int PayTypeID { get; set; }
        public string PayTypeName { get; set; }
        public int DaysDue { get; set; }
        public int PayMethID { get; set; }
        public string PayMethName { get; set; }
        public int DaysVal { get; set; }
        public int SPersonID { get; set; }
        public decimal PerSale { get; set; }
        public decimal PerPaid { get; set; }
        public bool FinPrice { get; set; }
        public bool FDiscount { get; set; }
        public decimal DiscountG { get; set; }
        #endregion

        #region Observaciones
        public string PurchaseOrder { get; set; }
        public string ObsAdicionales1 { get; set; }
        public string ObsAdicionales2 { get; set; }
        public string ObsAdicionales3 { get; set; }
        public string ObsAdicionales4 { get; set; }
        public string ObsAdicionales5 { get; set; }
        public string ObsAdicionales6 { get; set; }
        #endregion

        #region Totales
        private decimal _amountsubt;
        private decimal _discount;
        private decimal _amountpib;
        public decimal AmountSubt
        {
            get { return _amountsubt; }
            set
            {
                _amountsubt = value; RaisePropertyChanged("AmountSubt");
                RaisePropertyChanged("AmountDisc");
                RaisePropertyChanged("AmountGrav");
                RaisePropertyChanged("Amount");
            }
        }
        public decimal Discount
        {
            get { return _discount; }
            set
            {
                _discount = value; RaisePropertyChanged("Discount");
                RaisePropertyChanged("AmountDisc");
                RaisePropertyChanged("AmountGrav");
                RaisePropertyChanged("Amount");
            }
        }
        public decimal AmountDisc
        {
            get
            {
                return Math.Round(AmountSubt * Discount / 100, 2);
            }
        }
        public decimal AmountGrav
        {
            get
            {
                return AmountSubt - Math.Round(AmountSubt * Discount / 100, 2);
            }
        }
        public decimal AmountPib
        {
            get { return _amountpib; }
            set
            {
                _amountpib = value; RaisePropertyChanged("AmountPib");
                RaisePropertyChanged("Amount");
            }
        }
        public decimal Amount
        {
            get
            {
                return AmountSubt - Math.Round(AmountSubt * Discount / 100, 2) + AmountPib;
            }
        }
        #endregion
    }

    public class cmDispatchNoteDetail : Edl256.cmBaseINot
    {
        #region Comprobante
        public int DocID { get; set; }
        public string DesTyp { get; set; }
        public int DesID { get; set; }
        public int OrdID { get; set; }
        #endregion

        #region Producto
        public int ProductID { get; set; }
        public int Item { get; set; }
        public string ItemNote { get; set; }
        public int Quantity { get; set; }

        private string _productname;
        private string _detail;
        private int _htypeid;
        private int _ctypeid;
        private int _ctempid;
        private string _ctempname;
        private string _dosagename;
        private string _dosageunit;
        private string _power;
        private string _munitname;
        private int _units;

        public string LaboratoryName { get; set; }
        public string DrugName { get; set; }
        public string Certificate { get; set; }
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
        public string CTempNote { get; set; }
        public int CTypeID
        {
            get { return _ctypeid; }
            set
            {
                _ctypeid = value;
                RaisePropertyChanged("CTypeID");
                RaisePropertyChanged("PscLet");
                RaisePropertyChanged("EstLet");
            }
        }
        public string PscLet
        {
            get
            {
                string RetVal = "";
                switch (_ctypeid)
                {
                    case 2:
                        RetVal = "II";
                        break;
                    case 3:
                        RetVal = "III";
                        break;
                    case 4:
                        RetVal = "IV";
                        break;
                }
                return RetVal;
            }
        }
        public string EstLet
        {
            get
            {
                string RetVal = "";
                switch (_ctypeid)
                {
                    case 5:
                        RetVal = "I";
                        break;
                    case 6:
                        RetVal = "II";
                        break;
                    case 7:
                        RetVal = "III";
                        break;
                }
                return RetVal;
            }
        }
        public int HTypeID
        {
            get { return _htypeid; }
            set
            {
                _htypeid = value;
                RaisePropertyChanged("HTypeID");
                RaisePropertyChanged("SaleType");
            }
        }
        public string SaleType
        {
            get
            {
                string RetVal = "";
                switch (_htypeid)
                {
                    case 1:
                        RetVal = "E";
                        break;
                    case 2:
                        RetVal = "H";
                        break;
                    case 3:
                        RetVal = "I";
                        break;
                }
                return RetVal;
            }
        }

        public string ProductName
        {
            get { return _productname; }
            set
            {
                _productname = value;
                RaisePropertyChanged("ProductName");
                RaisePropertyChanged("ProdDesc");
                RaisePropertyChanged("ProdUnit");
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
                return (!String.IsNullOrEmpty(_productname) ? _productname.Trim() : "") +
                    (!String.IsNullOrEmpty(_detail) ? " " + _detail : "");
            }
        }
        public string ProdUnit
        {
            get
            {
                string retval = "";
                if (!string.IsNullOrEmpty(ProductName)) retval = ProductName.TrimEnd();
                if (!string.IsNullOrEmpty(_power)) retval = retval + " " + _power.TrimEnd();
                if (!string.IsNullOrEmpty(_munitname)) retval = retval + " " + _munitname.TrimEnd();
                if (!string.IsNullOrEmpty(_dosageunit)) retval = retval + " " + _dosageunit.TrimEnd();
                return retval;
            }
        }
        public string DosageName
        {
            get { return _dosagename; }
            set { _dosagename = value; RaisePropertyChanged("DosageName"); }
        }
        public string DosageUnit
        {
            get { return _dosageunit; }
            set
            {
                _dosageunit = value;
                RaisePropertyChanged("DosageUnit");
                RaisePropertyChanged("ProdUnit");
            }
        }
        public string Power
        {
            get { return _power; }
            set
            {
                _power = value;
                RaisePropertyChanged("Power");
                RaisePropertyChanged("PowerName");
                RaisePropertyChanged("ProdUnit");
            }
        }
        public string MUnitName
        {
            get { return _munitname; }
            set
            {
                _munitname = value;
                RaisePropertyChanged("MUnitName");
                RaisePropertyChanged("PowerName");
                RaisePropertyChanged("ProdUnit");
            }
        }
        public string PowerName
        {
            get
            {
                string RetVal = "";
                if (!String.IsNullOrEmpty(_power))
                    RetVal = _power.Trim();
                if (!String.IsNullOrEmpty(_munitname))
                    RetVal = RetVal + " " + _munitname.Trim();
                return RetVal;
            }
        }
        public int Units
        {
            get { return _units; }
            set { _units = value; RaisePropertyChanged("Units"); }
        }
        #endregion

        #region Lote
        private string _batch;
        private DateTime _vtodate;
        public int BatchID { get; set; }
        public string Troquel { get; set; }
        public string BarCode { get; set; }
        public string Batch
        {
            get { return _batch; }
            set
            {
                _batch = value;
                RaisePropertyChanged("Batch");
                RaisePropertyChanged("BatchLength");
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
                string RetVal = "";
                if (_vtodate != null && _vtodate.ToString("dd/MM/yy") != "01/01/01")
                {
                    RetVal = Edl256.Helper.DateToYYMM(_vtodate);
                }
                return RetVal;
            }
        }
        #endregion

        #region Serie
        private int _serialid;
        private int _packid;
        private string _tracecode;
        private string _labelcode;
        private string _labelpack;
        private bool _sntinf;
        private int _serielength;
        public int SerialID
        {
            get { return _serialid; }
            set { _serialid = value; RaisePropertyChanged("SerialID"); }
        }
        public int PackID
        {
            get { return _packid; }
            set { _packid = value; RaisePropertyChanged("PackID"); }
        }
        public string LabelPack
        {
            get { return _labelpack; }
            set { _labelpack = value; RaisePropertyChanged("LabelPack"); }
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
        public bool SNTInf
        {
            get { return _sntinf; }
            set
            {
                _sntinf = value;
                RaisePropertyChanged("SNTInf");
                RaisePropertyChanged("SNTLet");
            }
        }
        public string SNTLet
        {
            get
            {
                return _sntinf ? "T" : " ";
            }
        }
        #endregion

        #region Precio
        private int _decprice = 2;
        private decimal _unitprice;
        private decimal _disc1;
        private decimal _disc2;
        private decimal _unitpcost;
        private decimal _averagecost;
        public decimal UnitPrice
        {
            get { return _unitprice; }
            set
            {
                _unitprice = value;
                RaisePropertyChanged("UnitPrice");
                RaisePropertyChanged("Price");
            }
        }
        public decimal Disc1
        {
            get { return _disc1; }
            set
            {
                _disc1 = value;
                RaisePropertyChanged("Disc1");
                RaisePropertyChanged("Price");
            }
        }
        public decimal Disc2
        {
            get { return _disc2; }
            set
            {
                _disc2 = value;
                RaisePropertyChanged("Disc2");
                RaisePropertyChanged("Price");
            }
        }
        public int DecPrice
        {
            get { return _decprice; }
            set
            {
                _decprice = value;
                RaisePropertyChanged("DecPrice");
                RaisePropertyChanged("Price");
            }
        }
        public decimal Price
        {
            get
            {
                return Edl256.Helper.GetDrogPriceByDiscs(UnitPrice, Disc1, Disc2, DecPrice);
            }
        }
        public decimal UnitPCost
        {
            get { return _unitpcost; }
            set { _unitpcost = value; RaisePropertyChanged("UnitPCost"); }
        }
        public decimal AverageCost
        {
            get { return _averagecost; }
            set { _averagecost = value; RaisePropertyChanged("AverageCost"); }
        }
        #endregion
    }
    public class rgDispatchNote : Edl256.cmRegs
    {
        #region Fields
        private int _invtypeid;
        private int _customerid;
        private DateTime _dateini;
        private DateTime _dateend;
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
        public DateTime DateIni
        {
            get { return _dateini; }
            set { _dateini = value; RaisePropertyChanged("DateIni"); }
        }
        public DateTime DateEnd
        {
            get { return _dateend; }
            set { _dateend = value; RaisePropertyChanged("DateEnd"); }
        }
        #endregion
    }

    public class cmRegDispatchNote : rgDispatchNote
    {
        public Edl256.FullObservableCollection<dgDispatchNote> DispatchNotes = new Edl256.FullObservableCollection<dgDispatchNote>();
        public Edl256.FullObservableCollection<cmDispatchNoteDetail> DispatchNotesDetail = new Edl256.FullObservableCollection<cmDispatchNoteDetail>();
        public Edl256.FullObservableCollection<rgDocInvoice> Invoices = new Edl256.FullObservableCollection<rgDocInvoice>();

        public bool IsSelected;

        #region Printer
        private string _printerdoc;
        public string PrinterDoc
        {
            get { return _printerdoc; }
            set { _printerdoc = value; RaisePropertyChanged("PrinterDoc"); }
        }
        #endregion

        public cmRegDispatchNote()
        {
            DispatchNotes.CollectionChanged += DispatchNotes_CollectionChanged;
        }

        #region DispatchNotes_CollectionChanged
        private void DispatchNotes_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SubQuantity");
            RaisePropertyChanged("SubTotal");
            RaisePropertyChanged("SumQuantity");
        }
        public int SubQuantity
        {
            get { return DispatchNotes.Where(x => x.IsSelected).ToList().Count; }
        }
        public decimal SubTotal
        {
            get { return DispatchNotes.Where(x => x.IsSelected).Sum(x => x.Amount); }
        }
        public int SumQuantity
        {
            get { return DispatchNotes.Where(x => x.DocNum > 0).ToList().Count; }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (DispatchNotes != null) DispatchNotes.Clear();
            if (DispatchNotesDetail != null) DispatchNotesDetail.Clear();
            if (Invoices != null) Invoices.Clear();
        }
        #endregion
    }
}
