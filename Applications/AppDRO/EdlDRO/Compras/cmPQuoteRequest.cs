using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Compras
{
    #region enQuoteRequest
    public class enQuoteRequest: Edl256.enDocs
    {
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string ProvCode { get; set; }
        public string CityName { get; set; }
        public string LaboratoryName { get; set; }
    }
    #endregion

    #region cmQuoteRequest
    public class cmQuoteRequest : EdlDRO.Compras.cmDocPur
    {
        public int EventTypeID = 0;
        public string Doc = "PC";
        private DateTime _docdate;
        private int _supppayid;
        private int _paytypeid;
        private int _paymethid;
        private int _daysval;
        private int _daysexp;
        private decimal _discount1;
        private decimal _discount2;
        private decimal _discfinc;
        private int _decprice;
        private int _priority;
        private decimal _amount;
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        public int DaysExp
        {
            get { return _daysexp; }
            set
            {
                _daysexp = value; RaisePropertyChanged("DaysExp");
            }
        }
        public int DecPrice
        {
            get { return _decprice; }
            set { _decprice = value; RaisePropertyChanged("DecPrice"); }
        }
        public int SuppPayID
        {
            get { return _supppayid; }
            set { _supppayid = value; RaisePropertyChanged("SuppPayID"); }
        }

        public int PayTypeID
        {
            get { return _paytypeid; }
            set { _paytypeid = value; RaisePropertyChanged("PayTypeID"); }
        }
        public int PayMethID
        {
            get { return _paymethid; }
            set { _paymethid = value; RaisePropertyChanged("PayMethID"); }
        }
        public int DaysVal
        {
            get { return _daysval; }
            set { _daysval = value; RaisePropertyChanged("DaysVal"); }
        }
        public int Priority
        {
            get { return _priority; }
            set { _priority = value; RaisePropertyChanged("Priority"); }
        }
        public decimal Amount
        {
            get { return _amount; }
            set
            {
                _amount = value;
                RaisePropertyChanged("Amount");
                RaisePropertyChanged("AmountFinc");
            }
        }
        public decimal Discount1
        {
            get { return _discount1; }
            set
            { _discount1 = value; RaisePropertyChanged("Discount1"); }
        }

        public decimal Discount2
        {
            get { return _discount2; }
            set
            { _discount2 = value; RaisePropertyChanged("Discount2"); }
        }
        public decimal DiscFinc
        {
            get { return _discfinc; }
            set
            {
                _discfinc = value;
                RaisePropertyChanged("DiscFinc");
                RaisePropertyChanged("AmountFinc");
            }
        }
        public decimal AmountDiscf
        {
            get
            {
                return Math.Round(_amount * _discfinc / 100, 2);
            }
        }
        public decimal AmountFinc
        {
            get
            {
                return _amount - Math.Round(_amount * _discfinc / 100, 2);
            }
        }
    }
    #endregion

    #region dgQuoteRequestDetail
    public class dgQuoteRequestDetail : EdlDRO.dgProdInfDetail
    {
        private int _qtyord;
        private int _qtycot;
        private bool _nocost;
        private bool _canceled;

        #region Properties
        public bool NoCost
        {
            get { return _nocost; }
            set { _nocost = value; RaisePropertyChanged("NoCost"); }
        }
        public bool Canceled
        {
            get { return _canceled; }
            set { _canceled = value; RaisePropertyChanged("Canceled"); }
        }

        public int QtyOrd
        {
            get { return _qtyord; }
            set
            {
                _qtyord = value;
                RaisePropertyChanged("QtyOrd");
                RaisePropertyChanged("TotOrd");
                RaisePropertyChanged("QtyFal");
                RaisePropertyChanged("Flag");
            }
        }
        public int QtyCot
        {
            get { return _qtycot; }
            set
            {
                _qtycot = value;
                RaisePropertyChanged("QtyCot");
                RaisePropertyChanged("QtyFal");
                RaisePropertyChanged("Flag");
            }
        }
        public override void UpdTotPrice()
        {
            RaisePropertyChanged("TotOrd");
        }
        public decimal TotOrd
        {
            get
            {
                decimal RetVal = Math.Round(UnitPrice * QtyOrd, 2);
                return RetVal;
            }
        }
        public int QtyFal
        {
            get
            {
                int RetVal = QtyOrd - QtyCot;
                return RetVal;
            }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (DocID > 0 & ProductID != 0 & QtyOrd > QtyCot)
                {
                    if (QtyCot > 0) retval = "yellow"; else retval = "red";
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
            }
            return ErrorMsg;
        }
        public override StringBuilder CompareColumns(StringBuilder error)
        {
            if (QtyOrd <= 0 & !NoCost)
            {
                error.Append((error.Length != 0 ? Environment.NewLine : "") +
                    "DEBE INGRESAR LAS UNIDADES A COTIZAR");
            }
            return error;
        }
        #endregion

        #region Validation Unique

        public override string UniqueID
        {
            get
            {
                return ProductID.ToString() + NoCost.ToString();
            }
        }
        #endregion
    }

    #endregion

    #region cmDocQuoteRequest
    public class cmDocQuoteRequest : cmQuoteRequest
    {
        #region Detail
        public Edl256.FullObservableCollection<dgQuoteRequestDetail> Detail = new Edl256.FullObservableCollection<dgQuoteRequestDetail>();
        public cmDocQuoteRequest()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
        }
        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQtyOrd");
            RaisePropertyChanged("SumQtyFal");
            RaisePropertyChanged("SumTotOrd");
        }
        #endregion

        #region SubTotales
        public int SumQtyOrd
        {
            get { return Detail.Where(x => x.ProductID!=0).Select(x => x.QtyOrd).Sum(); }
        }
        public decimal SumTotOrd
        {
            get
            {
                Amount = Detail.Where(x => x.ProductID!=0).Select(x => x.TotOrd).Sum();
                return Amount;
            }
        }
        public int SumQtyCot
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtyCot).Sum(); }
        }
        public int SumQtyFal
        {
            get { return Detail.Where(x => x.ProductID!=0).Select(x => x.QtyOrd - x.QtyCot).Sum(); }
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
