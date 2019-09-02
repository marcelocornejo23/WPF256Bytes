using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Deudores
{
    #region rfAccount
    public class rfAccount : Edl256.cmReps
    {
        public int CustomerID { get; set; }
        public int PayTypeID { get; set; }
        public int CustGroupID { get; set; }
        public int SPersonID { get; set; }
        public int CustTypeID { get; set; }
        public int ProvinceID { get; set; }
    }
    #endregion

    #region rpAccountPen
    public class rpAccountPen
    {
        public DateTime DocDate { get; set; }
        public string Doc { get; set; }
        public DateTime ExpDate { get; set; }
        public int ExpDays { get; set; }
        public string Note { get; set; }
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public int CustInvID { get; set; }
        public string SubAccount { get; set; }
        public int SPersonID { get; set; }
        public string SPersonName { get; set; }
        public string CustTypeName { get; set; }
        public string CityName { get; set; }
        public int ProvinceID { get; set; }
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
        public DateTime ExpDate { get; set; }
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public int CustInvID { get; set; }
        public string SubAccount { get; set; }
        public string SPersonName { get; set; }
        public string CustTypeName { get; set; }
        public string CityName { get; set; }
        public int ProvinceID { get; set; }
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
        public int SPersonID { get; set; }
        public string SPersonName { get; set; }
        public int CustTypeID { get; set; }
        public string CustTypeName { get; set; }
        public string CityName { get; set; }
        public int ProvinceID { get; set; }
        public string ProvCode { get; set; }
        public string ProvinceName { get; set; }
        public decimal AmountSal { get; set; }
    }
    #endregion
}
