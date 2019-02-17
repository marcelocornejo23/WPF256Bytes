using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Deudores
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
        public string IvaTasaName
        {
            get { return _ivatasaname; }
            set { _ivatasaname = value; RaisePropertyChanged("IvaTasaName"); }
        }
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
    public class cmDocInvDes : cmDocInvoice
    {
        #region Detail
        new public Edl256.FullObservableCollection<dgInvDesDetail> Detail = new Edl256.FullObservableCollection<dgInvDesDetail>();
        public cmDocInvDes()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
        }

        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQuantity");
            RaisePropertyChanged("SumTotal");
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
                }
                ZumTotal = Detail.Where(x => !String.IsNullOrWhiteSpace(x.Description)).Select(x => x.Total).Sum();
                AmountDisc1 = Math.Round(ZumTotal * Discount1 / 100, 2);
                AmountDisc2 = Math.Round((ZumTotal - Math.Round(ZumTotal * Discount1 / 100, 2)) * Discount2 / 100, 2);
                SubTotal = Math.Round(ZumTotal - Math.Round(ZumTotal * Discount1 / 100, 2) -
                    (ZumTotal - Math.Round(ZumTotal * Discount1 / 100, 2)) * Discount2 / 100, 2);
                return ZumTotal;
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
    }
    #endregion
}
