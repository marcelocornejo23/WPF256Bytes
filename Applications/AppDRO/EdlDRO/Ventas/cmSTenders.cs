using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Ventas
{
    #region cmTender
    public class cmTender : EdlDRO.Ventas.cmDocSal
    {
        public override void Init()
        {
            DocTyp = "LI";
        }

        #region Fields
        private DateTime _docdate;
        private int _priority;
        private int _tendertypeid;
        private string _tendernum;
        private DateTime _tendate;
        private DateTime _opedate;
        private string _opehour;
        private int _daysbid;
        private int _daysdis;
        private string _expediente;
        private decimal _amountgar;
        private decimal _amountsel;
        private decimal _amountpli;
        private string _noteheader;
        private string _notefooter;
        private string _notedispatch;
        private string _noteinvoice;
        private bool _pricecost;
        #endregion

        #region Properties
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        public int Priority
        {
            get { return _priority; }
            set { _priority = value; RaisePropertyChanged("Priority"); }
        }
        public int TenderTypeID
        {
            get { return _tendertypeid; }
            set { _tendertypeid = value; RaisePropertyChanged("TenderTypeID"); }
        }
        public string TenderNum
        {
            get { return _tendernum; }
            set { _tendernum = value; RaisePropertyChanged("TenderNum"); }
        }
        public DateTime TenDate
        {
            get { return _tendate; }
            set { _tendate = value; RaisePropertyChanged("TenDate"); }
        }
        public DateTime OpeDate
        {
            get { return _opedate; }
            set { _opedate = value; RaisePropertyChanged("OpeDate"); }
        }
        public string OpeHour
        {
            get { return _opehour; }
            set { _opehour = value; RaisePropertyChanged("OpeHour"); }
        }
        public int DaysBid
        {
            get { return _daysbid; }
            set { _daysbid = value; RaisePropertyChanged("DaysBid"); }
        }
        public int DaysDis
        {
            get { return _daysdis; }
            set { _daysdis = value; RaisePropertyChanged("DaysDis"); }
        }
        public string Expediente
        {
            get { return _expediente; }
            set { _expediente = value; RaisePropertyChanged("Expediente"); }
        }
        public decimal AmountGar
        {
            get { return _amountgar; }
            set { _amountgar = value; RaisePropertyChanged("AmountGar"); }
        }
        public decimal AmountSel
        {
            get { return _amountsel; }
            set { _amountsel = value; RaisePropertyChanged("AmountSel"); }
        }
        public decimal AmountPli
        {
            get { return _amountpli; }
            set { _amountpli = value; RaisePropertyChanged("AmountPli"); }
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
        public string NoteDispatch
        {
            get { return _notedispatch; }
            set { _notedispatch = value; RaisePropertyChanged("NoteDispatch"); }
        }
        public string NoteInvoice
        {
            get { return _noteinvoice; }
            set { _noteinvoice = value; RaisePropertyChanged("NoteInvoice"); }
        }
        public bool PriceCost
        {
            get { return _pricecost; }
            set { _pricecost = value; RaisePropertyChanged("PriceCost"); }
        }
        #endregion

        #region Varios
        public string FacTypeName;
        public string Address;
        public string PostalCode;
        public string Cuit;
        public string IvaName;

        public bool DruPrice;
        public bool EnabledPUtil;
        public bool EnabledPBase;
        public bool EnabledDisc1;
        public bool EnabledDisc2;
        public bool EnabledPCost;
        public bool EnabledPrice;
        #endregion
    }
    #endregion

    #region dgTenderDetail
    public class dgTenderBase : EdlDRO.dgProdInfDetail
    {
        #region Fields
        private int _subitem;
        private int _qtyord;
        private int _qtyten;
        private bool _fixprice;
        #endregion

        #region Properties
        public bool FixPrice
        {
            get { return _fixprice; }
            set { _fixprice = value; RaisePropertyChanged("FixPrice"); }
        }
        public int SubItem
        {
            get { return _subitem; }
            set { _subitem = value; RaisePropertyChanged("SubItem"); }
        }
        public int QtyOrd
        {
            get { return _qtyord; }
            set
            {
                _qtyord = value;
                RaisePropertyChanged("QtyOrd");
                RaisePropertyChanged("Flag");
                RaisePropertyChanged("TotOrd");
            }
        }
        public int QtyTen
        {
            get { return _qtyten; }
            set
            {
                _qtyten = value;
                RaisePropertyChanged("QtyTen");
                RaisePropertyChanged("Flag");
                RaisePropertyChanged("TotTen");
            }
        }

        public override void UpdTotPrice()
        {
            RaisePropertyChanged("TotOrd");
            RaisePropertyChanged("TotTen");
        }
        public decimal TotOrd
        {
            get
            {
                decimal RetVal = Math.Round(Price * QtyOrd, DecPrice);
                return RetVal;
            }
        }
        public decimal TotTen
        {
            get
            {
                decimal RetVal = Math.Round(Price * QtyTen, DecPrice);
                return RetVal;
            }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (DocID > 0 & ProductID != 0 & QtyOrd != QtyTen)
                {
                    if (QtyTen > 0) retval = "yellow"; else retval = "red";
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
                //case "RowNum":
                //    if (RowNum == 0 & QtyOrd > 0)
                //        ErrorMsg = "DEBE INGRESAR EL NUMERO DE RENGLON";
                //    break;
                case "DrugID":
                    if (DrugID == 0 & QtyOrd > 0)
                        ErrorMsg = "DEBE SELECCIONAR LA DROGA";
                    break;
                case "MUnitID":
                    if (MUnitID == 0 & QtyOrd > 0)
                        ErrorMsg = "DEBE ESPECIFICAR LA UNIDAD DE MEDIDA";
                    break;
                case "DosageID":
                    if (DosageID == 0 & QtyOrd > 0)
                        ErrorMsg = "DEBE SELECCIONAR LA FORMA FARAMCEUTICA";
                    break;
                case "QtyOrd":
                    if (QtyOrd <= 0 & DrugID != 0)
                        ErrorMsg = "DEBE INGRESAR LA CANTIDAD PEDIDA";
                    break;
                    //case "QtyTen":
                    //    if (ProductID != 0 & QtyOrd > 0)
                    //    {
                    //        if (QtyTen == 0)
                    //            ErrorMsg = "DEBE INGRESAR LA CANTIDAD OFRECIDA";
                    //        else
                    //        {
                    //            if (!Edl256.Helper.IsDivisbleAndApproximate(QtyTen, QtyOrd, Units))
                    //            {
                    //                ErrorMsg = "LA CANTIDAD OFRECIDA DEBE SER MULTIPLO DE LAS UNIDADES DEL PRODUCTO"
                    //                    + Environment.NewLine + "EN CASO DE QUE LA CANTIDAD PEDIDA NO LO SEA"
                    //                    + Environment.NewLine + "SE PERMITIRA UNA CANTIDAD APROXIMADA";
                    //            }
                    //        }
                    //    }
                    //    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    public class dgTenderPliego: dgTenderBase
    {
        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return DrugID.ToString() + "*" + (string.IsNullOrEmpty(Power) ? "" : Power.ToString()) + "*" +
                    MUnitID.ToString() + "*" + DosageID.ToString();
            }
        }
        #endregion
    }
    public class dgTenderDetail : dgTenderBase
    {
        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return DrugID.ToString() + "*" + (string.IsNullOrEmpty(Power) ? "" : Power.ToString()) + "*" +
                    MUnitID.ToString() + "*" + DosageID.ToString() + "*" + ProductID.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region cmDocTender
    public class cmDocTender : cmTender
    {
        #region Detail
        public Edl256.FullObservableCollection<dgTenderPliego> Pliego = new Edl256.FullObservableCollection<dgTenderPliego>();
        public Edl256.FullObservableCollection<dgTenderDetail> Detail = new Edl256.FullObservableCollection<dgTenderDetail>();
        public cmDocTender()
        {
            Pliego.CollectionChanged += Pliego_CollectionChanged;
            Detail.CollectionChanged += Detail_CollectionChanged;
        }
        private void Pliego_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQtyPli");
        }
        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQtyOrd");
            RaisePropertyChanged("SumQtyTen");
            RaisePropertyChanged("SumTotOrd");
            RaisePropertyChanged("SumTotTen");
        }
        #endregion

        #region SubTotales
        public int SumQtyPli
        {
            get { return Pliego.Select(x => x.QtyOrd).Sum(); }
        }
        public int SumQtyOrd
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtyOrd).Sum(); }
        }
        public decimal SumTotOrd
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.TotOrd).Sum(); }
        }
        public int SumQtyTen
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtyTen).Sum(); }
        }
        public decimal SumTotTen
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.TotTen).Sum(); }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Pliego != null) Pliego.Clear();
            if (Detail != null) Detail.Clear();
        }
        #endregion

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            Type type = oRow.GetType();
            switch (type.Name)
            {
                case "dgTenderPliego":
                    Pliego.RemoveAt(currIndex);
                    break;
                case "dgTenderDetail":
                    Detail.RemoveAt(currIndex);
                    break;
            }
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
        //public override void ItemsList()
        //{
        //    if (Edl256.Helper.ConvertToBool(InEdition))
        //    {
        //        for (int i = 0; i < Detail.Count; i++)
        //        {
        //            Detail[i].Item = i + 1;
        //        }
        //    }
        //}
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
