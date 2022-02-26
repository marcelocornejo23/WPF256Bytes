using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    #region dgDocSerie
    public class dgDocSerie : Edl256.dgDocDetail
    {
        private int _warehid;
        private string _warehname;
        private int _packid;
        private string _packcode;
        private int _productid;
        private string _productname;
        private string _detail;
        private int _batchid;
        private string _batch;
        private DateTime _vtodate;
        private string _gtin;
        private int _serialid;
        private string _tracecode;
        private string _labelcode;
        private bool _sntinf;
        private Int64 _transnum;
        private int _serielength;
        private int _quantity;
        private bool _active;
        private int _transactions;

        #region Deposito
        public int WarehID
        {
            get { return _warehid; }
            set { _warehid = value; RaisePropertyChanged("WarehID"); }
        }
        public string WarehName
        {
            get { return _warehname; }
            set { _warehname = value; RaisePropertyChanged("WarehName"); }
        }
        #endregion

        #region Pack
        public int PackID
        {
            get { return _packid; }
            set { _packid = value; RaisePropertyChanged("PackID"); }
        }
        public string PackCode
        {
            get { return _packcode; }
            set
            {
                _packcode = value;
                RaisePropertyChanged("PackGS1");
            }
        }
        public string PackGS1
        {
            get
            {
                string RetVal = "";
                if (PackID != 0)
                {
                    RetVal = Edl256.Helper.GS1Code(_packcode);
                }
                return RetVal;
            }
        }
        #endregion

        #region Producto
        public int ProductID
        {
            get { return _productid; }
            set
            {
                _productid = value;
                RaisePropertyChanged("ProductID");
                RaisePropertyChanged("UniqueID");
            }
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
        #endregion

        #region Lote
        public int BatchID
        {
            get { return _batchid; }
            set
            {
                _batchid = value;
                RaisePropertyChanged("BatchID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string Batch
        {
            get { return _batch; }
            set
            {
                _batch = value;
                RaisePropertyChanged("Batch");
                RaisePropertyChanged("BatchLength");
                RaisePropertyChanged("TraceGS1");
            }
        }
        public int BatchLength
        {
            get
            {
                int RetVal = 0;
                if (!String.IsNullOrEmpty(_batch))
                {
                    RetVal = _batch.Length;
                }
                return RetVal;
            }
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

        public string Gtin
        {
            get { return _gtin; }
            set { _gtin = value; RaisePropertyChanged("Gtin"); }
        }
        #endregion

        #region Serie
        public int SerialID
        {
            get { return _serialid; }
            set { _serialid = value; RaisePropertyChanged("SerialID"); }
        }
        public int SerieLength
        {
            get { return _serielength; }
            set
            {
                _serielength = value;
                RaisePropertyChanged("SerieLength");
                RaisePropertyChanged("TraceGS1");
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
        public string TraceGS1
        {
            get
            {
                string RetVal = "";
                if (SerialID != 0)
                {
                    RetVal = Edl256.Helper.GS1Code(_tracecode, SerieLength, BatchLength);
                }
                return RetVal;
            }
        }

        public string LabelCode
        {
            get { return _labelcode; }
            set
            {
                _labelcode = value;
                RaisePropertyChanged("LabelCode");
                RaisePropertyChanged("LabelGS1");
            }
        }
        public string LabelGS1
        {
            get
            {
                string RetVal = "";
                if (SerialID != 0)
                {
                    RetVal = Edl256.Helper.GS1Code(_labelcode, SerieLength, BatchLength);
                }
                return RetVal;
            }
        }
        public int Quantity
        {
            get { return _quantity; }
            set { _quantity = value; RaisePropertyChanged("Quantity"); }
        }
        public bool SNTInf
        {
            get { return _sntinf; }
            set { _sntinf = value; RaisePropertyChanged("SNTInf"); }
        }
        public bool Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active");
                RaisePropertyChanged("Flag0");
            }
        }

        public string FlagAct
        {
            get { return Active ? "white" : "lightgray"; }
        }
        public Int64 TransNum
        {
            get { return _transnum; }
            set { _transnum = value; RaisePropertyChanged("TransNum"); }
        }
        public string FlagSnt
        {
            get
            {
                string retval = "";
                if (SerialID > 0)
                {
                    if (!_sntinf)
                    {
                        retval = "lightgray";
                    }
                    else
                    {
                        if (_transnum > 0) retval = "green"; else retval = "red";
                    }
                }
                return retval;
            }
        }

        public int Transactions
        {
            get { return _transactions; }
            set { _transactions = value; 
                RaisePropertyChanged("Transactions");
                RaisePropertyChanged("FlagTra");
            }
        }

        public string FlagTra
        {
            get
            {
                return _transactions > 0 ? "red" : "";
            }
        }
        #endregion
    }
    #endregion
}
