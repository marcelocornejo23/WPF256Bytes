using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Acreedores
{
    #region rfPayment
    public class rfPayment : Edl256.cmReps
    {
        #region Fields
        private int _supplierid;
        private int _invtypeid;
        private int _supptypeid;
        private int _provinceid;
        #endregion

        #region Properties
        public int SupplierID
        {
            get { return _supplierid; }
            set
            {
                _supplierid = value;
                RaisePropertyChanged("SupplierID");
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
        public int SuppTypeID
        {
            get { return _supptypeid; }
            set
            {
                _supptypeid = value;
                RaisePropertyChanged("SuppTypeID");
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
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string SuppTypeName { get; set; }
        public string InvTypeName { get; set; }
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
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string SuppTypeName { get; set; }
        public string InvTypeName { get; set; }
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
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string SuppTypeName { get; set; }
        public string InvTypeName { get; set; }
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
