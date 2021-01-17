using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Ventas
{
    #region cmBudGet
    public class cmBudGet : EdlDRO.Ventas.cmDocSal
    {
        public override void Init()
        {
            DocTyp = "PR";
        }
        #region Fields
        private int _custinvid;
        private int _custpayid;
        private int _agentid;
        private int _priority;
        private string _purchaseorder;
        private int _templateid;
        private int _decprice;
        private int _fixprice;
        #endregion

        #region Properties
        public int CustInvID
        {
            get { return _custinvid; }
            set { _custinvid = value; RaisePropertyChanged("CustInvID"); }
        }
        public int CustPayID
        {
            get { return _custpayid; }
            set { _custpayid = value; RaisePropertyChanged("CustPayID"); }
        }
        public int AgentID
        {
            get { return _agentid; }
            set { _agentid = value; RaisePropertyChanged("AgentID"); }
        }
        public int Priority
        {
            get { return _priority; }
            set { _priority = value; RaisePropertyChanged("Priority"); }
        }
        public string PurchaseOrder
        {
            get { return _purchaseorder; }
            set { _purchaseorder = value; RaisePropertyChanged("PurchaseOrder"); }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public int TemplateID
        {
            get { return _templateid; }
            set { _templateid = value; RaisePropertyChanged("TemplateID"); }
        }
        [Edl256.Help(HelpText = "NotQuery")]
        public int DecPrice
        {
            get { return _decprice; }
            set { _decprice = value; RaisePropertyChanged("DecPrice"); }
        }
        [Edl256.Help(HelpText = "NotQuery")]
        public int FixPrice
        {
            get { return _fixprice; }
            set { _fixprice = value; RaisePropertyChanged("FixPrice"); }
        }
        #endregion

        #region Varios
        public string FacTypeName;
        public string CusAddress;
        public string CusPostalCode;
        public string CusCuit;
        public string CusIvaName;
        #endregion
    }
    #endregion

    #region dgBudGetDetail
    public class dgBudGetDetail : EdlDRO.dgProdInfDetail
    {
        private int _quantity;
        private bool _fixprice;

        #region Properties
        public int Quantity
        {
            get { return _quantity; }
            set
            {
                _quantity = value;
                RaisePropertyChanged("Quantity");
                RaisePropertyChanged("TotQty");
            }
        }
        public bool FixPrice
        {
            get { return _fixprice; }
            set { _fixprice = value; RaisePropertyChanged("FixPrice"); }
        }
        public override void UpdTotPrice()
        {
            RaisePropertyChanged("TotPre");
        }
        public decimal TotPre
        {
            get
            {
                decimal RetVal = Math.Round(Price * Quantity, DecPrice);
                return RetVal;
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "Quantity":
                    if (ProductID > 0 & Quantity <= 0)
                        ErrorMsg = "DEBE INGRESAR LA CANTIDAD";
                    break;
            }
            return ErrorMsg;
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
    }

    #endregion

    #region cmDocBudGet
    public class cmDocBudGet : cmBudGet
    {
        #region Detail
        public Edl256.FullObservableCollection<dgBudGetDetail> Detail = new Edl256.FullObservableCollection<dgBudGetDetail>();
        public cmDocBudGet()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
        }
        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQtyPre");
            RaisePropertyChanged("SumTotPre");
            if (!IsGenByCode)
            {
                GetTotal();
            }
        }
        #endregion

        #region SubTotales
        public int SumQtyPre
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.Quantity).Sum(); }
        }
        public decimal SumTotPre
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.TotPre).Sum(); }
        }

        private decimal subtotal = 0;
        private void GetTotal()
        {
            decimal RetVal = 0;
            subtotal = Detail.Where(x => x.ProductID != 0).Select(x => x.TotPre - Math.Round(x.TotPre * DiscountG / 100, 2)).Sum();
            AmountGrav = Detail.Where(x => x.IvaTasa > 0).Select(x => x.TotPre - Math.Round(x.TotPre * DiscountG / 100, 2)).Sum();
            if (AmountGrav > 0)
                IvaTasas = Detail.Where(x => x.IvaTasa > 0).GroupBy(g => g.IvaTasa).Count();
            else IvaTasas = 0;
            AmountNGra = Detail.Where(x => x.IvaTasa == 0 & x.IvaTasaID != 0).Select(x => x.TotPre - Math.Round(x.TotPre * DiscountG / 100, 2)).Sum();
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
                        AmountGrav = y.Sum(z => z.TotPre - Math.Round(z.TotPre * DiscountG / 100, 2)),
                        AmountTax = y.Sum(z => Math.Round((z.TotPre - Math.Round(z.TotPre * DiscountG / 100, 2)) * z.IvaTasa / 100, 2))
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
                    List<EdlERP.enTaxBook> CalIva = Detail.Where(x => x.ProductID != 0 & x.IvaTasa != 0).GroupBy(g => g.IvaTasa).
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
            ZumTotal = Detail.Where(x => x.ProductID != 0).Select(x => x.TotPre).Sum();
            AmountDiscG = Math.Round(ZumTotal * DiscountG / 100, 2);
            SubTotal = ZumTotal - Math.Round(ZumTotal * DiscountG / 100, 2);
            RetVal = ZumTotal;
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Detail != null) Detail.Clear();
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
    }
    #endregion
}
