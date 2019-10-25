using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region enLosses
    public class enLosses : Edl256.enDocs
    {
        public int StockID { get; set; }
        public string StockName { get; set; }
    }
    #endregion

    #region cmLosses
    public class cmLosses : EdlDRO.cmDocsStock
    {
        public string Doc = "PE";

        private int _eventtypeid;
        private int _doccauseid;
        private DateTime _docdate;
        public int EventTypeID
        {
            get { return _eventtypeid; }
            set { _eventtypeid = value; RaisePropertyChanged("EventTypeID"); }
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

    #region dgLossesDetail
    public class dgLossesDetail : EdlDRO.dgProdFulDetail
    {
        private int _quantity;

        #region Properties
        public int Quantity
        {
            get { return _quantity; }
            set { _quantity = value; RaisePropertyChanged("Quantity"); }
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
                    if (BatchID == 0 & (ProductID != 0 || Quantity != 0))
                        ErrorMsg = "DEBE ESPECIFICAR EL LOTE";
                    break;
                case "WareHID":
                    if (WareHID == 0 & (ProductID != 0 || BatchID != 0))
                        ErrorMsg = "DEBE ESPECIFICAR EL DEPOSITO";
                    break;
                case "Quantity":
                    if ((Quantity > QtyDisp || Quantity < 1) & ProductID != 0 & Validate)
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
                    BatchID.ToString() + "*" + WareHID.ToString() + "*" + SerialID.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region cmDocLosses
    public class cmDocLosses : cmLosses
    {
        public cmDocLosses()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
            Pgroup.CollectionChanged += Pgroup_CollectionChanged;
            Lgroup.CollectionChanged += Lgroup_CollectionChanged;
            Series.CollectionChanged += Series_CollectionChanged;
        }

        #region Detail
        public Edl256.FullObservableCollection<dgLossesDetail> Detail = new Edl256.FullObservableCollection<dgLossesDetail>();
        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQuantity");
            if (DocID != 0)
            {
                for (int i = 0; i < Detail.Count; i++)
                {
                    Detail[i].Item = i + 1;
                }
                Pgroup.Clear();
                Pgroup.AddRange(Detail.GroupBy(x => new { x.ProductID, x.ProductName, x.Detail, x.BarCode })
                        .Select(y => new dgLossesDetail
                        {
                            DocID = y.First().DocID,
                            ProductID = y.First().ProductID,
                            ProductName = y.First().ProductName,
                            Detail = y.First().Detail,
                            BarCode = y.First().BarCode,
                            Quantity = y.Sum(z => z.Quantity)
                        }).ToList());
                for (int i = 0; i < Pgroup.Count; i++)
                {
                    Pgroup[i].Item = i + 1;
                }
                Lgroup.Clear();
                Lgroup.AddRange(Detail.GroupBy(x => new { x.ProductID, x.ProductName, x.Detail, x.BarCode, x.Batch, x.ExpDate })
                        .Select(y => new dgLossesDetail
                        {
                            DocID = y.First().DocID,
                            ProductID = y.First().ProductID,
                            ProductName = y.First().ProductName,
                            Detail = y.First().Detail,
                            BarCode = y.First().BarCode,
                            Batch = y.First().Batch,
                            ExpDate = y.First().ExpDate,
                            Quantity = y.Sum(z => z.Quantity)
                        }).ToList());
                for (int i = 0; i < Lgroup.Count; i++)
                {
                    Lgroup[i].Item = i + 1;
                }
            }
        }
        public int SumQuantity
        {
            get { return Detail.Where(x => x.ProductID!=0).Select(x => x.Quantity).Sum(); }
        }
        #endregion

        #region Pgroup
        public Edl256.FullObservableCollection<dgLossesDetail> Pgroup = new Edl256.FullObservableCollection<dgLossesDetail>();
        private void Pgroup_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SurQuantity");
        }
        public int SurQuantity
        {
            get { return Pgroup.Where(x => x.ProductID!=0).Select(x => x.Quantity).Sum(); }
        }
        #endregion

        #region Lgroup
        public Edl256.FullObservableCollection<dgLossesDetail> Lgroup = new Edl256.FullObservableCollection<dgLossesDetail>();
        private void Lgroup_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SulQuantity");
        }
        public int SulQuantity
        {
            get { return Lgroup.Where(x => x.ProductID!=0).Select(x => x.Quantity).Sum(); }
        }
        #endregion

        #region Series
        public Edl256.FullObservableCollection<dgDocSerie> Series = new Edl256.FullObservableCollection<dgDocSerie>();
        private void Series_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SubQtySer");
            RaisePropertyChanged("FlagSNT");
        }
        public int SubQtySer
        {
            get { return Series.Where(x => x.ProductID!=0).Select(x => x.Quantity).Sum(); }
        }
        public string FlagSNT
        {
            get
            {
                string retval = "";
                int totser = Series.Where(x => x.ProductID!=0).Select(x => x.Quantity).Sum();
                int totinf = Series.Where(x => !String.IsNullOrWhiteSpace(x.ProductName) & x.SNTInf).Select(x => x.Quantity).Sum();
                int tottra = Series.Where(x => !String.IsNullOrWhiteSpace(x.ProductName) & x.TransNum > 0).Select(x => x.Quantity).Sum();
                if (totser > 0)
                {
                    if (totinf == 0)
                        retval = "l";
                    else
                    {
                        if (tottra == 0)
                            retval = "r";
                        else
                            retval = totinf > tottra ? "y" : "g";
                    }
                }
                return retval;
            }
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
