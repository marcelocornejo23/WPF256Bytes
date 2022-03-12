using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    #region rfStockExp
    public class rfStockExp : Edl256.cmReps
    {
        public int StockID { get; set; }
        public int WarehID { get; set; }
        public int LaboratoryID { get; set; }
        public int DrugID { get; set; }
        public int PTypeID { get; set; }
        public int CTempID { get; set; }
        public int ProductID { get; set; }
    }
    #endregion

    #region rpStockExpPro
    public class rpStockExpPro : Edl256.cmBaseINPC
    {
        private int _productid;
        private string _productname;
        private string _detail;
        private string _batch;
        private string _expdate="";
        private int _units;
        private int _stockid;
        private string _stockname;
        private int _warehid;
        private string _warehname;
        private int _warehord;
        private string _laboratoryname;
        private string _drugname;
        private string _ptypename;
        public int ProductID
        {
            get { return _productid; }
            set { _productid = value; RaisePropertyChanged("ProductID"); }
        }
        public string ProductName
        {
            get { return _productname; }
            set { _productname = value; RaisePropertyChanged("ProductName"); }
        }
        public string Detail
        {
            get { return _detail; }
            set { _detail = value; RaisePropertyChanged("Detail"); }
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
        public int WarehOrd
        {
            get { return _warehord; }
            set { _warehord = value; RaisePropertyChanged("WarehOrd"); }
        }
        public int Units
        {
            get { return _units; }
            set { _units = value; RaisePropertyChanged("Units"); }
        }
        public string Batch
        {
            get { return _batch; }
            set { _batch = value; RaisePropertyChanged("Batch"); }
        }
        public string ExpDate
        {
            get { return _expdate; }
            set { _expdate = value; RaisePropertyChanged("ExpDate"); }
        }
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
        public string PTypeName
        {
            get { return _ptypename; }
            set { _ptypename = value; RaisePropertyChanged("PTypeName"); }
        }

        #region Temperatura
        private int _ctempid;
        private string _ctempname;
        public int CTempID
        {
            get { return _ctempid; }
            set
            {
                _ctempid = value;
                RaisePropertyChanged("CTempID");
                RaisePropertyChanged("CTempLet");
            }
        }
        public string CTempName
        {
            get { return _ctempname; }
            set
            {
                _ctempname = value;
                RaisePropertyChanged("CTempName");
                RaisePropertyChanged("CTempLet");
            }
        }
        public string CTempLet
        {
            get
            {
                string RetVal = "";
                switch (_ctempid)
                {
                    case 1:
                        RetVal = "";
                        break;
                    case 2:
                        RetVal = "(F)";
                        break;
                    case 3:
                        RetVal = "(C)";
                        break;
                    default:
                        if (!String.IsNullOrEmpty(_ctempname))
                            RetVal = _ctempname.Substring(0, 1);
                        break;
                }
                return RetVal;
            }
        }
        #endregion
    }
    #endregion

    #region rpStockExpSer
    public class rpStockExpSer : rpStockExpPro
    {
        private string _tracecode;
        private string _labelcode;
        public string TraceCode
        {
            get { return _tracecode; }
            set { _tracecode = value; RaisePropertyChanged("TraceCode");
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
            set { _labelcode = value; RaisePropertyChanged("LabelCode"); }
        }
    }
    #endregion
}
