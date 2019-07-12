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
        public string AccountName { get; set; }
        public string CurrencyID { get; set; }
        public string CurrencyName { get; set; }
        public string Currency { get; set; }
    }
    #endregion

    #region cmCash
    public class cmCash : Edl256.cmCRUD
    {
        private int _cashid;
        private string _name;
        private string _shortname;
        private bool? _active;
        private bool? _enabled;
        private string _accountid;
        private string _accountname;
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
        public string ShortName
        {
            get { return _shortname; }
            set { _shortname = value; RaisePropertyChanged("ShortName"); }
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
        public string Flag
        {
            get
            {
                string retval = "";
                if (!(bool)_enabled) retval = "darkslategray";
                else
                {
                    if (_active != true) retval = "gray";
                }
                return retval;
            }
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
}
