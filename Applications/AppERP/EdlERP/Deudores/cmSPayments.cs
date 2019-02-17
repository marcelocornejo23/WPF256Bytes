using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Deudores
{
    #region rfPayment
    public class rfPayment : Edl256.cmReps
    {
        public int CustomerID { get; set; }
        public int InvTypeID { get; set; }
        public int CustGroupID { get; set; }
        public int CustTypeID { get; set; }
        public string ProvinceID { get; set; }
    }
    #endregion
}
