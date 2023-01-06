using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region enBatch
    public class enBatch: Edl256.cmBaseINPC
    {
        public int BatchID { get; set; }
        public string Batch { get; set; }
        public string BatchName { get; set; }
        public string ExpDate { get; set; }
        public bool Active { get; set; }
        public int ProductID { get; set; }
        public string Troquel { get; set; }
        public string BarCode { get; set; }
        public string Gtin { get; set; }
        public int QtySto { get; set; }

        private string _productname;
        private string _detail;
        public string ProductName
        {
            get { return _productname; }
            set
            {
                _productname = value;
                RaisePropertyChanged("ProductName");
                RaisePropertyChanged("Description");
            }
        }
        public string Detail
        {
            get { return _detail; }
            set
            {
                _detail = value;
                RaisePropertyChanged("Detail");
                RaisePropertyChanged("Description");
            }
        }
        public string Description
        {
            get
            {
                string retval = "";
                if (!string.IsNullOrEmpty(_productname) & !string.IsNullOrEmpty(_detail))
                    retval = _productname.Trim() + " " + _detail.Trim();
                return retval;
            }
        }

        private DateTime _vtodate;
        public DateTime VtoDate
        {
            get { return _vtodate; }
            set { _vtodate = value; RaisePropertyChanged("VtoDate");
                RaisePropertyChanged("LotDate");
            }
        }

        public string LotDate
        {
            get { return Edl256.Helper.ConvertToDD_MM_YY(VtoDate); }
        }   
    }
    #endregion

    #region cmBatch
    public class cmBatch : Edl256.cmCRUD
    {
        private int _batchid;
        private string _batch;
        private bool? _active;
        private bool? _enabled;
        private DateTime _vtodate;
        private int _productid;
        private string _productname;
        private string _detail;
        private string _troquel;
        private string _barcode;
        private string _gtin;
        private int _qtysto;


        [Edl256.Help(HelpText = "PrimaryKey")]
        public int BatchID
        {
            get { return _batchid; }
            set { _batchid = value; RaisePropertyChanged("BatchID"); }
        }
        public string Batch
        {
            get { return _batch; }
            set { _batch = value; RaisePropertyChanged("Batch"); }
        }
        public bool? Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public bool? Enabled
        {
            get { return _enabled; }
            set { _enabled = value; RaisePropertyChanged("Enabled"); }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (!(bool)_enabled) retval = "darkslategray";
                else
                {
                    if (_active != true) retval = "gray";
                }
                return retval;
            }
        }
        public DateTime VtoDate
        {
            get { return _vtodate; }
            set { _vtodate = value; RaisePropertyChanged("VtoDate"); }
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
                RaisePropertyChanged("Description");
            }
        }
        public string Detail
        {
            get { return _detail; }
            set
            {
                _detail = value;
                RaisePropertyChanged("Detail");
                RaisePropertyChanged("Description");
            }
        }
        public string Description
        {
            get
            {
                string retval = "";
                if (!string.IsNullOrEmpty(_productname) & !string.IsNullOrEmpty(_detail))
                    retval = _productname.Trim() + " " + _detail.Trim();
                return retval;
            }
        }
        public string Troquel
        {
            get { return _troquel; }
            set { _troquel = value; RaisePropertyChanged("Troquel"); }
        }
        public string BarCode
        {
            get { return _barcode; }
            set { _barcode = value; RaisePropertyChanged("BarCode"); }
        }
        public string Gtin
        {
            get { return _gtin; }
            set { _gtin = value; RaisePropertyChanged("Gtin"); }
        }
        public int QtySto
        {
            get { return _qtysto; }
            set { _qtysto = value; RaisePropertyChanged("StockID"); }
        }
    }
    #endregion
}
