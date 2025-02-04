using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Deudores
{
    #region dgAccount
    public class dgAccount : Edl256.dgRow
    {
        private int _docid;
        private string _doc;
        private int _customerid;
        private DateTime _docdate;
        private DateTime _duedate;
        private int _duedays;
        private decimal _amountdoc;
        private decimal _amountpay;
        private decimal _amountpan;
        private string _state;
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
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        public DateTime DueDate
        {
            get { return _duedate; }
            set { _duedate = value; RaisePropertyChanged("DueDate"); }
        }
        public int DueDays
        {
            get { return _duedays; }
            set { _duedays = value; RaisePropertyChanged("DueDays"); }
        }
        public int CustomerID
        {
            get { return _customerid; }
            set { _customerid = value; RaisePropertyChanged("CustomerID"); }
        }
        public decimal AmountDoc
        {
            get { return _amountdoc; }
            set
            {
                _amountdoc = value;
                RaisePropertyChanged("AmountDoc");
                RaisePropertyChanged("AmountDeu");
            }
        }
        public decimal AmountPay
        {
            get { return _amountpay; }
            set
            {
                _amountpay = value;
                RaisePropertyChanged("AmountPay");
                RaisePropertyChanged("AmountDeu");
            }
        }
        public decimal AmountPan
        {
            get { return _amountpan; }
            set
            {
                _amountpan = value;
                RaisePropertyChanged("AmountPan");
                RaisePropertyChanged("AmountDeu");
            }
        }
        public decimal AmountDeu
        {
            get { return AmountDoc - AmountPay - AmountPan; }
        }
        public string State
        {
            get { return _state; }
            set { _state = value; RaisePropertyChanged("State"); }
        }

        public string StateName
        {
            get
            {
                string retval = "";
                switch (_state)
                {
                    case " ":
                        retval = "PENDIENTE";
                        break;
                    case "C":
                        retval = "CONVOCATORIA";
                        break;
                    case "G":
                        retval = "GESTION";
                        break;
                    case "R":
                        retval = "REVISION";
                        break;
                    case "Q":
                        retval = "PERDIDA";
                        break;
                }
                return retval;
            }
        }
        public string Flag
        {
            get { return _state; }
        }
    }
    #endregion

    #region rfAccount
    public class rfAccount : Edl256.cmReps
    {
        #region Fields
        private int _customerid;
        private int _invtypeid;
        private int _spersonid;
        private int _custtypeid;
        private int _provinceid;
        #endregion

        #region Properties
        public int CustomerID
        {
            get { return _customerid; }
            set
            {
                _customerid = value;
                RaisePropertyChanged("CustomerID");
                IsParamsChanged = true;
            }
        }
        public int InvTypeID
        {
            get { return _invtypeid; }
            set
            {
                _invtypeid = value;
                RaisePropertyChanged("InvTypeID");
                IsParamsChanged = true;
            }
        }
        public int SPersonID
        {
            get { return _spersonid; }
            set
            {
                _spersonid = value;
                RaisePropertyChanged("SPersonID");
                IsParamsChanged = true;
            }
        }
        public int CustTypeID
        {
            get { return _custtypeid; }
            set
            {
                _custtypeid = value;
                RaisePropertyChanged("CustTypeID");
                IsParamsChanged = true;
            }
        }
        public int ProvinceID
        {
            get { return _provinceid; }
            set
            {
                _provinceid = value;
                RaisePropertyChanged("ProvinceID");
                IsParamsChanged = true;
            }
        }
        #endregion
    }
    #endregion

    #region rpAccountPen
    public class rpAccountPen
    {
        public DateTime DocDate { get; set; }
        public string Doc { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime FinDate { get; set; }
        public DateTime TolDate { get; set; }
        public int DueDays { get; set; }
        public int DaysCre { get; set; }
        public int DaysTol { get; set; }
        public string DaysPlz { get; set; }
        public string Note { get; set; }
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public int CustInvID { get; set; }
        public string SubAccount { get; set; }
        public string InvTypeName { get; set; }
        public int SPersonID { get; set; }
        public string SPersonName { get; set; }
        public string CustTypeName { get; set; }
        public string CityName { get; set; }
        public string ProvCode { get; set; }
        public string ProvinceName { get; set; }
        public decimal AmountDoc { get; set; }
        public decimal AmountPay { get; set; }
        public decimal DiscFinc { get; set; }
        public decimal AmountFin { get; set; }
        public decimal AmountDeu { get; set; }
     }
    #endregion

    #region rpAccountBal
    public class rpAccountBal
    {
        public DateTime DocDate { get; set; }
        public string Doc { get; set; }
        public string Note { get; set; }
        public DateTime DueDate { get; set; }
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public int CustInvID { get; set; }
        public string SubAccount { get; set; }
        public string InvTypeName { get; set; }
        public string SPersonName { get; set; }
        public string CustTypeName { get; set; }
        public string CityName { get; set; }
        public string ProvCode { get; set; }
        public string ProvinceName { get; set; }
        public decimal AmountDeb { get; set; }
        public decimal AmountHab { get; set; }
    }
    #endregion

    #region rpAccountSum
    public class rpAccountSum
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string InvTypeName { get; set; }
        public string SPersonName { get; set; }
        public string CustTypeName { get; set; }
        public string CityName { get; set; }
        public string ProvCode { get; set; }
        public string ProvinceName { get; set; }
        public decimal AmountSal { get; set; }
    }
    #endregion
}
