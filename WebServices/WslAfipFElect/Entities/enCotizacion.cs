using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WslInt
{ 
    public class enCotizacion : enBaseInpc
    {
        #region Fields
        private DateTime _fchcotiz;
        private decimal _moncotiz;
        private string _monid;
        #endregion

        #region Properties
        public DateTime FchCotiz
        {
            get { return _fchcotiz; }
            set { _fchcotiz = value; RaisePropertyChanged("FchCotiz"); }
        }
        public decimal MonCotiz
        {
            get { return _moncotiz; }
            set { _moncotiz = value; RaisePropertyChanged("MonCotiz"); }
        }
        public string MonId
        {
            get { return _monid; }
            set { _monid = value; RaisePropertyChanged("MonId"); }
        }
        #endregion
    }
}
