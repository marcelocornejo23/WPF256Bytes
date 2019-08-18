using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Deudores
{
    #region cmAccountControl
    public class cmAccountControl : EdlERP.General.cmAccountControl
    {
        private int _customerid;

        #region Properties
        public int CustomerID
        {
            get { return _customerid; }
            set { _customerid = value; RaisePropertyChanged("CustomerID"); }
        }
        #endregion
    }
    #endregion
}
