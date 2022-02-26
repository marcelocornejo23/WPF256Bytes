using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region enSerOrders
    public class enSerOrders : Edl256.enDocs
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string Detail { get; set; }
        public string BatchName { get; set; }
        public DateTime VtoDate { get; set; }
        public string Ing { get; set; }
        public int IngID { get; set; }

    }
    #endregion

    #region cmSerOrders
    public class cmSerOrders : EdlDRO.cmDocsStock
    {
        public override void Init()
        {
            DocTyp = "OS";
        }
        private int _warehid;
        private DateTime _docdate;
        private int _productid;
        private string _productname;
        private string _detail;
        private string _producto;
        private int _batchid;
        private string _batchname;
        private DateTime _vtodate;
        private string _ing;
        private int _ingid;

        public int WarehID
        {
            get { return _warehid; }
            set { _warehid = value; RaisePropertyChanged("WarehID"); }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        public int ProductID
        {
            get { return _productid; }
            set { _productid = value; RaisePropertyChanged("ProductID"); }
        }
        public string ProductName
        {
            get { return _productname; }
            set
            {
                _productname = value;
                RaisePropertyChanged("ProductName");
                RaisePropertyChanged("ProdDesc");
            }
        }
        public string Detail
        {
            get { return _detail; }
            set
            {
                _detail = value;
                RaisePropertyChanged("Detail");
                RaisePropertyChanged("ProdDesc");
            }
        }
        public string ProdDesc
        {
            get
            {
                string RetVal = "";
                if (!String.IsNullOrEmpty(_productname))
                    RetVal = _productname.Trim() + (!String.IsNullOrEmpty(_detail) ? " " + _detail : "");
                return RetVal;
            }
        }
        public string Producto
        {
            get { return _producto; }
            set { _producto = value; RaisePropertyChanged("Producto"); }
        }
        public int BatchID
        {
            get { return _batchid; }
            set { _batchid = value; RaisePropertyChanged("BatchID"); }
        }
        public string BatchName
        {
            get { return _batchname; }
            set { _batchname = value; RaisePropertyChanged("BatchName"); }
        }
        public DateTime VtoDate
        {
            get { return _vtodate; }
            set
            {
                _vtodate = value;
                RaisePropertyChanged("VtoDate");
                RaisePropertyChanged("ExpDate");
            }
        }
        public string ExpDate
        {
            get
            {
                string retval = "";
                if (_vtodate != null)
                {
                    retval = Edl256.Helper.DateToYYMM(_vtodate);
                }
                return retval;
            }
        }
        public string Ing
        {
            get { return _ing; }
            set { _ing = value; RaisePropertyChanged("Ing"); }
        }
        public int IngID
        {
            get { return _ingid; }
            set { _ingid = value; RaisePropertyChanged("IngID"); }
        }
    }
    #endregion

    #region cmDocSerOrders
    public class cmDocSerOrders : cmSerOrders
    {
        public cmDocSerOrders()
        {
            Series.CollectionChanged += Series_CollectionChanged;
        }

        #region Series
        public Edl256.FullObservableCollection<dgDocSerie> Series = new Edl256.FullObservableCollection<dgDocSerie>();
        private void Series_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SubQtySer");
            RaisePropertyChanged("FlagSnt");
        }
        public int SubQtySer
        {
            get { return Series.Where(x => x.ProductID != 0).Select(x => x.Quantity).Sum(); }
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
            if (Series != null) Series.Clear();
        }
        #endregion

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            Series.RemoveAt(currIndex);
        }
        #endregion

        #region ChildrenQueryCondition
        public override string ChildrenQueryCondition()
        {
            string retval = "";
            for (int i = 0; i < Series.Count; i++)
            {
                if (Series[i].PackID != 0)
                {
                    retval = "PackID=" + Series[i].PackID.ToString();
                    break;
                }
                if (Series[i].SerialID != 0)
                {
                    retval = "SerialID=" + Series[i].SerialID.ToString();
                    break;
                }
                if (Series[i].ProductID != 0)
                {
                    retval = "ProductID=" + Series[i].ProductID.ToString();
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
            if (Series.Where(x => x.IsLocked).ToList().Count > 0)
                RetVal += "Existen Series con Movimientos Posteriores";
            return RetVal;
        }
        #endregion
    }
    #endregion
}
