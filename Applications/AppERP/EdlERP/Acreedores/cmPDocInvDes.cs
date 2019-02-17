using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Acreedores
{
    #region dgInvDesDetail
    public class dgInvDesDetail : Edl256.dgDocDetail
    {
        private string _description;
        private int _ivatasaid;
        private decimal _ivatasa;
        private string _ivatasaname;
        private int _ivatypeid;
        private decimal _price;
        private int _quantity;

        #region Properties
        public int IvaTasaID
        {
            get { return _ivatasaid; }
            set { _ivatasaid = value; RaisePropertyChanged("IvaTasaID"); }
        }
        public string IvaTasaName
        {
            get { return _ivatasaname; }
            set { _ivatasaname = value; RaisePropertyChanged("IvaTasaName"); }
        }
        public int IvaTypeID
        {
            get { return _ivatypeid; }
            set { _ivatypeid = value; RaisePropertyChanged("IvaTypeID"); }
        }
        public decimal Price
        {
            get { return _price; }
            set
            {
                _price = value;
                RaisePropertyChanged("Price");
                RaisePropertyChanged("Total");
            }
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

    #region cmDocInvDes
    public class cmDocInvDes : cmInvoice
    {
        public int IvaTaxID;  // Iva Credito Fiscal

        public decimal AmountDoc;

        #region Detail
        public Edl256.FullObservableCollection<dgInvDesDetail> Detail = new Edl256.FullObservableCollection<dgInvDesDetail>();
        public cmDocInvDes()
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
                if (Edl256.Helper.ConvertToBool(InEdition))
                {
                    List<enTaxBook> oTaxes = new List<enTaxBook>();
                    if (Taxes != null)
                    {
                        List<EdlERP.enTaxBook> CalIva = Detail.Where(x => !String.IsNullOrWhiteSpace(x.Description) & x.IvaTasa != 0).GroupBy(g => g.IvaTasa).
                        Select(y => new EdlERP.enTaxBook
                        {
                            TaxID = IvaTaxID,
                            Tasa = y.First().IvaTasa,
                            IvaTasaID = y.First().IvaTasaID,
                            AmountGrav = y.Sum(z => Math.Round(z.Total - Math.Round(z.Total * Discount1 / 100, 2) -
                                    (z.Total - Math.Round(z.Total * Discount1 / 100, 2)) * Discount2 / 100, 2)),
                            AmountTax = y.Sum(z => Math.Round((Math.Round(z.Total - Math.Round(z.Total * Discount1 / 100, 2) -
                                    (z.Total - Math.Round(z.Total * Discount1 / 100, 2)) * Discount2 / 100, 2)) * z.IvaTasa / 100, 2))
                        }).ToList();
                        List<EdlERP.enTaxBook> TaxIva = Taxes.Where(x => x.TaxID == IvaTaxID).Select(y => new EdlERP.enTaxBook
                        {
                            TaxID = y.TaxID,
                            IvaTasaID = y.IvaTasaID,
                            Tasa = y.Tasa,
                        }).ToList();
                        for (int i = 0; i < TaxIva.Count; i++)
                        {
                            for (int j = 0; j < TaxBook.Count; j++)
                            {
                                if (TaxIva[i].TaxID == TaxBook[j].TaxID & TaxIva[i].IvaTasaID == TaxBook[j].IvaTasaID)
                                {
                                    TaxIva[i].IsModified = TaxBook[j].IsModified;
                                    TaxIva[i].AmountTax = TaxBook[j].AmountTax;
                                    break;
                                }
                            }
                            decimal amountgrav = 0;
                            decimal amounttax = 0;
                            for (int k = 0; k < CalIva.Count; k++)
                            {
                                if (TaxIva[i].IvaTasaID == CalIva[k].IvaTasaID)
                                {
                                    amountgrav = CalIva[k].AmountGrav;
                                    amounttax = CalIva[k].AmountTax;
                                    break;
                                }
                            }
                            TaxIva[i].AmountGrav = amountgrav;
                            if (!TaxIva[i].IsModified)
                            {
                                TaxIva[i].AmountTax = amounttax;
                            }
                        }
                        List<EdlERP.enTaxBook> TaxVar = Taxes.Where(x => x.TaxID != IvaTaxID).Select(y => new EdlERP.enTaxBook
                        {
                            TaxID = y.TaxID,
                        }).ToList();
                        for (int i = 0; i < TaxVar.Count; i++)
                        {
                            for (int j = 0; j < TaxBook.Count; j++)
                            {
                                if (TaxVar[i].TaxID == TaxBook[j].TaxID)
                                {
                                    TaxVar[i].IsModified = TaxBook[j].IsModified;
                                    TaxVar[i].AmountTax = TaxBook[j].AmountTax;
                                    TaxVar[i].AmountGrav = subtotal;
                                    break;
                                }
                            }
                        }
                        var TaxFull = TaxIva.Union(TaxVar).ToList();
                        oTaxes.Clear();
                        oTaxes.AddRange((from Col1 in TaxFull
                                         join Col2 in Taxes on new { Col1.TaxID, Col1.Tasa } equals new { Col2.TaxID, Col2.Tasa }
                                         select new EdlERP.enTaxBook
                                         {
                                             TaxID = Col1.TaxID,
                                             Tasa = Col1.Tasa,
                                             IvaTasaID = Col1.IvaTasaID,
                                             AmountTax = Col1.AmountTax,
                                             IsModified = Col1.IsModified,
                                             TaxName = Col2.ShortName,
                                             TaxTypeID = Col2.TaxTypeID,
                                             AmountGrav = Col1.AmountGrav,
                                             AccountID = Col2.AccountID,
                                             AccountName = Col2.AccountName,
                                             ShortName = Col2.ShortName,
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
                    if (!Edl256.Helper.ConvertToBool(AmountDocIsModified))
                        Amount = subtotal + AmountIva + AmountPIva + AmountPIBr + AmountPMun + AmountIInt + AmountOTri;
                    else
                        Amount = AmountDoc;
                }
                else
                {
                    if (TaxBook != null & Detail != null)
                    {
                        List<EdlERP.enTaxBook> CalIva = Detail.Where(x => !String.IsNullOrWhiteSpace(x.Description) & x.IvaTasa != 0).GroupBy(g => g.IvaTasa).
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
                    AmountDocIsModified = Amount > 0 ? true : false;
                    AmountDoc = Amount;
                }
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
                List<EdlERP.enInvAmount> Col = new List<enInvAmount>();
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
                decimal AmountDif = Amount - SubTotal - TaxBook.Sum(x => x.AmountTax);
                Col.Add(new EdlERP.enInvAmount()
                {
                    AlternationIndex = AmountDif != 0 ? 6 : 0,
                    Description = "Ajuste",
                    Amount = AmountDif,
                });
                List<EdlERP.enInvAmount> oTaxes = TaxBook.
                Select(z => new EdlERP.enInvAmount
                {
                    TaxID = z.TaxID,
                    Description = z.ShortName.Trim() + " " + (z.Tasa != 0 ? z.Tasa.ToString("N2") + " %" : ""),
                    TaxTypeID = z.TaxTypeID,
                    AccountID = z.AccountID,
                    AccountName = z.AccountName,
                    Amount = z.AmountTax,
                    IvaTasaID = z.IvaTasaID,
                    IsEnabled = true,
                    AlternationIndex = 0
                }).ToList();
                Col.AddRange(oTaxes);
                Col.Add(new EdlERP.enInvAmount()
                {
                    AlternationIndex = 4,
                    Description = "T O T A L",
                    IsEnabled = true,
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
            if (Edl256.Helper.ConvertToBool(InEdition))
            {
                // Subdiario Compras
                SubDiaID = 1;
                EntDate = RegDate;
                EntDesc = Doc + DocLet + Edl256.Helper.StrZero(DocPto, 4) + Edl256.Helper.StrZero(DocNum, 8) + " (" + Edl256.Helper.StrZero(SupplierID, 5) + ") " + SupplierName;
                if (Doc != "" & Amount != 0 & TaxBook != null)
                {
                    SetEntry(Doc, Amount, Amount - TaxBook.Sum(x => x.AmountTax), TaxBook);
                }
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
