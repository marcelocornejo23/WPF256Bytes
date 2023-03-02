using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Ventas
{
    #region dgInvoiceDetail
    public class dgInvoiceDetail : EdlDRO.dgProdDocDetail
    {
        #region Fields
        private int _disid;
        private int _ordid;
        private string _note;
        private string _destyp;
        private int _desid;
        private int _quantity;
        private int _rempto;
        private int _remnum;
        private DateTime _remdate;
        #endregion

        #region Properties
        public int DisID
        {
            get { return _disid; }
            set
            {
                _disid = value;
                RaisePropertyChanged("DisID");
                RaisePropertyChanged("UniqueID");
            }
        }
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
        public string Note
        {
            get { return _note; }
            set { _note = value; RaisePropertyChanged("Note"); }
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
                RaisePropertyChanged("TotProd");
            }
        }
        public override void UpdTotPrice()
        {
            RaisePropertyChanged("Total");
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

        public int RemPto
        {
            get { return _rempto; }
            set
            {
                _rempto = value;
                RaisePropertyChanged("RemPto");
                RaisePropertyChanged("RemDesc");
            }
        }
        public int RemNum
        {
            get { return _remnum; }
            set
            {
                _remnum = value;
                RaisePropertyChanged("RemNum");
                RaisePropertyChanged("RemDesc");
            }
        }
        public DateTime RemDate
        {
            get { return _remdate; }
            set
            {
                _remdate = value;
                RaisePropertyChanged("RemDate");
                RaisePropertyChanged("RemDesc");
            }
        }
        public string RemDesc
        {
            get
            {
                string RetVal = RemNum == 0 ? "" : "RVX" + Edl256.Helper.StrZero(RemPto, 5) + Edl256.Helper.StrZero(RemNum, 8) + Edl256.Helper.DateToDDMMYY(RemDate);
                return RetVal;
            }
        }
        #endregion

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return DisID.ToString() + "*" + OrdID.ToString() + "*" +
                    PackID.ToString() + "*" + ProductID.ToString() + "*" +
                    BatchID.ToString() + "*" + SerialID.ToString() + "*" +
                    UnitPrice.ToString() + "*" + Disc1.ToString() + "*" + Disc2.ToString();
            }
        }
        #endregion

        public int FacID;
    }
    #endregion

    #region cmInvoice
    public class xmInvoice : EdlERP.Deudores.cmInvoice
    {
        #region Fields
        private int _eventtypeid;
        private int _stockid;
        private string _purchaseorder;
        private int _templateid;
        private int _agentid;
        private int _workid;
        private int _packid;
        private int _shipid;
        private DateTime _shipdate;
        private int _carrierid;
        #endregion

        #region Properties
        public int EventTypeID
        {
            get { return _eventtypeid; }
            set { _eventtypeid = value; RaisePropertyChanged("EventTypID"); }
        }
        public int StockID
        {
            get { return _stockid; }
            set { _stockid = value; RaisePropertyChanged("StockID"); }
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
        public int AgentID
        {
            get { return _agentid; }
            set { _agentid = value; RaisePropertyChanged("AgentID"); }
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
        public int CarrierID
        {
            get { return _carrierid; }
            set { _carrierid = value; RaisePropertyChanged("CarrierID"); }
        }
        #endregion

        #region Varios
        public string FacTypeName;
        public string AgentName;
        public string AgentCityName;
        public string AgentProvCode;
        public string AgentAddress;
        public string AgentPostalCode;
        public string AgentCuit;
        public string AgentGln;
        public string CarrierName;
        #endregion
    }
    #endregion

    #region rgDocInvoice
    public class rgDocInvoice : xmInvoice
    {
        public int FacID;
        public bool IsTotalPrice;
        public string AfipError;
        public bool Printed;

        #region SubTotales
        public decimal ZumTotal;
        public decimal AmountDisc1;
        public decimal AmountDisc2;
        public decimal AmountDiscG;
        public decimal SubTotal;
        #endregion

        private string _remito;
        public string Remito
        {
            get { return _remito; }
            set { _remito = value; RaisePropertyChanged("Remito"); }
        }

        public Edl256.FullObservableCollection<dgInvoiceDetail> Detail = new Edl256.FullObservableCollection<dgInvoiceDetail>();

        #region SubTotales
        public int SumQuantity
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.Quantity).Sum(); }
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

        #region Total
        public void SetTotal()
        {
            subtotal = Detail.Where(x => x.ProductID != 0).Select(x => x.Total).Sum();
            subtotal = Detail.Where(x => x.ProductID != 0).Select(x => x.Total - Math.Round(x.Total * DiscountG / 100, 2)).Sum();
            AmountGrav = Detail.Where(x => x.IvaTasa > 0).Select(x => x.Total - Math.Round(x.Total * DiscountG / 100, 2)).Sum();
            if (AmountGrav > 0)
                IvaTasas = Detail.Where(x => x.IvaTasa > 0).GroupBy(g => g.IvaTasa).Count();
            else IvaTasas = 0;
            AmountNGra = Detail.Where(x => x.IvaTasa == 0 & x.IvaTasaID != 0).Select(x => x.Total - Math.Round(x.Total * DiscountG / 100, 2)).Sum();

            if (Edl256.Helper.ConvertToBool(InEdition))
            {
                List<EdlERP.enTaxBook> oTaxes = new List<EdlERP.enTaxBook>();
                if (Taxes != null)
                {
                    List<EdlERP.enTaxBook> TaxIva = Detail.Where(x => x.ProductID != 0 & x.IvaTasa != 0).GroupBy(g => g.IvaTasa).
                    Select(y => new EdlERP.enTaxBook
                    {
                        TaxID = IvaTaxID,
                        Tasa = y.First().IvaTasa,
                        AmountGrav = y.Sum(z => Math.Round(z.Total - Math.Round(z.Total * z.Disc1 / 100, 2) -
                                (z.Total - Math.Round(z.Total * z.Disc1 / 100, 2)) * z.Disc2 / 100, 2)),
                        AmountTax = y.Sum(z => Math.Round((Math.Round(z.Total - Math.Round(z.Total * z.Disc1 / 100, 2) -
                                (z.Total - Math.Round(z.Total * z.Disc1 / 100, 2)) * z.Disc2 / 100, 2)) * z.IvaTasa / 100, 2))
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
            }
            else
            {
                if (TaxBook != null & Detail != null)
                {
                    List<EdlERP.enTaxBook> CalIva = Detail.Where(x => !String.IsNullOrWhiteSpace(x.ProdDesc) & x.IvaTasa != 0).GroupBy(g => g.IvaTasa).
                    Select(y => new EdlERP.enTaxBook
                    {
                        Tasa = y.First().IvaTasa,
                        IvaTasaID = y.First().IvaTasaID,
                    }).ToList();
                    for (int i = 0; i < CalIva.Count; i++)
                    {
                        for (int j = 0; j < TaxBook.Count; j++)
                        {
                            if (TaxBook[j].TaxID == IvaTaxID &
                                CalIva[i].Tasa == TaxBook[j].Tasa)
                            {
                                TaxBook[j].IvaTasaID = CalIva[i].IvaTasaID;
                                break;
                            }
                        }
                    }
                }
            }

            ZumTotal = Detail.Where(x => x.ProductID != 0).Select(x => x.Total).Sum();
            if (ZumTotal > 0)
            {
                decimal amount = 0;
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
                    amount = SubTotal + AmountIva + AmountPIva + AmountPIBr + AmountPMun + AmountIInt + AmountOTri;
                    decimal amountdiscg = Math.Round((ZumTotal - amountdisc1 - amountdisc2) * DiscountG / 100, 2);
                    decimal amountdiscf = amountdisc1 + amountdisc2 + amountdiscg;
                    DiscFinc = Math.Round(amountdiscf * 100 / SubTotal, 2);
                }
                else
                {
                    AmountDisc1 = amountdisc1;
                    AmountDisc2 = amountdisc2;
                    AmountDiscG = Math.Round((ZumTotal - AmountDisc1 - AmountDisc2) * DiscountG / 100, 2);
                    SubTotal = ZumTotal - AmountDisc1 - AmountDisc2 - AmountDiscG;
                    amount = SubTotal + AmountIva + AmountPIva + AmountPIBr + AmountPMun + AmountIInt + AmountOTri;
                    DiscFinc = 0;
                }
                if (Edl256.Helper.ConvertToBool(InEdition))
                {
                    Amount = amount;
                    RaisePropertyChanged("AmountFinc");
                }
            }
        }
        public decimal SumTotal
        {
            get
            {
                SetTotal();
                return ZumTotal;
            }
        }
        #endregion

        #region UpdEntry
        public decimal subtotal = 0;
        public override void UpdEntry()
        {
            // Subdiario Ventas
            SubDiaID = 3;
            EntDate = DocDate;
            EntDesc = Doc + DocLet + Edl256.Helper.StrZero(DocPto, 5) + Edl256.Helper.StrZero(DocNum, 8) + " (" + Edl256.Helper.StrZero(CustomerID, 5) + ") " + CustomerName;
            if (Doc != "" & Amount != 0)
            {
                SetEntry(Doc, Amount, subtotal, 0, TaxBook);
            }
        }
        #endregion

        #region ResetAsocDoc
        public void ResetAsocDoc()
        {
            AsocCbteFch = new DateTime(2001, 01, 01);
            AsocCbteTipo = 0;
            AsocDoc = "";
            AsocDocID = 0;
            AsocDocLet = "";
            AsocDocPto = 0;
            AsocDocNum = 0;
            AsocFCE = null;
        }
        #endregion
    }
    #endregion

    #region cmDocInvoice
    public class cmDocInvoice : rgDocInvoice
    {
        public override void Init()
        {
            DocTyp = "FV";
        }

        private string _destyp;
        private int _desid;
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

        public Ventas.cmTender Tender = new Ventas.cmTender();
        public Ventas.cmBudGet BudGet = new Ventas.cmBudGet();
        public ObrasSociales.cmPrescription Prescription = new ObrasSociales.cmPrescription();

        #region Detail
        public cmDocInvoice()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
        }

        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (DocID != 0)
            {
                Pgroup.Clear();
                Pgroup.AddRange(Detail.GroupBy(x => new { x.DisID, x.OrdID, x.ProductID, x.ProductName, x.Detail, x.BarCode })
                        .Select(y => new dgInvoiceDetail
                        {
                            DocID = y.First().DocID,
                            DisID = y.First().DisID,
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
                            RemDate = y.First().RemDate,
                            RemPto = y.First().RemPto,
                            RemNum = y.First().RemNum,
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
                Lgroup.AddRange(Detail.GroupBy(x => new { x.DisID, x.OrdID, x.ProductID, x.ProductName, x.Detail, x.BarCode, x.Batch, x.VtoDate })
                        .Select(y => new dgInvoiceDetail
                        {
                            DocID = y.First().DocID,
                            DisID = y.First().DisID,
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
                            RemDate = y.First().RemDate,
                            RemPto = y.First().RemPto,
                            RemNum = y.First().RemNum,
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
            RaisePropertyChanged("AmountDisc1");
            RaisePropertyChanged("AmountDisc2");
            RaisePropertyChanged("SubTotal");
            RaisePropertyChanged("SupQuantity");
            RaisePropertyChanged("SupTotal");
            RaisePropertyChanged("SulQuantity");
            RaisePropertyChanged("SulTotal");
        }
        #endregion

        #region Pgroup
        public Edl256.FullObservableCollection<dgInvoiceDetail> Pgroup = new Edl256.FullObservableCollection<dgInvoiceDetail>();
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
        public Edl256.FullObservableCollection<dgInvoiceDetail> Lgroup = new Edl256.FullObservableCollection<dgInvoiceDetail>();
        public int SulQuantity
        {
            get { return Lgroup.Where(x => x.ProductID != 0).Select(x => x.Quantity).Sum(); }
        }
        public decimal SulTotal
        {
            get { return Lgroup.Where(x => x.ProductID != 0).Select(x => x.Total).Sum(); }
        }
        #endregion

        #region Importes
        public List<EdlERP.enInvAmount> InvAmount
        {
            get
            {
                List<EdlERP.enInvAmount> Col = new List<EdlERP.enInvAmount>();
                Col.Add(new EdlERP.enInvAmount()
                {
                    AlternationIndex = 1,
                    Description = "Subtotal",
                    Amount = ZumTotal,
                });
                if (AmountDisc1 > 0)
                {
                    Col.Add(new EdlERP.enInvAmount()
                    {
                        AlternationIndex = 1,
                        Description = "Descuento ",
                        Amount = AmountDisc1,
                    });
                }
                if (AmountDisc2 > 0)
                {
                    Col.Add(new EdlERP.enInvAmount()
                    {
                        AlternationIndex = 1,
                        Description = "Descuento ",
                        Amount = AmountDisc2,
                    });
                }
                if (AmountDiscG > 0)
                {
                    Col.Add(new EdlERP.enInvAmount()
                    {
                        AlternationIndex = 1,
                        Description = "Descuento " + (DiscountG > 0 ? DiscountG.ToString("N2", CultureInfo.InvariantCulture) + " %" : ""),
                        Amount = AmountDiscG,
                    });
                }
                if (ZumTotal != SubTotal & SubTotal != Amount)
                {
                    Col.Add(new EdlERP.enInvAmount()
                    {
                        AlternationIndex = 1,
                        Description = "Subtotal",
                        Amount = SubTotal,
                    });
                }
                if (TaxBook != null)
                {
                    List<EdlERP.enInvAmount> oTaxes = TaxBook.
                    Select(z => new EdlERP.enInvAmount
                    {
                        TaxID = z.TaxID,
                        Description = z.ShortName.Trim() + " " + (z.Tasa != 0 ? z.Tasa.ToString("N2") + " %" : ""),
                        TaxTypeID = z.TaxTypeID,
                        AccountID = z.AccountID,
                        AccountName = z.AccountName,
                        Amount = z.AmountTax,
                        AlternationIndex = 0
                    }).ToList();
                    Col.AddRange(oTaxes);
                }
                Col.Add(new EdlERP.enInvAmount()
                {
                    AlternationIndex = 4,
                    Description = "T O T A L",
                    Amount = Amount,
                });
                if (DiscFinc > 0)
                {
                    Col.Add(new EdlERP.enInvAmount()
                    {
                        AlternationIndex = 7,
                        Description = "Dto. Financiero " + DiscFinc.ToString("N2", CultureInfo.InvariantCulture) + " %",
                        Amount = AmountDiscf,
                    });
                    Col.Add(new EdlERP.enInvAmount()
                    {
                        AlternationIndex = 8,
                        Description = "TOTAL BONIFICADO ",
                        Amount = AmountFinc,
                    });
                }
                return Col;
            }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            BaseResetList();
            if (Detail != null) Detail.Clear();
            Entity = new EdlERP.cmCustomer();
            Tender = new Ventas.cmTender();
            BudGet = new Ventas.cmBudGet();
            Prescription = new ObrasSociales.cmPrescription();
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
    }
    #endregion

    #region xgDocInvoice
    public class xnEntriesDetail
    {
        #region
        public string DocFull { get; set; }
        public int CbteTipo { get; set; }
        public string AccountID { get; set; }
        public bool IsDebit { get; set; }
        public decimal Amount { get; set; }
        #endregion
    }
    public class xnTaxBook
    {
        #region
        public string DocFull { get; set; }
        public int CbteTipo { get; set; }
        public int TaxID { get; set; }
        public decimal Tasa { get; set; }
        public decimal Coeficiente { get; set; }
        public decimal AmountGrav { get; set; }
        public decimal AmountTax { get; set; }
        #endregion
    }
    public class xgInvoiceDetail
    {
        #region
        public string DocFull { get; set; }
        public int CbteTipo { get; set; }
        public int DisID { get; set; }
        public int OrdID { get; set; }
        public string DesTyp { get; set; }
        public int DesID { get; set; }
        public int Item { get; set; }
        public int PackID { get; set; }
        public int ProductID { get; set; }
        public int BatchID { get; set; }
        public int SerialID { get; set; }
        public int WarehID { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Disc1 { get; set; }
        public decimal Disc2 { get; set; }
        public int DecPrice { get; set; }
        public decimal UnitPCost { get; set; }
        public decimal AverageCost { get; set; }
        public bool PriceUnit { get; set; }
        public int Quantity { get; set; }
        public bool SNTInf { get; set; }
        public string Note { get; set; }
        #endregion
    }
    public class xgDocInvoice
    {
        public string DocFull { get; set; }
        public int CbteTipo { get; set; }

        public List<xnEntriesDetail> EntriesDetail = new List<xnEntriesDetail>();
        public List<xnTaxBook> TaxBook = new List<xnTaxBook>();
        public List<xgInvoiceDetail> Detail = new List<xgInvoiceDetail>();

        #region
        public int InvTypeID { get; set; }
        public int FacTypeID { get; set; }
        public int FacItemID { get; set; }
        public int DocTypeID { get; set; }
        public string DocLet { get; set; }
        public string Doc { get; set; }
        public int DocPto { get; set; }
        public int DocNum { get; set; }
        public int Trans { get; set; }
        public int CustomerID { get; set; }
        public int CustPayID { get; set; }
        public DateTime DocDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime FinDate { get; set; }
        public decimal DiscDue { get; set; }
        public decimal DiscFin { get; set; }
        public string EntDesc { get; set; }
        public int PayTypeID { get; set; }
        public int PayMethID { get; set; }
        public int DaysVal { get; set; }
        public int SPersonID { get; set; }
        public decimal PerSale { get; set; }
        public decimal PerPaid { get; set; }
        public int Concepto { get; set; }
        public decimal Amount { get; set; }
        public decimal AmountGrav { get; set; }
        public decimal AmountNGra { get; set; }
        public decimal AmountIva { get; set; }
        public int IvaTasas { get; set; }
        public decimal AmountPIva { get; set; }
        public decimal AmountPIBr { get; set; }
        public decimal AmountPMun { get; set; }
        public decimal AmountIInt { get; set; }
        public decimal AmountOtri { get; set; }
        public decimal AmountIFac { get; set; }
        public decimal DiscountG { get; set; }
        public decimal DiscFinc { get; set; }
        public string Cai { get; set; }
        public DateTime CaiExp { get; set; }
        public int WorkID { get; set; }
        public int StockID { get; set; }
        public int EventTypeID { get; set; }
        public int AgentID { get; set; }
        public int TemplateID { get; set; }
        public string PurchaseOrder { get; set; }
        public string Note { get; set; }
        public string NoteHeader { get; set; }
        public string NoteFooter { get; set; }
        public int Copies { get; set; }
        #endregion
    }
    #endregion
}