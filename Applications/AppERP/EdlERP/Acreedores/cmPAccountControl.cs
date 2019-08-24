using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Acreedores
{
    #region cmAccountControl
    public class cmAccountControl : EdlERP.General.cmAccountControl
    {
        private int _supplierid;
        private int _limcredday;

        #region Properties
        public int SupplierID
        {
            get { return _supplierid; }
            set { _supplierid = value; RaisePropertyChanged("SupplierID"); }
        }
        public int LimCredDay
        {
            get { return _limcredday; }
            set { _limcredday = value; RaisePropertyChanged("LimCredDay"); }
        }
        #endregion
    }
    #endregion
}
