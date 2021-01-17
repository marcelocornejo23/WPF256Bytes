using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region enAdjustmentNeg
    public class enAdjustmentNeg : Edl256.enDocs
    {
        public int StockID { get; set; }
        public string StockName { get; set; }
    }
    #endregion

    #region cmAdjustmentNeg
    public class cmAdjustmentNeg : EdlDRO.cmDocsStock
    {
        public override void Init()
        {
            DocTyp = "AN";
        }
        public int EventTypeID = 0;
        private int _warehid;
        private int _doccauseid;
        private DateTime _docdate;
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

    #region dgAdjustmentNegDetail
    public class dgAdjustmentNegDetail : EdlDRO.dgProdSerDetail
    {
        private int _qtyneg;
        private int _qtypos;

        #region Properties
        public int QtyNeg
        {
            get { return _qtyneg; }
            set
            {
                _qtyneg = value;
                RaisePropertyChanged("QtyNeg");
                RaisePropertyChanged("QtyFal");
            }
        }
        public int QtyPos
        {
            get { return _qtypos; }
            set
            {
                _qtypos = value;
                RaisePropertyChanged("QtyPos");
                RaisePropertyChanged("QtyFal");
                RaisePropertyChanged("IsNotRowReset");
            }
        }
        public int QtyFal
        {
            get
            {
                int RetVal = _qtyneg - _qtypos;
                return RetVal;
            }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (DocID > 0 & ProductID != 0 & _qtyneg > _qtypos)
                {
                    if (_qtypos > 0) retval = "yellow"; else retval = "red";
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
                    if (BatchID == 0 & (ProductID != 0 || QtyNeg != 0))
                        ErrorMsg = "DEBE ESPECIFICAR EL LOTE";
                    break;
                case "WarehID":
                    if (WarehID == 0 & (ProductID != 0 || BatchID != 0))
                        ErrorMsg = "DEBE ESPECIFICAR EL DEPOSITO";
                    break;
                case "QtyNeg":
                    if ((QtyNeg > QtyDisp || QtyNeg < 1 || QtyNeg < QtyPos) & ProductID!=0 & Validate)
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
                IsLocked = (QtyNeg > 0 & QtyNeg == QtyPos) ? true : false;
                MsgLocked = IsLocked ? "EL PRODUCTO ESTA FINALIZADO, SE REGISTRARON LAS UNIDADES PENDIENTES" : "";
                RaisePropertyChanged("MsgNotRowReset");
                return QtyPos > 0 ? true : false;
            }
        }
        public override string MsgNotRowReset
        {
            get
            {
                return IsNotRowReset ? "EL PRODUCTO TIENE UNIDADES PENDIENTES REGISTRADAS" : "";
            }
        }
        #endregion
    }
    #endregion

    #region cmDocAdjusmentNeg
    public class cmDocAdjustmentNeg : cmAdjustmentNeg
    {
        public cmDocAdjustmentNeg()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
            Pgroup.CollectionChanged += Pgroup_CollectionChanged;
            Lgroup.CollectionChanged += Lgroup_CollectionChanged;
            Series.CollectionChanged += Series_CollectionChanged;
        }

        #region Detail
        public Edl256.FullObservableCollection<dgAdjustmentNegDetail> Detail = new Edl256.FullObservableCollection<dgAdjustmentNegDetail>();
        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQtyNeg");
            RaisePropertyChanged("SumQtyPos");
            RaisePropertyChanged("SumQtyFal");
            if (DocID != 0)
            {
                Pgroup.Clear();
                Pgroup.AddRange(Detail.GroupBy(x => new { x.ProductID, x.ProductName, x.Detail, x.BarCode })
                        .Select(y => new dgAdjustmentNegDetail
                        {
                            DocID = y.First().DocID,
                            ProductID = y.First().ProductID,
                            ProductName = y.First().ProductName,
                            Detail = y.First().Detail,
                            BarCode = y.First().BarCode,
                            QtyNeg = y.Sum(z => z.QtyNeg),
                            QtyPos = y.Sum(z => z.QtyPos)
                        }).ToList());
                for (int i = 0; i < Pgroup.Count; i++)
                {
                    Pgroup[i].Item = i + 1;
                }
                Lgroup.Clear();
                Lgroup.AddRange(Detail.GroupBy(x => new { x.ProductID, x.ProductName, x.Detail, x.BarCode, x.Batch, x.VtoDate })
                        .Select(y => new dgAdjustmentNegDetail
                        {
                            DocID = y.First().DocID,
                            ProductID = y.First().ProductID,
                            ProductName = y.First().ProductName,
                            Detail = y.First().Detail,
                            BarCode = y.First().BarCode,
                            Batch = y.First().Batch,
                            VtoDate = y.First().VtoDate,
                            QtyNeg = y.Sum(z => z.QtyNeg),
                            QtyPos = y.Sum(z => z.QtyPos)
                        }).ToList());
                for (int i = 0; i < Lgroup.Count; i++)
                {
                    Lgroup[i].Item = i + 1;
                }
            }
        }
        public int SumQtyNeg
        {
            get { return Detail.Where(x => !String.IsNullOrWhiteSpace(x.ProductName)).Select(x => x.QtyNeg).Sum(); }
        }
        public int SumQtyPos
        {
            get { return Detail.Where(x => !String.IsNullOrWhiteSpace(x.ProductName)).Select(x => x.QtyPos).Sum(); }
        }
        public int SumQtyFal
        {
            get { return Detail.Where(x => !String.IsNullOrWhiteSpace(x.ProductName)).Select(x => x.QtyFal).Sum(); }
        }
        #endregion

        #region Pgroup
        public Edl256.FullObservableCollection<dgAdjustmentNegDetail> Pgroup = new Edl256.FullObservableCollection<dgAdjustmentNegDetail>();
        private void Pgroup_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SurQtyNeg");
            RaisePropertyChanged("SurQtyPos");
            RaisePropertyChanged("SurQtyFal");
        }
        public int SurQtyNeg
        {
            get { return Pgroup.Where(x => !String.IsNullOrWhiteSpace(x.ProductName)).Select(x => x.QtyNeg).Sum(); }
        }
        public int SurQtyPos
        {
            get { return Pgroup.Where(x => !String.IsNullOrWhiteSpace(x.ProductName)).Select(x => x.QtyPos).Sum(); }
        }
        public int SurQtyFal
        {
            get { return Pgroup.Where(x => !String.IsNullOrWhiteSpace(x.ProductName)).Select(x => x.QtyFal).Sum(); }
        }
        #endregion

        #region Lgroup
        public Edl256.FullObservableCollection<dgAdjustmentNegDetail> Lgroup = new Edl256.FullObservableCollection<dgAdjustmentNegDetail>();
        private void Lgroup_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SulQtyNeg");
            RaisePropertyChanged("SulQtyPos");
            RaisePropertyChanged("SulQtyFal");
        }
        public int SulQtyNeg
        {
            get { return Lgroup.Where(x => !String.IsNullOrWhiteSpace(x.ProductName)).Select(x => x.QtyNeg).Sum(); }
        }
        public int SulQtyPos
        {
            get { return Lgroup.Where(x => !String.IsNullOrWhiteSpace(x.ProductName)).Select(x => x.QtyPos).Sum(); }
        }
        public int SulQtyFal
        {
            get { return Lgroup.Where(x => !String.IsNullOrWhiteSpace(x.ProductName)).Select(x => x.QtyFal).Sum(); }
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
            get { return Series.Where(x => !String.IsNullOrWhiteSpace(x.ProductName)).Select(x => x.Quantity).Sum(); }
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
            if (SumQtyPos > 0)
                RetVal += "Existen Unidades Recuperadas";
            return RetVal;
        }
        #endregion
    }
    #endregion
}
