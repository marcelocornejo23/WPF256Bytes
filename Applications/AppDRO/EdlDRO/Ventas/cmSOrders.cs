using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Ventas
{
    #region cmOrder
    public class cmOrder : EdlDRO.Ventas.cmDocSal
    {
        public override void Init()
        {
            DocTyp = "PV";
        }

        #region Fields
        private int _eventtypeid;
        private int _priority;
        private int _coldtype;
        private bool _fixcarrier;
        private bool _fragile;
        private bool _highvalue;
        private bool _deliverypayment;
        private bool _notdispatch;
        private bool _largevolumes;
        private int _preptype;
        private bool _prepman;
        private bool _pordman;
        private DateTime _invdate;
        private int _resnum;
        private int _workid;
        private int _packid;
        private int _shipid;
        private DateTime _shipdate;
        private int _siscauseid;
        private string _filename;
        private string _shipnote = "";
        #endregion

        #region Properties
        public int EventTypeID
        {
            get { return _eventtypeid; }
            set { _eventtypeid = value; RaisePropertyChanged("EventTypeID"); }
        }
        public int Priority
        {
            get { return _priority; }
            set { _priority = value; RaisePropertyChanged("Priority"); }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public int ColdType
        {
            get { return _coldtype; }
            set { _coldtype = value; RaisePropertyChanged("ColdType"); }
        }
        [Edl256.Help(HelpText = "NotQuery")]
        public bool FixCarrier
        {
            get { return _fixcarrier; }
            set { _fixcarrier = value; RaisePropertyChanged("FixCarrier"); }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public bool DeliveryPayment
        {
            get { return _deliverypayment; }
            set { _deliverypayment = value; RaisePropertyChanged("DeliveryPayment"); }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public bool NotDispatch
        {
            get { return _notdispatch; }
            set { _notdispatch = value; RaisePropertyChanged("NotDispatch"); }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public bool LargeVolumes
        {
            get { return _largevolumes; }
            set { _largevolumes = value; RaisePropertyChanged("LargeVolumes"); }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public bool Fragile
        {
            get { return _fragile; }
            set { _fragile = value; RaisePropertyChanged("Fragile"); }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public bool HighValue
        {
            get { return _highvalue; }
            set { _highvalue = value; RaisePropertyChanged("HighValue"); }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public int PrepType
        {
            get { return _preptype; }
            set { _preptype = value; RaisePropertyChanged("PrepType"); }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public bool PrepMan
        {
            get { return _prepman; }
            set { _prepman = value; RaisePropertyChanged("PrepMan"); }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public bool POrdMan
        {
            get { return _pordman; }
            set { _pordman = value; RaisePropertyChanged("POrdMan"); }
        }
        public DateTime InvDate
        {
            get { return _invdate; }
            set { _invdate = value; RaisePropertyChanged("InvDate"); }
        }
        public int ResNum
        {
            get { return _resnum; }
            set { _resnum = value; RaisePropertyChanged("ResNum"); }
        }
        public int WorkID
        {
            get { return _workid; }
            set { _workid = value; RaisePropertyChanged("WorkID"); }
        }
        public int PackID
        {
            get { return _packid; }
            set { _packid = value; RaisePropertyChanged("PackID"); }
        }
        public int ShipID
        {
            get { return _shipid; }
            set { _shipid = value; RaisePropertyChanged("ShipID"); }
        }
        public DateTime ShipDate
        {
            get { return _shipdate; }
            set { _shipdate = value; RaisePropertyChanged("ShipDate"); }
        }
        public int SisCauseID
        {
            get { return _siscauseid; }
            set { _siscauseid = value; RaisePropertyChanged("SisCauseID"); }
        }
        public string FileName
        {
            get { return _filename; }
            set { _filename = value; RaisePropertyChanged("FileName"); }
        }
        public string ShipNote
        {
            get { return _shipnote; }
            set { _shipnote = value; RaisePropertyChanged("ShipNote"); }
        }
        #endregion

        #region DatosAdicionales
        private int _doctypeid;
        private int _plistid;
        private bool _finprice;
        private string _notedoc;
        private int _remcopies;
        private int _remcopdif;
        private int _invcopies;
        private int _invcopdif;

        [Edl256.Help(HelpText = "NotQuery")]
        public int DocTypeID
        {
            get { return _doctypeid; }
            set { _doctypeid = value; RaisePropertyChanged("DocTypeID"); }
        }
        [Edl256.Help(HelpText = "NotQuery")]
        public int PListID
        {
            get { return _plistid; }
            set { _plistid = value; RaisePropertyChanged("PListID"); }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public bool FinPrice
        {
            get { return _finprice; }
            set { _finprice = value; RaisePropertyChanged("FinPrice"); }
        }
        [Edl256.Help(HelpText = "NotQuery")]
        public string NoteDoc
        {
            get { return _notedoc; }
            set { _notedoc = value; RaisePropertyChanged("NoteDoc"); }
        }
        [Edl256.Help(HelpText = "NotQuery")]
        public int RemCopies
        {
            get { return _remcopies; }
            set { _remcopies = value; RaisePropertyChanged("RemCopies"); }
        }
        [Edl256.Help(HelpText = "NotQuery")]
        public int RemCopDif
        {
            get { return _remcopdif; }
            set { _remcopdif = value; RaisePropertyChanged("RemCopDif"); }
        }
        [Edl256.Help(HelpText = "NotQuery")]
        public int InvCopies
        {
            get { return _invcopies; }
            set { _invcopies = value; RaisePropertyChanged("InvCopies"); }
        }
        [Edl256.Help(HelpText = "NotQuery")]
        public int InvCopDif
        {
            get { return _invcopdif; }
            set { _invcopdif = value; RaisePropertyChanged("InvCopDif"); }
        }
        #endregion

        #region Varios
        public string FacTypeName;
        #endregion

        #region Entidad
        private string _cuit;
        public string Cuit
        {
            get { return _cuit; }
            set { _cuit = value; RaisePropertyChanged("Cuit"); }
        }
        private string _ivaname;
        public string IvaName
        {
            get { return _ivaname; }
            set { _ivaname = value; RaisePropertyChanged("IvaName"); }
        }

        private string _address;
        public string Address
        {
            get { return _address; }
            set { _address = value; RaisePropertyChanged("Address"); }
        }
        private string _postalcode;
        public string PostalCode
        {
            get { return _postalcode; }
            set { _postalcode = value; RaisePropertyChanged("PostalCode"); }
        }

        private string _provincename;
        public string ProvinceName
        {
            get { return _provincename; }
            set { _provincename = value; RaisePropertyChanged("ProvinceName"); }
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

        #region Transporte
        private int _carrierid;
        public int CarrierID
        {
            get { return _carrierid; }
            set { _carrierid = value; RaisePropertyChanged("CarrierID"); }
        }
        private string _carriername;
        public string CarrierName
        {
            get { return _carriername; }
            set { _carriername = value; RaisePropertyChanged("CarrierName"); }
        }
        #endregion

        #region Reservar
        private bool? _reservar;
        private bool? _facturar;

        [Edl256.Help(HelpText = "NotQuery")]
        public bool? Reservar
        {
            get { return _reservar; }
            set
            {
                _reservar = value;
                if (_reservar != null && (bool)!_reservar)
                    _facturar = false;
                RaisePropertyChanged("Reservar");
                RaisePropertyChanged("Facturar");
            }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public bool? Facturar
        {
            get { return _facturar; }
            set { _facturar = value; RaisePropertyChanged("Facturar"); }
        }
        #endregion

        #region Facturado
        private string _facdoc;
        private string _faclet;
        private int _facpto;
        private int _facnum;
        private DateTime _facdate;
        private string _facstd;
        public string FacDoc
        {
            get { return _facdoc; }
            set { _facdoc = value; RaisePropertyChanged("FacDoc"); }
        }
        public string FacLet
        {
            get { return _faclet; }
            set { _faclet = value; RaisePropertyChanged("FacLet"); }
        }
        public int FacPto
        {
            get { return _facpto; }
            set { _facpto = value; RaisePropertyChanged("FacPto"); }
        }
        public int FacNum
        {
            get { return _facnum; }
            set { _facnum = value; RaisePropertyChanged("FacNum"); }
        }
        public DateTime FacDate
        {
            get { return _facdate; }
            set { _facdate = value; RaisePropertyChanged("FacDate"); }
        }
        public string FacStd
        {
            get { return _facstd; }
            set { _facstd = value; RaisePropertyChanged("FacStd"); }
        }
        #endregion

        #region Observaciones
        private string _noteheader = "";
        public string NoteHeader
        {
            get { return _noteheader; }
            set { _noteheader = value; RaisePropertyChanged("NoteHeader"); }
        }
        private string _notefooter = "";
        public string NoteFooter
        {
            get { return _notefooter; }
            set { _notefooter = value; RaisePropertyChanged("NoteFooter"); }
        }

        private string _obsadicionales1 = "";
        public string ObsAdicionales1
        {
            get { return _obsadicionales1; }
            set { _obsadicionales1 = value; RaisePropertyChanged("ObsAdicionales1"); }
        }
        private string _obsadicionales2 = "";
        public string ObsAdicionales2
        {
            get { return _obsadicionales2; }
            set { _obsadicionales2 = value; RaisePropertyChanged("ObsAdicionales2"); }
        }
        private string _obsadicionales3 = "";
        public string ObsAdicionales3
        {
            get { return _obsadicionales3; }
            set { _obsadicionales3 = value; RaisePropertyChanged("ObsAdicionales3"); }
        }
        private string _obsadicionales4 = "";
        public string ObsAdicionales4
        {
            get { return _obsadicionales4; }
            set { _obsadicionales4 = value; RaisePropertyChanged("ObsAdicionales4"); }
        }
        #endregion

        #region Remito
        private DateTime _disdate;
        private int _disnum;
        public DateTime DisDate
        {
            get { return _disdate; }
            set { _disdate = value; RaisePropertyChanged("DisDate"); }
        }
        public int DisNum
        {
            get { return _disnum; }
            set { _disnum = value; RaisePropertyChanged("DisNum"); }
        }
        #endregion
    }
    #endregion

    #region dgOrderDetail
    public class dgOrderDetail : EdlDRO.dgProdPreDetail
    {
        #region Fields
        public string DesTyp;
        public int DesID;
        //private int _quantity;
        private int _qtyord;
        private int _qtyres;
        private int _qtypro;
        private int _qtyinv;
        private bool _fixprice;
        #endregion

        #region Properties
        public int QtyOrd
        {
            get { return _qtyord; }
            set
            {
                _qtyord = value;
                RaisePropertyChanged("QtyOrd");
                RaisePropertyChanged("QtyFal");
                RaisePropertyChanged("Flag");
                RaisePropertyChanged("Total");
            }
        }
        public int QtyRes
        {
            get { return _qtyres; }
            set
            {
                _qtyres = value;
                RaisePropertyChanged("QtyRes");
                RaisePropertyChanged("QtyFal");
                RaisePropertyChanged("Flag");
            }
        }
        public int QtyPro
        {
            get { return _qtypro; }
            set { _qtypro = value; RaisePropertyChanged("QtyPro"); }
        }
        public int QtyInv
        {
            get { return _qtyinv; }
            set
            {
                _qtyinv = value;
                RaisePropertyChanged("QtyInv");
                RaisePropertyChanged("QtyFal");
                RaisePropertyChanged("Flag");
                RaisePropertyChanged("TotInv");
                RaisePropertyChanged("IsNotRowReset");
            }
        }

        public bool FixPrice
        {
            get { return _fixprice; }
            set { _fixprice = value; RaisePropertyChanged("FixPrice"); }
        }
        public override void UpdTotPrice()
        {
            RaisePropertyChanged("Total");
            RaisePropertyChanged("TotInv");
        }
        public decimal Total
        {
            get
            {
                decimal RetVal = IsTotalPrice ? Math.Round(Price * QtyOrd, DecPrice) : Math.Round(UnitPrice * QtyOrd, DecPrice);
                return RetVal;
            }
        }
        public decimal TotInv
        {
            get
            {
                decimal RetVal = IsTotalPrice ? Math.Round(Price * QtyInv, DecPrice) : Math.Round(UnitPrice * QtyInv, DecPrice);
                return RetVal;
            }
        }
        public int QtyFal
        {
            get
            {
                int RetVal = QtyOrd - QtyInv - QtyRes;
                return RetVal;
            }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (DocID > 0 & ProductID != 0 & QtyOrd - QtyInv > QtyRes)
                {
                    if (QtyRes > 0) retval = "yellow"; else retval = "red";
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
                    if (QtyOrd < QtyInv)
                        ErrorMsg = "LA CANTIDAD PEDIDA DEBE SER MAYOR O IGUAL A LA CANTIDAD YA FACTURADA";
                    break;
            }
            return ErrorMsg;
        }
        public override StringBuilder CompareColumns(StringBuilder error)
        {
            if (QtyOrd <= 0)
            {
                error.Append((error.Length != 0 ? Environment.NewLine : "") +
                    "DEBE INGRESAR LA CANTIDAD PEDIDA");
            }
            return error;
        }
        #endregion

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return ProductID.ToString();
            }
        }
        #endregion

        #region IsNotRowReset
        public override bool IsNotRowReset
        {
            get
            {
                IsLocked = (QtyOrd > 0 & QtyOrd == QtyInv) ? true : false;
                MsgLocked = IsLocked ? "EL PRODUCTO ESTA FINALIZADO, SE FACTURARON LAS UNIDADES REGISTRADAS" : "";
                RaisePropertyChanged("MsgNotRowReset");
                return QtyInv > 0 ? true : false;
            }
        }
        public override string MsgNotRowReset
        {
            get
            {
                return IsNotRowReset ? "EL PRODUCTO TIENE UNIDADES FACTURADAS" : "";
            }
        }
        #endregion
    }

    #endregion

    #region cmDocOrder
    public class cmDocOrder : cmOrder
    {
        public Edl256.FullObservableCollection<dgOrderDetail> Detail = new Edl256.FullObservableCollection<dgOrderDetail>();
        public List<Edl256.cmStage> Stages = new List<Edl256.cmStage>();

        public Ventas.cmTender Tender = new Ventas.cmTender();
        public Ventas.cmBudGet BudGet = new Ventas.cmBudGet();
        public ObrasSociales.cmPrescription Prescription = new ObrasSociales.cmPrescription();
        public cmDocOrder()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
        }

        #region Detail
        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            TotalList();
        }
        private void TotalList()
        {
            RaisePropertyChanged("SumQtyOrd");
            RaisePropertyChanged("SumQtyRes");
            RaisePropertyChanged("SumQtyPro");
            RaisePropertyChanged("SumQtyInv");
            RaisePropertyChanged("SumQtyFal");
            RaisePropertyChanged("SumTotal");
            if (!IsGenByCode)
            {
                SetColdType();
                GetTotal();
            }
        }
        #endregion

        #region SubTotales
        public int SumQtyOrd
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtyOrd).Sum(); }
        }
        public decimal SumTotal
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.Total).Sum(); }
        }
        public int SumQtyRes
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtyRes).Sum(); }
        }
        public int SumQtyPro
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtyPro).Sum(); }
        }
        public int SumQtyInv
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtyInv).Sum(); }
        }
        public int SumQtyFal
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtyFal).Sum(); }
        }
        private void SetColdType()
        {
            int CTempNat = Detail.Where(x => x.ProductID != 0 & x.CTempID == 1).Select(x => x.QtyOrd).Sum();
            int CTempCol = Detail.Where(x => x.ProductID != 0 & x.CTempID > 1).Select(x => x.QtyOrd).Sum();
            ColdType = 0;
            if(CTempNat+CTempCol>0)
            {
                ColdType = CTempNat > 0 & CTempCol > 0 ? 3 : (CTempNat > 0 ? 1 : 2);
            }
        }
        #endregion

        #region Total (Debe Ser Igual Presupuestos,Pedidos,Remitos)
        private decimal subtotal = 0;
        public void GetTotal()
        {
            decimal RetVal = 0;
            subtotal = Detail.Where(x => x.ProductID != 0).Select(x => x.Total - Math.Round(x.Total * DiscountG / 100, 2)).Sum();
            AmountGrav = Detail.Where(x => x.IvaTasa > 0).Select(x => x.Total - Math.Round(x.Total * DiscountG / 100, 2)).Sum();
            if (AmountGrav > 0)
                IvaTasas = Detail.Where(x => x.IvaTasa > 0).GroupBy(g => g.IvaTasa).Count();
            else IvaTasas = 0;
            AmountNGra = Detail.Where(x => x.IvaTasa == 0 & x.IvaTasaID != 0).Select(x => x.Total - Math.Round(x.Total * DiscountG / 100, 2)).Sum();

            List<EdlERP.enTaxBook> oTaxes = new List<EdlERP.enTaxBook>();
            if (Taxes != null)
            {
                List<EdlERP.enTaxBook> TaxIva = Detail.Where(x => x.ProductID != 0 & x.IvaTasa != 0).GroupBy(g => g.IvaTasa).
                Select(y => new EdlERP.enTaxBook
                {
                    TaxID = IvaTaxID,
                    Tasa = y.First().IvaTasa,
                    AmountGrav = y.Sum(z => z.Total - Math.Round(z.Total * DiscountG / 100, 2)),
                    AmountTax = y.Sum(z => Math.Round((z.Total - Math.Round(z.Total * DiscountG / 100, 2)) * z.IvaTasa / 100, 2))
                }).ToList();
                // en consultas taxes tiene las tasas de iva por eso se vincula incluyendo la tasa
                oTaxes = (from Col1 in TaxIva
                          join Col2 in Taxes on new { Col1.TaxID, Col1.Tasa } equals new { Col2.TaxID, Col2.Tasa }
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
                              join Col2 in Taxes on Col1.TaxID equals Col2.TaxID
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

                List<EdlERP.enTaxBook> TaxVar = Taxes.Where(x => x.TaxID != IvaTaxID).Select(y => new EdlERP.enTaxBook
                {
                    TaxID = y.TaxID,
                    TaxTypeID = y.TaxTypeID,
                    AmountGrav = subtotal,
                    Tasa = y.Tasa,
                    AmountTax = Math.Round(subtotal * y.Tasa / 100, 2)
                }).ToList();
                oTaxes.AddRange((from Col1 in TaxVar
                                 join Col2 in Taxes on new { Col1.TaxID, Col1.Tasa } equals new { Col2.TaxID, Col2.Tasa }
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

                AmountIva = oTaxes.Where(z => z.TaxTypeID == 1).Select(z => z.AmountTax).Sum();
                AmountPIva = oTaxes.Where(z => z.TaxTypeID == 2).Select(z => z.AmountTax).Sum();
                AmountPIBr = oTaxes.Where(z => z.TaxTypeID == 3).Select(z => z.AmountTax).Sum();
                AmountPMun = oTaxes.Where(z => z.TaxTypeID == 4).Select(z => z.AmountTax).Sum();
                AmountIInt = oTaxes.Where(z => z.TaxTypeID == 5).Select(z => z.AmountTax).Sum();
                AmountOTri = oTaxes.Where(z => z.TaxTypeID == 6).Select(z => z.AmountTax).Sum();
                AmountIFac = oTaxes.Where(z => z.TaxTypeID == 8).Select(z => z.AmountTax).Sum();
            }
            TaxBook = oTaxes;

            ZumTotal = Detail.Where(x => x.ProductID != 0).Select(x => x.Total).Sum();
            if (ZumTotal > 0)
            {
                decimal amountdisc1 = 0;
                decimal amountdisc2 = 0;
                if (!IsTotalPrice)
                {
                    amountdisc1 = Detail.Select(x => Math.Round(x.Total * x.Disc1 / 100, 2)).Sum();
                    amountdisc2 = Detail.Select(x => (x.Total - Math.Round(x.Total * x.Disc1 / 100, 2)) * x.Disc2 / 100).Sum();
                }
                if (FDiscount)
                {
                    AmountDisc1 = 0;
                    AmountDisc2 = 0;
                    AmountDiscG = 0;
                    SubTotal = ZumTotal;
                    Amount = SubTotal + AmountIva + AmountPIva + AmountPIBr + AmountPMun + AmountIInt + AmountOTri;
                    decimal amountdiscg = Math.Round((ZumTotal - amountdisc1 - amountdisc2) * DiscountG / 100, 2);
                    AmountDiscf = amountdisc1 + amountdisc2 + amountdiscg;
                    DiscFinc = Math.Round(AmountDiscf * 100 / SubTotal, 2);
                }
                else
                {
                    AmountDisc1 = amountdisc1;
                    AmountDisc2 = amountdisc2;
                    AmountDiscG = Math.Round((ZumTotal - AmountDisc1 - AmountDisc2) * DiscountG / 100, 2);
                    SubTotal = ZumTotal - AmountDisc1 - AmountDisc2 - AmountDiscG;
                    Amount = SubTotal + AmountIva + AmountPIva + AmountPIBr + AmountPMun + AmountIInt + AmountOTri;
                    DiscFinc = 0;
                    AmountDiscf = 0;
                }
            }
            RetVal = ZumTotal;
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Detail != null) Detail.Clear();
            if (Stages != null) Stages.Clear();
            Tender = new Ventas.cmTender();
            BudGet = new Ventas.cmBudGet();
            Prescription = new ObrasSociales.cmPrescription();
        }
        #endregion

        #region DuplicateList
        public override void DuplicateList()
        {
            Detail.ToList().ForEach(x =>
            {
                x.QtyRes = 0;
                x.QtyPro = 0;
                x.QtyInv = 0;
            });
        }
        #endregion

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            Detail.RemoveAt(currIndex);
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
                TotalList();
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

        #region ValidLocked
        public override string ValidLocked()
        {
            string RetVal = "";
            if (SumQtyInv > 0)
                RetVal += "Existen Unidades Facturadas";
            return RetVal;
        }
        #endregion
    }
    #endregion
}
