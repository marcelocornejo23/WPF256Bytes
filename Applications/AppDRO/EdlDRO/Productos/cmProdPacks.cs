using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region enProdPack
    public class enProdPack : Edl256.cmBaseINPC
    {
        public string LaboratoryName { get; set; }

        private string _productname;
        private string _detail;
        private DateTime _vtodate;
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
        public DateTime VtoDate
        {
            get { return _vtodate; }
            set { _vtodate = value; RaisePropertyChanged("VtoDate"); }
        }
        public int PackID { get; set; }
        public int ProductID { get; set; }
        public int BatchID { get; set; }
        public string BatchName { get; set; }
        public bool Active { get; set; }
        public bool Cancel { get; set; }
        public int StockID { get; set; }
        public string StockName { get; set; }
        public int WarehID { get; set; }
        public string WarehName { get; set; }
        public string LabelCode { get; set; }
        public int UnitPack { get; set; }
    }
    #endregion

    #region cmProdPack
    public class cmProdPack : Edl256.cmCRUD
    {
        private int _packid;
        private int _productid;
        private string _productname;
        private string _detail;
        private string _laboratoryname;
        private int _batchid;
        private string _batchname;
        private DateTime _vtodate;
        private bool? _active;
        private bool? _enabled;
        private bool? _cancel;
        private int _stockid;
        private string _stockname;
        private int _warehid;
        private string _warehname;
        private string _labelcode;
        private int _unitpack;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int PackID
        {
            get { return _packid; }
            set { _packid = value; RaisePropertyChanged("PackID"); }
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
        public string LaboratoryName
        {
            get { return _laboratoryname; }
            set { _laboratoryname = value; RaisePropertyChanged("LaboratoryName"); }
        }
        public DateTime VtoDate
        {
            get { return _vtodate; }
            set
            {
                _vtodate = value; RaisePropertyChanged("VtoDate");
                RaisePropertyChanged("LotDate");
            }
        }
        public string LotDate
        {
            get { return Edl256.Helper.ConvertToDD_MM_YY(VtoDate); }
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
        public bool? Cancel
        {
            get { return _cancel; }
            set { _cancel = value; RaisePropertyChanged("Cancel"); }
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
        public string WarehName
        {
            get { return _warehname; }
            set { _warehname = value; RaisePropertyChanged("WarehName"); }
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
                return Edl256.Helper.GS1Code(LabelCode);
            }
        }
        public int UnitPack
        {
            get { return _unitpack; }
            set { _unitpack = value; RaisePropertyChanged("UnitPack"); }
        }
    }
    #endregion

    #region ProdPackSerie
    public class dgProdPackSerie : Edl256.dgRow
    {
        private int _packid;
        private int _serialid;
        private string _tracecode;
        private string _labelcode;
        private int _serielength;
        private int _batchlength;
        private int _unititem;
        public int PackID
        {
            get { return _packid; }
            set { _packid = value; RaisePropertyChanged("PackID"); }
        }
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
                RaisePropertyChanged("LabelGS1");
            }
        }
        public int BatchLength
        {
            get { return _batchlength; }
            set
            {
                _batchlength = value;
                RaisePropertyChanged("BatchLength");
                RaisePropertyChanged("TraceGS1");
                RaisePropertyChanged("LabelGS1");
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
                    RetVal = Edl256.Helper.GS1Code(_tracecode);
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
                if (SerialID != 0 || !String.IsNullOrEmpty(_labelcode))
                {
                    RetVal = Edl256.Helper.GS1Code(_labelcode, SerieLength, BatchLength);
                }
                return RetVal;
            }
        }
        public int UnitItem
        {
            get { return _unititem; }
            set { _unititem = value; RaisePropertyChanged("UnitItem"); }
        }
    }
    #endregion
    public class cmCrudProdPack : cmProdPack
    {
        public Edl256.FullObservableCollection<dgProdPackSerie> Series = new Edl256.FullObservableCollection<dgProdPackSerie>();

        public cmCrudProdPack()
        {
            Series.CollectionChanged += Series_CollectionChanged;
        }

        private void Series_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQty");
        }
        public int SumQty
        {
            get { return Series.Where(x => x.SerialID != 0).Count(); }
        }

        #region SetPrinter
        public string PrintFormName;
        private string _prntrayname;
        public string PrnTrayName
        {
            get { return _prntrayname; }
            set { _prntrayname = value; RaisePropertyChanged("PrnTrayName"); }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Series != null) Series.Clear();
        }
        #endregion

        #region ChildrenQueryCondition
        public override string ChildrenQueryCondition()
        {
            string retval = "";
            for (int i = 0; i < Series.Count; i++)
            {
                if (!String.IsNullOrEmpty(Series[i].LabelCode))
                {
                    retval = "LabelCode='" + Series[i].LabelCode.ToString() + "'";
                    break;
                }
            }
            return retval;
        }
        #endregion
    }
}
