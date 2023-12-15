using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    #region cmProcSPrice
    public class cmProcSPrice : Edl256.cmBaseINPC
    {
        private decimal _padjprec;
        public decimal PAdjPrec
        {
            get { return _padjprec; }
            set { _padjprec = value; RaisePropertyChanged("PAdjPrec"); }
        }
        private decimal _pupdprec;
        public decimal PUpdPrec
        {
            get { return _pupdprec; }
            set { _pupdprec = value; RaisePropertyChanged("PUpdPrec"); }
        }
    }
    #endregion
}
