using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP
{
    #region rfFinDocs
    public class rfFinDocs : Edl256.cmReps
    {
        public int CashID { get; set; }
        public int BankID { get; set; }
    }
    #endregion

    #region rpFinDocs
    public class rpFinDocs
    {
        public DateTime DocDate { get; set; }
        public string DocLet { get; set; }
        public string DocTyp { get; set; }
        public int DocPto { get; set; }
        public int DocNum { get; set; }
        public string StdID { get; set; }
        public int EntityID { get; set; }
        public string Description { get; set; }
        public string Note { get; set; }
        public decimal Amount { get; set; }
        public string Funds { get; set; }
    }
    #endregion
}
