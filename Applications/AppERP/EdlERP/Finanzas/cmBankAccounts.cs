using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    #region enBankAccounts
    public class enBankAccount
    {
        public int BankID { get; set; }
        public string Name { get; set; }
        public int BTypeID { get; set; }
        public bool Active { get; set; }
        public string CBU { get; set; }
        public string BankAccount { get; set; }
        public string AccountID { get; set; }
        public string AccountName { get; set; }
        public string AccPDebID { get; set; }
        public string AccPCreID { get; set; }
        public string AccPTraID { get; set; }
        public int CurrencyID { get; set; }
        public string CurrencyName { get; set; }
        public string Currency { get; set; }
        public string BTypeName { get; set; }
        public int Hsa  { get; set; }
        public string CityName { get; set; }
        public string ProvinceID { get; set; }
    }
    #endregion

    #region cmBankAccount
    public class cmBankAccount : Edl256.cmCRUD
    {
        private int _bankid;
        private string _name;
        private bool? _active;
        private bool? _enabled;
        private int _cityid;
        private int _currencyid;
        private int _btypeid;
        private string _btypename;
        private string _cbu;
        private string _aliascbu;
        private string _bankaccount;
        private bool? _ich;
        private int _hsa;
        private string _accountid;
        private string _accountname;
        private string _accpdebid;
        private string _accpcreid;
        private string _accptraid;
        private string _currencyname;
        private string _currency;
        private string _provinceid;
        private string _provincename;
        private string _cityname;
        private string _citypostalcode;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int BankID
        {
            get { return _bankid; }
            set { _bankid = value; RaisePropertyChanged("BankID"); }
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
        public int CityID
        {
            get { return _cityid; }
            set { _cityid = value; RaisePropertyChanged("CityID"); }
        }
        public int CurrencyID
        {
            get { return _currencyid; }
            set { _currencyid = value; RaisePropertyChanged("CurrencyID"); }
        }
        public int BTypeID
        {
            get { return _btypeid; }
            set { _btypeid = value; RaisePropertyChanged("BTypeID"); }
        }
        public string BTypeName
        {
            get { return _btypename; }
            set { _btypename = value; RaisePropertyChanged("BTypeName"); }
        }
        public string CBU
        {
            get { return _cbu; }
            set { _cbu = value; RaisePropertyChanged("CBU"); }
        }

        public string AliasCBU
        {
            get { return _aliascbu; }
            set { _aliascbu = value; RaisePropertyChanged("AliasCBU"); }
        }
        public string BankAccount
        {
            get { return _bankaccount; }
            set { _bankaccount = value; RaisePropertyChanged("BankAccount"); }
        }
        public bool? Ich
        {
            get { return _ich; }
            set { _ich = value; RaisePropertyChanged("Ich"); }
        }
        public int Hsa
        {
            get { return _hsa; }
            set { _hsa = value; RaisePropertyChanged("Hsa"); }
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
        public string AccPDebID
        {
            get { return _accpdebid; }
            set { _accpdebid = value; RaisePropertyChanged("AccPDebID"); }
        }
        public string AccPCreID
        {
            get { return _accpcreid; }
            set { _accpcreid = value; RaisePropertyChanged("AccPCreID"); }
        }
        public string AccPTraID
        {
            get { return _accptraid; }
            set { _accptraid = value; RaisePropertyChanged("AccPTraID"); }
        }
        public string CurrencyName
        {
            get { return _currencyname; }
            set { _currencyname = value; RaisePropertyChanged("CurrencyName"); }
        }
        public string Currency
        {
            get { return _currency; }
            set { _currency = value; RaisePropertyChanged("Currency"); }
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
    }
    #endregion

    #region dgBankExpRel
    public class dgBankExpRel : Edl256.dgRowCrud
    {
        private int _bexpid;
        private string _bexpname;
        private decimal _amount;
        private bool _active;

        #region Properties
        public string BExpName
        {
            get { return _bexpname; }
            set { _bexpname = value; RaisePropertyChanged("BExpName"); }
        }
        public decimal Amount
        {
            get { return _amount; }
            set { _amount = value; RaisePropertyChanged("Amount"); }
        }
        public bool Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        #endregion

        #region Validation Unique
        public int BExpID
        {
            get { return _bexpid; }
            set
            {
                _bexpid = value;
                RaisePropertyChanged("BExpID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return BExpID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "BExpID":
                    if (BExpID == 0)
                        ErrorMsg = "DEBE SELECCIONARSE EL TIPO DE IMPUESTO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region cmCrudBankAccount
    public class cmCrudBankAccount: cmBankAccount
    {
        public Edl256.FullObservableCollection<dgTaxes> Taxes = new Edl256.FullObservableCollection<dgTaxes>();
        public Edl256.FullObservableCollection<dgBankExpRel> Expenes = new Edl256.FullObservableCollection<dgBankExpRel>();

        #region ResetList
        public override void ResetList()
        {
            if (Taxes != null) Taxes.Clear();
            if (Expenes != null) Expenes.Clear();
        }
        #endregion

        #region RemoveInvalidItems
        public override void RemoveInvalidItems()
        {
            List<Edl256.dgRow> dgRow = new List<Edl256.dgRow>();
            dgRow.AddRange(Taxes.Select(x => new Edl256.dgRow { RowInvalid = !x.IsValid || x.RowInvalid || x.RowEmpty ? true : false }));
            int j = 0;
            for (int i = 0; i < dgRow.Count; i++)
            {
                if (dgRow[i].RowInvalid)
                {
                    Taxes.RemoveAt(j);
                    j--;
                }
                j++;
            }
        }
        #endregion
    }
    #endregion

    #region enBankTrans
    public class enBankTrans
    {
        public int TBankID { get; set; }
        public int BankID { get; set; }
        public string BankName { get; set; }
        public int TTypeID { get; set; }
        public string TTypeName { get; set; }
        public DateTime BankDate { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public string AccountID { get; set; }
        public string AccountName { get; set; }
        public string Note { get; set; }
    }
    #endregion
}
