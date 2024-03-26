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
            set
            {
                _isselected = value; RaisePropertyChanged("IsSelected");
                RaisePropertyChanged("Flag");
            }
        }

        private int _docnum;
        public int DocNum
        {
            get { return _docnum; }
            set
            {
                _docnum = value; RaisePropertyChanged("DocNum");
                RaisePropertyChanged("Flag");
            }
        }

        private int _docid;
        public int DocID
        {
            get { return _docid; }
            set
            {
                _docid = value; RaisePropertyChanged("DocID");
                RaisePropertyChanged("Flag");
            }
        }

        public string Flag
        {
            get
            {
                string retval = "";
                if (DocID != 0)
                {
                    retval = "green";
                }
                else
                {
                    if (DocNum != 0)
                    {
                        retval = "yellow";
                    }
                }
                if (IsSelected & DocID == 0 & DocNum == 0)
                {
                    retval = "red";
                }
                return retval;
            }
        }

        public int FacID;
        #endregion

        #region Comprobante
        public int RemID { get; set; }
        public int RemPto { get; set; }
        public int RemNum { get; set; }
        public DateTime RemDate { get; set; }
        public string RemNote { get; set; }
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

        #region DocType
        //11	SIN REMITO, FACTURA X PEDIDO  
        //12	SIN REMITO, FACTURA GLOBAL    
        //13	RTO X PED, FAC GLOBAL DIF     
        //14	RTO X PED, FAC GLOBAL DIR     
        //15	RTO X PED, FACT X RTO DIF     
        //16	RTO X PED, FACT X RTO DIR     
        //17	RTO GLOBAL, FAC X RTO DIF     
        //18	RTO GLOBAL, FAC X RTO DIR     
        //19	RTO X PED, FAC SERVICIO DIF
        private int _doctypeid;
        public int DocTypeID
        {
            get { return _doctypeid; }
            set
            {
                _doctypeid = value;
                RaisePropertyChanged("DocTypeID");
                RaisePropertyChanged("RemPrn");
            }
        }
        public bool InvGlobal
        {
            get
            {
                bool RetVal = false;
                if (DocTypeID == 12 || DocTypeID == 13 || DocTypeID == 14)
                    RetVal = true;
                return RetVal;
            }
        }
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
        public string InvPostalCode { get; set; }
        public string InvProvinceName { get; set; }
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
        public int IvaTasas;
        public List<EdlERP.enTaxes> Taxes = new List<EdlERP.enTaxes>();
        public List<EdlERP.enTaxBook> TaxBook = new List<EdlERP.enTaxBook>();
        public int IvaTaxID;
        public decimal SubTotal;
        public decimal AmountDisc1;
        public decimal AmountDisc2;
        public decimal AmountDiscG;
        public decimal AmountDiscf;
        public decimal DiscFinc;

        public decimal AmountGrav;
        public decimal AmountNGra;
        public decimal AmountIva;
        public decimal AmountPIva;
        public decimal AmountPIBr;
        public decimal AmountPMun;
        public decimal AmountIInt;
        public decimal AmountOTri;
        public decimal AmountIFac;

        private decimal _amount;
        public decimal Amount
        {
            get { return _amount; }
            set { _amount = value; RaisePropertyChanged("Amount"); }
        }
        #endregion
    }

    public class cmDispatchNoteDetail : Edl256.cmBaseINot
    {
        public int FacID;
        public bool IsTotalPrice;
        public decimal IvaTasa;
        public int IvaTasaID;
        public DateTime RemDate;
        public int RemPto;
        public int RemNum;

        #region Comprobante
        public int DocID { get; set; }
        public string DesTyp { get; set; }
        public int DesID { get; set; }
        public int OrdID { get; set; }
        public int WarehID { get; set; }
        #endregion

        #region Producto
        public int ProductID { get; set; }
        public int Item { get; set; }
        public string ItemNote { get; set; }

        private string _productname;
        private string _detail;
        private int _htypeid;
        private int _ctypeid;
        private string _dosagename;
        //private string _dosagecomp;
        private string _dosageunit;
        private string _power;
        private string _munitname;
        private int _units;

        public string LaboratoryName { get; set; }
        public string DrugName { get; set; }
        public string Certificate { get; set; }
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
                    case 4:
                        RetVal = "F";
                        break;
                    case 5:
                        RetVal = "X";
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
                //RaisePropertyChanged("ProdUnit");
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
        //public string ProdUnit
        //{
        //    get
        //    {
        //        string retval = "";
        //        if (!string.IsNullOrEmpty(ProductName)) retval = ProductName.TrimEnd();
        //        if (!string.IsNullOrEmpty(_power)) retval = retval + " " + _power.TrimEnd();
        //        if (!string.IsNullOrEmpty(_munitname)) retval = retval + " " + _munitname.TrimEnd();
        //        if (!string.IsNullOrEmpty(_dosageunit)) retval = retval + " " + _dosageunit.TrimEnd();
        //        return retval;
        //    }
        //}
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
                //RaisePropertyChanged("ProdUnit");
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
                //RaisePropertyChanged("ProdUnit");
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
                //RaisePropertyChanged("ProdUnit");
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
        public int UnitItem;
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
                if (SerialID != 0)
                    RetVal = Edl256.Helper.GS1Code(_tracecode);
                else
                {
                    if (PackID != 0)
                        RetVal = Edl256.Helper.GS1Code(_labelpack);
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
                if (SerialID != 0)
                    RetVal = Edl256.Helper.GS1Code(_labelcode, SerieLength, BatchLength);
                else
                {
                    if (PackID != 0)
                        RetVal = Edl256.Helper.GS1Code(_labelpack);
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

        #region Temperatura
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
                        RetVal = "";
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
            set
            {
                _ctempnote = value;
                RaisePropertyChanged("CTempNote");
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
                RaisePropertyChanged("Total");
                RaisePropertyChanged("TotProd");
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

        #region Total
        private int _quantity;
        public int Quantity
        {
            get { return _quantity; }
            set
            {
                _quantity = value;
                RaisePropertyChanged("Quantity");
                RaisePropertyChanged("Total");
                RaisePropertyChanged("TotProd");
            }
        }
        public decimal Total
        {
            get
            {
                decimal RetVal = IsTotalPrice ? Math.Round(Price * Quantity, DecPrice) : Math.Round(UnitPrice * Quantity, DecPrice);
                return RetVal;
            }
        }
        public decimal TotProd
        {
            get
            {
                decimal RetVal = Math.Round(Price * Quantity, DecPrice);
                return RetVal;
            }
        }
        #endregion
    }
    public class rgDispatchNote : Edl256.cmRegs
    {
        public bool IsTotalPrice;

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

        public bool wsAfipFElect = false;
        public int EmpresaIvaID;
        public int IvaTasaID = 0;
        public int CustIvaID = 0;
        public int IvaTaxID = 1;

        public EdlERP.enParameters Parameters = new EdlERP.enParameters();
        public List<EdlERP.enIvaTasa> IvaTasas = new List<EdlERP.enIvaTasa>();
        public List<EdlERP.enTaxes> Taxes = new List<EdlERP.enTaxes>();
        public List<EdlERP.enPerIngBrutos> PerIBCust = new List<EdlERP.enPerIngBrutos>();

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

        #region SetDispatchNotes
        public void SetDispatchNotes()
        {
            foreach (dgDispatchNote item in DispatchNotes)
            {
                item.Taxes = Taxes;
                for (int i = 0; i < item.Taxes.Count; i++)
                {
                    if (item.Taxes[i].TaxTypeID == 3)
                    {
                        decimal tasa = 0;
                        foreach (EdlERP.enPerIngBrutos itep in PerIBCust.Where(x => x.CustomerID == item.CustInvID & x.TaxID == item.Taxes[i].TaxID))
                        {
                            tasa = itep.Tasa;
                            break;
                        }
                        item.Taxes[i].Tasa = tasa;
                    }
                }
                List<cmDispatchNoteDetail> Detail = new List<cmDispatchNoteDetail>();
                Detail.AddRange(DispatchNotesDetail.Where(x => x.DocID == item.RemID).ToList());
                GetTotalDispatchNote(item, Detail);
            }
        }
        #endregion

        #region GetTotalDispachtNote
        private void GetTotalDispatchNote(dgDispatchNote item, List<cmDispatchNoteDetail> Detail)
        {
            decimal subtotal = Detail.Where(x => x.ProductID != 0).Select(x => x.TotProd - Math.Round(x.TotProd * item.DiscountG / 100, 2)).Sum();
            item.AmountGrav = Detail.Where(x => x.IvaTasa > 0).Select(x => x.TotProd - Math.Round(x.TotProd * item.DiscountG / 100, 2)).Sum();
            if (item.AmountGrav > 0)
                item.IvaTasas = Detail.Where(x => x.IvaTasa > 0).GroupBy(g => g.IvaTasa).Count();
            else item.IvaTasas = 0;
            item.AmountNGra = Detail.Where(x => x.IvaTasa == 0 & x.IvaTasaID != 0).Select(x => x.Total - Math.Round(x.TotProd * item.DiscountG / 100, 2)).Sum();

            List<EdlERP.enTaxBook> oTaxes = new List<EdlERP.enTaxBook>();
            List<EdlERP.enTaxBook> TaxIva = Detail.Where(x => x.ProductID != 0 & x.IvaTasa != 0).GroupBy(g => g.IvaTasa).
            Select(y => new EdlERP.enTaxBook
            {
                TaxID = item.IvaTaxID,
                Tasa = y.First().IvaTasa,
                AmountGrav = y.Sum(z => z.Total - Math.Round(z.Total * item.DiscountG / 100, 2)),
                AmountTax = y.Sum(z => Math.Round((z.Total - Math.Round(z.Total * item.DiscountG / 100, 2)) * z.IvaTasa / 100, 2))
            }).ToList();
            // en consultas taxes tiene las tasas de iva por eso se vincula incluyendo la tasa
            oTaxes = (from Col1 in TaxIva
                      join Col2 in item.Taxes on new { Col1.TaxID, Col1.Tasa } equals new { Col2.TaxID, Col2.Tasa }
                      select new EdlERP.enTaxBook
                      {
                          TaxID = Col1.TaxID,
                          TaxName = Col2.ShortName,
                          TaxTypeID = Col2.TaxTypeID,
                          AmountGrav = Col1.AmountGrav,
                          Tasa = Col1.Tasa,
                          AmountTax = Col1.AmountTax,
                          AccountID = Col2.AccountID,
                          AccountName = Col2.AccountName,
                          ShortName = Col2.ShortName
                      }).ToList();
            // en altas la tasa esta en cero por eso la consulta anterior falla y se vuelve a vincular sin incluir la tasa
            if (oTaxes.Count == 0)
            {
                oTaxes = (from Col1 in TaxIva
                          join Col2 in item.Taxes on Col1.TaxID equals Col2.TaxID
                          select new EdlERP.enTaxBook
                          {
                              TaxID = Col1.TaxID,
                              TaxName = Col2.ShortName,
                              TaxTypeID = Col2.TaxTypeID,
                              AmountGrav = Col1.AmountGrav,
                              Tasa = Col1.Tasa,
                              AmountTax = Col1.AmountTax,
                              AccountID = Col2.AccountID,
                              AccountName = Col2.AccountName,
                              ShortName = Col2.ShortName
                          }).ToList();
            }

            List<EdlERP.enTaxBook> TaxVar = item.Taxes.Where(x => x.TaxID != IvaTaxID).Select(y => new EdlERP.enTaxBook
            {
                TaxID = y.TaxID,
                TaxTypeID = y.TaxTypeID,
                AmountGrav = subtotal,
                Tasa = y.Tasa,
                AmountTax = Math.Round(subtotal * y.Tasa / 100, 2)
            }).ToList();
            oTaxes.AddRange((from Col1 in TaxVar
                             join Col2 in item.Taxes on new { Col1.TaxID, Col1.Tasa } equals new { Col2.TaxID, Col2.Tasa }
                             select new EdlERP.enTaxBook
                             {
                                 TaxID = Col1.TaxID,
                                 TaxName = Col2.ShortName,
                                 TaxTypeID = Col2.TaxTypeID,
                                 AmountGrav = Col1.AmountGrav,
                                 Tasa = Col1.Tasa,
                                 AmountTax = Col1.AmountTax,
                                 AccountID = Col2.AccountID,
                                 AccountName = Col2.AccountName,
                                 ShortName = Col2.ShortName
                             }).Where(x => x.AmountTax > 0).ToList());

            item.AmountIva = oTaxes.Where(z => z.TaxTypeID == 1).Select(z => z.AmountTax).Sum();
            item.AmountPIva = oTaxes.Where(z => z.TaxTypeID == 2).Select(z => z.AmountTax).Sum();
            item.AmountPIBr = oTaxes.Where(z => z.TaxTypeID == 3).Select(z => z.AmountTax).Sum();
            item.AmountPMun = oTaxes.Where(z => z.TaxTypeID == 4).Select(z => z.AmountTax).Sum();
            item.AmountIInt = oTaxes.Where(z => z.TaxTypeID == 5).Select(z => z.AmountTax).Sum();
            item.AmountOTri = oTaxes.Where(z => z.TaxTypeID == 6).Select(z => z.AmountTax).Sum();
            item.AmountIFac = oTaxes.Where(z => z.TaxTypeID == 8).Select(z => z.AmountTax).Sum();

            item.TaxBook = oTaxes;

            decimal ZumTotal = Detail.Where(x => x.ProductID != 0).Select(x => x.Total).Sum();
            if (ZumTotal > 0)
            {
                decimal amountdisc1 = 0;
                decimal amountdisc2 = 0;
                if (!IsTotalPrice)
                {
                    amountdisc1 = Detail.Select(x => Math.Round(x.Total * x.Disc1 / 100, 2)).Sum();
                    amountdisc2 = Detail.Select(x => (x.Total - Math.Round(x.Total * x.Disc1 / 100, 2)) * x.Disc2 / 100).Sum();
                }
                if (item.FDiscount)
                {
                    item.AmountDisc1 = 0;
                    item.AmountDisc2 = 0;
                    item.AmountDiscG = 0;
                    item.SubTotal = ZumTotal;
                    item.Amount = SubTotal + item.AmountIva + item.AmountPIva + item.AmountPIBr + item.AmountPMun + item.AmountIInt + item.AmountOTri;
                    decimal amountdiscg = Math.Round((ZumTotal - amountdisc1 - amountdisc2) * item.DiscountG / 100, 2);
                    item.AmountDiscf = amountdisc1 + amountdisc2 + amountdiscg;
                    item.DiscFinc = Math.Round(item.AmountDiscf * 100 / SubTotal, 2);
                }
                else
                {
                    item.AmountDisc1 = amountdisc1;
                    item.AmountDisc2 = amountdisc2;
                    item.AmountDiscG = Math.Round((ZumTotal - item.AmountDisc1 - item.AmountDisc2) * item.DiscountG / 100, 2);
                    item.SubTotal = ZumTotal - item.AmountDisc1 - item.AmountDisc2 - item.AmountDiscG;
                    item.Amount = item.SubTotal + item.AmountIva + item.AmountPIva + item.AmountPIBr + item.AmountPMun + item.AmountIInt + item.AmountOTri;
                    item.DiscFinc = 0;
                    item.AmountDiscf = 0;
                }
            }
        }
        #endregion

        #region SetInvoices
        public void SetInvoices()
        {
            #region Agrupar Remitos
            int FacID = 0;
            int InvTypeID = 0;
            int FacTypeID = 0;
            int FacItemID = 0;
            int CustInvID = 0;
            int CustPayID = 0;
            int DocTypeID = 0;
            foreach (dgDispatchNote item in DispatchNotes.Where(x => x.IsSelected).OrderBy(x => x.InvTypeID).ThenBy(x => x.FacTypeID)
                .ThenBy(x => x.FacItemID).ThenBy(x => x.CustInvID).ThenBy(x => x.CustPayID).ThenBy(x => x.DocTypeID).ThenBy(x => x.DocNum))
            {
                if (item.InvGlobal & item.InvTypeID == InvTypeID & item.FacTypeID == FacTypeID & item.FacItemID == FacItemID &
                    item.DocTypeID == DocTypeID & item.CustInvID == CustInvID & item.CustPayID == CustPayID)
                {
                    //nada
                }
                else
                {
                    FacID++;
                    InvTypeID = item.InvTypeID;
                    FacTypeID = item.FacTypeID;
                    FacItemID = item.FacItemID;
                    DocTypeID = item.DocTypeID;
                    CustInvID = item.CustInvID;
                    CustPayID = item.CustPayID;
                }
                item.FacID = FacID;
            }
            foreach (dgDispatchNote item in DispatchNotes)
            {
                foreach (cmDispatchNoteDetail itep in DispatchNotesDetail.Where(x => x.DocID == item.RemID))
                {
                    itep.FacID = item.FacID;
                }
            }
            #endregion

            #region Facturas
            Invoices.AddRange(DispatchNotes.Where(x => x.IsSelected).GroupBy(x => new
            {
                x.FacID,
                x.InvTypeID,
                x.FacTypeID,
                x.FacItemID,
                x.DocTypeID,
                x.CustInvID,
                x.CustPayID,
                x.PayTypeID,
                x.DaysDue,
                x.PayMethID,
                x.DaysVal,
                x.SPersonID,
                x.PerSale,
                x.PerPaid,
                x.StockID,
                x.FCE,
                x.InvCopies,
                x.InvCopDif
            })
                .Select(y => new rgDocInvoice
                {
                    FacID = y.First().FacID,
                    Doc = "FC",
                    DocLet = Edl256.Helper.GetDocLet(EmpresaIvaID, 1, y.First().InvIvaID),
                    FCE = y.First().FCE,
                    DocDate = DateTime.Now,
                    DueDate = DateTime.Now.AddDays(y.First().DaysDue),

                    CustomerID = y.First().CustInvID,
                    CustPayID = y.First().CustPayID,
                    CustomerName = y.First().InvCustomerName,
                    Cuit = y.First().InvCuit,
                    IvaID = y.First().InvIvaID,
                    IvaName = y.First().InvIvaName,
                    Address = y.First().InvAddress,
                    CityName = y.First().InvCityName,
                    ProvCode = y.First().InvProvCode,
                    PostalCode = y.First().InvPostalCode,
                    ProvinceName = y.First().InvProvinceName,
                    AccAcrID = y.First().AccAcrID,
                    AccDeuID = y.First().AccDeuID,
                    Concepto = y.First().ConceptoID,
                    TemplateID = y.First().TemplateID,

                    InvTypeID = y.First().InvTypeID,
                    FacTypeID = y.First().FacTypeID,
                    FacItemID = y.First().FacItemID,
                    DocTypeID = y.First().DocTypeID,
                    FDiscount = y.First().FDiscount,
                    PayTypeID = y.First().PayTypeID,
                    PayTypeName = y.First().PayTypeName,
                    PayMethID = y.First().PayMethID,
                    PayMethName = y.First().PayMethName,
                    DaysVal = y.First().DaysVal,
                    SPersonID = y.First().SPersonID,
                    PerSale = y.First().PerSale,
                    PerPaid = y.First().PerPaid,
                    StockID = y.First().StockID,
                    Copies = y.First().InvCopies,
                    CopDif = y.First().InvCopDif,
                    ObsAdicionales1 = y.First().ObsAdicionales1,
                    ObsAdicionales2 = y.First().ObsAdicionales2,
                    ObsAdicionales3 = y.First().ObsAdicionales3,
                    ObsAdicionales4 = y.First().ObsAdicionales4,
                    ObsAdicionales5 = y.First().ObsAdicionales5,
                    ObsAdicionales6 = y.First().ObsAdicionales6,

                    PurchaseOrder = y.First().InvGlobal ? "" : y.First().PurchaseOrder,
                    WorkID = y.First().InvGlobal ? 0 : y.First().WorkID,
                    AgentID = y.First().InvGlobal ? 0 : y.First().AgentID,
                    AgentName = y.First().InvGlobal ? "" : y.First().AgentName,
                    AgentAddress = y.First().InvGlobal ? "" : y.First().AgentAddress,
                    AgentCityName = y.First().InvGlobal ? "" : y.First().AgentCityName,
                    AgentCuit = y.First().InvGlobal ? "" : y.First().AgentCuit,
                    AgentGln = y.First().InvGlobal ? "" : y.First().AgentGln,
                    AgentPostalCode = y.First().InvGlobal ? "" : y.First().AgentPostalCode,
                    AgentProvCode = y.First().InvGlobal ? "" : y.First().AgentProvCode,
                    DocSource = y.First().InvGlobal ? "" : "RVX" + Edl256.Helper.StrZero(y.First().RemPto, 5) + Edl256.Helper.StrZero(y.First().RemNum, 8),

                    AccAcrName = "",
                    AccDeuName = "",
                    AccNgrID = "",
                    AccNgrName = "",
                    CarrierName = "",
                    FacTypeName = "",
                    Gln = "",
                    Note = "",
                    NoteHeader = "",
                    NoteFooter = ""
                }).ToList()
             );
            #endregion

            #region Productos y Totales
            foreach (rgDocInvoice item in Invoices)
            {
                item.Taxes = Taxes;
                for (int i = 0; i < item.Taxes.Count; i++)
                {
                    if (item.Taxes[i].TaxTypeID == 3)
                    {
                        decimal tasa = 0;
                        foreach (EdlERP.enPerIngBrutos itep in PerIBCust.Where(x => x.CustomerID == item.CustomerID & x.TaxID == item.Taxes[i].TaxID))
                        {
                            tasa = itep.Tasa;
                            break;
                        }
                        item.Taxes[i].Tasa = tasa;
                    }
                }
                foreach (cmDispatchNoteDetail itep in DispatchNotesDetail.Where(x => x.FacID == item.FacID).ToList())
                {
                    item.Detail.Add(new dgInvoiceDetail()
                    {
                        FacID = itep.FacID,
                        DisID = itep.DocID,
                        OrdID = itep.OrdID,
                        DesTyp = itep.DesTyp,
                        DesID = itep.DesID,
                        RemPto = itep.RemPto,
                        RemNum = itep.RemNum,
                        RemDate = itep.RemDate,
                        Item = itep.Item,
                        ProductID = itep.ProductID,
                        UnitPrice = itep.UnitPrice,
                        Disc1 = itep.Disc1,
                        Disc2 = itep.Disc2,
                        DecPrice = itep.DecPrice,
                        UnitPCost = itep.UnitPCost,
                        AverageCost = itep.AverageCost,
                        Note = itep.ItemNote,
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
                GetTotalInvoices(item);
            }
            #endregion
        }
        #endregion

        #region GetTotalInvoices
        private void GetTotalInvoices(rgDocInvoice item)
        {
            item.subtotal = item.Detail.Where(x => x.ProductID != 0).Select(x => x.TotProd - Math.Round(x.TotProd * item.DiscountG / 100, 2)).Sum();
            item.AmountGrav = item.Detail.Where(x => x.IvaTasa > 0).Select(x => x.TotProd - Math.Round(x.TotProd * item.DiscountG / 100, 2)).Sum();
            if (item.AmountGrav > 0)
                item.IvaTasas = item.Detail.Where(x => x.IvaTasa > 0).GroupBy(g => g.IvaTasa).Count();
            else item.IvaTasas = 0;
            item.AmountNGra = item.Detail.Where(x => x.IvaTasa == 0 & x.IvaTasaID != 0).Select(x => x.Total - Math.Round(x.TotProd * item.DiscountG / 100, 2)).Sum();

            List<EdlERP.enTaxBook> oTaxes = new List<EdlERP.enTaxBook>();
            List<EdlERP.enTaxBook> TaxIva = item.Detail.Where(x => x.ProductID != 0 & x.IvaTasa != 0).GroupBy(g => g.IvaTasa).
            Select(y => new EdlERP.enTaxBook
            {
                TaxID = item.IvaTaxID,
                Tasa = y.First().IvaTasa,
                AmountGrav = y.Sum(z => z.Total - Math.Round(z.Total * item.DiscountG / 100, 2)),
                AmountTax = y.Sum(z => Math.Round((z.Total - Math.Round(z.Total * item.DiscountG / 100, 2)) * z.IvaTasa / 100, 2))
            }).ToList();
            // en consultas taxes tiene las tasas de iva por eso se vincula incluyendo la tasa
            oTaxes = (from Col1 in TaxIva
                      join Col2 in item.Taxes on new { Col1.TaxID, Col1.Tasa } equals new { Col2.TaxID, Col2.Tasa }
                      select new EdlERP.enTaxBook
                      {
                          TaxID = Col1.TaxID,
                          TaxName = Col2.ShortName,
                          TaxTypeID = Col2.TaxTypeID,
                          AmountGrav = Col1.AmountGrav,
                          Tasa = Col1.Tasa,
                          AmountTax = Col1.AmountTax,
                          AccountID = Col2.AccountID,
                          AccountName = Col2.AccountName,
                          ShortName = Col2.ShortName
                      }).ToList();
            // en altas la tasa esta en cero por eso la consulta anterior falla y se vuelve a vincular sin incluir la tasa
            if (oTaxes.Count == 0)
            {
                oTaxes = (from Col1 in TaxIva
                          join Col2 in item.Taxes on Col1.TaxID equals Col2.TaxID
                          select new EdlERP.enTaxBook
                          {
                              TaxID = Col1.TaxID,
                              TaxName = Col2.ShortName,
                              TaxTypeID = Col2.TaxTypeID,
                              AmountGrav = Col1.AmountGrav,
                              Tasa = Col1.Tasa,
                              AmountTax = Col1.AmountTax,
                              AccountID = Col2.AccountID,
                              AccountName = Col2.AccountName,
                              ShortName = Col2.ShortName
                          }).ToList();
            }

            List<EdlERP.enTaxBook> TaxVar = item.Taxes.Where(x => x.TaxID != IvaTaxID).Select(y => new EdlERP.enTaxBook
            {
                TaxID = y.TaxID,
                TaxTypeID = y.TaxTypeID,
                AmountGrav = item.subtotal,
                Tasa = y.Tasa,
                AmountTax = Math.Round(item.subtotal * y.Tasa / 100, 2)
            }).ToList();
            oTaxes.AddRange((from Col1 in TaxVar
                             join Col2 in item.Taxes on new { Col1.TaxID, Col1.Tasa } equals new { Col2.TaxID, Col2.Tasa }
                             select new EdlERP.enTaxBook
                             {
                                 TaxID = Col1.TaxID,
                                 TaxName = Col2.ShortName,
                                 TaxTypeID = Col2.TaxTypeID,
                                 AmountGrav = Col1.AmountGrav,
                                 Tasa = Col1.Tasa,
                                 AmountTax = Col1.AmountTax,
                                 AccountID = Col2.AccountID,
                                 AccountName = Col2.AccountName,
                                 ShortName = Col2.ShortName
                             }).Where(x => x.AmountTax > 0).ToList());

            item.AmountIva = oTaxes.Where(z => z.TaxTypeID == 1).Select(z => z.AmountTax).Sum();
            item.AmountPIva = oTaxes.Where(z => z.TaxTypeID == 2).Select(z => z.AmountTax).Sum();
            item.AmountPIBr = oTaxes.Where(z => z.TaxTypeID == 3).Select(z => z.AmountTax).Sum();
            item.AmountPMun = oTaxes.Where(z => z.TaxTypeID == 4).Select(z => z.AmountTax).Sum();
            item.AmountIInt = oTaxes.Where(z => z.TaxTypeID == 5).Select(z => z.AmountTax).Sum();
            item.AmountOTri = oTaxes.Where(z => z.TaxTypeID == 6).Select(z => z.AmountTax).Sum();
            item.AmountIFac = oTaxes.Where(z => z.TaxTypeID == 8).Select(z => z.AmountTax).Sum();

            item.TaxBook = oTaxes;

            decimal ZumTotal = item.Detail.Where(x => x.ProductID != 0).Select(x => x.Total).Sum();
            if (ZumTotal > 0)
            {
                decimal amountdisc1 = 0;
                decimal amountdisc2 = 0;
                if (!IsTotalPrice)
                {
                    amountdisc1 = item.Detail.Select(x => Math.Round(x.Total * x.Disc1 / 100, 2)).Sum();
                    amountdisc2 = item.Detail.Select(x => (x.Total - Math.Round(x.Total * x.Disc1 / 100, 2)) * x.Disc2 / 100).Sum();
                }
                if (item.FDiscount)
                {
                    item.AmountDisc1 = 0;
                    item.AmountDisc2 = 0;
                    item.AmountDiscG = 0;
                    item.SubTotal = ZumTotal;
                    item.Amount = SubTotal + item.AmountIva + item.AmountPIva + item.AmountPIBr + item.AmountPMun + item.AmountIInt + item.AmountOTri;
                    decimal amountdiscg = Math.Round((ZumTotal - amountdisc1 - amountdisc2) * item.DiscountG / 100, 2);
                    decimal amountdiscf = amountdisc1 + amountdisc2 + amountdiscg;
                    item.DiscFinc = Math.Round(amountdiscf * 100 / SubTotal, 2);
                }
                else
                {
                    item.AmountDisc1 = amountdisc1;
                    item.AmountDisc2 = amountdisc2;
                    item.AmountDiscG = Math.Round((ZumTotal - item.AmountDisc1 - item.AmountDisc2) * item.DiscountG / 100, 2);
                    item.SubTotal = ZumTotal - item.AmountDisc1 - item.AmountDisc2 - item.AmountDiscG;
                    item.Amount = item.SubTotal + item.AmountIva + item.AmountPIva + item.AmountPIBr + item.AmountPMun + item.AmountIInt + item.AmountOTri;
                    item.DiscFinc = 0;
                }
            }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (DispatchNotes != null) DispatchNotes.Clear();
            if (DispatchNotesDetail != null) DispatchNotesDetail.Clear();
            if (Invoices != null) Invoices.Clear();
            if (IvaTasas != null) IvaTasas.Clear();
            if (Taxes != null) Taxes.Clear();
            if (PerIBCust != null) PerIBCust.Clear();
        }
        #endregion
    }
}
