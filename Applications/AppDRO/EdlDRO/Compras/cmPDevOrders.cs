using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Compras
{
    #region enDevOrder
    public class enDevOrder : Edl256.enDocs
    {
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string ProvCode { get; set; }
        public string CityName { get; set; }
    }
    #endregion

    #region cmDevOrder
    public class cmDevOrder : EdlDRO.cmDocsStock
    {
        public override void Init()
        {
            DocTyp = "OD";
        }
        public int EventTypeID = 0;
        private int _warehid;
        private DateTime _docdate;
        private int _supplierid;
        private string _suppliername;
        private string _provcode;
        private string _cityname;
        private int _dordtypeid;
        private int _doccauseid;
        private int _priority;
        private string _ingdoc;
        private int _ingid;
        public int WarehID
        {
            get { return _warehid; }
            set { _warehid = value; RaisePropertyChanged("WarehID"); }
        }
        public int DOrdTypeID
        {
            get { return _dordtypeid; }
            set { _dordtypeid = value; RaisePropertyChanged("DOrdTypeID"); }
        }
        public int DocCauseID
        {
            get { return _doccauseid; }
            set { _doccauseid = value; RaisePropertyChanged("DocCauseID"); }
        }
        public int Priority
        {
            get { return _priority; }
            set { _priority = value; RaisePropertyChanged("Priority"); }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        public int SupplierID
        {
            get { return _supplierid; }
            set { _supplierid = value; RaisePropertyChanged("SupplierID"); }
        }
        public string SupplierName
        {
            get { return _suppliername; }
            set { _suppliername = value; RaisePropertyChanged("SupplierName"); }
        }
        public string ProvCode
        {
            get { return _provcode; }
            set { _provcode = value; RaisePropertyChanged("ProvCode"); }
        }
        public string CityName
        {
            get { return _cityname; }
            set { _cityname = value; RaisePropertyChanged("CityName"); }
        }
        public string IngDoc
        {
            get { return _ingdoc; }
            set { _ingdoc = value; RaisePropertyChanged("IngDoc"); }
        }
        public int IngID
        {
            get { return _ingid; }
            set { _ingid = value; RaisePropertyChanged("IngID"); }
        }
    }
    #endregion

    #region dgDevOrderDetail
    public class dgDevOrderDetail : EdlDRO.dgProdSerDetail
    {
        private int _qtydev;
        private int _qtydes;

        #region Properties
        public int QtyDev
        {
            get { return _qtydev; }
            set
            {
                _qtydev = value;
                RaisePropertyChanged("QtyDev");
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
                int RetVal = _qtydev - _qtydes;
                return RetVal;
            }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (DocID > 0 & ProductID != 0 & _qtydev > _qtydes)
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
                    if (ProductID == 0)
                        ErrorMsg = "DEBE SELECCIONAR EL PRODUCTO";
                    break;
                case "BatchID":
                    if (BatchID == 0 & ProductID != 0)
                        ErrorMsg = "DEBE ESPECIFICAR EL LOTE";
                    break;
                case "WarehID":
                    if (WarehID == 0 & BatchID != 0)
                        ErrorMsg = "DEBE ESPECIFICAR EL DEPOSITO";
                    break;
                case "QtyDev":
                    if ((QtyDev > QtyDisp || QtyDev < 1 || QtyDev < QtyDes) & ProductID != 0 & Validate)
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
                IsLocked = QtyDev > 0 & QtyDev == QtyDes ? true : false;
                MsgLocked = IsLocked ? "EL PRODUCTO YA FUE COMPLETADO, SE REGISTRARON LAS DEVOLUCIONES SOLICITADAS" : "";
                RaisePropertyChanged("MsgNotRowReset");
                return QtyDes > 0 ? true : false;
            }
        }
        public override string MsgNotRowReset
        {
            get
            {
                return QtyDes > 0 ? "EL PRODUCTO TIENE DEVOLUCIONES REGISTRADAS" : "";
            }
        }
        #endregion
    }
    #endregion

    #region cmDocDevOrder
    public class cmDocDevOrder : cmDevOrder
    {
        public cmDocDevOrder()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
            Pgroup.CollectionChanged += Pgroup_CollectionChanged;
            Lgroup.CollectionChanged += Lgroup_CollectionChanged;
            Series.CollectionChanged += Series_CollectionChanged;
        }

        #region Detail
        public Edl256.FullObservableCollection<dgDevOrderDetail> Detail = new Edl256.FullObservableCollection<dgDevOrderDetail>();
        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQtyDev");
            RaisePropertyChanged("SumQtyDes");
            RaisePropertyChanged("SumQtyFal");
            if (DocID != 0)
            {
                Pgroup.Clear();
                Pgroup.AddRange(Detail.GroupBy(x => new { x.ProductID, x.ProductName, x.Detail, x.BarCode })
                        .Select(y => new dgDevOrderDetail
                        {
                            DocID = y.First().DocID,
                            ProductID = y.First().ProductID,
                            ProductName = y.First().ProductName,
                            Detail = y.First().Detail,
                            BarCode = y.First().BarCode,
                            QtyDev = y.Sum(z => z.QtyDev),
                            QtyDes = y.Sum(z => z.QtyDes)
                        }).ToList());
                for (int i = 0; i < Pgroup.Count; i++)
                {
                    Pgroup[i].Item = i + 1;
                }
                Lgroup.Clear();
                Lgroup.AddRange(Detail.GroupBy(x => new { x.ProductID, x.ProductName, x.Detail, x.BarCode, x.Batch, x.VtoDate })
                        .Select(y => new dgDevOrderDetail
                        {
                            DocID = y.First().DocID,
                            ProductID = y.First().ProductID,
                            ProductName = y.First().ProductName,
                            Detail = y.First().Detail,
                            BarCode = y.First().BarCode,
                            Batch = y.First().Batch,
                            VtoDate = y.First().VtoDate,
                            QtyDev = y.Sum(z => z.QtyDev),
                            QtyDes = y.Sum(z => z.QtyDes)
                        }).ToList());
                for (int i = 0; i < Lgroup.Count; i++)
                {
                    Lgroup[i].Item = i + 1;
                }
            }
        }
        public int SumQtyNeg
        {
            get { return Detail.Where(x => x.ProductID!=0).Select(x => x.QtyDev).Sum(); }
        }
        public int SumQtyPos
        {
            get { return Detail.Where(x => x.ProductID!=0).Select(x => x.QtyDes).Sum(); }
        }
        public int SumQtyFal
        {
            get { return Detail.Where(x => x.ProductID!=0).Select(x => x.QtyFal).Sum(); }
        }
        #endregion

        #region Pgroup
        public Edl256.FullObservableCollection<dgDevOrderDetail> Pgroup = new Edl256.FullObservableCollection<dgDevOrderDetail>();
        private void Pgroup_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SupQtyDev");
            RaisePropertyChanged("SupQtyDes");
            RaisePropertyChanged("SupQtyFal");
        }
        public int SupQtyNeg
        {
            get { return Pgroup.Where(x => x.ProductID!=0).Select(x => x.QtyDev).Sum(); }
        }
        public int SupQtyPos
        {
            get { return Pgroup.Where(x => x.ProductID!=0).Select(x => x.QtyDes).Sum(); }
        }
        public int SupQtyFal
        {
            get { return Pgroup.Where(x => x.ProductID!=0).Select(x => x.QtyFal).Sum(); }
        }
        #endregion

        #region Lgroup
        public Edl256.FullObservableCollection<dgDevOrderDetail> Lgroup = new Edl256.FullObservableCollection<dgDevOrderDetail>();
        private void Lgroup_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SulQtyDev");
            RaisePropertyChanged("SulQtyDes");
            RaisePropertyChanged("SulQtyFal");
        }
        public int SulQtyNeg
        {
            get { return Lgroup.Where(x => x.ProductID!=0).Select(x => x.QtyDev).Sum(); }
        }
        public int SulQtyPos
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
    }
    #endregion
}
