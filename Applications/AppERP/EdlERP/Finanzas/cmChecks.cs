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
    }
    #endregion    
}
