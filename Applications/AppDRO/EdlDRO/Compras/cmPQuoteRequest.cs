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
        public override void Init()
        {
            DocTyp = "PC";
        }

        #region Fields
        private int _supppayid;
        private int _templateid;
        private int _paytypeid;
        private string _paytypename;
        private int _paymethid;
        private string _paymethname;
        private string _cuit;
        private int _ivaid;
        private string _ivaname;
        private string _address;
        private string _postalcode;
        private string _provincename;
        private int _daysval;
        private int _daysdue;
        private int _daysdel;
        private decimal _discountg;
        private int _decprice;
        private int _priority;
        private decimal _amount;
        private string _noteheader;
        private string _notefooter;
        #endregion

        #region Properties
        public int DaysDue
        {
            get { return _daysdue; }
            set
            {
                _daysdue = value; RaisePropertyChanged("DaysDue");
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

        [Edl256.Help(HelpText = "NotQuery")]
        public int TemplateID
        {
            get { return _templateid; }
            set { _templateid = value; RaisePropertyChanged("TemplateID"); }
        }
        public int PayTypeID
        {
            get { return _paytypeid; }
            set { _paytypeid = value; RaisePropertyChanged("PayTypeID"); }
        }
        public string PayTypeName
        {
            get { return _paytypename; }
            set { _paytypename = value; RaisePropertyChanged("PayTypeName"); }
        }
        public int PayMethID
        {
            get { return _paymethid; }
            set { _paymethid = value; RaisePropertyChanged("PayMethID"); }
        }
        public string PayMethName
        {
            get { return _paymethname; }
            set { _paymethname = value; RaisePropertyChanged("PayMethName"); }
        }
        public string Cuit
        {
            get { return _cuit; }
            set { _cuit = value; RaisePropertyChanged("Cuit"); }
        }
        public int IvaID
        {
            get { return _ivaid; }
            set { _ivaid = value; RaisePropertyChanged("IvaID"); }
        }
        public string IvaName
        {
            get { return _ivaname; }
            set { _ivaname = value; RaisePropertyChanged("IvaName"); }
        }
        public string Address
        {
            get { return _address; }
            set { _address = value; RaisePropertyChanged("Address"); }
        }
        public string PostalCode
        {
            get { return _postalcode; }
            set { _postalcode = value; RaisePropertyChanged("PostalCode"); }
        }
        public string ProvinceName
        {
            get { return _provincename; }
            set { _provincename = value; RaisePropertyChanged("ProvinceName"); }
        }
        public int DaysVal
        {
            get { return _daysval; }
            set { _daysval = value; RaisePropertyChanged("DaysVal"); }
        }
        public int DaysDel
        {
            get { return _daysdel; }
            set { _daysdel = value; RaisePropertyChanged("DaysDel"); }
        }
        public int Priority
        {
            get { return _priority; }
            set { _priority = value; RaisePropertyChanged("Priority"); }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public decimal Amount
        {
            get { return _amount; }
            set
            {
                _amount = value;
                RaisePropertyChanged("Amount");
                RaisePropertyChanged("AmountBonif");
            }
        }
        public decimal DiscountG
        {
            get { return _discountg; }
            set
            {
                _discountg = value;
                RaisePropertyChanged("DiscountG");
                RaisePropertyChanged("AmountDiscG");
            }
        }
        public decimal AmountDiscG
        {
            get
            {
                return Math.Round(_amount * _discountg / 100, 2);
            }
        }
        public decimal AmountBonif
        {
            get
            {
                return _amount - Math.Round(_amount * _discountg / 100, 2);
            }
        }
        public string NoteHeader
        {
            get { return _noteheader; }
            set { _noteheader = value; RaisePropertyChanged("NoteHeader"); }
        }
        public string NoteFooter
        {
            get { return _notefooter; }
            set { _notefooter = value; RaisePropertyChanged("NoteFooter"); }
        }
        #endregion
    }
    #endregion

    #region dgQuoteRequestDetail
    public class dgQuoteRequestDetail : EdlDRO.dgProdPreDetail
    {
        private int _qtyord;
        private int _qtycot;
        private bool _canceled;

        #region Properties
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
                RaisePropertyChanged("IsNotRowReset");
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
                decimal RetVal = Math.Round(Price * QtyOrd, 2);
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
            if (QtyOrd <= 0)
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
                return ProductID.ToString() + ExpDate.ToString() +
                    UnitPrice.ToString() + Disc1.ToString() + Disc2.ToString();
            }
        }
        #endregion

        #region IsNotRowReset
        public override bool IsNotRowReset
        {
            get
            {
                IsLocked = (Canceled || (_qtyord > 0 & _qtyord == _qtycot)) ? true : false;
                string retval = "";
                if (_canceled)
                    retval = "EL PRODUCTO ESTA FINALIZADO, SE COTIZARON LAS UNIDADES PENDIENTES";
                else
                {
                    if (_qtyord > 0 & _qtyord == _qtycot)
                        retval = "EL PRODUCTO YA FUE COMPLETADO, SE COTIZARON LAS UNIDADES SOLICITADAS";
                }
                MsgLocked = retval;
                RaisePropertyChanged("MsgNotRowReset");
                return _qtycot > 0 ? true : false;
            }
        }
        public override string MsgNotRowReset
        {
            get
            {
                string retval = "";
                if (_canceled)
                    retval = "EL PRODUCTO ESTA FINALIZADO, SE CANCELARON LAS UNIDADES PENDIENTES";
                else
                {
                    if (_qtycot > 0)
                        retval = "EL PRODUCTO TIENE COTIZACIONES REGISTRADAS";
                }
                return retval;
            }
        }
        #endregion
    }

    #endregion

    #region cmDocQuoteRequest
    public class cmDocQuoteRequest : cmQuoteRequest
    {
        public Ventas.cmTender Tender = new Ventas.cmTender();
        public Ventas.cmBudGet BudGet = new Ventas.cmBudGet();

        #region Detail
        public Edl256.FullObservableCollection<dgQuoteRequestDetail> Detail = new Edl256.FullObservableCollection<dgQuoteRequestDetail>();
        public cmDocQuoteRequest()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
        }
        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            TotalList();
        }
        #endregion

        #region SubTotales
        private void TotalList()
        {
            RaisePropertyChanged("SumQtyOrd");
            RaisePropertyChanged("SumQtyFal");
            RaisePropertyChanged("SumTotOrd");
        }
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
                if (DiscountG > 0)
                {
                    Col.Add(new EdlERP.enInvAmount()
                    {
                        AlternationIndex = 7,
                        Description = "Dto. General " + DiscountG.ToString("N2", CultureInfo.InvariantCulture) + " %",
                        Amount = AmountDiscG,
                    });
                    Col.Add(new EdlERP.enInvAmount()
                    {
                        AlternationIndex = 8,
                        Description = "TOTAL BONIFICADO ",
                        Amount = AmountBonif,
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
            Tender = new Ventas.cmTender();
            BudGet = new Ventas.cmBudGet();
        }
        #endregion

        #region DuplicateList
        public override void DuplicateList()
        {
            Detail.ToList().ForEach(x =>
            {
                x.QtyCot = 0;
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
            if (SumQtyCot > 0)
                RetVal += "Existen Unidades Cotizadas";
            return RetVal;
        }
        #endregion
    }
    #endregion
}
