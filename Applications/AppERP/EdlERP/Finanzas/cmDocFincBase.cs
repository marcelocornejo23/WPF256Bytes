using EdlERP.Deudores;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Finanzas
{
    #region dgChecTBook
    public class dgChecTBook : Edl256.dgDocDetail
    {
        private int _tbankid;
        private string _bankcityid;
        private int _bankid;
        private int _cityid;
        private string _checknum;
        private string _currency;
        private int _currencyid;
        private DateTime _checkdate;
        private decimal _amount;
        private int _hsa;
        private string _bankname;
        private string _cityname;
        private string _provcode;
        private string _accountid;
        private string _accountname;
        private bool _own;
        private bool _selected;
        private int _custchecid;

        #region Properties
        public int TBankID
        {
            get { return _tbankid; }
            set { _tbankid = value; RaisePropertyChanged("TBankID"); }
        }
        public string BankCityID
        {
            get { return _bankcityid; }
            set { _bankcityid = value; RaisePropertyChanged("BankCityID"); }
        }
        public string BankName
        {
            get { return _bankname; }
            set { _bankname = value; RaisePropertyChanged("BankName"); }
        }
        public DateTime CheckDate
        {
            get { return _checkdate; }
            set { _checkdate = value; RaisePropertyChanged("CheckDate"); }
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
        public bool Own
        {
            get { return _own; }
            set { _own = value; RaisePropertyChanged("Own");
                RaisePropertyChanged("Flag");
            }
        }
        public string Flag
        {
            get
            {
                return Own ? "green" : "";
            }
        }
        public bool Selected
        {
            get { return _selected; }
            set { _selected = value; RaisePropertyChanged("Selected"); }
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
        public int CurrencyID
        {
            get { return _currencyid; }
            set { _currencyid = value; RaisePropertyChanged("CurrencyID"); }
        }
        public int CustChecID
        {
            get { return _custchecid; }
            set { _custchecid = value; RaisePropertyChanged("CustChecID"); }
        }
        #endregion

        #region Validation Unique
        public int BankID
        {
            get { return _bankid; }
            set
            {
                _bankid = value;
                RaisePropertyChanged("BankID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public int CityID
        {
            get { return _cityid; }
            set
            {
                _cityid = value;
                RaisePropertyChanged("CityID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string CheckNum
        {
            get { return _checknum; }
            set
            {
                _checknum = value;
                RaisePropertyChanged("CheckNum");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string Currency
        {
            get { return _currency; }
            set
            {
                _currency = value;
                RaisePropertyChanged("Currency");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return BankID.ToString() + CityID.ToString() + CheckNum + Currency;
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "BankID":
                    if (BankID == 0)
                        ErrorMsg = "DEBE INGRESARSE EL BANCO";
                    break;
                case "CityID":
                    if (CityID == 0)
                        ErrorMsg = "DEBE INGRESARSE LA LOCALIDAD";
                    break;
                case "CheckNum":
                    if (string.IsNullOrEmpty(CheckNum))
                        ErrorMsg = "DEBE INGRESARSE EL NUMERO DE CHEQUE";
                    else
                    {
                        if (CheckNum.Trim().Length < 8)
                        {
                            ErrorMsg = "EL NUMERO DE CHEQUE DEBE TENER OCHO DIGITOS";
                        }
                    }
                    break;
                case "CheckDate":
                    if (CheckDate == new DateTime(2001, 01, 01))
                        ErrorMsg = "DEBE INGRESARSE LA FECHA";
                    break;
                case "Amount":
                    if (Amount <= 0)
                        ErrorMsg = "EL IMPORTE DEBE SER MAYOR QUE CERO";
                    break;
                case "IsInvalid":
                    if (IsInvalid)
                        ErrorMsg = "ESTE CHEQUE YA FUE REGISTRADO EN EL COMPROBANTE " + MsgInvalid;
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region dgChecPBook
    public class dgChecPBook : Edl256.dgDocDetail
    {
        private int _tbankid;
        private int _bankid;
        private int _cityid;
        private string _checknum;
        private string _currency;
        private int _currencyid;
        private DateTime _checkdate;
        private decimal _amount;
        private int _hsa;
        private string _bankname;
        private string _cityname;
        private string _provcode;
        private string _accountid;
        private string _accountname;

        #region Properties
        public int TBankID
        {
            get { return _tbankid; }
            set { _tbankid = value; RaisePropertyChanged("TBankID"); }
        }
        public string BankName
        {
            get { return _bankname; }
            set { _bankname = value; RaisePropertyChanged("BankName"); }
        }
        public DateTime CheckDate
        {
            get { return _checkdate; }
            set { _checkdate = value; RaisePropertyChanged("CheckDate"); }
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
        public int CurrencyID
        {
            get { return _currencyid; }
            set { _currencyid = value; RaisePropertyChanged("CurrencyID"); }
        }
        #endregion

        #region Validation Unique
        public int BankID
        {
            get { return _bankid; }
            set
            {
                _bankid = value;
                RaisePropertyChanged("BankID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public int CityID
        {
            get { return _cityid; }
            set
            {
                _cityid = value;
                RaisePropertyChanged("CityID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string CheckNum
        {
            get { return _checknum; }
            set
            {
                _checknum = value;
                RaisePropertyChanged("CheckNum");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string Currency
        {
            get { return _currency; }
            set
            {
                _currency = value;
                RaisePropertyChanged("Currency");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return BankID.ToString() + CityID.ToString() + CheckNum + Currency;
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "BankID":
                    if (BankID == 0)
                        ErrorMsg = "DEBE INGRESARSE EL BANCO";
                    break;
                case "CityID":
                    if (CityID == 0)
                        ErrorMsg = "DEBE INGRESARSE LA LOCALIDAD";
                    break;
                case "CheckNum":
                    if (string.IsNullOrEmpty(CheckNum))
                        ErrorMsg = "DEBE INGRESARSE EL NUMERO DE CHEQUE";
                    else
                    {
                        if (CheckNum.Trim().Length < 8)
                        {
                            ErrorMsg = "EL NUMERO DE CHEQUE DEBE TENER OCHO DIGITOS";
                        }
                    }
                    break;
                case "CheckDate":
                    if (CheckDate == new DateTime(2001, 01, 01))
                        ErrorMsg = "DEBE INGRESARSE LA FECHA";
                    break;
                case "Amount":
                    if (Amount <= 0 & DocTyp != "PG")
                        ErrorMsg = "EL IMPORTE DEBE SER MAYOR QUE CERO";
                    break;
                case "IsInvalid":
                    if (IsInvalid)
                        ErrorMsg = "ESTE CHEQUE YA FUE REGISTRADO EN EL COMPROBANTE " + MsgInvalid;
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region dgTranTBook
    public class dgTranTBook : Edl256.dgDocDetail
    {
        private int _tbankid;
        private int _bankid;
        private int _ttypeid;
        private DateTime _bankdate;
        private decimal _amount;
        private string _bankname;
        private string _ttypename;
        private string _accountid;
        private string _accountname;
        private string _currency;
        private string _note;
        private string _received;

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
        public int TTypeID
        {
            get { return _ttypeid; }
            set { _ttypeid = value; RaisePropertyChanged("TTypeID"); }
        }
        public string TTypeName
        {
            get { return _ttypename; }
            set { _ttypename = value; RaisePropertyChanged("TTypeName"); }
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
        public string Currency
        {
            get { return _currency; }
            set { _currency = value; RaisePropertyChanged("Currency"); }
        }
        public string Note
        {
            get { return _note; }
            set { _note = value; RaisePropertyChanged("Note"); }
        }
        public string Received
        {
            get { return _received; }
            set { _received = value; RaisePropertyChanged("Received"); }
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
                case "TBankID":
                    if (TBankID == 0)
                        ErrorMsg = "DEBE SELECCIONAR UNA TRANSFERENCIA";
                    break;
                    //case "BankID":
                    //    if (BankID == 0)
                    //        ErrorMsg = "DEBE INGRESARSE EL BANCO";
                    //    break;
                    //case "TTypeID":
                    //    if (TTypeID == 0)
                    //        ErrorMsg = "DEBE INGRESARSE EL TIPO DE TRANSFERENCIA";
                    //    break;
                    //case "BankDate":
                    //    if (BankDate == new DateTime(2001, 01, 01))
                    //        ErrorMsg = "DEBE INGRESARSE LA FECHA";
                    //    break;
                    //case "Amount":
                    //    if (Amount <= 0)
                    //        ErrorMsg = "EL IMPORTE DEBE SER MAYOR QUE CERO";
                    //    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region dgTranPBook
    public class dgTranPBook : Edl256.dgDocDetail
    {
        private int _tbankid;
        private int _bankid;
        private int _ttypeid;
        private DateTime _docdate;
        private DateTime _bankdate;
        private decimal _amount;
        private string _bankname;
        private string _ttypename;
        private string _accountid;
        private string _accountname;
        private string _currency;

        #region Properties
        public int TBankID
        {
            get { return _tbankid; }
            set { _tbankid = value; RaisePropertyChanged("TBankID"); }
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
        public string Currency
        {
            get { return _currency; }
            set { _currency = value; RaisePropertyChanged("Currency"); }
        }
        #endregion

        #region Validation Unique
        //NO CONTROLA DUPLICADOS
        //SE PUEDEN CARGAR DOS DEBITOS DE LA MISMA FECHA Y HASTA EL MISMO IMPORTE
        public int BankID
        {
            get { return _bankid; }
            set
            {
                _bankid = value;
                RaisePropertyChanged("BankID");
                //RaisePropertyChanged("UniqueID");
            }
        }
        public int TTypeID
        {
            get { return _ttypeid; }
            set
            {
                _ttypeid = value;
                RaisePropertyChanged("TTypeID");
                //RaisePropertyChanged("UniqueID");
            }
        }
        //public override string UniqueID
        //{
        //    get
        //    {
        //        return BankID.ToString() + TTypeID.ToString();
        //    }
        //}
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "BankID":
                    if (BankID == 0)
                        ErrorMsg = "DEBE INGRESARSE EL BANCO";
                    break;
                case "TTypeID":
                    if (TTypeID == 0)
                        ErrorMsg = "DEBE INGRESARSE EL TIPO DE TRANSFERENCIA";
                    break;
                case "BankDate":
                    if (BankDate == new DateTime(2001, 01, 01))
                        ErrorMsg = "DEBE INGRESARSE LA FECHA";
                    break;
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

    #region dgCashsBook
    public class dgCashsBook : Edl256.dgDocDetail
    {
        private int _tbankid;
        private int _cashid;
        private decimal _amount;
        private string _cashname;
        private string _shortname;
        private string _currency;
        private string _currencyname;
        private string _accountid;
        private string _accountname;

        #region Properties
        public int TBankID
        {
            get { return _tbankid; }
            set { _tbankid = value; RaisePropertyChanged("TBankID"); }
        }
        public string CashName
        {
            get { return _cashname; }
            set { _cashname = value; RaisePropertyChanged("CashName"); }
        }
        public string ShortName
        {
            get { return _shortname; }
            set { _shortname = value; RaisePropertyChanged("ShortName"); }
        }
        public decimal Amount
        {
            get { return _amount; }
            set { _amount = value; RaisePropertyChanged("Amount"); }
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
        #endregion

        #region Validation Unique
        public int CashID
        {
            get { return _cashid; }
            set
            {
                _cashid = value;
                RaisePropertyChanged("CashID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return CashID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "CashID":
                    if(CashName=="AJUSTE")
                    {
                        CashID = 0;
                    }
                    break;
                case "Amount":
                    if (Amount < 0 & CashID != 0)
                        ErrorMsg = "EL IMPORTE DEBE TENER UN VALOR POSITIVO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region dgTaxesBook
    public class dgTaxesBook : Edl256.dgDocDetail
    {
        private int _tbankid;
        private int _taxid;
        private int _taxtypeid;
        private decimal _coeficiente;
        private decimal _tasa;
        private decimal _amountgrav;
        private decimal _amount;
        private decimal _amounttax;
        private string _taxname;
        private string _shortname;
        private string _accountid;
        private string _accountname;
        private bool _amountzero;

        #region Properties
        public int TBankID
        {
            get { return _tbankid; }
            set { _tbankid = value; RaisePropertyChanged("TBankID"); }
        }
        public int TaxTypeID
        {
            get { return _taxtypeid; }
            set { _taxtypeid = value; RaisePropertyChanged("TaxTypeID"); }
        }
        public string TaxName
        {
            get { return _taxname; }
            set { _taxname = value; RaisePropertyChanged("TaxName"); }
        }
        public string ShortName
        {
            get { return _shortname; }
            set { _shortname = value; RaisePropertyChanged("ShortName"); }
        }
        public decimal Coeficiente
        {
            get { return _coeficiente; }
            set { _coeficiente = value; RaisePropertyChanged("Coeficiente"); }
        }
        public decimal Tasa
        {
            get { return _tasa; }
            set { _tasa = value; RaisePropertyChanged("Tasa"); }
        }
        public decimal AmountGrav
        {
            get { return _amountgrav; }
            set { _amountgrav = value; RaisePropertyChanged("AmountGrav"); }
        }
        public decimal Amount
        {
            get { return _amount; }
            set
            {
                _amount = value;
                _amounttax = value;
                RaisePropertyChanged("Amount");
                RaisePropertyChanged("AmountTax");
            }
        }

        public decimal AmountTax
        {
            get { return _amounttax; }
            set { _amounttax = value; RaisePropertyChanged("AmountTax"); }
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
        public bool AmountZero
        {
            get { return _amountzero; }
            set { _amountzero = value; RaisePropertyChanged("AmountZero"); }
        }
        #endregion

        #region Validation Unique
        public int TaxID
        {
            get { return _taxid; }
            set
            {
                _taxid = value;
                RaisePropertyChanged("TaxID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return TaxID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "TaxID":
                    if (TaxID == 0)
                        ErrorMsg = "DEBE INGRESARSE EL TIPO DE IMPUESTO";
                    break;
                case "AmountTax":
                    if (Amount < 0)
                        ErrorMsg = "EL IMPORTE DEBE TENER UN VALOR POSITIVO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region dgRetencionesAct
    public class dgRetencionesAct : dgTaxesBook
    {
        private int _docpto;
        private string _docnum;
        private string _cuit;

        public string Cuit
        {
            get { return _cuit; }
            set { _cuit = value; RaisePropertyChanged("Cuit"); }
        }

        #region Validation Unique
        public int DocPto
        {
            get { return _docpto; }
            set
            {
                _docpto = value;
                RaisePropertyChanged("DocPto");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string DocNum
        {
            get { return _docnum; }
            set
            {
                _docnum = value;
                RaisePropertyChanged("DocNum");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return TaxID.ToString() + "*" + DocPto.ToString() + "*" + DocNum.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "TaxID":
                    if (TaxID == 0)
                        ErrorMsg = "DEBE INGRESARSE EL TIPO DE IMPUESTO";
                    break;
                case "DocNum":
                    if ((String.IsNullOrEmpty(DocNum) || DocNum == "0") & Amount > 0)
                        ErrorMsg = "DEBE INGRESAR EL NUMERO DE COMPROBANTE";
                    break;
                case "AmountTax":
                    if (Amount < 0)
                        ErrorMsg = "EL IMPORTE DEBE TENER UN VALOR POSITIVO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region cmDocFincBase
    public class cmDocFincBase : EdlERP.cmDocEntry
    {
        #region Fields
        private string _doclet;
        private int _docpto;
        private DateTime _docdate;
        private decimal _amount;
        //private int _copies;
        public bool OwnChecks;
        private string _noteheader;
        private string _notefooter;
        #endregion

        #region Properties
        [Edl256.Help(HelpText = "NotQuery")]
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
            set
            {
                _amount = value;
                RaisePropertyChanged("Amount");
                UpdEntry();
            }
        }
        //public int Copies
        //{
        //    get { return _copies; }
        //    set { _copies = value; RaisePropertyChanged("Copies"); }
        //}
        public string NoteHeader
        {
            get { return _noteheader; }
            set { _noteheader = value; RaisePropertyChanged("NoteHeader"); }
        }
        public string NoteFooter
        {
            get { return _notefooter; }
            set { _notefooter = value; RaisePropertyChanged("NoteFooter"); }
        }
        #endregion

        #region OtherProperties
        public DateTime ValDateMin;
        public DateTime ValDateMax;
        #endregion

        #region Detail
        public Edl256.FullObservableCollection<dgChecTBook> ChecTBook = new Edl256.FullObservableCollection<dgChecTBook>();
        public Edl256.FullObservableCollection<dgChecPBook> ChecPBook = new Edl256.FullObservableCollection<dgChecPBook>();
        public Edl256.FullObservableCollection<dgTranTBook> TranTBook = new Edl256.FullObservableCollection<dgTranTBook>();
        public Edl256.FullObservableCollection<dgTranPBook> TranPBook = new Edl256.FullObservableCollection<dgTranPBook>();
        public Edl256.FullObservableCollection<dgCashsBook> CashsBook = new Edl256.FullObservableCollection<dgCashsBook>();
        public Edl256.FullObservableCollection<dgTaxesBook> TaxesBook = new Edl256.FullObservableCollection<dgTaxesBook>();
        public cmDocFincBase()
        {
            ChecTBook.CollectionChanged += ChecTBook_CollectionChanged;
            ChecPBook.CollectionChanged += ChecPBook_CollectionChanged;
            TranTBook.CollectionChanged += TranTBook_CollectionChanged;
            TranPBook.CollectionChanged += TranPBook_CollectionChanged;
            CashsBook.CollectionChanged += CashsBook_CollectionChanged;
            TaxesBook.CollectionChanged += TaxesBook_CollectionChanged;
        }

        private void ChecTBook_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumChecTTot");
            RaisePropertyChanged("QtyChecTTot");
            RaisePropertyChanged("SumChecTDep");
            RaisePropertyChanged("QtyChecTDep");
            SetTotal();
        }
        private void ChecPBook_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumChecPTot");
            RaisePropertyChanged("QtyChecPTot");
            SetTotal();
        }
        private void TranTBook_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumTranTTot");
            RaisePropertyChanged("QtyTranTTot");
            SetTotal();
        }
        private void TranPBook_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumTranPTot");
            RaisePropertyChanged("QtyTranPTot");
            SetTotal();
        }
        private void CashsBook_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            CashsBookRaise();
        }
        public void CashsBookRaise()
        {
            RaisePropertyChanged("SumCashsTot");
            SetTotal();
        }
        private void TaxesBook_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            TaxesBookRaise();
        }
        public void TaxesBookRaise()
        {
            RaisePropertyChanged("SumTaxesTot");
            SetTotal();
        }
        public virtual void SetTotal() { }
        #endregion

        #region SubTotales
        public decimal SumChecTTot
        {
            get { return ChecTBook.Where(x => !String.IsNullOrWhiteSpace(x.CheckNum)).Select(x => x.Amount).Sum(); }
        }
        public int QtyChecTTot
        {
            get { return ChecTBook.Where(x => !String.IsNullOrWhiteSpace(x.CheckNum)).Count(); }
        }
        public decimal SumChecTDep
        {
            get { return ChecTBook.Where(x => !String.IsNullOrWhiteSpace(x.CheckNum) & x.Selected).Select(x => x.Amount).Sum(); }
        }
        public int QtyChecTDep
        {
            get { return ChecTBook.Where(x => !String.IsNullOrWhiteSpace(x.CheckNum) & x.Selected).Count(); }
        }
        public decimal SumChecPTot
        {
            get { return ChecPBook.Where(x => !String.IsNullOrWhiteSpace(x.CheckNum)).Select(x => x.Amount).Sum(); }
        }
        public int QtyChecPTot
        {
            get { return ChecPBook.Where(x => !String.IsNullOrWhiteSpace(x.CheckNum)).Count(); }
        }
        public decimal SumTranTTot
        {
            get { return TranTBook.Where(x => !String.IsNullOrWhiteSpace(x.BankName)).Select(x => x.Amount).Sum(); }
        }
        public int QtyTranTTot
        {
            get { return TranTBook.Where(x => !String.IsNullOrWhiteSpace(x.BankName)).Count(); }
        }
        public decimal SumTranPTot
        {
            get { return TranPBook.Where(x => !String.IsNullOrWhiteSpace(x.BankName)).Select(x => x.Amount).Sum(); }
        }
        public int QtyTranPTot
        {
            get { return TranPBook.Where(x => !String.IsNullOrWhiteSpace(x.BankName)).Count(); }
        }
        public decimal SumCashsTot
        {
            get { return CashsBook.Where(x => !String.IsNullOrWhiteSpace(x.CashName)).Select(x => x.Amount).Sum(); }
        }
        public decimal SumTaxesTot
        {
            get { return TaxesBook.Where(x => !String.IsNullOrWhiteSpace(x.TaxName)).Select(x => x.Amount).Sum(); }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            BaseResetList();
            FincResetList();
        }
        public void FincResetList()
        {
            if (ChecTBook != null) ChecTBook.Clear();
            if (ChecPBook != null) ChecPBook.Clear();
            if (TranTBook != null) TranTBook.Clear();
            if (TranPBook != null) TranPBook.Clear();
            if (CashsBook != null) CashsBook.Clear();
            if (TaxesBook != null) TaxesBook.Clear();
        }
        #endregion

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            Type type = oRow.GetType();
            switch (type.Name)
            {
                case "dgChecTBook":
                    ChecTBook.RemoveAt(currIndex);
                    break;
                case "dgChecPBook":
                    ChecPBook.RemoveAt(currIndex);
                    break;
                case "dgTranTBook":
                    TranTBook.RemoveAt(currIndex);
                    break;
                case "dgTranPBook":
                    TranPBook.RemoveAt(currIndex);
                    break;
                case "dgCashsBook":
                    CashsBook.RemoveAt(currIndex);
                    break;
                case "dgTaxesBook":
                    TaxesBook.RemoveAt(currIndex);
                    break;
            }
        }
        #endregion

        #region ValidLocked
        public override string ValidLocked()
        {
            string RetVal = "";
            if (ChecTBook.Where(x => x.IsLocked).ToList().Count() > 0)
                RetVal += "Existen Cheques de Terceros que han sido Procesados en Otros Comprobantes";
            if (ChecPBook.Where(x => x.IsLocked).ToList().Count() > 0)
                RetVal += "Existen Cheques Propios que han sido Procesados en Otros Comprobantes" + (RetVal.Length > 0 ? Environment.NewLine : "");
            if (TranPBook.Where(x => x.IsLocked).ToList().Count() > 0)
                RetVal += "Existen Transferencias Propias que han sido Procesadas en Otros Comprobantes" + (RetVal.Length > 0 ? Environment.NewLine : "");
            if (ChecPBook.Where(x => x.IsLocked).ToList().Count() > 0)
                RetVal += "Existen Transferencias Recibidas que han sido Procesadas en Otros Comprobantes" + (RetVal.Length > 0 ? Environment.NewLine : "");
            return RetVal;
        }
        #endregion

        #region Importes
        public List<EdlERP.enInvAmount> InvAmount
        {
            get
            {
                List<EdlERP.enInvAmount> Col = new List<enInvAmount>();
                if (ChecTBook.Count > 0)
                {
                    Col.Add(new EdlERP.enInvAmount()
                    {
                        AlternationIndex = 1,
                        Description = "Cheques Terceros",
                        Amount = ChecTBook.Sum(x => x.Amount),
                    });
                }
                if (ChecPBook.Count > 0)
                {
                    Col.Add(new EdlERP.enInvAmount()
                    {
                        AlternationIndex = 1,
                        Description = "Cheques Propios",
                        Amount = ChecPBook.Sum(x => x.Amount),
                    });
                }
                if (TranTBook.Count > 0)
                {
                    Col.Add(new EdlERP.enInvAmount()
                    {
                        AlternationIndex = 1,
                        Description = "Transf. Recibidas",
                        Amount = TranTBook.Sum(x => x.Amount),
                    });
                }
                if (TranPBook.Count > 0)
                {
                    Col.Add(new EdlERP.enInvAmount()
                    {
                        AlternationIndex = 1,
                        Description = "Transf. Emitidas",
                        Amount = TranPBook.Sum(x => x.Amount),
                    });
                }
                if (TaxesBook.Count > 0)
                {
                    List<EdlERP.enInvAmount> oTaxes = TaxesBook.
                    Select(z => new EdlERP.enInvAmount
                    {
                        Description = z.ShortName,
                        Amount = z.Amount,
                        AlternationIndex = 1
                    }).ToList();
                    Col.AddRange(oTaxes);
                }
                if (CashsBook.Where(x => x.CashID != 0).ToList().Count > 0)
                {
                    Col.Add(new EdlERP.enInvAmount()
                    {
                        AlternationIndex = 1,
                        Description = "Efectivo",
                        Amount = CashsBook.Where(x => x.CashID != 0).Sum(x => x.Amount),
                    });
                }
                if (CashsBook.Where(x => x.CashID == 0).ToList().Count > 0)
                {
                    Col.Add(new EdlERP.enInvAmount()
                    {
                        AlternationIndex = 1,
                        Description = "Ajuste",
                        Amount = CashsBook.Where(x => x.CashID == 0).Sum(x => x.Amount),
                    });
                }
                Col.Add(new EdlERP.enInvAmount()
                {
                    AlternationIndex = 4,
                    Description = "T O T A L",
                    IsEnabled = true,
                    Amount = Amount,
                });
                return Col;
            }
        }
        #endregion

        #region ValEntry
        public List<enTaxBook> ValEntry()
        {
            List<enTaxBook> oValBook = new List<enTaxBook>();
            if (ChecTBook.Count > 0)
            {
                List<enTaxBook> oValues = ChecTBook.GroupBy(x => new { x.AccountID, x.AccountName })
                    .Select(y => new enTaxBook
                    {
                        AccountID = y.First().AccountID,
                        AccountName = y.First().AccountName,
                        AmountTax = y.Sum(z => z.Amount)
                    }).ToList();
                oValBook.AddRange(oValues);
            }
            if (ChecPBook.Count > 0)
            {
                List<enTaxBook> oValues = ChecPBook.GroupBy(x => new { x.AccountID, x.AccountName })
                    .Select(y => new enTaxBook
                    {
                        AccountID = y.First().AccountID,
                        AccountName = y.First().AccountName,
                        AmountTax = y.Sum(z => z.Amount)
                    }).ToList();
                oValBook.AddRange(oValues);
            }
            if (TranTBook.Count > 0)
            {
                List<enTaxBook> oValues = TranTBook.GroupBy(x => new { x.AccountID, x.AccountName })
                    .Select(y => new enTaxBook
                    {
                        AccountID = y.First().AccountID,
                        AccountName = y.First().AccountName,
                        AmountTax = y.Sum(z => z.Amount)
                    }).ToList();
                oValBook.AddRange(oValues);
            }
            if (TranPBook.Count > 0)
            {
                List<enTaxBook> oValues = TranPBook.GroupBy(x => new { x.AccountID, x.AccountName })
                    .Select(y => new enTaxBook
                    {
                        AccountID = y.First().AccountID,
                        AccountName = y.First().AccountName,
                        AmountTax = y.Sum(z => z.Amount)
                    }).ToList();
                oValBook.AddRange(oValues);
            }
            if (CashsBook.Count > 0)
            {
                List<enTaxBook> oValues = CashsBook.GroupBy(x => new { x.AccountID, x.AccountName })
                    .Select(y => new enTaxBook
                    {
                        AccountID = y.First().AccountID,
                        AccountName = y.First().AccountName,
                        AmountTax = y.Sum(z => z.Amount)
                    }).ToList();
                oValBook.AddRange(oValues);
            }
            if (TaxesBook.Count > 0)
            {
                List<enTaxBook> oValues = TaxesBook.GroupBy(x => new { x.AccountID, x.AccountName })
                    .Select(y => new enTaxBook
                    {
                        AccountID = y.First().AccountID,
                        AccountName = y.First().AccountName,
                        AmountTax = y.Sum(z => z.Amount)
                    }).ToList();
                oValBook.AddRange(oValues);
            }
            return oValBook;
        }
        #endregion
    }
    #endregion

    #region dgInvoices
    public class dgInvoices : Edl256.dgDocDetail
    {
        private int _entityid;
        private string _entityname;
        private int _cbtetipo;
        private string _doc;
        private DateTime _duedate;
        private DateTime _docdate;
        private DateTime _findate;
        private DateTime _recdate;
        private decimal _discfinc;
        private decimal _amountivc;
        private decimal _amounttax;
        private decimal _amountdoc;
        private decimal _amountpay;
        private decimal _amountpan;
        private decimal _amountpag;
        private string _note;
        private bool _applydisc;
        private string _paytypename;
        private string _paymethname;
        private int _daysval;

        #region Properties
        public int EntityID
        {
            get { return _entityid; }
            set { _entityid = value; RaisePropertyChanged("EntityID"); }
        }
        public string EntityName
        {
            get { return _entityname; }
            set { _entityname = value; RaisePropertyChanged("EntityName"); }
        }
        public string Note
        {
            get { return _note; }
            set
            {
                _note = value;
                RaisePropertyChanged("Note");
                ToolTip = String.IsNullOrEmpty(value) ? null : value;
                RaisePropertyChanged("ToolTip");
            }
        }
        public int CbteTipo
        {
            get { return _cbtetipo; }
            set { _cbtetipo = value; RaisePropertyChanged("CbteTipo"); }
        }
        public string Doc
        {
            get { return _doc; }
            set
            {
                _doc = value;
                RaisePropertyChanged("Doc");
                RaisePropertyChanged("Flag2");
            }
        }
        public DateTime DueDate
        {
            get { return _duedate; }
            set { _duedate = value; RaisePropertyChanged("DueDate");
                RaisePropertyChanged("DueDays");
            }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate");}
        }

        public DateTime RecDate
        {
            get { return _recdate; }
            set
            {
                _recdate = value; RaisePropertyChanged("RecDate");
                RaisePropertyChanged("DueDays");
            }
        }
        public int DueDays
        {
            get
            {
                int RetVal = 0;
                if(_duedate>_recdate)
                {
                    TimeSpan tspan = _duedate - _recdate;
                    RetVal = tspan.Days;
                }
                return RetVal;
            }
        }
        public DateTime FinDate
        {
            get { return _findate; }
            set { _findate = value; RaisePropertyChanged("FinDate"); }
        }
        public decimal DiscFinc
        {
            get { return _discfinc; }
            set
            {
                _discfinc = value;
                RaisePropertyChanged("DiscFinc");
                RaisePropertyChanged("AmountDto");
            }
        }
        public decimal AmountDto
        {
            get
            {
                decimal RetVal = 0;
                if (AmountPay + AmountPan == 0)
                {
                    //solo se puede aplicar el descuento financiero si la 
                    //factura esta impaga totalmente, de este modo se evita
                    //que se aplique mas de una vez
                    RetVal = Math.Round(AmountDoc * DiscFinc / 100, 2);
                }
                return RetVal;
            }
        }
        public decimal AmountIvc
        {
            get { return _amountivc; }
            set { _amountivc = value; RaisePropertyChanged("AmountIvc"); }
        }
        public decimal AmountTax
        {
            get { return _amounttax; }
            set
            {
                _amounttax = value;
                RaisePropertyChanged("AmountTax");
                RaisePropertyChanged("AmountDtx");
            }
        }
        public decimal AmountDtx
        {
            get
            {
                decimal RetVal = 0;
                if (AmountPay + AmountPan == 0)
                {
                    //solo se puede aplicar el descuento financiero si la 
                    //factura esta impaga totalmente, de este modo se evita
                    //que se aplique mas de una vez
                    RetVal = Math.Round((AmountDoc - AmountTax) * DiscFinc / 100, 2);
                }
                return RetVal;
            }
        }
        public bool ApplyDisc
        {
            get { return _applydisc; }
            set
            {
                _applydisc = value;
                RaisePropertyChanged("ApplyDisc");
                RaisePropertyChanged("Flag");
            }
        }
        public decimal AmountDoc
        {
            get { return _amountdoc; }
            set
            {
                _amountdoc = value;
                RaisePropertyChanged("AmountDoc");
                RaisePropertyChanged("AmountSal");
                RaisePropertyChanged("AmountDto");
                RaisePropertyChanged("AmountDtx");
                RaisePropertyChanged("Flag");
            }
        }
        public decimal AmountPay
        {
            get { return _amountpay; }
            set
            {
                _amountpay = value;
                RaisePropertyChanged("AmountPay");
                RaisePropertyChanged("AmountPar");
                RaisePropertyChanged("AmountSal");
                RaisePropertyChanged("AmountDto");
                RaisePropertyChanged("AmountDtx");
                RaisePropertyChanged("Flag");
            }
        }
        public decimal AmountPan
        {
            get { return _amountpan; }
            set
            {
                _amountpan = value;
                RaisePropertyChanged("AmountPan");
                RaisePropertyChanged("AmountPar");
                RaisePropertyChanged("AmountSal");
                RaisePropertyChanged("AmountDto");
                RaisePropertyChanged("AmountDtx");
                RaisePropertyChanged("Flag");
            }
        }

        public decimal AmountPag
        {
            get { return _amountpag; }
            set
            {
                if (AmountSal < 0)
                {
                    if (value > 0)
                        value = value * -1;
                }
                else
                {
                    if (value < 0)
                        value = value * -1;
                }
                _amountpag = value;
                RaisePropertyChanged("AmountPag");
                RaisePropertyChanged("Flag");
            }
        }
        public decimal AmountPar
        {
            get { return AmountPay + AmountPan; }
        }
        public decimal AmountSal
        {
            get { return AmountDoc - AmountPay - AmountPan; }
        }
        public string PayTypeName
        {
            get { return _paytypename; }
            set { _paytypename = value; RaisePropertyChanged("PayTypeName"); }
        }
        public string PayMethName
        {
            get { return _paymethname; }
            set { _paymethname = value; RaisePropertyChanged("PayMethName"); }
        }
        public int DaysVal
        {
            get { return _daysval; }
            set { _daysval = value; RaisePropertyChanged("DaysVal"); }
        }
        public string Flag
        {
            get
            {
                string RetVal = "";
                if (AmountPag != 0)
                {
                    RetVal = AmountPag == AmountSal ? (ApplyDisc ? "red" : "green") : "yellow";
                }
                else
                {
                    RetVal = DiscFinc > 0 ? "gray" : "";
                }
                return RetVal;
            }
        }
        public string Flag2
        {
            get
            {
                string RetVal = "";
                switch (Doc.Substring(0, 2))
                {
                    case "RE":
                        RetVal = "blue";
                        break;
                    case "NC":
                        RetVal = "green";
                        break;
                    case "ND":
                        RetVal = "red";
                        break;
                }
                return RetVal;
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "AmountPag":
                    if (AmountDoc > 0 & AmountPag < 0)
                        ErrorMsg = "EL IMPORTE NO PUEDE SER NEGATIVO";
                    if (AmountDoc < 0 & AmountPag > 0)
                        ErrorMsg = "EL IMPORTE NO PUEDE SER POSITIVO";
                    if (AmountSal > 0 & AmountPag > AmountSal)
                        ErrorMsg = "EL IMPORTE NO PUEDE SER MAYOR QUE EL SALDO PENDIENTE";
                    if (AmountSal < 0 & AmountPag * -1 > AmountSal * -1)
                        ErrorMsg = "EL IMPORTE NO PUEDE SER MAYOR QUE EL SALDO PENDIENTE";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region enAccRel
    public class enAccRel
    {
        public int DocIDD { get; set; }
        public string DocD { get; set; }
        public int DocIDC { get; set; }
        public string DocC { get; set; }
        public decimal Amount { get; set; }
    }
    #endregion

    #region cmDocFincBInv
    public class cmDocFincBInv : cmDocFincBase
    {
        #region Fields
        public int TaxTypeGciaID = 9;
        public int TaxTypeIngBID = 10;
        private int _paytypeid;
        private string _paytypename;
        private string _cuit;
        private int _ivaid;
        private string _ivaname;
        private string _address;
        private string _cityname;
        private string _postalcode;
        private string _provincename;
        private string _provcode;
        #endregion

        #region Properties
        public decimal AmountVar;

        private DateTime _dateini;
        private DateTime _dateend;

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
        private decimal _amountdif;
        public decimal AmountDif
        {
            get { return _amountdif; }
            set { _amountdif = value; RaisePropertyChanged("AmountDif"); }
        }
        public int PayTypeID
        {
            get { return _paytypeid; }
            set { _paytypeid = value; RaisePropertyChanged("PayTypeID"); }
        }
        public string PayTypeName
        {
            get { return _paytypename; }
            set { _paytypename = value; RaisePropertyChanged("PayTypeName"); }
        }
        public string Cuit
        {
            get { return _cuit; }
            set { _cuit = value; RaisePropertyChanged("Cuit"); }
        }
        public int IvaID
        {
            get { return _ivaid; }
            set { _ivaid = value; RaisePropertyChanged("IvaID"); }
        }
        public string IvaName
        {
            get { return _ivaname; }
            set { _ivaname = value; RaisePropertyChanged("IvaName"); }
        }
        public string Address
        {
            get { return _address; }
            set { _address = value; RaisePropertyChanged("Address"); }
        }
        public string PostalCode
        {
            get { return _postalcode; }
            set { _postalcode = value; RaisePropertyChanged("PostalCode"); }
        }
        public string CityName
        {
            get { return _cityname; }
            set { _cityname = value; RaisePropertyChanged("CityName"); }
        }
        public string ProvinceName
        {
            get { return _provincename; }
            set { _provincename = value; RaisePropertyChanged("ProvinceName"); }
        }
        public string ProvCode
        {
            get { return _provcode; }
            set { _provcode = value; RaisePropertyChanged("ProvCode"); }
        }
        #endregion

        #region Detail
        public Edl256.FullObservableCollection<dgInvoices> Invoices = new Edl256.FullObservableCollection<dgInvoices>();
        public List<enAccRel> AccRel = new List<enAccRel>();

        public cmDocFincBInv()
        {
            Invoices.CollectionChanged += Invoices_CollectionChanged;
        }

        private void Invoices_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumAmountDoc");
            RaisePropertyChanged("SumAmountPar");
            RaisePropertyChanged("SumAmountSal");
            InvoicesRaise();
            if (DocTyp == "OP")    // retenciones
                TaxesBookRaise();
        }
        public void InvoicesRaise()
        {
            RaisePropertyChanged("SumAmountPag");
        }
        #endregion

        #region SetAccRel
        public void SetAccRel()
        {
            AccRel.Clear();
            List<dgInvoices> Cred = new List<dgInvoices>();
            foreach (dgInvoices item in Invoices.Where(x => x.AmountSal < 0 & x.AmountPag != 0).ToList())
            {
                Cred.Add(new dgInvoices { DocID = item.DocID, Doc = item.Doc, AmountPag = item.AmountPag * -1 });
            }
            foreach (dgInvoices item in Invoices)
            {
                if (item.AmountPag > 0)
                {
                    int docidd = item.DocID;
                    string docd = item.Doc;
                    decimal amountpag = item.ApplyDisc ? item.AmountPag - item.AmountDto : item.AmountPag;
                    int index = 0;
                    foreach (dgInvoices itec in Cred)
                    {
                        decimal amountcre = itec.AmountPag;
                        if (amountcre > 0)
                        {
                            decimal amountpax = amountpag < amountcre ? amountpag : amountcre;
                            Cred[index].AmountPag = Cred[index].AmountPag - amountpax;
                            int docidc = Cred[index].DocID;
                            string docc = Cred[index].Doc;
                            AccRel.Add(new enAccRel
                            {
                                DocIDD = docidd,
                                DocD = docd,
                                DocIDC = docidc,
                                DocC = docc,
                                Amount = amountpax
                            });
                            amountpag = amountpag - amountpax;
                            if (amountpag == 0)
                                break;
                        }
                        index++;
                    }
                    if (amountpag > 0)
                    {
                        AccRel.Add(new enAccRel
                        {
                            DocIDD = docidd,
                            DocD = docd,
                            DocIDC = 0,
                            DocC = "",
                            Amount = amountpag
                        });
                    }
                }
            }
        }
        #endregion

        #region SubTotales
        public decimal SumAmountDoc
        {
            get { return Invoices.Select(x => x.AmountDoc).Sum(); }
        }
        public decimal SumAmountPar
        {
            get { return Invoices.Select(x => x.AmountPar).Sum(); }
        }
        public decimal SumAmountSal
        {
            get { return Invoices.Select(x => x.AmountSal).Sum(); }
        }
        public decimal SumAmountPag
        {
            get { return Invoices.Select(x => x.AmountPag).Sum(); }
        }
        public decimal SumAmountDeb
        {
            get { return Invoices.Where(x => x.Doc.Substring(0, 2) == "FC" || x.Doc.Substring(0, 2) == "ND").Select(x => x.AmountPag).Sum(); }
        }
        public decimal SumAmountCre
        {
            get { return Invoices.Where(x => x.Doc.Substring(0, 2) == "NC" || x.Doc.Substring(0, 2) == "RE" || x.Doc.Substring(0, 2) == "OP").Select(x => x.AmountPag * -1).Sum(); }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            BaseResetList();
            FincResetList();
            if (Invoices != null) Invoices.Clear();
            if (AccRel != null) AccRel.Clear();
        }
        #endregion
    }
    #endregion
}
