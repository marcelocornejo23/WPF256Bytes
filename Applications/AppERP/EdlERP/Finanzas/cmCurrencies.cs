using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    public class enCurrencies
    {
        public int CurrencyID { get; set; }
        public string Name { get; set; }
        private string Currency { get; set; }
    }

    public class cmCurrencies : Edl256.cmCRUD
    {
        private int _currencyid;
        private string _name;
        private string _currency;
        private string _accountid;
        private string _accountname;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int CurrencyID
        {
            get { return _currencyid; }
            set { _currencyid = value; RaisePropertyChanged("CurrencyID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public string Currency
        {
            get { return _currency; }
            set { _currency = value; RaisePropertyChanged("Currency"); }
        }
        public string AccountID
        {
            get { return _accountid; }
            set { _accountid = value; RaisePropertyChanged("AccountID"); }
        }
        public string AccountName
        {
            get { return _accountname; }
            set { _accountname = value; RaisePropertyChanged("AccountName"); }
        }
    }
}
