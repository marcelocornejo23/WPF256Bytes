using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP
{
    #region rfCashBook
    public class rfCashBook : Edl256.cmReps
    {
        public int CashID { get; set; }
    }
    #endregion

    #region rpCashBookBal
    public class rpCashBookBal
    {
        public DateTime DocDate { get; set; }
        public string Descrip { get; set; }
        public int CashID { get; set; }
        public string CashName { get; set; }
        public decimal AmountDeb { get; set; }
        public decimal AmountCre { get; set; }
    }
    #endregion

    #region rpCashBookSum
    public class rpCashBookSum
    {
        public int CashID { get; set; }
        public string CashName { get; set; }
        public decimal AmountSal { get; set; }
    }
    #endregion
}
