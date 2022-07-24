using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region enIncomesControl
    public class enIncomesControl : Edl256.enDocs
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

    #region cmIncomesControl
    public class cmIncomesControl : EdlDRO.cmDocsStock
    {
        public override void Init()
        {
            DocTyp = "CI";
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
        private bool? _serialized;
        private int _qtying;
        private int _qtyret;
        private bool? _incidence;
        private int _doccauseid;
        private string _doccausename;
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
        public bool? Serialized
        {
            get { return _serialized; }
            set { _serialized = value; RaisePropertyChanged("Serialized"); }
        }
        public int QtyIng
        {
            get { return _qtying; }
            set { _qtying = value; RaisePropertyChanged("QtyIng"); }
        }
        public int QtyRet
        {
            get { return _qtyret; }
            set { _qtyret = value; RaisePropertyChanged("QtyRet"); }
        }
        public bool? Incidence
        {
            get { return _incidence; }
            set { _incidence = value; RaisePropertyChanged("Incidence"); }
        }
        public int DocCauseID
        {
            get { return _doccauseid; }
            set { _doccauseid = value; RaisePropertyChanged("CauseID"); }
        }
        public string DocCauseName
        {
            get { return _doccausename; }
            set { _doccausename = value; RaisePropertyChanged("DocCauseName"); }
        }
    }
    #endregion

    #region cmDocIncomesControl
    public class cmDocIncomesControl : cmIncomesControl
    {
        public cmDocIncomesControl()
        {
            Series.CollectionChanged += Series_CollectionChanged;
        }

        #region Series
        public Edl256.FullObservableCollection<dgDocSerie> Series = new Edl256.FullObservableCollection<dgDocSerie>();
        private void Series_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SubQtySer");
            RaisePropertyChanged("FlagTra");
        }
        public int SubQtySer
        {
            get { return Series.Where(x => x.ProductID != 0).Select(x => x.Quantity).Sum(); }
        }
        public string FlagTra
        {
            get
            {
                return Series.Where(x => x.Transactions > 0).Count() > 0 ? "r" : "";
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

    #region dgIncomeControl
    public class dgIncomeControl : Edl256.dgRow
    {
        #region Fields
        private int _docid;
        private string _creuser;
        private DateTime _credate;
        private int _qtying;
        private int _qtyret;
        private bool _incidence;
        private int _doccauseid;
        private string _doccausename;
        private string _note;
        #endregion

        #region Properties
        public int DocID
        {
            get { return _docid; }
            set { _docid = value; RaisePropertyChanged("DocID"); }
        }
        public string CreUser
        {
            get { return _creuser; }
            set { _creuser = value; RaisePropertyChanged("CreUser"); }
        }
        public DateTime CreDate
        {
            get { return _credate; }
            set { _credate = value; RaisePropertyChanged("CreDate"); }
        }
        public int QtyIng
        {
            get { return _qtying; }
            set { _qtying = value; RaisePropertyChanged("QtyIng"); }
        }
        public int QtyRet
        {
            get { return _qtyret; }
            set { _qtyret = value; RaisePropertyChanged("QtyRet"); }
        }
        public int DocCauseID
        {
            get { return _doccauseid; }
            set { _doccauseid = value; RaisePropertyChanged("DocCauseID"); }
        }
        public string DocCauseName
        {
            get { return _doccausename; }
            set { _doccausename = value; RaisePropertyChanged("DocCauseName"); }
        }
        public string Note
        {
            get { return _note; }
            set { _note = value; RaisePropertyChanged("Note"); }
        }
        public bool Incidence
        {
            get { return _incidence; }
            set
            {
                _incidence = value; RaisePropertyChanged("Incidence");
                RaisePropertyChanged("Flag");
            }
        }
        public string Flag
        {
            get
            {
                string retval = Incidence ? "red" : "";
                return retval;
            }
        }
        #endregion
    }
    #endregion
}
