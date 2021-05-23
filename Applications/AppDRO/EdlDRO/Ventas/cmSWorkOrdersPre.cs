using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace EdlDRO.Ventas
{
    public class dgWorkOrderPre: Edl256.dgRow
    {
        #region Fields
        private string _worknum;
        private string _customername;
        #endregion

        #region Properties
        public string WorkNum
        {
            get { return _worknum; }
            set { _worknum = value; RaisePropertyChanged("WorkNum");
                RaisePropertyChanged("InvTypeID");
                RaisePropertyChanged("WorkID");
            }
        }
        public int InvTypeID
        {
            get
            {
                int RetVal=0;
                if (!String.IsNullOrEmpty(WorkNum) && WorkNum.Length == 13)
                    RetVal = Convert.ToInt32(WorkNum.Substring(0, 3));
                return RetVal;
            }
        }
        public int WorkID
        {
            get
            {
                int RetVal = 0;
                if (!String.IsNullOrEmpty(WorkNum) && WorkNum.Length == 13)
                    RetVal = Convert.ToInt32(WorkNum.Substring(3, 10));
                return RetVal;
            }
        }
        public string CustomerName
        {
            get { return _customername; }
            set { _customername = value; RaisePropertyChanged("CustomerName"); }
        }
        #endregion

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return WorkID.ToString();
            }
        }
        #endregion
    }
    public class cmWorkOrderPre: Edl256.dgRow
    {
        #region Fields
        private int _workid;
        private int _invtypeid;
        private int _customerid;
        private int _agentid;
        private DateTime _prndate;
        private int _qtyprn;
        private int _qtypre;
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
        public DateTime PrnDate
        {
            get { return _prndate; }
            set { _prndate = value; RaisePropertyChanged("PrnDate");
                RaisePropertyChanged("PrnDateHour");
            }
        }
        public int QtyPrn
        {
            get { return _qtyprn; }
            set { _qtyprn = value; RaisePropertyChanged("QtyPrn");
                RaisePropertyChanged("QtyPrn");
                RaisePropertyChanged("QtyFal");
                RaisePropertyChanged("Flag");
            }
        }
        public int QtyPre
        {
            get { return _qtypre; }
            set
            {
                _qtypre = value; RaisePropertyChanged("QtyPre");
                RaisePropertyChanged("QtyPre");
                RaisePropertyChanged("QtyFal");
                RaisePropertyChanged("Flag");
            }
        }
        public int QtyFal
        {
            get { return QtyPrn - QtyPre; }
        }
        public string WorkNum
        {
            get { return Edl256.Helper.StrZero(InvTypeID, 3) + Edl256.Helper.StrZero(WorkID, 10); }
        }
        public string PrnDateHour
        {
            get { return Edl256.Helper.DateToDD_MM_YY_HH_MM_SS(PrnDate); }
        }
        public string Flag
        {
            get
            {
                return QtyPrn > QtyPre ? "red" : "";
            }
        }
        #endregion

        #region Varios
        private string _invtypename;
        private string _customername;
        private string _agentname;
        private string _agentprovcode;
        private string _agentcityname;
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
        #endregion
    }

    public class cmRegWorkOrderPre: Edl256.cmBaseINPC
    {
        private int _userid;
        public int UserID
        {
            get { return _userid; }
            set { _userid = value; RaisePropertyChanged("UserID"); }
        }

        public string UserLog = "";

        public Edl256.FullObservableCollection<cmWorkOrderPre> Orders = new Edl256.FullObservableCollection<cmWorkOrderPre>();
        public Edl256.FullObservableCollection<dgWorkOrderPre> Detail = new Edl256.FullObservableCollection<dgWorkOrderPre>();
        public cmRegWorkOrderPre()
        {
            Orders.CollectionChanged += Orders_CollectionChanged;
        }
        private void Orders_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumQtyPrn");
            RaisePropertyChanged("SumQtyPre");
            RaisePropertyChanged("SumQtyFal");
        }

        #region SubTotales
        public int SumQtyPrn
        {
            get { return Orders.Select(x => x.QtyPrn).Sum(); }
        }
        public int SumQtyPre
        {
            get { return Orders.Select(x => x.QtyPre).Sum(); }
        }
        public int SumQtyFal
        {
            get { return Orders.Select(x => x.QtyPrn - x.QtyPre).Sum(); }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Orders != null) Orders.Clear();
            if (Detail != null) Detail.Clear();
        }
        #endregion
    }
}
