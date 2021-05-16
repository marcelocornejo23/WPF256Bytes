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
            set { _workid = value; RaisePropertyChanged("WorkID"); }
        }
        public int InvTypeID
        {
            get { return _invtypeid; }
            set { _invtypeid = value; RaisePropertyChanged("InvTypeID"); }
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
        public int PrepType
        {
            get { return _preptype; }
            set { _preptype = value; RaisePropertyChanged("PrepType"); }
        }
        public int ColdType
        {
            get { return _coldtype; }
            set { _coldtype = value; RaisePropertyChanged("ColdType"); }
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
            set { _prnnum = value; RaisePropertyChanged("PrnNum"); }
        }
        public string PrnUser
        {
            get { return _prnuser; }
            set { _prnuser = value; RaisePropertyChanged("PrnUser"); }
        }
        public DateTime PrnDate
        {
            get { return _prndate; }
            set { _prndate = value; RaisePropertyChanged("PrnDate"); }
        }
        public string PreUser
        {
            get { return _preuser; }
            set { _preuser = value; RaisePropertyChanged("PreUser"); }
        }
        public DateTime PreDate
        {
            get { return _predate; }
            set { _predate = value; RaisePropertyChanged("PreDate"); }
        }
        #endregion

        #region Varios
        public string InvTypeName;
        public string CustomerName;
        public string AgentName;
        public string AgentProvCode;
        public string AgentCityName;
        public string CarrierName;
        #endregion
    }
    public class rgWorkOrderPrn: Edl256.cmBaseINPC
    {
        #region Fields
        private int _carrierid;
        private int _invtypeid;
        private int _scheduleid;
        private int _prnnum;
        private int _prnqty=20;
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
        #endregion
    }

    public class cmRegWorkOrderPrn: rgWorkOrderPrn
    {
        public Edl256.FullObservableCollection<dgWorkOrderPrn> Detail = new Edl256.FullObservableCollection<dgWorkOrderPrn>();

        #region ResetList
        public override void ResetList()
        {
            if (Detail != null) Detail.Clear();
        }
        #endregion
    }

}
