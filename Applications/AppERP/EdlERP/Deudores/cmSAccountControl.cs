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
        private int _limcredday;
        private int _gendaystol;
        private decimal _limcredinv;
        private decimal _limcredval;
        private int _spersonid;
        private string _datadic;

        #region Properties
        public int CustomerID
        {
            get { return _customerid; }
            set { _customerid = value; RaisePropertyChanged("CustomerID"); }
        }
        public decimal LimCredInv
        {
            get { return _limcredinv; }
            set { _limcredinv = value; RaisePropertyChanged("LimCredInv"); }
        }

        public override void UpdLimCredDis()
        {
            RaisePropertyChanged("LimCredDis");
        }
        public decimal LimCredDis
        {
            get
            {
                return LimCredInv - (SumAmountSal + SumChecTTot);
            }
        }
        public decimal LimCredVal
        {
            get { return _limcredval; }
            set { _limcredval = value; RaisePropertyChanged("LimCredVal"); }
        }
        public int LimCredDay
        {
            get { return _limcredday; }
            set { _limcredday = value; RaisePropertyChanged("LimCredDay"); }
        }
        public int GenDaysTol
        {
            get { return _gendaystol; }
            set { _gendaystol = value; RaisePropertyChanged("GenDaysTol"); }
        }
        public int SPersonID
        {
            get { return _spersonid; }
            set { _spersonid = value; RaisePropertyChanged("SPersonID"); }
        }
        public string DatAdic
        {
            get { return _datadic; }
            set { _datadic = value; RaisePropertyChanged("DatAdic"); }
        }
        #endregion
    }
    #endregion
}
