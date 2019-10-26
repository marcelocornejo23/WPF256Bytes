using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Finanzas
{
    #region dgBankBSumm
    public class dgBankBSumm : Edl256.dgDocDetail
    {
        private int _tbankid;
        private int _bankid;
        private int _typeid;
        private bool _isdebit;
        private DateTime _bankdate;
        private decimal _amount;
        private string _bankname;
        private string _typename;
        private string _accountid;
        private string _accountname;
        private string _descrip;

        #region Properties
        public int BankID
        {
            get { return _bankid; }
            set { _bankid = value; RaisePropertyChanged("BankID"); }
        }

        public decimal Amount
        {
            get { return _amount; }
            set
            {
                _amount = value;
                RaisePropertyChanged("Amount");
                RaisePropertyChanged("AmountDeb");
                RaisePropertyChanged("AmountCre");
            }
        }

        public decimal AmountDeb
        {
            get
            {
                decimal RetVal = 0;
                if (IsDebit)
                    RetVal = Amount;
                return RetVal;
            }
        }
        public decimal AmountCre
        {
            get
            {
                decimal RetVal = 0;
                if (!IsDebit)
                    RetVal = Amount;
                return RetVal;
            }
        }
        public string BankName
        {
            get { return _bankname; }
            set { _bankname = value; RaisePropertyChanged("BankName"); }
        }
        public string TypeName
        {
            get { return _typename; }
            set { _typename = value; RaisePropertyChanged("TypeName"); }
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
        public string Descrip
        {
            get { return _descrip; }
            set { _descrip = value; RaisePropertyChanged("Descrip"); }
        }
        #endregion

        #region Validation Unique
        public int TypeID
        {
            get { return _typeid; }
            set
            {
                _typeid = value;
                RaisePropertyChanged("TypeID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public int TBankID
        {
            get { return _tbankid; }
            set
            {
                _tbankid = value;
                RaisePropertyChanged("TBankID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public bool IsDebit
        {
            get { return _isdebit; }
            set
            {
                _isdebit = value;
                RaisePropertyChanged("IsDebit");
                RaisePropertyChanged("UniqueID");
                RaisePropertyChanged("AmountDeb");
                RaisePropertyChanged("AmountCre");
            }
        }
        public DateTime BankDate
        {
            get { return _bankdate; }
            set
            {
                _bankdate = value;
                RaisePropertyChanged("BankDate");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return TypeID.ToString() + "*" + TBankID.ToString() + "*" + IsDebit.ToString() + "*" + BankDate.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region dgChecTSumm
    public class dgChecTSumm : Edl256.dgDocDetail
    {
        private int _tbankid;
        private int _bankid;
        private int _cityid;
        private string _checknum;
        private string _checktype;
        private DateTime _checkdate;
        private DateTime _depodate;
        private DateTime _bankdate;
        private decimal _amount;
        private decimal _amountdebcre;
        private bool _acre;
        private bool _rech;
        private string _currency;
        private string _bankname;
        private string _cityname;
        private string _provcode;
        private string _accountid;
        private string _accountname;

        #region Properties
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
        public decimal AmountDebCre
        {
            get { return _amountdebcre; }
            set { _amountdebcre = value; RaisePropertyChanged("AmountDebCre"); }
        }
        public bool Acre
        {
            get { return _acre; }
            set { _acre = value; RaisePropertyChanged("Acre"); }
        }
        public bool Rech
        {
            get { return _rech; }
            set { _rech = value; RaisePropertyChanged("Rech"); }
        }
        public string BankName
        {
            get { return _bankname; }
            set { _bankname = value; RaisePropertyChanged("BankName"); }
        }
        public string CityName
        {
            get { return _cityname; }
            set
            {
                _cityname = value;
                RaisePropertyChanged("CityName");
                RaisePropertyChanged("City");
            }
        }
        public string ProvCode
        {
            get { return _provcode; }
            set
            {
                _provcode = value;
                RaisePropertyChanged("ProvCode");
                RaisePropertyChanged("City");
            }
        }

        public string City
        {
            get
            {
                string RetVal = "";
                if (!String.IsNullOrEmpty(CityName))
                {
                    RetVal = CityName.Trim();
                    if (!String.IsNullOrEmpty(ProvCode))
                    {
                        RetVal = RetVal + " (" + ProvCode.Trim() + ")";
                    }
                }
                return RetVal;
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
        #endregion

        #region Validation Unique
        public int TBankID
        {
            get { return _tbankid; }
            set
            {
                _tbankid = value;
                RaisePropertyChanged("TBankID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return TBankID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "Amount":
                    if (Amount <= 0)
                        ErrorMsg = "EL IMPORTE DEBE SER MAYOR QUE CERO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region dgChecPSumm
    public class dgChecPSumm : Edl256.dgDocDetail
    {
        private int _tbankid;
        private int _bankid;
        private string _checknum;
        private string _checktype;
        private DateTime _checkdate;
        private DateTime _depodate;
        private DateTime _bankdate;
        private decimal _amount;
        private decimal _amountdebcre;
        private bool _acre;
        private bool _rech;
        private string _bankname;

        #region Properties
        public int BankID
        {
            get { return _bankid; }
            set { _bankid = value; RaisePropertyChanged("BankID"); }
        }
        public string CheckNum
        {
            get { return _checknum; }
            set { _checknum = value; RaisePropertyChanged("CheckNum"); }
        }
        public string CheckType
        {
            get { return _checktype; }
            set { _checktype = value; RaisePropertyChanged("CheckType"); }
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
        public decimal AmountDebCre
        {
            get { return _amountdebcre; }
            set { _amountdebcre = value; RaisePropertyChanged("AmountDebCre"); }
        }
        public bool Acre
        {
            get { return _acre; }
            set { _acre = value; RaisePropertyChanged("Acre"); }
        }
        public bool Rech
        {
            get { return _rech; }
            set { _rech = value; RaisePropertyChanged("Rech"); }
        }
        public string BankName
        {
            get { return _bankname; }
            set { _bankname = value; RaisePropertyChanged("BankName"); }
        }
        #endregion

        #region Validation Unique
        public int TBankID
        {
            get { return _tbankid; }
            set
            {
                _tbankid = value;
                RaisePropertyChanged("TBankID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return TBankID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "Amount":
                    if (Amount <= 0)
                        ErrorMsg = "EL IMPORTE DEBE SER MAYOR QUE CERO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region dgTranTSumm
    public class dgTranTSumm : Edl256.dgDocDetail
    {
        private int _tbankid;
        private int _bankid;
        private int _ttypeid;
        private int _typeid;
        private int _bexpid;
        private DateTime _bankdate;
        private decimal _amount;
        private decimal _amountdebcre;
        private bool _acre;
        private bool _rech;
        private bool _idc;
        private string _bankname;
        private string _ttypename;
        private string _accountid;
        private string _accountname;
        private string _note = "";

        #region Properties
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
        public int TTypeID
        {
            get { return _ttypeid; }
            set { _ttypeid = value; RaisePropertyChanged("TTypeID"); }
        }
        public int TypeID
        {
            get { return _typeid; }
            set { _typeid = value; RaisePropertyChanged("TypeID"); }
        }
        public int BExpID
        {
            get { return _bexpid; }
            set { _bexpid = value; RaisePropertyChanged("BExpID"); }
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
        public decimal AmountDebCre
        {
            get { return _amountdebcre; }
            set { _amountdebcre = value; RaisePropertyChanged("AmountDebCre"); }
        }
        public bool Acre
        {
            get { return _acre; }
            set { _acre = value; RaisePropertyChanged("Acre"); }
        }
        public bool Rech
        {
            get { return _rech; }
            set { _rech = value; RaisePropertyChanged("Rech"); }
        }
        public bool Idc
        {
            get { return _idc; }
            set { _idc = value; RaisePropertyChanged("Idc"); }
        }
        public string BankName
        {
            get { return _bankname; }
            set { _bankname = value; RaisePropertyChanged("BankName"); }
        }
        public string TTypeName
        {
            get { return _ttypename; }
            set { _ttypename = value; RaisePropertyChanged("TTypeName"); }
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
        public string Note
        {
            get { return _note; }
            set { _note = value; RaisePropertyChanged("Note"); }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "BankDate":
                    if (Amount > 0 & BankDate <= DateTime.ParseExact("20010101", "yyyyMMdd", null))
                        ErrorMsg = "DEBE INGRESAR LA FECHA DE LA TRANSFERENCIA";
                    break;
                case "Amount":
                    if (Amount <= 0 & BankDate > DateTime.ParseExact("20010101", "yyyyMMdd", null))
                        ErrorMsg = "EL IMPORTE DEBE SER MAYOR QUE CERO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region dgTranPSumm
    public class dgTranPSumm : Edl256.dgDocDetail
    {
        private int _tbankid;
        private int _bankid;
        private int _ttypeid;
        private int _typeid;
        private int _bexpid;
        private DateTime _bankdate;
        private DateTime _docdate;
        private decimal _amount;
        private decimal _amountdebcre;
        private bool _acre;
        private bool _rech;
        private bool _idc;
        private string _bankname;
        private string _ttypename;
        private string _accountid;
        private string _accountname;

        #region Properties
        public int BankID
        {
            get { return _bankid; }
            set { _bankid = value; RaisePropertyChanged("BankID"); }
        }
        public int TTypeID
        {
            get { return _ttypeid; }
            set { _ttypeid = value; RaisePropertyChanged("TTypeID"); }
        }
        public int TypeID
        {
            get { return _typeid; }
            set { _typeid = value; RaisePropertyChanged("TypeID"); }
        }
        public int BExpID
        {
            get { return _bexpid; }
            set { _bexpid = value; RaisePropertyChanged("BExpID"); }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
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
        public decimal AmountDebCre
        {
            get { return _amountdebcre; }
            set { _amountdebcre = value; RaisePropertyChanged("AmountDebCre"); }
        }
        public bool Acre
        {
            get { return _acre; }
            set { _acre = value; RaisePropertyChanged("Acre"); }
        }
        public bool Rech
        {
            get { return _rech; }
            set { _rech = value; RaisePropertyChanged("Rech"); }
        }
        public bool Idc
        {
            get { return _idc; }
            set { _idc = value; RaisePropertyChanged("Idc"); }
        }
        public string BankName
        {
            get { return _bankname; }
            set { _bankname = value; RaisePropertyChanged("BankName"); }
        }
        public string TTypeName
        {
            get { return _ttypename; }
            set { _ttypename = value; RaisePropertyChanged("TTypeName"); }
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
        #endregion

        #region Validation Unique
        public int TBankID
        {
            get { return _tbankid; }
            set
            {
                _tbankid = value;
                RaisePropertyChanged("TBankID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return TBankID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "Amount":
                    if (Amount <= 0)
                        ErrorMsg = "EL IMPORTE DEBE SER MAYOR QUE CERO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region dgTranFSumm
    public class dgTranFSumm : Edl256.dgDocDetail
    {
        private int _tbankid;
        private int _bankid;
        private int _ttypeid;
        private int _typeid;
        private int _bexpid;
        private DateTime _bankdate;
        private DateTime _docdate;
        private decimal _amount;
        private decimal _amountdebcre;
        private bool _acre;
        private bool _rech;
        private bool _idc;
        private string _bankname;
        private string _ttypename;
        private string _accountid;
        private string _accountname;

        #region Properties
        public int BankID
        {
            get { return _bankid; }
            set { _bankid = value; RaisePropertyChanged("BankID"); }
        }
        public int TTypeID
        {
            get { return _ttypeid; }
            set { _ttypeid = value; RaisePropertyChanged("TTypeID"); }
        }
        public int TypeID
        {
            get { return _typeid; }
            set { _typeid = value; RaisePropertyChanged("TypeID"); }
        }
        public int BExpID
        {
            get { return _bexpid; }
            set { _bexpid = value; RaisePropertyChanged("BExpID"); }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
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
        public decimal AmountDebCre
        {
            get { return _amountdebcre; }
            set { _amountdebcre = value; RaisePropertyChanged("AmountDebCre"); }
        }
        public bool Acre
        {
            get { return _acre; }
            set { _acre = value; RaisePropertyChanged("Acre"); }
        }
        public bool Rech
        {
            get { return _rech; }
            set { _rech = value; RaisePropertyChanged("Rech"); }
        }
        public bool Idc
        {
            get { return _idc; }
            set { _idc = value; RaisePropertyChanged("Idc"); }
        }
        public string BankName
        {
            get { return _bankname; }
            set { _bankname = value; RaisePropertyChanged("BankName"); }
        }
        public string TTypeName
        {
            get { return _ttypename; }
            set { _ttypename = value; RaisePropertyChanged("TTypeName"); }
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
        #endregion

        #region Validation Unique
        public int TBankID
        {
            get { return _tbankid; }
            set
            {
                _tbankid = value;
                RaisePropertyChanged("TBankID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return TBankID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "Amount":
                    if (Amount <= 0)
                        ErrorMsg = "EL IMPORTE DEBE SER MAYOR QUE CERO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region dgCashsSumm
    public class dgCashsSumm : Edl256.dgDocDetail
    {
        private int _tbankid;
        private int _bankid;
        private DateTime _bankdate;
        private DateTime _docdate;
        private decimal _amount;
        private decimal _amountdebcre;
        private bool _acre;
        private bool _rech;
        private string _cashname;

        #region Properties
        public int BankID
        {
            get { return _bankid; }
            set { _bankid = value; RaisePropertyChanged("BankID"); }
        }
        public DateTime BankDate
        {
            get { return _bankdate; }
            set { _bankdate = value; RaisePropertyChanged("BankDate"); }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        public decimal Amount
        {
            get { return _amount; }
            set { _amount = value; RaisePropertyChanged("Amount"); }
        }
        public decimal AmountDebCre
        {
            get { return _amountdebcre; }
            set { _amountdebcre = value; RaisePropertyChanged("AmountDebCre"); }
        }
        public bool Acre
        {
            get { return _acre; }
            set { _acre = value; RaisePropertyChanged("Acre"); }
        }
        public bool Rech
        {
            get { return _rech; }
            set { _rech = value; RaisePropertyChanged("Rech"); }
        }
        public string CashName
        {
            get { return _cashname; }
            set { _cashname = value; RaisePropertyChanged("CashName"); }
        }
        #endregion

        #region Validation Unique
        public int TBankID
        {
            get { return _tbankid; }
            set
            {
                _tbankid = value;
                RaisePropertyChanged("TBankID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return TBankID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "Amount":
                    if (Amount <= 0)
                        ErrorMsg = "EL IMPORTE DEBE SER MAYOR QUE CERO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region dgExpenSumm
    public class dgExpenSumm : Edl256.dgDocDetail
    {
        private int _bexpid;
        private DateTime _bankdate;
        private decimal _amount;
        private decimal _amountgrav;
        private decimal _amountiva;
        private decimal _amountexp;
        private bool _cal;
        private bool _idc;
        private bool _iva;
        private string _bexpname;
        private string _accountid;
        private string _accountname;

        #region Properties
        public decimal Amount
        {
            get { return _amount; }
            set { _amount = value; RaisePropertyChanged("Amount"); }
        }
        public decimal AmountGrav
        {
            get { return _amountgrav; }
            set { _amountgrav = value; RaisePropertyChanged("AmountGrav"); }
        }
        public decimal AmountIva
        {
            get { return _amountiva; }
            set { _amountiva = value; RaisePropertyChanged("AmountIva"); }
        }
        public decimal AmountExp
        {
            get { return _amountexp; }
            set { _amountexp = value; RaisePropertyChanged("AmountExp"); }
        }
        public bool Cal
        {
            get { return _cal; }
            set { _cal = value; RaisePropertyChanged("Cal"); }
        }
        public bool Idc
        {
            get { return _idc; }
            set { _idc = value; RaisePropertyChanged("Idc"); }
        }
        public bool Iva
        {
            get { return _iva; }
            set { _iva = value; RaisePropertyChanged("Iva"); }
        }
        public string BExpName
        {
            get { return _bexpname; }
            set { _bexpname = value; RaisePropertyChanged("BExpName"); }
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
        public DateTime BankDate
        {
            get { return _bankdate; }
            set
            {
                _bankdate = value;
                RaisePropertyChanged("BankDate");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return BExpID.ToString() + BankDate.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "Amount":
                    if (Amount == 0)
                        ErrorMsg = "EL IMPORTE NO PUEDE SER CERO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion
    public class cmDocBankStatements : EdlERP.cmDocEntry
    {
        #region Fields
        private int _bankid;
        private string _bankname;
        private string _doclet;
        private int _docpto;
        private DateTime _docdate;
        private decimal _amount;
        private decimal _amountsrb;
        private decimal _amountsib;
        private decimal _amountsrf;
        private decimal _amountsrc;
        #endregion

        #region Properties
        public int BankID
        {
            get { return _bankid; }
            set { _bankid = value; RaisePropertyChanged("BankID"); }
        }
        public string BankName
        {
            get { return _bankname; }
            set { _bankname = value; RaisePropertyChanged("BankName"); }
        }
        public string DocLet
        {
            get { return _doclet; }
            set { _doclet = value; RaisePropertyChanged("DocLet"); }
        }
        public int DocPto
        {
            get { return _docpto; }
            set { _docpto = value; RaisePropertyChanged("DocPto"); }
        }

        public string DocFull
        {
            get
            {
                string RetVal = "";
                if (!String.IsNullOrEmpty(DocTyp) & !String.IsNullOrEmpty(_doclet))
                {
                    RetVal = DocTyp + _doclet + Edl256.Helper.StrZero(_docpto, 5) + Edl256.Helper.StrZero(DocNum, 8);
                }
                return RetVal;
            }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        public decimal Amount
        {
            get { return _amount; }
            set { _amount = value; RaisePropertyChanged("Amount"); }
        }
        public decimal AmountSRB
        {
            get { return _amountsrb; }
            set { _amountsrb = value; RaisePropertyChanged("AmountSRB"); }
        }
        public decimal AmountSIB
        {
            get { return _amountsib; }
            set { _amountsib = value; RaisePropertyChanged("AmountSIB"); }
        }
        #endregion

        #region OtherProperties
        public int CurrencyID;
        public bool Idc = false;
        public int BExpCdtID = 0;
        public int BExpCdpID = 0;
        public int BExpIdcID = 0;
        public string AccCheID = "";
        public string AccIbaID = "";
        public string AccCheName = "";
        public string AccIbaName = "";
        public string AccPCreID = "";
        public string AccPCreName = "";
        public string AccPDebID = "";
        public string AccPDebName = "";
        public string AccPTraID = "";
        public string AccPTraName = "";
        public decimal IvaTasa = 0;
        public decimal IdcTasa = 0;
        #endregion
        public cmDocBankStatements()
        {
            Entity = new EdlERP.cmBankAccount();
            BankBSumm.CollectionChanged += BankBSumm_CollectionChanged;
            ChecTSumm.CollectionChanged += ChecTSumm_CollectionChanged;
            ChecPSumm.CollectionChanged += ChecPSumm_CollectionChanged;
            TranTSumm.CollectionChanged += TranTSumm_CollectionChanged;
            TranPSumm.CollectionChanged += TranPSumm_CollectionChanged;
            TranFSumm.CollectionChanged += TranFSumm_CollectionChanged;
            CashsSumm.CollectionChanged += CashsSumm_CollectionChanged;
            ExpenSumm.CollectionChanged += ExpenSumm_CollectionChanged;
        }

        #region Detail
        public Edl256.FullObservableCollection<dgBankBSumm> BankBSumm = new Edl256.FullObservableCollection<dgBankBSumm>();
        public Edl256.FullObservableCollection<dgChecTSumm> ChecTSumm = new Edl256.FullObservableCollection<dgChecTSumm>();
        public Edl256.FullObservableCollection<dgChecPSumm> ChecPSumm = new Edl256.FullObservableCollection<dgChecPSumm>();
        public Edl256.FullObservableCollection<dgTranTSumm> TranTSumm = new Edl256.FullObservableCollection<dgTranTSumm>();
        public Edl256.FullObservableCollection<dgTranPSumm> TranPSumm = new Edl256.FullObservableCollection<dgTranPSumm>();
        public Edl256.FullObservableCollection<dgTranFSumm> TranFSumm = new Edl256.FullObservableCollection<dgTranFSumm>();
        public Edl256.FullObservableCollection<dgCashsSumm> CashsSumm = new Edl256.FullObservableCollection<dgCashsSumm>();
        public Edl256.FullObservableCollection<dgExpenSumm> ExpenSumm = new Edl256.FullObservableCollection<dgExpenSumm>();

        private void BankBSumm_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumBankBDeb");
            RaisePropertyChanged("SumBankBCre");
            RaisePropertyChanged("AmountSRC");
            RaisePropertyChanged("AmountSRF");
            SetTotal();
        }
        private void ChecTSumm_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumChecTTot");
            SetTotal();
        }
        private void ChecPSumm_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumChecPTot");
            SetTotal();
        }
        private void TranTSumm_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumTranTTot");
            SetTotal();
        }
        private void TranPSumm_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumTranPTot");
            SetTotal();
        }
        private void TranFSumm_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumTranFTot");
            SetTotal();
        }
        private void CashsSumm_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            CashsSummRaise();
        }
        public void CashsSummRaise()
        {
            RaisePropertyChanged("SumCashsTot");
            SetTotal();
        }
        private void ExpenSumm_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            ExpenSummRaise();
        }
        public void ExpenSummRaise()
        {
            RaisePropertyChanged("SumExpenTot");
            SetTotal();
        }
        #endregion

        #region SubTotales
        public decimal SumBankBDeb
        {
            get { return BankBSumm.Select(x => x.AmountDeb).Sum(); }
        }
        public decimal SumBankBCre
        {
            get { return BankBSumm.Select(x => x.AmountCre).Sum(); }
        }
        public decimal AmountSRF
        {
            get { return AmountSIB + BankBSumm.Select(x => x.AmountCre).Sum() - BankBSumm.Select(x => x.AmountDeb).Sum(); }
            set
            {
                _amountsrf = AmountSIB + BankBSumm.Select(x => x.AmountCre).Sum() - BankBSumm.Select(x => x.AmountDeb).Sum(); ;
                RaisePropertyChanged("AmountSRF");
            }
        }
        public decimal AmountSRC
        {
            get { return AmountSRB - (AmountSIB + BankBSumm.Select(x => x.AmountCre).Sum() - BankBSumm.Select(x => x.AmountDeb).Sum()); }
            set
            {
                _amountsrc = AmountSRB - (AmountSIB + BankBSumm.Select(x => x.AmountCre).Sum() - BankBSumm.Select(x => x.AmountDeb).Sum()); ;
                RaisePropertyChanged("AmountSRF");
            }
        }
        public decimal SumChecTTot
        {
            get { return ChecTSumm.Where(x => !String.IsNullOrWhiteSpace(x.CheckNum)).Select(x => x.Amount).Sum(); }
        }
        public decimal SumChecPTot
        {
            get { return ChecPSumm.Where(x => !String.IsNullOrWhiteSpace(x.CheckNum)).Select(x => x.Amount).Sum(); }
        }
        public decimal SumTranTTot
        {
            get { return TranTSumm.Where(x => !String.IsNullOrWhiteSpace(x.TTypeName)).Select(x => x.Amount).Sum(); }
        }
        public decimal SumTranPTot
        {
            get { return TranPSumm.Where(x => !String.IsNullOrWhiteSpace(x.BankName)).Select(x => x.Amount).Sum(); }
        }
        public decimal SumTranFTot
        {
            get { return TranFSumm.Where(x => !String.IsNullOrWhiteSpace(x.BankName)).Select(x => x.Amount).Sum(); }
        }
        public decimal SumCashsTot
        {
            get { return CashsSumm.Where(x => !String.IsNullOrWhiteSpace(x.CashName)).Select(x => x.Amount).Sum(); }
        }
        public decimal SumExpenTot
        {
            get { return ExpenSumm.Where(x => !String.IsNullOrWhiteSpace(x.BExpName)).Select(x => x.Amount).Sum(); }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            BaseResetList();
            if (BankBSumm != null) BankBSumm.Clear();
            if (ChecTSumm != null) ChecTSumm.Clear();
            if (ChecPSumm != null) ChecPSumm.Clear();
            if (TranFSumm != null) TranFSumm.Clear();
            if (TranPSumm != null) TranPSumm.Clear();
            if (TranTSumm != null) TranTSumm.Clear();
            if (CashsSumm != null) CashsSumm.Clear();
            if (ExpenSumm != null) ExpenSumm.Clear();
        }
        #endregion

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            Type type = oRow.GetType();
            switch (type.Name)
            {
                case "dgBankBSumm":
                    BankBSumm.RemoveAt(currIndex);
                    break;
                case "dgChecTSumm":
                    ChecTSumm.RemoveAt(currIndex);
                    break;
                case "dgChecPSumm":
                    ChecPSumm.RemoveAt(currIndex);
                    break;
                case "dgTranTSumm":
                    TranTSumm.RemoveAt(currIndex);
                    break;
                case "dgTranPSumm":
                    TranPSumm.RemoveAt(currIndex);
                    break;
                case "dgTranFSumm":
                    TranFSumm.RemoveAt(currIndex);
                    break;
                case "dgCashsSumm":
                    CashsSumm.RemoveAt(currIndex);
                    break;
                case "dgExpenSumm":
                    ExpenSumm.RemoveAt(currIndex);
                    break;
            }
        }
        #endregion

        #region SetCashs
        public void SetCashs(dgCashsSumm obj)
        {
            BankBRemove(obj.TBankID, obj.Item);
            if (obj.Acre)
            {
                BankBSumm.Add(new dgBankBSumm()
                {
                    TBankID = obj.TBankID,
                    BankID = BankID,
                    BankDate = obj.BankDate,
                    Descrip = obj.CashName,
                    Amount = obj.Amount,
                    IsDebit = false,
                    TypeID = 5,
                    TypeName = "EFD"
                });
            }
            if (obj.Rech)
            {
                BankBSumm.Add(new dgBankBSumm()
                {
                    TBankID = obj.TBankID,
                    BankID = BankID,
                    BankDate = obj.BankDate,
                    Descrip = obj.CashName,
                    Amount = obj.Amount,
                    IsDebit = true,
                    TypeID = 5,
                    TypeName = "EFD"
                });
            }
        }
        #endregion

        #region SetChecT
        public void SetChecT(dgChecTSumm obj)
        {
            BankBRemove(obj.TBankID, obj.Item);
            if (obj.Acre)
            {
                BankBSumm.Add(new dgBankBSumm()
                {
                    TBankID = obj.TBankID,
                    BankID = BankID,
                    BankDate = obj.BankDate,
                    Descrip = obj.CheckNum + " " + obj.BankName,
                    Amount = obj.Amount,
                    IsDebit = false,
                    TypeID = 1,
                    TypeName = "CHD"
                });
            }
            if (obj.Rech)
            {
                BankBSumm.Add(new dgBankBSumm()
                {
                    TBankID = obj.TBankID,
                    BankID = BankID,
                    BankDate = obj.BankDate,
                    Descrip = obj.CheckNum + " " + obj.BankName,
                    Amount = obj.Amount,
                    IsDebit = true,
                    TypeID = 1,
                    TypeName = "CHD"
                });
            }
        }
        #endregion

        #region SetChecP
        public void SetChecP(dgChecPSumm obj)
        {
            BankBRemove(obj.TBankID, obj.Item);
            if (obj.Acre)
            {
                BankBSumm.Add(new dgBankBSumm()
                {
                    TBankID = obj.TBankID,
                    BankID = BankID,
                    BankDate = obj.BankDate,
                    Descrip = obj.CheckNum + " " + obj.BankName,
                    Amount = obj.Amount,
                    IsDebit = true,
                    TypeID = 2,
                    TypeName = "CHE"
                });
            }
            if (obj.Rech)
            {
                BankBSumm.Add(new dgBankBSumm()
                {
                    TBankID = obj.TBankID,
                    BankID = BankID,
                    BankDate = obj.BankDate,
                    Descrip = obj.CheckNum + " " + obj.BankName,
                    Amount = obj.Amount,
                    IsDebit = false,
                    TypeID = 2,
                    TypeName = "CHE"
                });
            }
        }
        #endregion

        #region SetTranP
        public void SetTranP(dgTranPSumm obj)
        {
            BankBRemove(obj.TBankID, obj.Item);
            if (obj.Acre)
            {
                BankBSumm.Add(new dgBankBSumm()
                {
                    TBankID = obj.TBankID,
                    BankID = BankID,
                    BankDate = obj.BankDate,
                    Descrip = obj.TTypeName,
                    Amount = obj.Amount,
                    IsDebit = true,
                    TypeID = 4,
                    TypeName = "TRE"
                });
            }
            if (obj.Rech)
            {
                BankBSumm.Add(new dgBankBSumm()
                {
                    TBankID = obj.TBankID,
                    BankID = BankID,
                    BankDate = obj.BankDate,
                    Descrip = obj.TTypeName,
                    Amount = obj.Amount,
                    IsDebit = false,
                    TypeID = 4,
                    TypeName = "TRE"
                });
            }
        }
        #endregion

        #region SetTranF
        public void SetTranF(dgTranFSumm obj)
        {
            BankBRemove(obj.TBankID, obj.Item);
            if (obj.Acre)
            {
                BankBSumm.Add(new dgBankBSumm()
                {
                    TBankID = obj.TBankID,
                    BankID = BankID,
                    BankDate = obj.BankDate,
                    Descrip = obj.TTypeName,
                    Amount = obj.Amount,
                    IsDebit = false,
                    TypeID = 9,
                    TypeName = "TPR"
                });
            }
            if (obj.Rech)
            {
                BankBSumm.Add(new dgBankBSumm()
                {
                    TBankID = obj.TBankID,
                    BankID = BankID,
                    BankDate = obj.BankDate,
                    Descrip = obj.TTypeName,
                    Amount = obj.Amount,
                    IsDebit = true,
                    TypeID = 9,
                    TypeName = "TPR"
                });
            }
        }
        #endregion

        #region SetTranT
        public void SetTranT(dgTranTSumm obj)
        {
            obj.BankID = BankID;
            if (String.IsNullOrEmpty(obj.Note))
            {
                obj.Note = "";
            }
            if (obj.IsValid)
            {
                BankBRemove(obj.TBankID, obj.Item);
                BankBSumm.Add(new dgBankBSumm()
                {
                    TBankID = obj.TBankID,
                    Item = obj.Item,
                    BankID = BankID,
                    BankDate = obj.BankDate,
                    Descrip = obj.TTypeName.Trim() + " " + obj.Note.Trim(),
                    IsDebit = false,
                    Amount = obj.Amount,
                    TypeID = 3,
                    TypeName = "TRT"
                });
            }
        }
        #endregion

        #region BankBRemove
        public void BankBRemove(int TBankID, int Item)
        {
            var toRemove = BankBSumm.Where(x => x.TBankID == TBankID & x.Item == Item).ToList();
            foreach (var item in toRemove)
                BankBSumm.Remove(item);
        }
        #endregion

        #region SetTotal
        public void SetTotal()
        {
            Amount = AmountSIB + BankBSumm.Select(x => x.AmountCre).Sum() - BankBSumm.Select(x => x.AmountDeb).Sum();
            UpdEntry();
        }
        #endregion

        #region UpdEntry
        public decimal subtotal = 0;
        public override void UpdEntry()
        {
            if (Edl256.Helper.ConvertToBool(InEdition))
            {
                SubDiaID = 2;
                EntDate = DocDate;
                EntDesc = DocTyp + DocLet + Edl256.Helper.StrZero(DocPto, 5) + Edl256.Helper.StrZero(DocNum, 8) + " (" + Edl256.Helper.StrZero(BankID, 5) + ") " + BankName;
                if (DocTyp != "" & Amount != 0)
                {
                    SetEntry(DocTyp, 0, 0, null, ValEntry());
                }
            }
        }
        #endregion

        #region ValEntry
        public List<enTaxBook> ValEntry()
        {
            List<enTaxBook> oValBook = new List<enTaxBook>();
            foreach (dgBankBSumm item in BankBSumm)
            {
                switch (item.TypeID)
                {
                    case 1:
                    case 5:
                    case 8:
                    case 9:
                        if (item.AmountCre > 0)
                            AccEntry(AccDeuID, AccDeuName, AccPCreID, AccPCreName, item.AmountCre, oValBook);
                        else
                            AccEntry(AccCheID, AccCheName, AccDeuID, AccDeuName, item.AmountDeb, oValBook);
                        break;
                    case 2:
                    case 4:
                        if (item.AmountCre > 0)
                            AccEntry(AccDeuID, AccDeuName, AccPDebID, AccPDebName, item.AmountCre, oValBook);
                        else
                            AccEntry(AccPDebID, AccPDebName, AccDeuID, AccDeuName, item.AmountDeb, oValBook);
                        break;
                    case 3:
                        AccEntry(AccDeuID, AccDeuName, AccPTraID, AccPTraName, item.AmountCre, oValBook);
                        break;
                    case 6:
                        if (item.AmountDeb > 0)
                            AccEntry(item.AccountID, item.AccountName, AccDeuID, AccDeuName, item.AmountDeb, oValBook);
                        break;
                    case 7:
                        if (item.AmountDeb > 0)
                            AccEntry(AccIbaID, AccIbaName, AccDeuID, AccDeuName, item.AmountDeb, oValBook);
                        break;
                }
            }
            return oValBook;
            //            Select C_BANKBOOK
            //Scan
            //    Do Case

            //        Case(typeid = 1 Or typeid = 5 Or typeid = 8 Or typeid = 9) And amountcre> 0

            //            Thisform.SetAccount(lcAccBankID, lcAccBankNa, lcAccPCreID, lcAccPCreNa, amountcre)


            //        Case(typeid = 1 Or typeid = 5 Or typeid = 8 Or typeid = 9) And amountdeb> 0

            //            Thisform.SetAccount(lcAccCheRID, lcAccCheRNa, lcAccBankID, lcAccBankNa, amountdeb)


            //        Case(typeid = 2 Or typeid = 4) And amountcre> 0

            //            Thisform.SetAccount(lcAccBankID, lcAccBankNa, lcAccPDebID, lcAccPDebNa, amountcre)


            //        Case(typeid = 2 Or typeid = 4) And amountdeb> 0

            //            Thisform.SetAccount(lcAccPDebID, lcAccPDebNa, lcAccBankID, lcAccBankNa, amountdeb)


            //        Case typeid = 3

            //            Thisform.SetAccount(lcAccBankID, lcAccBankNa, lcAccPTraID, lcAccPTraNa, amountcre)



            //        Case typeid = 6 And amountdeb> 0

            //            Thisform.SetAccount(AccountID, accname, lcAccBankID, lcAccBankNa, amountdeb)


            //        Case typeid = 7 And amountdeb> 0

            //            Thisform.SetAccount(lcAccIvaBID, lcAccIvaBNa, lcAccBankID, lcAccBankNa, amountdeb)

            //    Endcase
            //Endscan
            //Select C_ENTRIES
            //Scan
            //    Do Case
            //        Case debe > haber And haber> 0

            //            Replace debe With debe-haber,haber With 0

            //        Case haber> debe And debe> 0

            //            Replace haber With haber-debe,debe With 0

            //    Endcase
            //Endscan
        }
        private void AccEntry(string AccDebID, string AccDebName, string AccCreID, string AccCreName, decimal Amount, List<enTaxBook> oValBook)
        {
            int index = -1;
            for (int i = 0; i < oValBook.Count; i++)
            {
                if (oValBook[i].AccountID == AccDebID)
                {
                    index = i;
                    break;
                }
            }
            if (index == -1)
            {
                oValBook.Add(new enTaxBook()
                {
                    AccountID = AccDebID,
                    AccountName = AccDebName,
                    IsDebit = true
                });
                index = oValBook.Count - 1;
            }
            oValBook[index].AmountTax += Amount;
            index = -1;
            for (int i = 0; i < oValBook.Count; i++)
            {
                if (oValBook[i].AccountID == AccCreID)
                {
                    index = i;
                    break;
                }
            }
            if (index == -1)
            {
                oValBook.Add(new enTaxBook()
                {
                    AccountID = AccCreID,
                    AccountName = AccCreName,
                    IsDebit = false
                });
                index = oValBook.Count - 1;
            }
            oValBook[index].AmountTax += Amount;
        }
        #endregion

        #region ValidLocked
        public override string ValidLocked()
        {
            string RetVal = "";
            if (TranTSumm.Where(x => x.IsLocked).ToList().Count() > 0)
                RetVal += "Existen Transferencias Recbidas que han sido Procesadas en Otros Comprobantes";
            return RetVal;
        }
        #endregion
    }
}

