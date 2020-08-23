using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region enProdSerial
    public class enProdSerial : Edl256.cmBaseINPC
    {
        private string _productname;
        private string _detail;
        private string _vtodate;
        private string _tracecode;
        private string _labelcode;
        private string _batchname;
        private int _serielength;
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
        public string BatchName
        {
            get { return _batchname; }
            set
            {
                _batchname = value;
                RaisePropertyChanged("BatchName");
                RaisePropertyChanged("BatchLength");
                RaisePropertyChanged("LabelGS1");
            }
        }
        public int BatchLength
        {
            get
            {
                int RetVal = 0;
                if (!String.IsNullOrEmpty(_batchname))
                {
                    RetVal = _batchname.Length;
                }
                return RetVal;
            }
        }
        public int SerieLength
        {
            get { return _serielength; }
            set
            {
                _serielength = value;
                RaisePropertyChanged("SerieLength");
                RaisePropertyChanged("LabelGS1");
            }
        }
        public string VtoDate
        {
            get { return _vtodate; }
            set { _vtodate = value; RaisePropertyChanged("VtoDate"); }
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
                return Edl256.Helper.GS1Code(TraceCode);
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
                return Edl256.Helper.GS1Code(LabelCode, SerieLength, BatchLength);
            }
        }

        public int SerialID { get; set; }
        public int ProductID { get; set; }
        public int BatchID { get; set; }
        public bool Active { get; set; }
        public int StockID { get; set; }
        public string StockName { get; set; }
        public int WarehID { get; set; }
        public string WareHName { get; set; }
        public string Troquel { get; set; }
        public string BarCode { get; set; }
        public string Gtin { get; set; }
        public int UnitItem { get; set; }
        public string LaboratoryName { get; set; }
        public string DrugName { get; set; }
    }

    #endregion

    #region cmProdSerial
    public class cmProdSerial : Edl256.cmCRUD
    {
        private int _serialid;
        private int _productid;
        private string _productname;
        private string _detail;
        private int _batchid;
        private string _batchname;
        private string _vtodate;
        private bool? _active;
        private bool? _enabled;
        private int _stockid;
        private string _stockname;
        private int _warehid;
        private string _warehname;
        private string _tracecode;
        private string _labelcode;
        private string _doc;
        private int _ingid;
        private int _unititem;
        private bool? _sntinf;
        private bool? _labelled;
        private int _packid;
        private string _troquel;
        private string _barcode;
        private string _gtin;
        private int _serielength;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int SerialID
        {
            get { return _serialid; }
            set { _serialid = value; RaisePropertyChanged("SerialID"); }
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
        public string VtoDate
        {
            get { return _vtodate; }
            set { _vtodate = value; RaisePropertyChanged("VtoDate"); }
        }
        public int BatchID
        {
            get { return _batchid; }
            set { _batchid = value; RaisePropertyChanged("BatchID"); }
        }
        public string BatchName
        {
            get { return _batchname; }
            set
            {
                _batchname = value;
                RaisePropertyChanged("BatchName");
                RaisePropertyChanged("BatchLength");
                RaisePropertyChanged("LabelGS1");
            }
        }
        public int BatchLength
        {
            get
            {
                int RetVal = 0;
                if (!String.IsNullOrEmpty(_batchname))
                {
                    RetVal = _batchname.Length;
                }
                return RetVal;
            }
        }
        public int SerieLength
        {
            get { return _serielength; }
            set
            {
                _serielength = value;
                RaisePropertyChanged("SerieLength");
                RaisePropertyChanged("LabelGS1");
            }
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
        public int StockID
        {
            get { return _stockid; }
            set { _stockid = value; RaisePropertyChanged("StockID"); }
        }
        public string StockName
        {
            get { return _stockname; }
            set { _stockname = value; RaisePropertyChanged("StockName"); }
        }
        public int WarehID
        {
            get { return _warehid; }
            set { _warehid = value; RaisePropertyChanged("WarehID"); }
        }
        public string WareHName
        {
            get { return _warehname; }
            set { _warehname = value; RaisePropertyChanged("WareHName"); }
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
                return Edl256.Helper.GS1Code(TraceCode);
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
                return Edl256.Helper.GS1Code(LabelCode, SerieLength, BatchLength);
            }
        }
        public string Doc
        {
            get { return _doc; }
            set { _doc = value; RaisePropertyChanged("Doc"); }
        }
        public int IngID
        {
            get { return _ingid; }
            set { _ingid = value; RaisePropertyChanged("IngID"); }
        }
        public int UnitItem
        {
            get { return _unititem; }
            set { _unititem = value; RaisePropertyChanged("UnitItem"); }
        }
        public bool? SNTInf
        {
            get { return _sntinf; }
            set { _sntinf = value; RaisePropertyChanged("SNTInf"); }
        }
        public bool? Labelled
        {
            get { return _labelled; }
            set { _labelled = value; RaisePropertyChanged("Labelled"); }
        }
        public int PackID
        {
            get { return _packid; }
            set { _packid = value; RaisePropertyChanged("PackID"); }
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

        private string _laboratoryname;
        private string _drugname;
        public string LaboratoryName
        {
            get { return _laboratoryname; }
            set { _laboratoryname = value; RaisePropertyChanged("LaboratoryName"); }
        }
        public string DrugName
        {
            get { return _drugname; }
            set { _drugname = value; RaisePropertyChanged("DrugName"); }
        }

    }
    #endregion
}
