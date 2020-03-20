using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Deudores
{
    #region enLimCreDocs
    public class enLimCreDocs
    {
        public DateTime DocDate { get; set; }
        public int CustomerID { get; set; }
        public string Doc { get; set; }
        public string DocLet { get; set; }
        public int DocPto { get; set; }
        public int DocNum { get; set; }
        public decimal AmountInv { get; set; }
        public decimal AmountCre { get; set; }
        public decimal AmountVal { get; set; }
        public decimal AmountPen { get; set; }
        public decimal AmountPev { get; set; }
        public decimal PerTol { get; set; }
        public string UpdUser { get; set; }
    }
    #endregion

    #region rpLimCreDocs
    public class rpLimCreDocs : Edl256.cmReps
    {
        #region Fields
        private int _customerid;
        #endregion

        #region Properties
        public int CustomerID
        {
            get { return _customerid; }
            set
            {
                _customerid = value;
                RaisePropertyChanged("CustomerID");
                IsParamsChanged = true;
            }
        }
        #endregion
    }
    #endregion
}
