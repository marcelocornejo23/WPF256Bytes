using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP
{
    #region rfCheck
    public class rfCheck : Edl256.cmReps
    {
        public int CustomerID { get; set; }
        public int SupplierID { get; set; }
        public int BankID { get; set; }
        public int BantID { get; set; }
        public int CityID { get; set; }
    }
    #endregion

    #region rpCheckBook
    public class rpCheckBook
    {
        public DateTime CreDate { get; set; }
        public DateTime CheckDate { get; set; }
        public string CheckNum { get; set; }
        public int BankID { get; set; }
        public string BankName { get; set; }
        public string CityName { get; set; }
        public string ProvCode { get; set; }
        public int EntityID { get; set; }
        public string EntityName { get; set; }
        public string EntityCityName { get; set; }
        public string EntityProvCode { get; set; }
        public string BankAccount { get; set; }
        public string BTypeName { get; set; }
        public decimal Amount { get; set; }
        public string DocI { get; set; }
        public string DocO { get; set; }
        public string DocD { get; set; }
    }
    #endregion
}
