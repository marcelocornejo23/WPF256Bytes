using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP
{
    #region rfTransTBook
    public class rfTransTBook : Edl256.cmReps
    {
        public int BankID { get; set; }
        public int CustomerID { get; set; }
        public int SPersonID { get; set; }
    }
    #endregion

    #region rpTransTPend
    public class rpTransTPend
    {
        public DateTime BankDate { get; set; }
        public string DocI { get; set; }
        public int BankID { get; set; }
        public string BankName { get; set; }
        public string Currency { get; set; }
        public int TTypeID { get; set; }
        public string TTypeName { get; set; }
        public decimal Amount { get; set; }
        public string Note { get; set; }
        public string Received { get; set; }
    }
    #endregion

    #region rpTransTBook
    public class rpTransTBook : rpTransTPend
    {
        public string DocO { get; set; }
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string CityName { get; set; }
        public string ProvCode { get; set; }
        public int SPersonID { get; set; }
        public string SPersonName { get; set; }
    }
    #endregion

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
