using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region enDesOrders
    public class enDesOrders : Edl256.enDocs
    {
        public int StockID { get; set; }
        public string StockName { get; set; }
    }
    #endregion

    #region cmDesOrders
    public class cmDesOrders : EdlDRO.cmDocsStock
    {
        public override void Init()
        {
            DocTyp = "OT";
        }
        private int _eventtypeid;
        private int _warehid;
        private int _doccauseid;
        private DateTime _docdate;
        public int EventTypeID
        {
            get { return _eventtypeid; }
            set { _eventtypeid = value; RaisePropertyChanged("EventTypeID"); }
        }
        public int WarehID
        {
            get { return _warehid; }
            set { _warehid = value; RaisePropertyChanged("WarehID"); }
        }
        public int DocCauseID
        {
            get { return _doccauseid; }
            set { _doccauseid = value; RaisePropertyChanged("DocCauseID"); }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
    }
    #endregion

    #region dgDesOrdersDetail
    public class dgDesOrdersDetail : EdlDRO.dgProdSerDetail
    {
        private int _qtyret;
        private int _qtydes;

        #region Properties
        public int QtyRet
        {
            get { return _qtyret; }
            set
            {
                _qtyret = value;
                RaisePropertyChanged("QtyNeg");
                RaisePropertyChanged("QtyFal");
            }
        }
        public int QtyDes
        {
            get { return _qtydes; }
            set
            {
                _qtydes = value;
                RaisePropertyChanged("QtyDes");
                RaisePropertyChanged("QtyFal");
                RaisePropertyChanged("IsNotRowReset");
            }
        }
        public int QtyFal
        {
            get
            {
                int RetVal = _qtyret - _qtydes;
                return RetVal;
            }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (DocID > 0 & ProductID != 0 & _qtyret > _qtydes)
                {
                    if (_qtydes > 0) retval = "yellow"; else retval = "red";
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
                    if (ProductID == 0 & Validate)
                        ErrorMsg = "DEBE SELECCIONAR EL PRODUCTO";
                    break;
                case "BatchID":
                    if (BatchID == 0 & (ProductID != 0 || QtyRet != 0))
                        ErrorMsg = "DEBE ESPECIFICAR EL LOTE";
                    break;
                case "WarehID":
                    if (WarehID == 0 & (ProductID != 0 || BatchID != 0))
                        ErrorMsg = "DEBE ESPECIFICAR EL DEPOSITO";
                    break;
                case "QtyRet":
                    if ((QtyRet > QtyDisp || QtyRet < 1 || QtyRet < QtyDes) & ProductID != 0 & Validate)
                        ErrorMsg = "LA CANTIDAD DEBE SER MAYOR QUE CERO Y MENOR O IGUAL AL STOCK DISPONIBLE";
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
                return PackID.ToString() + "*" + ProductID.ToString() + "*" +
                    BatchID.ToString() + "*" + WarehID.ToString() + "*" + SerialID.ToString();
            }
        }
        #endregion

        #region IsNotRowReset
        public override bool IsNotRowReset
        {
            get
            {
                IsLocked = (QtyRet> 0 & QtyRet == QtyDes) ? true : false;
                MsgLocked = IsLocked ? "EL PRODUCTO ESTA FINALIZADO, SE REGISTRARON LAS UNIDADES PENDIENTES" : "";
                RaisePropertyChanged("MsgNotRowReset");
                return QtyDes > 0 ? true : false;
            }
        }
        public override string MsgNotRowReset
        {
            get
            {
                return IsNotRowReset ? "EL PRODUCTO TIENE UNIDADES EN DESTRUCCION" : "";
            }
        }
        #endregion
    }
    #endregion

    #region cmDocDesOrders
    public class cmDocDesOrders : cmDesOrders
    {
        public cmDocDesOrders()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
            Pgroup.CollectionChanged += Pgroup_CollectionChanged;
            Lgroup.CollectionChanged += Lgroup_CollectionChanged;
            Series.CollectionChanged += Series_CollectionChanged;
        }

        #region Detail
        public Edl256.FullObservableCollection<dgDesOrdersDetail> Detail = new Edl256.FullObservableCollection<dgDesOrdersDetail>();
        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQtyRet");
            RaisePropertyChanged("SumQtyDes");
            RaisePropertyChanged("SumQtyFal");
            if (DocID != 0)
            {
                Pgroup.Clear();
                Pgroup.AddRange(Detail.GroupBy(x => new { x.ProductID, x.ProductName, x.Detail, x.BarCode })
                        .Select(y => new dgDesOrdersDetail
                        {
                            DocID = y.First().DocID,
                            ProductID = y.First().ProductID,
                            ProductName = y.First().ProductName,
                            Detail = y.First().Detail,
                            BarCode = y.First().BarCode,
                            QtyRet = y.Sum(z => z.QtyRet),
                            QtyDes = y.Sum(z => z.QtyDes)
                        }).ToList());
                for (int i = 0; i < Pgroup.Count; i++)
                {
                    Pgroup[i].Item = i + 1;
                }
                Lgroup.Clear();
                Lgroup.AddRange(Detail.GroupBy(x => new { x.ProductID, x.ProductName, x.Detail, x.BarCode, x.Batch, x.ExpDate })
                        .Select(y => new dgDesOrdersDetail
                        {
                            DocID = y.First().DocID,
                            ProductID = y.First().ProductID,
                            ProductName = y.First().ProductName,
                            Detail = y.First().Detail,
                            BarCode = y.First().BarCode,
                            Batch = y.First().Batch,
                            ExpDate = y.First().ExpDate,
                            QtyRet = y.Sum(z => z.QtyRet),
                            QtyDes = y.Sum(z => z.QtyDes)
                        }).ToList());
                for (int i = 0; i < Lgroup.Count; i++)
                {
                    Lgroup[i].Item = i + 1;
                }
            }
        }
        public int SumQtyRet
        {
            get { return Detail.Where(x => x.ProductID!=0).Select(x => x.QtyRet).Sum(); }
        }
        public int SumQtyDes
        {
            get { return Detail.Where(x => x.ProductID!=0).Select(x => x.QtyDes).Sum(); }
        }
        public int SumQtyFal
        {
            get { return Detail.Where(x => x.ProductID!=0).Select(x => x.QtyFal).Sum(); }
        }
        #endregion

        #region Pgroup
        public Edl256.FullObservableCollection<dgDesOrdersDetail> Pgroup = new Edl256.FullObservableCollection<dgDesOrdersDetail>();
        private void Pgroup_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SurQtyRet");
            RaisePropertyChanged("SurQtyDes");
            RaisePropertyChanged("SurQtyFal");
        }
        public int SurQtyRet
        {
            get { return Pgroup.Where(x => x.ProductID!=0).Select(x => x.QtyRet).Sum(); }
        }
        public int SurQtyDes
        {
            get { return Pgroup.Where(x => x.ProductID!=0).Select(x => x.QtyDes).Sum(); }
        }
        public int SurQtyFal
        {
            get { return Pgroup.Where(x => x.ProductID!=0).Select(x => x.QtyFal).Sum(); }
        }
        #endregion

        #region Lgroup
        public Edl256.FullObservableCollection<dgDesOrdersDetail> Lgroup = new Edl256.FullObservableCollection<dgDesOrdersDetail>();
        private void Lgroup_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SulQtyRet");
            RaisePropertyChanged("SulQtyDes");
            RaisePropertyChanged("SulQtyFal");
        }
        public int SulQtyRet
        {
            get { return Lgroup.Where(x => x.ProductID!=0).Select(x => x.QtyRet).Sum(); }
        }
        public int SulQtyDes
        {
            get { return Lgroup.Where(x => x.ProductID!=0).Select(x => x.QtyDes).Sum(); }
        }
        public int SulQtyFal
        {
            get { return Lgroup.Where(x => x.ProductID!=0).Select(x => x.QtyFal).Sum(); }
        }
        #endregion

        #region Series
        public Edl256.FullObservableCollection<dgDocSerie> Series = new Edl256.FullObservableCollection<dgDocSerie>();
        private void Series_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SubQtySer");
        }
        public int SubQtySer
        {
            get { return Series.Where(x => x.ProductID!=0).Select(x => x.Quantity).Sum(); }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Detail != null) Detail.Clear();
            if (Pgroup != null) Pgroup.Clear();
            if (Lgroup != null) Lgroup.Clear();
            if (Series != null) Series.Clear();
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
            dgRow.AddRange(Detail.Select(x => new Edl256.dgRow { IsLocked = x.IsValid }));
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    Detail.RemoveAt(i);
                }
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
                if (Detail[i].PackID != 0)
                {
                    retval = "PackID=" + Detail[i].PackID.ToString();
                    break;
                }
                if (Detail[i].SerialID != 0)
                {
                    retval = "SerialID=" + Detail[i].SerialID.ToString();
                    break;
                }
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
            if (SumQtyDes > 0)
                RetVal += "Existen Unidades en Destruccion";
            return RetVal;
        }
        #endregion
    }
    #endregion
}
