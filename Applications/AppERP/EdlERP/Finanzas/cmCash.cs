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

    #region dgCashDocs
    public class dgCashDocs : Edl256.dgRowCrud
    {
        private int _cashid;
        private string _doctyp;
        private string _doctypname;
        private bool _active;
        public int CashID
        {
            get { return _cashid; }
            set { _cashid = value; RaisePropertyChanged("CashID"); }
        }
        public string DocTyp
        {
            get { return _doctyp; }
            set { _doctyp = value; RaisePropertyChanged("DocTyp"); }
        }
        public string DocTypName
        {
            get { return _doctypname; }
            set { _doctypname = value; RaisePropertyChanged("DocTypName"); }
        }
        public bool Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
    }
    #endregion

    #region cmCrudCash
    public class cmCrudCash : cmCash
    {
        public Edl256.FullObservableCollection<dgCashDocs> Docs = new Edl256.FullObservableCollection<dgCashDocs>();

        #region ResetList
        public override void ResetList()
        {
            if (Docs != null) Docs.Clear();
        }
        #endregion
    }
    #endregion

    #region dgCash
    public class dgCash : Edl256.dgRowCrud
    {
        private int _cashid;
        private string _cashname;
        private string _currency;
        private string _currencyname;
        private string _accountid;
        private string _accountname;
        public int CashID
        {
            get { return _cashid; }
            set { _cashid = value; RaisePropertyChanged("CashID"); }
        }
        public string CashName
        {
            get { return _cashname; }
            set { _cashname = value; RaisePropertyChanged("CashName"); }
        }
        public string Currency
        {
            get { return _currency; }
            set { _currency = value; RaisePropertyChanged("Currency"); }
        }
        public string CurrencyName
        {
            get { return _currencyname; }
            set { _currencyname = value; RaisePropertyChanged("CurrencyName"); }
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
    #endregion
}
