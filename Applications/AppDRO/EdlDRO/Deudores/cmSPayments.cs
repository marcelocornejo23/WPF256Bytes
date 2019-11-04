using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Deudores
{
    #region rfPayment
    public class rfPayment : Edl256.cmReps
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

    #region rpPaymentDet
    public class rpPaymentDet
    {
        public DateTime DocDate { get; set; }
        public string DocLet { get; set; }
        public string DocTyp { get; set; }
        public int DocPto { get; set; }
        public int DocNum { get; set; }
        public string StdID { get; set; }
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public int SPersonID { get; set; }
        public string SPersonName { get; set; }
        public string CustTypeName { get; set; }
        public string CityName { get; set; }
        public int ProvinceID { get; set; }
        public string ProvCode { get; set; }
        public string ProvinceName { get; set; }
        public decimal Amount { get; set; }
    }
    #endregion

    #region rpPaymentSum
    public class rpPaymentSum
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public int SPersonID { get; set; }
        public string SPersonName { get; set; }
        public int CustTypeID { get; set; }
        public string CustTypeName { get; set; }
        public string CityName { get; set; }
        public int ProvinceID { get; set; }
        public string ProvCode { get; set; }
        public string ProvinceName { get; set; }
        public decimal Amount { get; set; }
    }
    #endregion

    #region rpPaymentMen
    public class rpPaymentMen
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public int SPersonID { get; set; }
        public string SPersonName { get; set; }
        public int CustTypeID { get; set; }
        public string CustTypeName { get; set; }
        public string CityName { get; set; }
        public int ProvinceID { get; set; }
        public string ProvCode { get; set; }
        public string ProvinceName { get; set; }
        public decimal ENE { get; set; }
        public decimal FEB { get; set; }
        public decimal MAR { get; set; }
        public decimal ABR { get; set; }
        public decimal MAY { get; set; }
        public decimal JUN { get; set; }
        public decimal JUL { get; set; }
        public decimal AGO { get; set; }
        public decimal SEP { get; set; }
        public decimal OCT { get; set; }
        public decimal NOV { get; set; }
        public decimal DIC { get; set; }
    }
    #endregion
}
