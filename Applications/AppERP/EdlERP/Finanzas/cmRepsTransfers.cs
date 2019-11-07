using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP
{
    #region rfTransfer
    public class rfTransfer : Edl256.cmReps
    {
        public int BankID { get; set; }
        public int CustomerID { get; set; }
        public int SPersonID { get; set; }
        public int SupplierID { get; set; }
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
        public string Note { get; set; }
        public string Received { get; set; }
    }
    #endregion

    #region rpTransTBook
    public class rpTransTBook : rpTransTPend
    {
        public string DocO { get; set; }
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string CityName { get; set; }
        public string ProvCode { get; set; }
        public int SPersonID { get; set; }
        public string SPersonName { get; set; }
    }
    #endregion

    #region rpTransPBook
    public class rpTransPBook
    {
        public DateTime DocDate { get; set; }
        public DateTime RegDate { get; set; }
        public string DocI { get; set; }
        public string DocO { get; set; }
        public int BankID { get; set; }
        public string BankName { get; set; }
        public string Currency { get; set; }
        public string TTypeName { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
    }
    #endregion

    #region rpTransPSupp
    public class rpTransPSupp: rpTransPBook 
    {
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string CityName { get; set; }
        public string ProvCode { get; set; }
    }
    #endregion
}
