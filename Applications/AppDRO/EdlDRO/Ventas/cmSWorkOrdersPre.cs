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
        private int _workid;
        private int _invtypeid;
        private int _customerid;
        private int _agentid;
        private DateTime _prndate;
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
            set { _prndate = value; RaisePropertyChanged("PreDate"); }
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
        public Edl256.FullObservableCollection<dgWorkOrderPre> Detail = new Edl256.FullObservableCollection<dgWorkOrderPre>();

        #region ResetList
        public override void ResetList()
        {
            if (Detail != null) Detail.Clear();
        }
        #endregion
    }
}
