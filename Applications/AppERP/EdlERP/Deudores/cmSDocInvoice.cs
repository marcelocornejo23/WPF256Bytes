using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace EdlERP.Deudores
{
    #region cmDocInvoice
    public class cmDocInvoice : cmInvoice
    {
        #region Detail
        [XmlIgnore]
        public Edl256.FullObservableCollection<Edl256.dgDocDetail> Detail = new Edl256.FullObservableCollection<Edl256.dgDocDetail>();
        public cmDocInvoice()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
        }

        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("AmountDiscG");
            RaisePropertyChanged("SubTotal");
        }
        #endregion

        #region SubTotales
        public decimal ZumTotal;
        public decimal AmountDisc1;
        public decimal AmountDisc2;
        public decimal AmountDiscG;
        public decimal SubTotal;
        public decimal AmountAverageCost;
        public decimal PerRent;
        public decimal AmountRent;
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
                if (AmountRent > 0)
                {
                    Col.Add(new EdlERP.enInvAmount()
                    {
                        AlternationIndex = 7,
                        Description = "Costo ",
                        Amount = AmountAverageCost,
                    });
                    Col.Add(new EdlERP.enInvAmount()
                    {
                        AlternationIndex = 7,
                        Description = "Rentabilidad " + (PerRent.ToString("N2", CultureInfo.InvariantCulture) + " %"),
                        Amount = AmountRent,
                    });
                }
                return Col;
            }
        }
        #endregion

        #region UpdEntry
        public decimal subtotal = 0;
        public override void UpdEntry()
        {
            if (Edl256.Helper.ConvertToBool(InEdition))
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
}