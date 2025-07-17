using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Compras
{
    #region cmReceivingRev
    public class cmReceivingRev : cmReceiving
    {
        private int _ingid;

        public int IngID
        {
            get { return _ingid; }
            set { _ingid = value; RaisePropertyChanged("IngID"); }
        }
    }
    #endregion

    #region dgReceivingRevDetail
    public class dgReceivingRevDetail : EdlDRO.Compras.dgReceivingDetail
    {
        #region Fields
        private int _qtyann;
        private int _qtydev;
        private int _qtydes;
        private int _qtysto;
        private bool _finalized;
        #endregion

        #region Properties
        public bool Finalized
        {
            get { return _finalized; }
            set { _finalized = value; }
        }
        public int QtyAnn
        {
            get { return _qtyann; }
            set
            {
                _qtyann = value;
                RaisePropertyChanged("QtyAnn");
                RaisePropertyChanged("QtyDis");
                RaisePropertyChanged("Flag");
            }
        }
        public int QtyDev
        {
            get { return _qtydev; }
            set
            {
                _qtydev = value;
                RaisePropertyChanged("QtyDev");
                RaisePropertyChanged("QtyDis");
                RaisePropertyChanged("Flag");
            }
        }

        public int QtyDes
        {
            get { return _qtydes; }
            set
            {
                _qtydes = value;
                RaisePropertyChanged("QtyDes");
                RaisePropertyChanged("QtyDis");
                RaisePropertyChanged("Flag");
            }
        }

        public int QtySto
        {
            get { return _qtysto; }
            set
            {
                _qtysto = value;
                RaisePropertyChanged("QtySto");
                RaisePropertyChanged("QtyDis");
                RaisePropertyChanged("Flag");
            }
        }
        new public int QtyDis
        {
            get { return QtyIng - QtyRet - SntPen - SntErr > 0 ? QtyIng - QtyRet - SntPen - SntErr : 0; }
        }

        new public string Flag
        {
            get
            {
                string retval = "";
                if (DocID > 0 & ProductID != 0 & QtyRem > QtyIng)
                {
                    if (QtyIng > 0) retval = "yellow"; else retval = "red";
                }
                return retval;
            }
        }
        #endregion

        #region Serie
        private int _serialid;
        private string _tracecode;
        private string _labelcode;
        public int SerialID
        {
            get { return _serialid; }
            set
            {
                _serialid = value;
                RaisePropertyChanged("SerialID");
                RaisePropertyChanged("Label");
                RaisePropertyChanged("LabelGS1");
                RaisePropertyChanged("TraceGS1");
                RaisePropertyChanged("FlagLabel");
                RaisePropertyChanged("UniqueID");
            }
        }

        public string TraceCode
        {
            get { return _tracecode; }
            set
            {
                _tracecode = value;
                RaisePropertyChanged("TraceCode");
                RaisePropertyChanged("TraceGS1");
            }
        }
        public string LabelCode
        {
            get { return _labelcode; }
            set
            {
                _labelcode = value;
                RaisePropertyChanged("LabelCode");
                RaisePropertyChanged("Label");
            }
        }

        public string Label
        {
            get
            {
                string RetVal = "";
                if (SerialID != 0)
                    RetVal = _labelcode;
                else
                    RetVal = BarCode;
                return RetVal;
            }
        }

        public string TraceGS1
        {
            get
            {
                string RetVal = "";
                if (SerialID != 0)
                    RetVal = Edl256.Helper.GS1Code(_tracecode);
                else
                    RetVal = BarCode;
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
                case "QtyAnn":
                    if (QtyAnn < 0)
                        ErrorMsg = "LA CANTIDAD NO PUEDE SER MENOR CERO";
                    else
                    {
                        if (QtyAnn > 0 && QtyAnn > QtyRem - QtyIng)
                            ErrorMsg = "LA CANTIDAD NO DEBE SUPERAR A LA DEL REMITO SIN INGRESAR";
                    }
                    break;
                case "QtyDev":
                    if (QtyDev < 0)
                        ErrorMsg = "LA CANTIDAD NO PUEDE SER MENOR CERO";
                    else
                    {
                        if (QtyDev > 0 && QtyDev > QtyRet - QtyDes - QtySto)
                            ErrorMsg = "LA CANTIDAD NO DEBE SUPERAR LA CANTIDAD RETENIDA";
                    }
                    break;
                case "QtyDes":
                    if (QtyDes < 0)
                        ErrorMsg = "LA CANTIDAD NO PUEDE SER MENOR CERO";
                    else
                    {
                        if (QtyDes > 0 && QtyDes > QtyRet - QtyDev - QtySto)
                            ErrorMsg = "LA CANTIDAD NO DEBE SUPERAR LA CANTIDAD RETENIDA";
                    }
                    break;
                case "QtySto":
                    if (QtySto < 0)
                        ErrorMsg = "LA CANTIDAD NO PUEDE SER MENOR CERO";
                    else
                    {
                        if (QtySto > 0 && QtySto > QtyRet - QtyDev - QtyDes)
                            ErrorMsg = "LA CANTIDAD NO DEBE SUPERAR LA CANTIDAD RETENIDA";
                    }
                    break;
            }
            return ErrorMsg;
        }

        public override StringBuilder CompareColumns(StringBuilder error)
        {
            if (ProductID == 0 & String.IsNullOrEmpty(Batch))
            {
                error.Append((error.Length != 0 ? Environment.NewLine : "") +
                    "DEBE INGRESAR PRODUCTO Y LOTE");
            }
            return error;
        }
        #endregion

        #region Validation Unique

        public override string UniqueID
        {
            get
            {
                return ProductID.ToString() + "*" + (String.IsNullOrEmpty(Batch) ? "" : Batch);
            }
        }
        #endregion
    }
    #endregion

    #region cmDocReceivingRev
    public class cmDocReceivingRev : cmReceivingRev
    {
        public cmDocReceivingRev()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
        }

        #region Detail
        public Edl256.FullObservableCollection<dgReceivingRevDetail> Detail = new Edl256.FullObservableCollection<dgReceivingRevDetail>();
        public Edl256.FullObservableCollection<dgReceivingRevDetail> PGroup = new Edl256.FullObservableCollection<dgReceivingRevDetail>();
        public Edl256.FullObservableCollection<dgReceivingRevDetail> Series = new Edl256.FullObservableCollection<dgReceivingRevDetail>();
        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            TotalList();
        }

        private void TotalList()
        {
            RaisePropertyChanged("SumQtyRem");
            RaisePropertyChanged("SumQtyIng");
            RaisePropertyChanged("SumQtyRet");
            RaisePropertyChanged("SumSntApp");
            RaisePropertyChanged("SumSntPen");
            RaisePropertyChanged("SumSntErr");
            RaisePropertyChanged("SumQtyDis");
            RaisePropertyChanged("SumQtyAnn");
            RaisePropertyChanged("SumQtyDev");
            RaisePropertyChanged("SumQtyDes");
            RaisePropertyChanged("SumQtySto");
        }
        public int SumQtyRem
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtyRem).Sum(); }
        }
        public int SumQtyIng
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtyIng).Sum(); }
        }
        public int SumQtyRet
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtyRet).Sum(); }
        }
        public int SumSntApp
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.SntApp).Sum(); }
        }
        public int SumSntPen
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.SntPen).Sum(); }
        }
        public int SumSntErr
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.SntErr).Sum(); }
        }
        public int SumQtyDis
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtyDis).Sum(); }
        }
        public int SumQtyAnn
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtyAnn).Sum(); }
        }
        public int SumQtyDev
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtyDev).Sum(); }
        }
        public int SumQtyDes
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtyDes).Sum(); }
        }
        public int SumQtySto
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtySto).Sum(); }
        }
        #endregion

        #region SetPGroup
        public void SetPGroup()
        {
            List<dgReceivingRevDetail> oCollection = new List<dgReceivingRevDetail>();
            oCollection.AddRange(Detail.GroupBy(x => new { x.ProductID, x.ProductName, x.Detail, x.BatchID, x.Batch, x.VtoDate, x.NotExpand })
                    .Select(y => new dgReceivingRevDetail
                    {
                        DocID = y.First().DocID,
                        Item = y.First().Item,
                        ProductID = y.First().ProductID,
                        ProductName = y.First().ProductName,
                        Detail = y.First().Detail,
                        BatchID = y.First().BatchID,
                        Batch = y.First().Batch,
                        VtoDate = y.First().VtoDate,
                        NotExpand = y.First().NotExpand,
                        QtyRem = y.Sum(z => z.QtyRem),
                        QtyIng = y.Sum(z => z.QtyIng),
                        QtyRet = y.Sum(z => z.QtyRet),
                        SntPen = y.Sum(z => z.SntPen),
                        SntApp = y.Sum(z => z.SntApp),
                        SntErr = y.Sum(z => z.SntErr),
                        QtyAnn = y.Sum(z => z.QtyIng),
                        QtyDev = y.Sum(z => z.QtyDev),
                        QtyDes = y.Sum(z => z.QtyDes),
                    }));
            foreach (dgReceivingRevDetail item in oCollection)
            {
                PGroup.Add(new dgReceivingRevDetail()
                {
                    DocID = item.DocID,
                    Item = item.Item,
                    ProductID = item.ProductID,
                    ProductName = item.ProductName,
                    Detail = item.Detail,
                    BatchID = item.BatchID,
                    Batch = item.Batch,
                    VtoDate = item.VtoDate,
                    NotExpand = item.NotExpand,
                    QtyRem = item.QtyRem,
                    QtyIng = item.QtyIng,
                    QtyRet = item.QtyRet,
                    SntPen = item.QtyIng,
                    SntApp = item.SntApp,
                    SntErr = item.SntErr,
                    QtyAnn = item.QtyAnn,
                    QtyDev = item.QtyDev,
                    QtyDes = item.QtyDes
                });
            }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Detail != null) Detail.Clear();
            if (PGroup != null) PGroup.Clear();
        }
        #endregion

        #region ItemsList
        public override void ItemsList()
        {
            if (Edl256.Helper.ConvertToBool(InEdition))
            {
                TotalList();
            }
        }
        #endregion
    }
    #endregion
}
