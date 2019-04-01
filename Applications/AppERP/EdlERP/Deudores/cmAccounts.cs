using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Deudores
{
    #region rpAccountPen
    public class rpAccountPen
    {
        public DateTime DocDate { get; set; }
        public string DocLet { get; set; }
        public string Doc { get; set; }
        public int DocPto { get; set; }
        public int DocNum { get; set; }
        public string StdID { get; set; }
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string SubAccountName { get; set; }
        public string CustTypeName { get; set; }
        public string CityName { get; set; }
        public string ProvinceID { get; set; }
        public string ProvinceName { get; set; }
        public decimal AmountDoc { get; set; }
        public decimal AmountPay { get; set; }
        public decimal AmountDeu { get; set; }
    }
    #endregion

    #region rpAccountSum
    public class rpAccountSum
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public int InvTypeID { get; set; }
        public string InvTypeName { get; set; }
        public int CustTypeID { get; set; }
        public string CustTypeName { get; set; }
        public string CityName { get; set; }
        public string ProvinceID { get; set; }
        public string ProvinceName { get; set; }
        public decimal Amount { get; set; }
    }
    #endregion
}
