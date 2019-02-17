using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Acreedores
{
    #region rfPayment
    public class rfPayment : Edl256.cmReps
    {
        public int SupplierID { get; set; }
        public int InvTypeID { get; set; }
        public int SuppGroupID { get; set; }
        public int SuppTypeID { get; set; }
        public string ProvinceID { get; set; }
    }
    #endregion
}
