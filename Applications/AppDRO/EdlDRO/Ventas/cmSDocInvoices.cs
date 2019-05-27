using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Ventas
{
    #region dgInvoicesDetail
    public class dgInvoicesDetail : EdlDRO.dgProdFulDetail
    {
        private string _description;
        private int _ivatasaid;
        private decimal _ivatasa;
        private int _ivatypeid;
        private int _quantity;

        #region Properties
        public int IvaTasaID
        {
            get { return _ivatasaid; }
            set { _ivatasaid = value; RaisePropertyChanged("IvaTasaID"); }
        }
        public int IvaTypeID
        {
            get { return _ivatypeid; }
            set { _ivatypeid = value; RaisePropertyChanged("IvaTypeID"); }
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
        public override void UpdTotPrice()
        {
            RaisePropertyChanged("Total");
        }
        public decimal Total
        {
            get
            {
                decimal RetVal = Math.Round(Price * Quantity, 2);
                return RetVal;
            }
        }
        #endregion

        #region Validation Unique
        public string Description
        {
            get { return _description; }
            set
            {
                _description = value;
                RaisePropertyChanged("Description");
                RaisePropertyChanged("UniqueID");
            }
        }

        public decimal IvaTasa
        {
            get { return _ivatasa; }
            set
            {
                _ivatasa = value;
                RaisePropertyChanged("IvaTasa");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return Description + IvaTasa.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {

            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "Description":
                    if (string.IsNullOrEmpty(Description))
                        ErrorMsg = "LA DESCRIPCION NO PUEDE QUEDAR VACIA";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region cmDocInvoice
    public class cmDocInvoice : EdlERP.Deudores.cmInvoice
    {
        private int IvaTaxID = 1;   // Iva Debito Fiscal
        private int _spersonid;
        public int SPersonID
        {
            get { return _spersonid; }
            set { _spersonid = value; RaisePropertyChanged("SPersonID"); }
        }

        #region Detail
        public Edl256.FullObservableCollection<dgInvoicesDetail> Detail = new Edl256.FullObservableCollection<dgInvoicesDetail>();
        public cmDocInvoice()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
        }

        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQuantity");
            RaisePropertyChanged("SumTotal");
            RaisePropertyChanged("AmountDisc1");
            RaisePropertyChanged("AmountDisc2");
            RaisePropertyChanged("SubTotal");
        }
        #endregion

        #region SubTotales
        public int SumQuantity
        {
            get { return Detail.Where(x => !String.IsNullOrWhiteSpace(x.Description)).Select(x => x.Quantity).Sum(); }
        }
        public decimal SumTotal
        {
            get
            {
                subtotal = Detail.Where(x => !String.IsNullOrWhiteSpace(x.Description)).Select(x => x.Total - Math.Round(x.Total * Discount1 / 100, 2) -
                    Math.Round((x.Total - Math.Round(x.Total * Discount1 / 100, 2)) * Discount2 / 100, 2)).Sum();
                AmountGrav = Detail.Where(x => x.IvaTasa > 0).Select(x => x.Total - Math.Round(x.Total * Discount1 / 100, 2) -
                          Math.Round((x.Total - Math.Round(x.Total * Discount1 / 100, 2)) * Discount2 / 100, 2)).Sum();
                if (AmountGrav > 0)
                    IvaTasas = Detail.Where(x => x.IvaTasa > 0).GroupBy(g => g.IvaTasa).Count();
                else IvaTasas = 0;
                AmountNGra = Detail.Where(x => x.IvaTasa == 0 & x.IvaTasaID != 0).Select(x => x.Total - Math.Round(x.Total * Discount1 / 100, 2) -
                            Math.Round((x.Total - Math.Round(x.Total * Discount1 / 100, 2)) * Discount2 / 100, 2)).Sum();
                List<EdlERP.enTaxBook> oTaxes = new List<EdlERP.enTaxBook>();
                if (Taxes != null)
                {
                    List<EdlERP.enTaxBook> TaxIva = Detail.Where(x => !String.IsNullOrWhiteSpace(x.Description) & x.IvaTasa != 0).GroupBy(g => g.IvaTasa).
                    Select(y => new EdlERP.enTaxBook
                    {
                        TaxID = IvaTaxID,
                        Tasa = y.First().IvaTasa,
                        AmountGrav = y.Sum(z => Math.Round(z.Total - Math.Round(z.Total * Discount1 / 100, 2) -
                                (z.Total - Math.Round(z.Total * Discount1 / 100, 2)) * Discount2 / 100, 2)),
                        AmountTax = y.Sum(z => Math.Round((Math.Round(z.Total - Math.Round(z.Total * Discount1 / 100, 2) -
                                (z.Total - Math.Round(z.Total * Discount1 / 100, 2)) * Discount2 / 100, 2)) * z.IvaTasa / 100, 2))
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
                                     }).ToList());

                    AmountIva = oTaxes.Where(z => z.TaxTypeID == 1).Select(z => z.AmountTax).Sum();
                    AmountPIva = oTaxes.Where(z => z.TaxTypeID == 2).Select(z => z.AmountTax).Sum();
                    AmountPIBr = oTaxes.Where(z => z.TaxTypeID == 3).Select(z => z.AmountTax).Sum();
                    AmountPMun = oTaxes.Where(z => z.TaxTypeID == 4).Select(z => z.AmountTax).Sum();
                    AmountIInt = oTaxes.Where(z => z.TaxTypeID == 5).Select(z => z.AmountTax).Sum();
                    AmountOTri = oTaxes.Where(z => z.TaxTypeID == 6).Select(z => z.AmountTax).Sum();
                    AmountIFac = oTaxes.Where(z => z.TaxTypeID == 8).Select(z => z.AmountTax).Sum();
                }
                TaxBook = oTaxes;
                Amount = subtotal + AmountIva + AmountPIva + AmountPIBr + AmountPMun + AmountIInt + AmountOTri;
                return Detail.Where(x => !String.IsNullOrWhiteSpace(x.Description)).Select(x => x.Total).Sum();
            }
        }

        public decimal AmountDisc1
        {
            get { return Math.Round(SumTotal * Discount1 / 100, 2); }
        }

        public decimal AmountDisc2
        {
            get { return Math.Round((SumTotal - Math.Round(SumTotal * Discount1 / 100, 2)) * Discount2 / 100, 2); ; }
        }

        public decimal SubTotal
        {
            get
            {
                return Math.Round(SumTotal - Math.Round(SumTotal * Discount1 / 100, 2) -
                (SumTotal - Math.Round(SumTotal * Discount1 / 100, 2)) * Discount2 / 100, 2); ;
            }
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
                    Amount = SumTotal,
                });
                if (Discount1 > 0)
                {
                    Col.Add(new EdlERP.enInvAmount()
                    {
                        AlternationIndex = 1,
                        Description = "Descuento " + Discount1.ToString("N2", CultureInfo.InvariantCulture) + " %",
                        Amount = AmountDisc1,
                    });
                }
                if (Discount2 > 0)
                {
                    Col.Add(new EdlERP.enInvAmount()
                    {
                        AlternationIndex = 1,
                        Description = "Descuento " + Discount2.ToString("N2", CultureInfo.InvariantCulture) + " %",
                        Amount = AmountDisc2,
                    });
                }
                if (SumTotal != SubTotal)
                {
                    Col.Add(new EdlERP.enInvAmount()
                    {
                        AlternationIndex = 1,
                        Description = "Subtotal",
                        Amount = SubTotal,
                    });
                }
                List<EdlERP.enInvAmount> oTaxes = TaxBook.
                Select(z => new EdlERP.enInvAmount
                {
                    TaxID = z.TaxID,
                    Description = z.TaxName.Trim() + " " + (z.Tasa != 0 ? z.Tasa.ToString("N2") + " %" : ""),
                    TaxTypeID = z.TaxTypeID,
                    AccountID = z.AccountID,
                    AccountName = z.AccountName,
                    Amount = z.AmountTax,
                    AlternationIndex = 0
                }).ToList();
                Col.AddRange(oTaxes);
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

        #region UpdEntry
        private decimal subtotal = 0;
        public override void UpdEntry()
        {
            // Subdiario Ventas
            SubDiaID = 3;
            EntDate = DocDate;
            EntDesc = Doc + DocLet + Edl256.Helper.StrZero(DocPto, 4) + Edl256.Helper.StrZero(DocNum, 8) + " (" + Edl256.Helper.StrZero(CustomerID, 5) + ") " + CustomerName;
            if (Doc != "" & Amount != 0)
            {
                SetEntry(Doc, Amount, subtotal, TaxBook);
            }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            BaseResetList();
            if (Detail != null) Detail.Clear();
            Entity = new EdlERP.cmCustomer();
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
}
