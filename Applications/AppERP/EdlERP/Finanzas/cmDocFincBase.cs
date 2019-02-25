using System;
using System.Collections.Generic;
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
        private int _bankid;
        private int _cityid;
        private string _checknum;
        private string _currency;
        private DateTime _checkdate;
        private decimal _amount;
        private int _hsa;
        private string _bankname;
        private string _cityname;
        private string _provinceid;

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
        public string ProvinceID
        {
            get { return _provinceid; }
            set
            {
                _provinceid = value;
                RaisePropertyChanged("ProvinceID");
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
                    if (!String.IsNullOrEmpty(ProvinceID))
                    {
                        RetVal = RetVal + " (" + ProvinceID.Trim() + ")";
                    }
                }
                return RetVal;
            }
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
                    if (BankID==0)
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
                        if(CheckNum.Trim().Length<8)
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
                    if (Amount<=0)
                        ErrorMsg = "EL IMPORTE DEBE SER MAYOR QUE CERO";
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
        private DateTime _checkdate;
        private decimal _amount;
        private int _hsa;
        private string _bankname;
        private string _cityname;
        private string _provinceid;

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
        public string ProvinceID
        {
            get { return _provinceid; }
            set
            {
                _provinceid = value;
                RaisePropertyChanged("ProvinceID");
                RaisePropertyChanged("City");
            }
        }
        public string City
        {
            get
            {
                string RetVal = "";
                if(!String.IsNullOrEmpty(CityName))
                {
                    RetVal = CityName.Trim();
                    if (!String.IsNullOrEmpty(ProvinceID))
                    {
                        RetVal = RetVal + " (" + ProvinceID.Trim() + ")";
                    }
                }
                return RetVal;
            }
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
        public int TTypeID
        {
            get { return _ttypeid; }
            set
            {
                _ttypeid = value;
                RaisePropertyChanged("TTypeID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return BankID.ToString() + TTypeID.ToString();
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

    #region dgTranPBook
    public class dgTranPBook : Edl256.dgDocDetail
    {
        private int _tbankid;
        private int _bankid;
        private int _ttypeid;
        private DateTime _bankdate;
        private decimal _amount;
        private string _bankname;
        private string _ttypename;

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
        public int TTypeID
        {
            get { return _ttypeid; }
            set
            {
                _ttypeid = value;
                RaisePropertyChanged("TTypeID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return BankID.ToString() + TTypeID.ToString();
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
        public decimal Amount
        {
            get { return _amount; }
            set { _amount = value; RaisePropertyChanged("Amount"); }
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
                    if (CashID == 0)
                        ErrorMsg = "DEBE INGRESARSE EL TIPO DE CAJA";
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

    #region dgTaxesBook
    public class dgTaxesBook : Edl256.dgDocDetail
    {
        private int _tbankid;
        private int _taxid;
        private decimal _amount;
        private string _taxname;

        #region Properties
        public int TBankID
        {
            get { return _tbankid; }
            set { _tbankid = value; RaisePropertyChanged("TBankID"); }
        }
        public string TaxName
        {
            get { return _taxname; }
            set { _taxname = value; RaisePropertyChanged("TaxName"); }
        }
        public decimal Amount
        {
            get { return _amount; }
            set { _amount = value; RaisePropertyChanged("Amount"); }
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

    #region cmDocFincBase
    public class cmDocFincBase : EdlERP.cmDocEntry
    {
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
            RaisePropertyChanged("SumChecTTotal");
        }
        private void ChecPBook_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumChecPTotal");
        }
        private void TranTBook_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumTranTTotal");
        }
        private void TranPBook_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumTranPTotal");
        }
        private void CashsBook_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumCashsTotal");
        }
        private void TaxesBook_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumTaxesTotal");
        }
        #endregion

        #region SubTotales
        public decimal SumChecTTotal
        {
            get { return ChecTBook.Where(x => !String.IsNullOrWhiteSpace(x.CheckNum)).Select(x => x.Amount).Sum(); }
        }
        public decimal SumChecPTotal
        {
            get { return ChecPBook.Where(x => !String.IsNullOrWhiteSpace(x.CheckNum)).Select(x => x.Amount).Sum(); }
        }
        public decimal SumTranTTotal
        {
            get { return TranTBook.Where(x => !String.IsNullOrWhiteSpace(x.BankName)).Select(x => x.Amount).Sum(); }
        }
        public decimal SumTranPTotal
        {
            get { return TranPBook.Where(x => !String.IsNullOrWhiteSpace(x.BankName)).Select(x => x.Amount).Sum(); }
        }
        public decimal SumCashsTotal
        {
            get { return CashsBook.Where(x => !String.IsNullOrWhiteSpace(x.CashName)).Select(x => x.Amount).Sum(); }
        }
        public decimal SumTaxesTotal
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
    }
    #endregion

    #region dgInvoices
    public class dgInvoices : Edl256.dgDocDetail
    {
        private string _doc;
        private DateTime _expdate;
        private DateTime _docdate;
        private decimal _amountdoc;
        private decimal _amountpay;
        private decimal _amountpag;

        #region Properties
        public string Doc
        {
            get { return _doc; }
            set { _doc = value; RaisePropertyChanged("Doc"); }
        }
        public DateTime ExpDate
        {
            get { return _expdate; }
            set { _expdate = value; RaisePropertyChanged("ExpDate"); }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        public decimal AmountDoc
        {
            get { return _amountdoc; }
            set
            {
                _amountdoc = value;
                RaisePropertyChanged("AmountDoc");
                RaisePropertyChanged("AmountSal");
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
                RaisePropertyChanged("AmountSal");
                RaisePropertyChanged("Flag");
            }
        }
        public decimal AmountPag
        {
            get { return _amountpag; }
            set
            {
                _amountpag = value;
                RaisePropertyChanged("AmountPag");
                RaisePropertyChanged("Flag");
            }
        }
        public decimal AmountSal
        {
            get { return AmountDoc - AmountPay; }
        }
        public string Flag
        {
            get
            {
                string RetVal = "";
                if(AmountPag>0)
                {
                    RetVal = AmountPag == AmountSal ? "green" : "yellow";
                }
                return RetVal;
            }
        }
        #endregion
    }
    #endregion

    #region cmDocFincBInv
    public class cmDocFincBInv : cmDocFincBase
    {
        #region Detail
        public Edl256.FullObservableCollection<dgInvoices> Invoices = new Edl256.FullObservableCollection<dgInvoices>();

        public cmDocFincBInv()
        {
            Invoices.CollectionChanged += Invoices_CollectionChanged;
        }

        private void Invoices_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumAmounTotal");
        }
        #endregion

        #region SubTotales
        public decimal SumAmounTotal
        {
            get { return Invoices.Select(x => x.AmountPag).Sum(); }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            BaseResetList();
            FincResetList();
            if (Invoices != null) Invoices.Clear();
        }
        #endregion
    }
    #endregion
}
