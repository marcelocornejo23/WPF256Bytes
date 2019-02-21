using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    #region enCash
    public class enCash
    {
        public int CashID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public string AccountID { get; set; }
        public string CurrencyID { get; set; }
        public string CurrencyName { get; set; }
    }
    #endregion

    #region cmCash
    public class cmCash : Edl256.cmCRUD
    {
        private int _cashid;
        private string _name;
        private bool? _active;
        private bool? _enabled;
        private string _accountid;
        private int _currencyid;
        private string _currencyname;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int CashID
        {
            get { return _cashid; }
            set { _cashid = value; RaisePropertyChanged("CashID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public bool? Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public bool? Enabled
        {
            get { return _enabled; }
            set { _enabled = value; RaisePropertyChanged("Enabled"); }
        }
        public string AccountID
        {
            get { return _accountid; }
            set { _accountid = value; RaisePropertyChanged("AccountID"); }
        }
        public int CurrencyID
        {
            get { return _currencyid; }
            set { _currencyid = value; RaisePropertyChanged("CurrencyID"); }
        }

        public string CurrencyName
        {
            get { return _currencyname; }
            set { _currencyname = value; RaisePropertyChanged("CurrencyName"); }
        }
    }
    #endregion

    #region rfCash
    public class rfCash : Edl256.cmReps
    {
        public int BankID { get; set; }
    }
    #endregion    
}
