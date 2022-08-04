using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    #region rfStockProduct
    public class rfStockProduct : Edl256.cmReps
    {
        public int StockID { get; set; }
        public int WarehID { get; set; }
        public int LaboratoryID { get; set; }
        public int DrugID { get; set; }
        public int PTypeID { get; set; }
        public int CTempID { get; set; }

        private int _productid;
        private int _batchid;
        public int ProductID
        {
            get { return _productid; }
            set
            {
                _productid = value; RaisePropertyChanged("ProductID");
                if (_productid == 0)
                {
                    _batchid = 0;
                    RaisePropertyChanged("BatchID");
                }
            }
        }
        public int BatchID
        {
            get { return _batchid; }
            set { _batchid = value; RaisePropertyChanged("BatchID"); }
        }
    }
    #endregion

    #region rpStockUniPro
    public class rpStockUniPro : Edl256.cmBaseINPC
    {
        private int _productid;
        private string _productname;
        private string _detail;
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
                        RetVal = "F";
                        break;
                    case 3:
                        RetVal = "C";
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

    #region rpStockUniExp
    public class rpStockUniExp: rpStockUniPro
    {
        private string _expdate="";
        public string ExpDate
        {
            get { return _expdate; }
            set { _expdate = value; RaisePropertyChanged("ExpDate"); }
        }
    }
    #endregion

    #region rpStockUniBat
    public class rpStockUniBat : rpStockUniExp
    {
        private string _batchname;
        public string BatchName
        {
            get { return _batchname; }
            set { _batchname = value; RaisePropertyChanged("BatchName"); }
        }
    }
    #endregion

    #region rpStockValPro
    public class rpStockValPro : Edl256.cmBaseINPC
    {
        private int _productid;
        private string _productname;
        private string _detail;
        private int _units;
        private int _stockid;
        private string _stockname;
        private int _warehord;
        private int _warehid;
        private string _warehname;
        private string _laboratoryname;
        private string _drugname;
        private string _ptypename;
        private decimal _pprice;
        private decimal _uprice;
        private decimal _dprice;
        private decimal _lastcost;
        private decimal _averagecost;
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
        public int WarehOrd
        {
            get { return _warehord; }
            set { _warehord = value; RaisePropertyChanged("WarehOrd"); }
        }
        public string WarehName
        {
            get { return _warehname; }
            set { _warehname = value; RaisePropertyChanged("WarehName"); }
        }
        public int Units
        {
            get { return _units; }
            set { _units = value; RaisePropertyChanged("Units"); }
        }
        public decimal PPrice
        {
            get { return _pprice; }
            set { _pprice = value; RaisePropertyChanged("PPrice"); }
        }
        public decimal UPrice
        {
            get { return _uprice; }
            set { _uprice = value; RaisePropertyChanged("UPrice"); }
        }
        public decimal DPrice
        {
            get { return _dprice; }
            set { _dprice = value; RaisePropertyChanged("DPrice"); }
        }
        public decimal LastCost
        {
            get { return _lastcost; }
            set { _lastcost = value; RaisePropertyChanged("LastCost"); }
        }
        public decimal AverageCost
        {
            get { return _averagecost; }
            set { _averagecost = value; RaisePropertyChanged("AverageCost"); }
        }
        public decimal TotPPrice
        {
            get
            {
                decimal RetVal = Math.Round(_units * _pprice, 2);
                return RetVal;
            }
        }
        public decimal TotUPrice
        {
            get
            {
                decimal RetVal = Math.Round(_units * _uprice, 2);
                return RetVal;
            }
        }
        public decimal TotDPrice
        {
            get
            {
                decimal RetVal = Math.Round(_units * _dprice, 2);
                return RetVal;
            }
        }
        public decimal TotLastCost
        {
            get
            {
                decimal RetVal = Math.Round(_units * _lastcost, 2);
                return RetVal;
            }
        }
        public decimal TotAverageCost
        {
            get
            {
                decimal RetVal = Math.Round(_units * _averagecost, 2);
                return RetVal;
            }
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
                        RetVal = "F";
                        break;
                    case 3:
                        RetVal = "C";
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

    #region rpStockValExp
    public class rpStockValExp : rpStockValPro
    {
        private string _expdate="";
        public string ExpDate
        {
            get { return _expdate; }
            set { _expdate = value; RaisePropertyChanged("ExpDate"); }
        }
    }
    #endregion

    #region rpStockValBat
    public class rpStockValBat : rpStockValExp
    {
        private string _batchname;
        public string BatchName
        {
            get { return _batchname; }
            set { _batchname = value; RaisePropertyChanged("BatchName"); }
        }
    }
    #endregion

    #region rpStockMovPro
    public class rpStockMovPro : Edl256.cmBaseINPC
    {
        private DateTime _upddate;
        private string _upduser;
        private int _docid;
        private string _doc;
        private int _productid;
        private string _productname;
        private string _detail;
        private int _batchid;
        private string _batchname;
        private string _expdate="";
        private int _quantity;
        private int _stockid;
        private string _stockname;
        private int _warehid;
        private string _warehname;
        private string _doclet;
        private string _doctip;
        private int _docpto;
        private int _docnum;
        private int _entityid;
        private string _entityname;
        private int _agentid;
        private string _agentname;
        public DateTime UpdDate
        {
            get { return _upddate; }
            set { _upddate = value; RaisePropertyChanged("UpdDate"); }
        }
        public string UpdUser
        {
            get { return _upduser; }
            set { _upduser = value; RaisePropertyChanged("UpdUser"); }
        }
        public int DocID
        {
            get { return _docid; }
            set { _docid = value; RaisePropertyChanged("DocID"); }
        }
        public string Doc
        {
            get { return _doc; }
            set { _doc = value; RaisePropertyChanged("Doc"); }
        }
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
        public string ExpDate
        {
            get { return _expdate; }
            set { _expdate = value; RaisePropertyChanged("ExpDate"); }
        }
        public int Quantity
        {
            get { return _quantity; }
            set { _quantity = value; RaisePropertyChanged("Quantity"); }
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
        public string DocLet
        {
            get { return _doclet; }
            set
            {
                _doclet = value;
                RaisePropertyChanged("DocLet");
                RaisePropertyChanged("Document");
            }
        }
        public string DocTip
        {
            get { return _doctip; }
            set
            {
                _doctip = value;
                RaisePropertyChanged("DocTip");
                RaisePropertyChanged("Document");
            }
        }
        public int DocPto
        {
            get { return _docpto; }
            set
            {
                _docpto = value;
                RaisePropertyChanged("DocPto");
                RaisePropertyChanged("Document");
            }
        }
        public int DocNum
        {
            get { return _docnum; }
            set
            {
                _docnum = value;
                RaisePropertyChanged("DocNum");
                RaisePropertyChanged("Document");
            }
        }

        public string Document
        {
            get
            {
                string retval = "";
                if (_docnum > 0)
                {
                    if (!string.IsNullOrEmpty(_doctip))
                        retval = _doctip.Trim() + "-";
                    if (!string.IsNullOrEmpty(_doclet))
                        retval = retval + _doclet.Trim() + "-";
                    if (_docpto != 0)
                        retval = retval + Edl256.Helper.StrZero(_docpto, 5) + "-";
                    if (_docnum != 0)
                        retval = retval + Edl256.Helper.StrZero(_docnum, 8);
                }
                return retval;
            }
        }
        public int EntityID
        {
            get { return _entityid; }
            set { _entityid = value; RaisePropertyChanged("EntityID"); }
        }
        public string EntityName
        {
            get { return _entityname; }
            set { _entityname = value; RaisePropertyChanged("EntityName"); }
        }
        public int AgentID
        {
            get { return _agentid; }
            set { _agentid = value; RaisePropertyChanged("AgentID"); }
        }
        public string AgentName
        {
            get { return _agentname; }
            set { _agentname = value; RaisePropertyChanged("AgentName"); }
        }
    }
    #endregion
}
