using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace EdlDRO.Ventas
{
    public class dgWorkOrderPrn: Edl256.dgRow
    {
        #region Fields
        private int _workid;
        private int _invtypeid;
        private int _factypeid;
        private int _facitemid;
        private int _customerid;
        private int _agentid;
        private int _carrierid;
        private int _stockid;
        private int _preptype;
        private int _coldtype;
        private int _priority;
        private string _creuser;
        private DateTime _credate;
        private int _prnnum;
        private string _prnuser;
        private DateTime _prndate;
        private string _preuser;
        private DateTime _predate;
        #endregion

        #region Properties
        public int WorkID
        {
            get { return _workid; }
            set { _workid = value; RaisePropertyChanged("WorkID");
                RaisePropertyChanged("WorkNum");
            }
        }
        public int InvTypeID
        {
            get { return _invtypeid; }
            set { _invtypeid = value; RaisePropertyChanged("InvTypeID");
                RaisePropertyChanged("WorkNum");
            }
        }
        public int FacTypeID
        {
            get { return _factypeid; }
            set { _factypeid = value; RaisePropertyChanged("FacTypeID"); }
        }
        public int FacItemID
        {
            get { return _facitemid; }
            set { _facitemid = value; RaisePropertyChanged("FacItemID"); }
        }
        public int CustomerID
        {
            get { return _customerid; }
            set { _customerid = value; RaisePropertyChanged("CustomerID"); }
        }
        public int AgentID
        {
            get { return _agentid; }
            set { _agentid = value; RaisePropertyChanged("AgentID"); }
        }
        public int CarrierID
        {
            get { return _carrierid; }
            set { _carrierid = value; RaisePropertyChanged("CarrierID"); }
        }
        public int StockID
        {
            get { return _stockid; }
            set { _stockid = value; RaisePropertyChanged("StockID"); }
        }
        public int PrepType
        {
            get { return _preptype; }
            set { _preptype = value; RaisePropertyChanged("PrepType"); }
        }
        public int ColdType
        {
            get { return _coldtype; }
            set { _coldtype = value; RaisePropertyChanged("ColdType");
                RaisePropertyChanged("Flag1");
            }
        }
        public int Priority
        {
            get { return _priority; }
            set { _priority = value; RaisePropertyChanged("Priority"); }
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
        public int PrnNum
        {
            get { return _prnnum; }
            set { _prnnum = value; RaisePropertyChanged("PrnNum");
                RaisePropertyChanged("Flag2");
            }
        }
        public string PrnUser
        {
            get { return _prnuser; }
            set { _prnuser = value; RaisePropertyChanged("PrnUser"); }
        }
        public DateTime PrnDate
        {
            get { return _prndate; }
            set { _prndate = value; RaisePropertyChanged("PrnDate");
                RaisePropertyChanged("PrnDateHour");
            }
        }
        public string PreUser
        {
            get { return _preuser; }
            set { _preuser = value; RaisePropertyChanged("PreUser");
                RaisePropertyChanged("Flag3");
            }
        }
        public DateTime PreDate
        {
            get { return _predate; }
            set { _predate = value; RaisePropertyChanged("PreDate");
                RaisePropertyChanged("PreDateHour");
            }
        }
        #endregion

        #region Varios
        private string _invtypename;
        private string _customername;
        private string _agentname;
        private string _agentgln;
        private string _agentaddress;
        private string _agentprovcode;
        private string _agentcityname;
        private string _carriername;
        private string _stockname;
        public string InvTypeName
        {
            get { return _invtypename; }
            set { _invtypename = value; RaisePropertyChanged("InvTypeName"); }
        }
        public string CustomerName
        {
            get { return _customername; }
            set { _customername = value; RaisePropertyChanged("CustomerName"); }
        }
        public string AgentName
        {
            get { return _agentname; }
            set { _agentname = value; RaisePropertyChanged("AgentName"); }
        }
        public string AgentGln
        {
            get { return _agentgln; }
            set { _agentgln = value; RaisePropertyChanged("AgentGln"); }
        }
        public string AgentAddress
        {
            get { return _agentaddress; }
            set { _agentaddress = value; RaisePropertyChanged("AgentAddress"); }
        }
        public string AgentCityName
        {
            get { return _agentcityname; }
            set { _agentcityname = value; RaisePropertyChanged("AgentCityName"); }
        }
        public string AgentProvCode
        {
            get { return _agentprovcode; }
            set { _agentprovcode = value; RaisePropertyChanged("AgentProvCode"); }
        }
        public string CarrierName
        {
            get { return _carriername; }
            set { _carriername = value; RaisePropertyChanged("CarrierName"); }
        }
        public string StockName
        {
            get { return _stockname; }
            set { _stockname = value; RaisePropertyChanged("StockName"); }
        }
        #endregion

        #region Flags
        public string WorkNum
        {
            get { return Edl256.Helper.StrZero(InvTypeID, 3) + Edl256.Helper.StrZero(WorkID, 10); }
        }
        public string PrnDateHour
        {
            get { return Edl256.Helper.DateToDD_MM_YY_HH_MM_SS(PrnDate); }
        }
        public string PreDateHour
        {
            get { return Edl256.Helper.DateToDD_MM_YY_HH_MM_SS(PreDate); }
        }
        public string Flag1
        {
            get { return ColdType>1 ? "blue" : ""; }
        }
        public string Flag2
        {
            get { return PrnNum>0 ? "gray" : ""; }
        }
        public string Flag3
        {
            get { return !String.IsNullOrEmpty(PreUser) ? "gray" : ""; }
        }
        #endregion
    }

    public class enWorkOrderPrn 
    {
        public int WorkID;

        #region Products
        public string Location;
        public int ProductID;
        public bool Automated;
        public string ExpDate;
        public string ProductName;
        public string Detail;
        public bool Cold;
        public string LaboratoryName;
        public int Quantity;
        #endregion
    }

    public class rgWorkOrderPrn: Edl256.cmBaseINPC
    {
        #region Fields
        private int _carrierid;
        private int _invtypeid;
        private int _scheduleid;
        private int _prnnum;
        private int _prnqty;
        private string _printerdoc;
        #endregion

        #region Properties
        public int CarrierID
        {
            get { return _carrierid; }
            set { _carrierid = value; RaisePropertyChanged("CarrierID"); }
        }
        public int InvTypeID
        {
            get { return _invtypeid; }
            set { _invtypeid = value; RaisePropertyChanged("InvTypeID"); }
        }
        public int ScheduleID
        {
            get { return _scheduleid; }
            set { _scheduleid = value; RaisePropertyChanged("ScheduleID"); }
        }
        public int PrnNum
        {
            get { return _prnnum; }
            set { _prnnum = value; RaisePropertyChanged("PrnNum"); }
        }
        public int PrnQty
        {
            get { return _prnqty; }
            set { _prnqty = value; RaisePropertyChanged("PrnQty"); }
        }
        public string PrinterDoc
        {
            get { return _printerdoc; }
            set { _printerdoc = value; RaisePropertyChanged("PrinterDoc"); }
        }
        #endregion
    }

    public class cmRegWorkOrderPrn: rgWorkOrderPrn
    {
        public Edl256.FullObservableCollection<dgWorkOrderPrn> Detail = new Edl256.FullObservableCollection<dgWorkOrderPrn>();
        public List<enWorkOrderPrn> Products = new List<enWorkOrderPrn>();

        #region ResetList
        public override void ResetList()
        {
            if (Detail != null) Detail.Clear();
            if (Products != null) Products.Clear();
        }
        #endregion
    }
}
