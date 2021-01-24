using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region enInventories
    public class enInventories : Edl256.enDocs
    {
        public int StockID { get; set; }
        public string StockName { get; set; }
        public string LaboratoryName { get; set; }
    }
    #endregion

    #region cmInventories
    public class cmInventories : EdlDRO.cmDocsStock
    {
        public override void Init()
        {
            DocTyp = "IN";
        }
        public int EventTypeID = 0;
        private string _laboratoryname;
        private DateTime _docdate;

        public string LaboratoryName
        {
            get { return _laboratoryname; }
            set { _laboratoryname = value; RaisePropertyChanged("LaboratoryName"); }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
    }
    #endregion

    #region dgInventoriesDetail
    public class dgInventoriesDetail : EdlDRO.dgProdStoDetail
    {
        private int _qtyinv;
        private int _qtyser;
        private bool _retained;
        private bool _controlled;
        private string _conuser;
        private DateTime _condate;

        #region Properties
        public bool Retained
        {
            get { return _retained; }
            set { _retained = value; RaisePropertyChanged("Retained"); }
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
        public int QtyInv
        {
            get { return _qtyinv; }
            set
            {
                _qtyinv = value;
                RaisePropertyChanged("QtyInv");
                RaisePropertyChanged("QtyFal");
            }
        }
        public int QtySer
        {
            get { return _qtyser; }
            set
            {
                _qtyser = value;
                RaisePropertyChanged("QtySer");
                RaisePropertyChanged("QtyFal");
                RaisePropertyChanged("IsNotRowReset");
            }
        }
        public int QtyFal
        {
            get
            {
                int RetVal = _qtyinv - _qtyser;
                return RetVal;
            }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (DocID > 0 & ProductID != 0 & _qtyinv > _qtyser & Serialized)
                {
                    if (_qtyser > 0) retval = "yellow"; else retval = "red";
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
                case "Batch":
                    if (String.IsNullOrWhiteSpace(Batch))
                        ErrorMsg = "DEBE ESPECIFICAR EL LOTE";
                    break;
                case "ExpDate":
                    if (String.IsNullOrWhiteSpace(ExpDate))
                        ErrorMsg = "DEBE ESPECIFICAR EL VENCIMIENTO (AA/MM)";
                    else
                    {
                        if (ExpDate.Length != 4)
                            ErrorMsg = "VENCIMIENTO INVALIDO";
                        else
                        {
                            try
                            {
                                DateTime expdate = DateTime.ParseExact("20" + ExpDate + "01", "yyyyMMdd", null);
                            }
                            catch
                            {
                                ErrorMsg = "VENCIMIENTO INVALIDO";
                            }

                        }
                    }
                    break;
                case "QtyInv":
                    if (QtyInv < QtySer)
                        ErrorMsg = "LA CANTIDAD NO PUEDE SER MENOR A LA YA SERIALIZADA";
                    break;
            }
            return ErrorMsg;
        }
        public override StringBuilder CompareColumns(StringBuilder error)
        {
            if (QtyInv <= 0)
            {
                error.Append((error.Length != 0 ? Environment.NewLine : "") +
                    "DEBE INGRESAR LAS UNIDADES");
            }
            return error;
        }
        #endregion

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return ProductID.ToString() + "*" + Batch;
            }
        }
        #endregion

        #region IsNotRowReset
        public override bool IsNotRowReset
        {
            get
            {
                IsLocked = (QtyInv > 0 & QtyInv == QtySer) ? true : false;
                MsgLocked = IsLocked ? "EL PRODUCTO ESTA FINALIZADO, SE SERIALIZARON LAS UNIDADES REGISTRADAS" : "";
                RaisePropertyChanged("MsgNotRowReset");
                return QtySer > 0 ? true : false;
            }
        }
        public override string MsgNotRowReset
        {
            get
            {
                return IsNotRowReset ? "EL PRODUCTO TIENE UNIDADES SERIALIZADAS" : "";
            }
        }
        #endregion
    }
    #endregion

    #region cmDocInventories
    public class cmDocInventories : cmInventories
    {
        public cmDocInventories()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
            Pgroup.CollectionChanged += Pgroup_CollectionChanged;
            Series.CollectionChanged += Series_CollectionChanged;
        }

        #region Detail
        public Edl256.FullObservableCollection<dgInventoriesDetail> Detail = new Edl256.FullObservableCollection<dgInventoriesDetail>();
        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQtyInv");
            RaisePropertyChanged("SumQtySer");
            RaisePropertyChanged("SumQtyFal");
            if (DocID != 0)
            {
                Pgroup.Clear();
                Pgroup.AddRange(Detail.GroupBy(x => new { x.ProductID, x.ProductName, x.Detail })
                        .Select(y => new dgInventoriesDetail
                        {
                            ProductID = y.First().ProductID,
                            ProductName = y.First().ProductName,
                            Detail = y.First().Detail,
                            QtyInv = y.Sum(z => z.QtyInv),
                            QtySer = y.Sum(z => z.QtySer)
                        }).ToList());
                for (int i = 0; i < Pgroup.Count; i++)
                {
                    Pgroup[i].Item = i + 1;
                }
            }
        }
        public int SumQtyInv
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtyInv).Sum(); }
        }
        public int SumQtySer
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtySer).Sum(); }
        }
        public int SumQtyFal
        {
            get { return Detail.Where(x => x.ProductID != 0).Select(x => x.QtyFal).Sum(); }
        }
        #endregion

        #region Pgroup
        public Edl256.FullObservableCollection<dgInventoriesDetail> Pgroup = new Edl256.FullObservableCollection<dgInventoriesDetail>();
        private void Pgroup_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SupQtyInv");
            RaisePropertyChanged("SupQtySer");
            RaisePropertyChanged("SupQtyFal");
        }
        public int SupQtyInv
        {
            get { return Pgroup.Where(x => x.ProductID != 0).Select(x => x.QtyInv).Sum(); }
        }
        public int SupQtySer
        {
            get { return Pgroup.Where(x => x.ProductID != 0).Select(x => x.QtySer).Sum(); }
        }
        public int SupQtyFal
        {
            get { return Pgroup.Where(x => x.ProductID != 0).Select(x => x.QtyFal).Sum(); }
        }
        #endregion

        #region Series
        public Edl256.FullObservableCollection<dgDocSerie> Series = new Edl256.FullObservableCollection<dgDocSerie>();
        private void Series_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SubQtySer");
            RaisePropertyChanged("FlagAct");
            RaisePropertyChanged("FlagSnt");
        }
        public int SubQtySer
        {
            get { return Series.Where(x => x.ProductID != 0).Select(x => x.Quantity).Sum(); }
        }

        public string FlagAct
        {
            get
            {
                string retval = "";
                int totser = Series.Where(x => x.ProductID != 0).Select(x => x.Quantity).Sum();
                int totact = Series.Where(x => !String.IsNullOrWhiteSpace(x.ProductName) & x.Active).Select(x => x.Quantity).Sum();
                if (totser > 0)
                {
                    if (totact == 0)
                        retval = "l";
                    else
                    {
                        if (totact < totser)
                            retval = "y";
                    }
                }
                return retval;
            }
        }
        public string FlagSnt
        {
            get
            {
                string retval = "";
                int totser = Series.Where(x => x.ProductID != 0).Select(x => x.Quantity).Sum();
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
            if (SumQtySer > 0)
                RetVal += "Existen Unidades Serializadas";
            return RetVal;
        }
        #endregion
    }
    #endregion
}
