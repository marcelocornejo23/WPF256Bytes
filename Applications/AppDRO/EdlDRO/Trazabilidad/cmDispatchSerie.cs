using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    #region cmDispatchSerie
    public class cmDispachSerie : Edl256.cmBaseINPC
    {
        private int _serialid;
        private int _customerid;
        private int _docpto;
        private int _docnum;
        public int SerialID
        {
            get { return _serialid; }
            set { _serialid = value; RaisePropertyChanged("SerialID"); }
        }
        public int CustomerID
        {
            get { return _customerid; }
            set { _customerid = value; RaisePropertyChanged("CustomerID"); }
        }
        public int DocPto
        {
            get { return _docpto; }
            set { _docpto = value; RaisePropertyChanged("DocPtro"); }
        }
        public int DocNum
        {
            get { return _docnum; }
            set { _docnum = value; RaisePropertyChanged("DocNum"); }
        }
    }
    #endregion
}
