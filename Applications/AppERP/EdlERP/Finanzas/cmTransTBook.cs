using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP
{
    #region rgTransTBook
    public class rgTransTBook : Edl256.cmRegs
    {
        private int _bankid;
        private DateTime _dateini;
        private DateTime _dateend;
        public int BankID
        {
            get { return _bankid; }
            set { _bankid = value; RaisePropertyChanged("BankID "); }
        }
        public DateTime DateIni
        {
            get { return _dateini; }
            set { _dateini = value; RaisePropertyChanged("DateIni"); }
        }
        public DateTime DateEnd
        {
            get { return _dateend; }
            set { _dateend = value; RaisePropertyChanged("DateEnd"); }
        }

        public Edl256.FullObservableCollection<Finanzas.dgTranTBook> Detail = new Edl256.FullObservableCollection<Finanzas.dgTranTBook>();

        #region ResetList
        public override void ResetList()
        {
            if (Detail != null) Detail.Clear();
        }
        #endregion

    }
    #endregion
}
