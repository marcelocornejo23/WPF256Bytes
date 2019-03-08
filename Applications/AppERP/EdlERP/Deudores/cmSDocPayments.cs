using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Deudores
{
    public class cmDocPayments : EdlERP.Finanzas.cmDocFincBInv
    {
        #region Fields
        private int _customerid;
        private string _customername;
        #endregion

        #region Properties
        public int CustomerID
        {
            get { return _customerid; }
            set { _customerid = value; RaisePropertyChanged("CustomerID"); }
        }
        public string CustomerName
        {
            get { return _customername; }
            set { _customername = value; RaisePropertyChanged("CustomerName"); }
        }
        #endregion

        public cmDocPayments()
        {
            Entity = new EdlERP.cmCustomer();
        }

        #region SetTotal
        //public override decimal SetTotal()
        //{
        //    Amount = SumChecTTot + SumTranTTot + SumCashsTot;
        //    return Amount;
        //}
        #endregion
    }
}

