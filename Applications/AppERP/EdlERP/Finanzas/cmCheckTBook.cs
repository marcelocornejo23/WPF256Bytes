using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    public class cmCheckTBook : Edl256.cmCRUD
    {
        private int _tbankid;
        private int _bankid;
        private int _cityid;
        private string _checknum;
        private int _currencyid;
        private DateTime _checkdate;
        private DateTime _depodate;
        private DateTime _bankdate;
        private decimal _amount;
        private int _hsa;
        private string _doci;
        private int _docidi;
        private string _doco;
        private int _docido;
        private string _stdid;
        private string _checktype;
        private string _bankname;
        private string _cityname;
        private string _city;
        private string _provinceid;
        private string _provincename;
        private string _citypostalcode;
        private string _currency;
        private bool? _own;
        private int _docidb;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int TBankID
        {
            get { return _tbankid; }
            set { _tbankid = value; RaisePropertyChanged("TBankID"); }
        }
        public int BankID
        {
            get { return _bankid; }
            set { _bankid = value; RaisePropertyChanged("BankID"); }
        }
        public int CityID
        {
            get { return _cityid; }
            set { _cityid = value; RaisePropertyChanged("CityID"); }
        }
        public string CheckNum
        {
            get { return _checknum; }
            set { _checknum = value; RaisePropertyChanged("CheckNum"); }
        }
        public int CurrencyID
        {
            get { return _currencyid; }
            set { _currencyid = value; RaisePropertyChanged("CurrencyID"); }
        }
        public DateTime CheckDate
        {
            get { return _checkdate; }
            set { _checkdate = value; RaisePropertyChanged("CheckDate"); }
        }
        public DateTime DepoDate
        {
            get { return _depodate; }
            set { _depodate = value; RaisePropertyChanged("DepoDate"); }
        }
        public DateTime BankDate
        {
            get { return _bankdate; }
            set { _bankdate = value; RaisePropertyChanged("BankDate"); }
        }
        public decimal Amount
        {
            get { return _amount; }
            set { _amount = value; RaisePropertyChanged("Amount"); }
        }
        public int Hsa
        {
            get { return _hsa; }
            set { _hsa = value; RaisePropertyChanged("Hsa"); }
        }
        public string DocI
        {
            get { return _doci; }
            set { _doci = value; RaisePropertyChanged("DocI"); }
        }
        public int DocIDI
        {
            get { return _docidi; }
            set { _docidi = value; RaisePropertyChanged("DocIDI"); }
        }
        public string DocO
        {
            get { return _doco; }
            set { _doco = value; RaisePropertyChanged("DocO"); }
        }
        public int DocIDO
        {
            get { return _docido; }
            set { _docido = value; RaisePropertyChanged("DocIDO"); }
        }
        public string StdID
        {
            get { return _stdid; }
            set { _stdid = value; RaisePropertyChanged("StdID"); }
        }
        public string CheckType
        {
            get { return _checktype; }
            set { _checktype = value; RaisePropertyChanged("CheckType"); }
        }
        public string Currency
        {
            get { return _currency; }
            set { _currency = value; RaisePropertyChanged("Currency"); }
        }
        public string BankName
        {
            get { return _bankname; }
            set { _bankname = value; RaisePropertyChanged("BankName"); }
        }
        public string CityName
        {
            get { return _cityname; }
            set { _cityname = value; RaisePropertyChanged("CityName"); }
        }
        public string CityPostalCode
        {
            get { return _citypostalcode; }
            set { _citypostalcode = value; RaisePropertyChanged("CityPostalCode"); }
        }
        public string City
        {
            get { return _city; }
            set { _city = value; RaisePropertyChanged("City"); }
        }
        public string ProvinceID
        {
            get { return _provinceid; }
            set { _provinceid = value; RaisePropertyChanged("ProvinceID"); }
        }
        public string ProvinceName
        {
            get { return _provincename; }
            set { _provincename = value; RaisePropertyChanged("ProvinceName"); }
        }
        public bool? Own
        {
            get { return _own; }
            set { _own = value; RaisePropertyChanged("Own"); }
        }
        public int DocIDB
        {
            get { return _docidb; }
            set { _docidb = value; RaisePropertyChanged("DocIDB"); }
        }
    }
}
