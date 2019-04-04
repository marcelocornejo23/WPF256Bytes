using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP
{
    #region rfBankBook
    public class rfBankBook : Edl256.cmReps
    {
        public int BankID { get; set; }
    }
    #endregion

    #region rpBankBookBal
    public class rpBankBookBal
    {
        public DateTime BankDate { get; set; }
        public string Descrip { get; set; }
        public int BankID { get; set; }
        public string BankName { get; set; }
        public int TypeID { get; set; }
        public string TypeName { get; set; }
        public decimal AmountDeb { get; set; }
        public decimal AmountCre { get; set; }
    }
    #endregion

    #region rpBankBookSum
    public class rpBankBookSum
    {
        public int BankID { get; set; }
        public string BankName { get; set; }
        public decimal AmountSal { get; set; }
    }
    #endregion
}
