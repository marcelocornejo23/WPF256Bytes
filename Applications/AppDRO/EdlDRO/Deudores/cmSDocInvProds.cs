using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Deudores
{
    #region dgInvDesProd
    public class dgInvDesProd : Edl256.dgDocDetail
    {
        #region Fields
        private int _disid;
        private int _productid;
        private string _proddesc;
        private int _laboratoryid;
        private string _laboratoryname;
        private int _drugid;
        private string _drugname;
        private string _obs;
        private string _note;
        private string _batch;
        private string _expdate = "";
        private int _ivatasaid;
        private decimal _ivatasa;
        private string _ivatasaname;
        private int _ivatypeid;
        private int _quantity;
        #endregion

        public DateTime RemDate;
        public int RemPto;
        public int RemNum;

        #region Properties
        public string ProdDesc
        {
            get { return _proddesc; }
            set { _proddesc = value; RaisePropertyChanged("ProdDesc"); }
        }
        public int LaboratoryID
        {
            get { return _laboratoryid; }
            set { _laboratoryid = value; RaisePropertyChanged("LaboratoryID"); }
        }
        public string LaboratoryName
        {
            get { return _laboratoryname; }
            set { _laboratoryname = value; RaisePropertyChanged("LaboratoryName"); }
        }
        public int DrugID
        {
            get { return _drugid; }
            set { _drugid = value; RaisePropertyChanged("DrugID"); }
        }
        public string DrugName
        {
            get { return _drugname; }
            set { _drugname = value; RaisePropertyChanged("DrugName"); }
        }
        public string Batch
        {
            get { return _batch; }
            set { _batch = value; RaisePropertyChanged("Batch"); }
        }
        public string ExpDate
        {
            get { return _expdate; }
            set { _expdate = value; RaisePropertyChanged("ExpDate"); }
        }
        public string Obs
        {
            get { return _obs; }
            set { _obs = value; RaisePropertyChanged("Obs"); }
        }
        public string Note
        {
            get { return _note; }
            set { _note = value; RaisePropertyChanged("Note"); }
        }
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
        #endregion

        #region Precio
        private decimal _averagecost;
        private int _decprice = 2;
        private decimal _unitprice;
        private decimal _disc1;
        private decimal _disc2;
        private bool _discfinc;
        public decimal AverageCost
        {
            get { return _averagecost; }
            set
            {
                _averagecost = value; RaisePropertyChanged("AverageCost");
                RaisePropertyChanged("Rent");
                RaisePropertyChanged("PerRent");
            }
        }
        public bool DiscFinc
        {
            get { return _discfinc; }
            set { _discfinc = value; RaisePropertyChanged("DiscFinc"); }
        }
        public decimal UnitPrice
        {
            get { return _unitprice; }
            set
            {
                _unitprice = value;
                RaisePropertyChanged("UnitPrice");
                RaisePropertyChanged("Price");
                RaisePropertyChanged("Rent");
                RaisePropertyChanged("PerRent");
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
                RaisePropertyChanged("Rent");
                RaisePropertyChanged("PerRent");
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
                RaisePropertyChanged("Rent");
                RaisePropertyChanged("PerRent");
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
                RaisePropertyChanged("Rent");
                RaisePropertyChanged("PerRent");
            }
        }
        public decimal Price
        {
            get
            {
                return Edl256.Helper.GetDrogPriceByDiscs(UnitPrice, Disc1, Disc2, DecPrice);
            }
        }
        public decimal Rent
        {
            get
            {
                return Edl256.Helper.GetDrogPriceByDiscs(UnitPrice, Disc1, Disc2, DecPrice) - AverageCost;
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
                decimal RetVal = Math.Round(UnitPrice * Quantity, 2);
                return RetVal;
            }
        }
        public decimal TotalAverageCost
        {
            get
            {
                decimal RetVal = Math.Round(AverageCost * Quantity, 2);
                return RetVal;
            }
        }

        public decimal PerRent
        {
            get
            {
                decimal RetVal = 0;
                if (AverageCost > 0)
                {
                    RetVal= Math.Round(100 * Rent / AverageCost, 2);
                }
                return RetVal;
            }
        }
        public decimal TotalRent
        {
            get
            {
                decimal RetVal = Math.Round(Rent * Quantity, 2);
                return RetVal;
            }
        }
        #endregion

        #region Validation Unique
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
        public int ProductID
        {
            get { return _productid; }
            set
            {
                _productid = value;
                RaisePropertyChanged("ProductID");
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
                return DisID.ToString() + Item.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {

            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "ProdDesc":
                    if (string.IsNullOrEmpty(ProdDesc))
                        ErrorMsg = "DEBE INGRESARSE UN PRODUCTO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region cmDocInvProd
    public class cmDocInvProd : EdlERP.Deudores.cmDocInvoice
    {
        private string _remito;
        public string Remito
        {
            get { return _remito; }
            set { _remito = value; RaisePropertyChanged("Remito"); }
        }

        #region Detail
        new public Edl256.FullObservableCollection<dgInvDesProd> Detail = new Edl256.FullObservableCollection<dgInvDesProd>();
        public cmDocInvProd()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
        }

        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQuantity");
            RaisePropertyChanged("SumTotal");
            RaisePropertyChanged("SumTotalAverageCost");
            RaisePropertyChanged("SumTotalRent");
            RaisePropertyChanged("SumTotalPerRent");
        }
        #endregion

        #region SubTotales
        public decimal SumTotalAverageCost
        {
            get { return Detail.Where(x => !String.IsNullOrWhiteSpace(x.ProdDesc)).Select(x => x.TotalAverageCost).Sum(); }
        }
        public decimal SumTotalRent
        {
            get { return Detail.Where(x => !String.IsNullOrWhiteSpace(x.ProdDesc)).Select(x => x.TotalRent).Sum(); }
        }
        public int SumQuantity
        {
            get { return Detail.Where(x => !String.IsNullOrWhiteSpace(x.ProdDesc)).Select(x => x.Quantity).Sum(); }
        }
        public decimal SumTotalPerRent
        {
            get
            {
                decimal RetVal = 0;
                AmountAverageCost = Detail.Where(x => !String.IsNullOrWhiteSpace(x.ProdDesc)).Select(x => Math.Round(x.AverageCost * x.Quantity, 2)).Sum();
                AmountRent = Detail.Where(x => !String.IsNullOrWhiteSpace(x.ProdDesc)).Select(x => Math.Round(x.Rent * x.Quantity, 2)).Sum();
                RetVal = 0;
                if (AmountAverageCost > 0)
                {
                    RetVal = Math.Round(100 * AmountRent / AmountAverageCost, 2);
                }
                return RetVal;
            }
        }
        public decimal SumTotal
        {
            get
            {
                subtotal = Detail.Where(x => !String.IsNullOrWhiteSpace(x.ProdDesc)).Select(x => x.Total).Sum();
                AmountGrav = Detail.Where(x => x.IvaTasa > 0).Select(x => x.Total - Math.Round(x.Total * x.Disc1 / 100, 2) -
                          Math.Round((x.Total - Math.Round(x.Total * x.Disc1 / 100, 2)) * x.Disc2 / 100, 2)).Sum();
                if (AmountGrav > 0)
                    IvaTasas = Detail.Where(x => x.IvaTasa > 0).GroupBy(g => g.IvaTasa).Count();
                else IvaTasas = 0;
                AmountNGra = Detail.Where(x => x.IvaTasa == 0 & x.IvaTasaID != 0).Select(x => x.Total - Math.Round(x.Total * x.Disc1 / 100, 2) -
                            Math.Round((x.Total - Math.Round(x.Total * x.Disc1 / 100, 2)) * x.Disc2 / 100, 2)).Sum();
                if (Edl256.Helper.ConvertToBool(InEdition))
                {
                    List<EdlERP.enTaxBook> oTaxes = new List<EdlERP.enTaxBook>();
                    if (Taxes != null)
                    {
                        List<EdlERP.enTaxBook> TaxIva = Detail.Where(x => !String.IsNullOrWhiteSpace(x.ProdDesc) & x.IvaTasa != 0).GroupBy(g => g.IvaTasa).
                        Select(y => new EdlERP.enTaxBook
                        {
                            TaxID = IvaTaxID,
                            Tasa = y.First().IvaTasa,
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
                    Amount = subtotal + AmountIva + AmountPIva + AmountPIBr + AmountPMun + AmountIInt + AmountOTri;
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
                ZumTotal = Detail.Where(x => !String.IsNullOrWhiteSpace(x.ProdDesc)).Select(x => x.Total).Sum();
                AmountAverageCost = Detail.Where(x => !String.IsNullOrWhiteSpace(x.ProdDesc)).Select(x => Math.Round(x.AverageCost * x.Quantity, 2)).Sum();
                AmountRent = Detail.Where(x => !String.IsNullOrWhiteSpace(x.ProdDesc)).Select(x => Math.Round(x.Rent * x.Quantity, 2)).Sum();
                PerRent = 0;
                if (AmountAverageCost > 0)
                {
                    PerRent = Math.Round(100 * AmountRent / AmountAverageCost, 2);
                }
                if (DiscFinc == 0)
                {
                    AmountDisc1 = Detail.Select(x => Math.Round(x.Total * x.Disc1 / 100, 2)).Sum();
                    AmountDisc2 = Detail.Select(x => (x.Total - Math.Round(x.Total * x.Disc1 / 100, 2)) * x.Disc2 / 100).Sum();
                }
                else
                {
                    AmountDisc1 = 0;
                    AmountDisc2 = 0;
                }
                SubTotal = ZumTotal - AmountDisc1 - AmountDisc2;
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

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            Detail.RemoveAt(currIndex);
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
