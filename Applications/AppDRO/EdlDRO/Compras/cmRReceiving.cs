using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Compras
{
    #region drReceivingDetail
    public class drReceivingDetail : EdlDRO.dgProdSerDetail
    {
        #region Fields
        private int _qtyrem;
        private int _qtying;
        private int _qtyret;
        private int _sntpen;
        private int _sntapp;
        private int _snterr;
        private bool _controlled;
        private string _conuser;
        private DateTime _condate;
        private bool _incidence;
        private int _qtyann;
        private int _qtydev;
        private int _qtydes;
        private int _qtysto;
        #endregion

        #region Properties
        public bool Incidence
        {
            get { return _incidence; }
            set { _incidence = value; RaisePropertyChanged("Incidence"); }
        }
        public bool Controlled
        {
            get { return _controlled; }
            set { _controlled = value; RaisePropertyChanged("Controlled"); }
        }
        public string ConUser
        {
            get { return _conuser; }
            set { _conuser = value; RaisePropertyChanged("ConUser"); }
        }
        public DateTime ConDate
        {
            get { return _condate; }
            set { _condate = value; RaisePropertyChanged("ConDate"); }
        }
        public int QtyRem
        {
            get { return _qtyrem; }
            set
            {
                _qtyrem = value;
                RaisePropertyChanged("QtyRem");
                RaisePropertyChanged("Flag");
            }
        }
        public int QtyIng
        {
            get { return _qtying; }
            set
            {
                _qtying = value;
                RaisePropertyChanged("QtyIng");
                RaisePropertyChanged("QtyDis");
                RaisePropertyChanged("Flag");
            }
        }
        public int QtyRet
        {
            get { return _qtyret; }
            set
            {
                _qtyret = value;
                RaisePropertyChanged("QtyRet");
                RaisePropertyChanged("Flag");
            }
        }
        public int SntPen
        {
            get { return _sntpen; }
            set
            {
                _sntpen = value;
                RaisePropertyChanged("SntPen");
                RaisePropertyChanged("QtyDis");
                RaisePropertyChanged("Flag");
            }
        }
        public int SntApp
        {
            get { return _sntapp; }
            set
            {
                _sntapp = value;
                RaisePropertyChanged("SntApp");
                RaisePropertyChanged("Flag");
            }
        }
        public int SntErr
        {
            get { return _snterr; }
            set
            {
                _snterr = value;
                RaisePropertyChanged("SntErr");
                RaisePropertyChanged("QtyDis");
                RaisePropertyChanged("Flag");
            }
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
        public int QtyDis
        {
            get { return QtyIng - QtyRet - SntPen - SntErr > 0 ? QtyIng - QtyRet - SntPen - SntErr : 0; }
        }

        public string Flag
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
                        if (QtyAnn > QtyRem-QtyIng)
                            ErrorMsg = "LA CANTIDAD NO DEBE SUPERAR A LA DEL REMITO SIN INGRESAR";
                    }
                    break;
                case "QtyDev":
                    if (QtyDev < 0)
                        ErrorMsg = "LA CANTIDAD NO PUEDE SER MENOR CERO";
                    else
                    {
                        if (QtyDev > QtyRet - QtyDes -QtySto)
                            ErrorMsg = "LA CANTIDAD NO DEBE SUPERAR LA CANTIDAD RETENIDA";
                    }
                    break;
                case "QtyDes":
                    if (QtyDes < 0)
                        ErrorMsg = "LA CANTIDAD NO PUEDE SER MENOR CERO";
                    else
                    {
                        if (QtyDes > QtyRet - QtyDev - QtySto)
                            ErrorMsg = "LA CANTIDAD NO DEBE SUPERAR LA CANTIDAD RETENIDA";
                    }
                    break;
                case "QtySto":
                    if (QtySto < 0)
                        ErrorMsg = "LA CANTIDAD NO PUEDE SER MENOR CERO";
                    else
                    {
                        if (QtySto > QtyRet - QtyDev - QtyDes)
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

    #region cmDorReceiving
    public class cmDorReceiving : cmReceiving
    {
        public cmDorReceiving()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
        }

        #region Detail
        public Edl256.FullObservableCollection<drReceivingDetail> Detail = new Edl256.FullObservableCollection<drReceivingDetail>();
        public Edl256.FullObservableCollection<drReceivingDetail> PGroup = new Edl256.FullObservableCollection<drReceivingDetail>();
        public Edl256.FullObservableCollection<drReceivingDetail> Series = new Edl256.FullObservableCollection<drReceivingDetail>();
        public Edl256.FullObservableCollection<dgIncomeControl> IncomesControl = new Edl256.FullObservableCollection<dgIncomeControl>();
        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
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
            List<drReceivingDetail> oCollection = new List<drReceivingDetail>();
            oCollection.AddRange(Detail.GroupBy(x => new { x.ProductID, x.ProductName, x.Detail, x.BatchID, x.Batch, x.VtoDate, x.NotExpand })
                    .Select(y => new drReceivingDetail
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
            foreach (drReceivingDetail item in oCollection)
            {
                PGroup.Add(new drReceivingDetail()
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
            if (IncomesControl != null) IncomesControl.Clear();
        }
        #endregion
    }
    #endregion
}
