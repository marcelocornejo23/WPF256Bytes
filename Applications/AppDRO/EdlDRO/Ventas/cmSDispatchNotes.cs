using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Ventas
{
    #region cmDispatchNote
    public class cmDispatchNote : EdlDRO.Ventas.cmDocSal
    {
        public string DocLet { get; set; }
        public override void Init()
        {
            DocLet = "R";
            DocTyp = "RV";
        }

        #region Fields
        private int _eventtypeid;
        private int _workid;
        #endregion

        #region Properties
        public int EventTypeID
        {
            get { return _eventtypeid; }
            set { _eventtypeid = value; RaisePropertyChanged("EventTypeID"); }
        }
        public int WorkID
        {
            get { return _workid; }
            set { _workid = value; RaisePropertyChanged("WorkID"); }
        }
        #endregion

        #region DatosAdicionales
        private int _doctypeid;
        private bool _signdispatchnote;

        [Edl256.Help(HelpText = "NotQuery")]
        public int DocTypeID
        {
            get { return _doctypeid; }
            set { _doctypeid = value; RaisePropertyChanged("DocTypeID"); }
        }
        [Edl256.Help(HelpText = "NotQuery")]
        public bool SignDispatchNote
        {
            get { return _signdispatchnote; }
            set { _signdispatchnote = value; RaisePropertyChanged("SignDispatchNote"); }
        }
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

        #region Varios
        private string _factypename;
        public string FacTypeName
        {
            get { return _factypename; }
            set { _factypename = value; RaisePropertyChanged("FacTypeName"); }
        }

        private string _paytypename;
        public string PayTypeName
        {
            get { return _paytypename; }
            set { _paytypename = value; RaisePropertyChanged("PayTypeName"); }
        }

        private string _paymethname;
        public string PayMethName
        {
            get { return _paymethname; }
            set { _paymethname = value; RaisePropertyChanged("PayMethName"); }
        }
        private int _trans;
        public int Trans
        {
            get { return _trans; }
            set { _trans = value; RaisePropertyChanged("Trans"); }
        }
        #endregion

        #region DispatchNote
        private int _docpto;
        private DateTime _docdate;
        private string _cai = "";
        public int DocPto
        {
            get { return _docpto; }
            set { _docpto = value; RaisePropertyChanged("DocPto"); }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        public string Cai
        {
            get { return _cai; }
            set { _cai = value; RaisePropertyChanged("Cai"); }
        }
        private DateTime _caiexp = new DateTime(2001, 01, 01);
        public DateTime CaiExp
        {
            get { return _caiexp; }
            set { _caiexp = value; RaisePropertyChanged("CaiExp"); }
        }
        #endregion

        #region DispatchCarrier
        private int _shiptypeid;
        private int _priority;
        private int _coldtype;
        private int _carrierid;
        private string _carriername;
        private int _packid;
        private int _shipid;
        private DateTime _shipdate;
        public int ShipTypeID
        {
            get { return _shiptypeid; }
            set
            {
                _shiptypeid = value;
                RaisePropertyChanged("ShipTypeID");
                RaisePropertyChanged("PackCode");
            }
        }
        public int Priority
        {
            get { return _priority; }
            set { _priority = value; RaisePropertyChanged("Priority"); }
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
        public string CarrierName
        {
            get { return _carriername; }
            set { _carriername = value; RaisePropertyChanged("CarrierName"); }
        }
        public int PackID
        {
            get { return _packid; }
            set
            {
                _packid = value;
                RaisePropertyChanged("PackID");
                RaisePropertyChanged("PackCode");
            }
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
        public string PackCode
        {
            get
            {
                string retval = "";
                if (ShipTypeID != 0 & PackID != 0)
                    retval = Edl256.Helper.StrZero(ShipTypeID, 1) +
                        Edl256.Helper.StrZero(PackID, 9);
                return retval;
            }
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
    }
    #endregion

    #region dgDispatchNoteDetail
    public class dgDispatchNoteDetail : EdlDRO.dgProdDocDetail
    {
        #region Fields
        private int _ordid;
        private string _destyp;
        private int _desid;
        private int _quantity;
        private bool _fixprice;
        private string _note;
        #endregion

        #region Properties
        public int OrdID
        {
            get { return _ordid; }
            set
            {
                _ordid = value;
                RaisePropertyChanged("OrdID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string DesTyp
        {
            get { return _destyp; }
            set { _destyp = value; RaisePropertyChanged("DesTyp"); }
        }
        public int DesID
        {
            get { return _desid; }
            set { _desid = value; RaisePropertyChanged("DesID"); }
        }
        public int Quantity
        {
            get { return _quantity; }
            set
            {
                _quantity = value;
                RaisePropertyChanged("Quantity");
                RaisePropertyChanged("Total");
            }
        }
        public string Note
        {
            get { return _note; }
            set { _note = value; RaisePropertyChanged("Note"); }
        }
        public bool FixPrice
        {
            get { return _fixprice; }
            set { _fixprice = value; RaisePropertyChanged("FixPrice"); }
        }
        public decimal Total
        {
            get
            {
                decimal RetVal = IsTotalPrice ? Math.Round(Price * Quantity, DecPrice) : Math.Round(UnitPrice * Quantity, DecPrice);
                return RetVal;
            }
        }
        #endregion

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return OrdID.ToString() + "*" + PackID.ToString() + "*" + ProductID.ToString() + "*" +
                    BatchID.ToString() + "*" + SerialID.ToString() + "*" +
                    UnitPrice.ToString() + "*" + Disc1.ToString() + "*" + Disc2.ToString();
            }
        }
        #endregion
    }

    #endregion

    #region rgDocDispatchNote
    public class rgDocDispatchNote : cmDispatchNote
    {
        public Edl256.FullObservableCollection<dgDispatchNoteDetail> Detail = new Edl256.FullObservableCollection<dgDispatchNoteDetail>();
        public Edl256.FullObservableCollection<dgDispatchNoteDetail> Series = new Edl256.FullObservableCollection<dgDispatchNoteDetail>();

        #region ItemsList
        public override void ItemsList()
        {
            int i = 0;
            foreach (dgDispatchNoteDetail item in Detail.OrderBy(x => x.ProductName).ThenBy(x => x.Detail)
                .ThenBy(x => x.VtoDate).ThenBy(x => x.Batch).ThenBy(x => x.TraceCode))
            {
                i++;
                item.Item = i;
            }
        }
        #endregion
    }
    #endregion

    #region cmDocDispatchNote
    public class cmDocDispatchNote : rgDocDispatchNote
    {
        public Ventas.cmTender Tender = new Ventas.cmTender();
        public Ventas.cmBudGet BudGet = new Ventas.cmBudGet();
        public ObrasSociales.cmPrescription Prescription = new ObrasSociales.cmPrescription();

        #region Detail
        public cmDocDispatchNote()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
        }
        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (!IsGenByCode)
            {
                GetTotal();
            }
            if (DocID != 0)
            {
                Pgroup.Clear();
                Pgroup.AddRange(Detail.GroupBy(x => new { x.OrdID, x.ProductID, x.ProductName, x.Detail, x.BarCode })
                        .Select(y => new dgDispatchNoteDetail
                        {
                            DocID = y.First().DocID,
                            OrdID = y.First().OrdID,
                            Item = y.First().Item,
                            ProductID = y.First().ProductID,
                            ProductName = y.First().ProductName,
                            Detail = y.First().Detail,
                            LaboratoryName = y.First().LaboratoryName,
                            BarCode = y.First().BarCode,
                            UnitPrice = y.First().UnitPrice,
                            Disc1 = y.First().Disc1,
                            Disc2 = y.First().Disc2,
                            Troquel = y.First().Troquel,
                            CTempID = y.First().CTempID,
                            CTypeID = y.First().CTypeID,
                            Certificate = y.First().Certificate,
                            Note = y.First().Note,
                            Quantity = y.Sum(z => z.Quantity)
                        }).ToList());
                if (Detail.Count > 0 && Detail[0].Item == 0)
                {
                    for (int i = 0; i < Pgroup.Count; i++)
                    {
                        Pgroup[i].Item = i + 1;
                    }
                }
                Lgroup.Clear();
                Lgroup.AddRange(Detail.GroupBy(x => new { x.OrdID, x.ProductID, x.ProductName, x.Detail, x.BarCode, x.Batch, x.VtoDate })
                        .Select(y => new dgDispatchNoteDetail
                        {
                            DocID = y.First().DocID,
                            OrdID = y.First().OrdID,
                            Item = y.First().Item,
                            ProductID = y.First().ProductID,
                            ProductName = y.First().ProductName,
                            Detail = y.First().Detail,
                            LaboratoryName = y.First().LaboratoryName,
                            BarCode = y.First().BarCode,
                            UnitPrice = y.First().UnitPrice,
                            Disc1 = y.First().Disc1,
                            Disc2 = y.First().Disc2,
                            Troquel = y.First().Troquel,
                            CTempID = y.First().CTempID,
                            CTypeID = y.First().CTypeID,
                            Certificate = y.First().Certificate,
                            Note = y.First().Note,
                            Batch = y.First().Batch,
                            VtoDate = y.First().VtoDate,
                            Quantity = y.Sum(z => z.Quantity)
                        }).ToList());


                if (Detail.Count > 0 && Detail[0].Item == 0)
                {
                    for (int i = 0; i < Lgroup.Count; i++)
                    {
                        Lgroup[i].Item = i + 1;
                    }
                }
            }
            RaisePropertyChanged("SumQuantity");
            RaisePropertyChanged("SumTotal");
            RaisePropertyChanged("FlagSnt");
            RaisePropertyChanged("SupQuantity");
            RaisePropertyChanged("SupTotal");
            RaisePropertyChanged("SulQuantity");
            RaisePropertyChanged("SulTotal");
        }
        #endregion

        #region Pgroup
        public Edl256.FullObservableCollection<dgDispatchNoteDetail> Pgroup = new Edl256.FullObservableCollection<dgDispatchNoteDetail>();
        public int SupQuantity
        {
            get { return Pgroup.Where(x => x.ProductID != 0).Select(x => x.Quantity).Sum(); }
        }
        public decimal SupTotal
        {
            get { return Pgroup.Where(x => x.ProductID != 0).Select(x => x.Total).Sum(); }
        }
        #endregion

        #region Lgroup
        public Edl256.FullObservableCollection<dgDispatchNoteDetail> Lgroup = new Edl256.FullObservableCollection<dgDispatchNoteDetail>();
        public int SulQuantity
        {
            get { return Lgroup.Where(x => x.ProductID != 0).Select(x => x.Quantity).Sum(); }
        }
        public decimal SulTotal
        {
            get { return Lgroup.Where(x => x.ProductID != 0).Select(x => x.Total).Sum(); }
        }
        #endregion

        #region SubTotales
        public int SumQuantity
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.Quantity).Sum(); }
        }
        public decimal SumTotal
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.Total).Sum(); }
        }
        public string FlagSnt
        {
            get
            {
                string retval = "";
                int totser = Detail.Where(x => x.ProductID != 0).Select(x => x.Quantity).Sum();
                int totinf = Detail.Where(x => !String.IsNullOrWhiteSpace(x.ProductName) & x.SNTInf).Select(x => x.Quantity).Sum();
                int tottra = Detail.Where(x => !String.IsNullOrWhiteSpace(x.ProductName) & x.TransNum > 0).Select(x => x.Quantity).Sum();
                if (totser > 0)
                {
                    if (totinf == 0)
                        retval = "l";
                    else
                    {
                        if (tottra == 0)
                            retval = "r";
                        else
                            retval = totinf > tottra ? "y" : "g";
                    }
                }
                return retval;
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
            Tender = new Ventas.cmTender();
            BudGet = new Ventas.cmBudGet();
            Prescription = new ObrasSociales.cmPrescription();
        }
        #endregion

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            Detail.RemoveAt(currIndex);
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
