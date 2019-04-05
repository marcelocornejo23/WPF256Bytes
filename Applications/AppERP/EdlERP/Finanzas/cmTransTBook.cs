using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP
{
    #region rfTransTBook
    public class rfTransTBook : Edl256.cmReps
    {
        public int CustomerID { get; set; }
    }
    #endregion

    #region rpTransTPend
    public class rpTransTPend
    {
        public DateTime BankDate { get; set; }
        public string DocI { get; set; }
        public int BankID { get; set; }
        public string BankName { get; set; }
        public string Currency { get; set; }
        public int TTypeID { get; set; }
        public string TTypeName { get; set; }
        public decimal Amount { get; set; }
    }
    #endregion

    #region rpTransTBook
    public class rpTransTBook : rpTransTPend
    {
        public string DocO { get; set; }
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string CityName { get; set; }
        public string ProvinceID { get; set; }
    }
    #endregion
}
