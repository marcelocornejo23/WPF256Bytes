using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP
{
    #region cmEntry
    public class cmEntry : Edl256.cmDocs
    {
        private int _entryid;
        private int _subdiaid;
        private string _entdesc;
        private DateTime _entdate;
        public int EntryID
        {
            get { return _entryid; }
            set { _entryid = value; RaisePropertyChanged("EntryID"); }
        }
        public int SubDiaID
        {
            get { return _subdiaid; }
            set { _subdiaid = value; RaisePropertyChanged("SubDiaID"); }
        }
        public string EntDesc
        {
            get { return _entdesc; }
            set { _entdesc = value; RaisePropertyChanged("EntDesc"); }
        }
        public DateTime EntDate
        {
            get { return _entdate; }
            set { _entdate = value; RaisePropertyChanged("EntDate"); }
        }
    }
    #endregion

    #region dgEntriesDetail
    public class dgEntriesDetail : Edl256.dgRow
    {
        private int _entryid;
        private string _accountid;
        private string _accountname;
        private decimal _amountdeb;
        private decimal _amounthab;
        private decimal _amount;
        private bool _isdebit;

        #region Validation Unique
        public int EntryID
        {
            get { return _entryid; }
            set
            {
                _entryid = value;
                RaisePropertyChanged("EntryID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string AccountID
        {
            get { return _accountid; }
            set
            {
                _accountid = value;
                RaisePropertyChanged("AccountID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                //return EntryID.ToString() + "*" + AccountID;
                //return EntryID.ToString() + "*" + AccountID + "*" +IsDebit.ToString() + "*" + Amount.ToString();
                return EntryID.ToString() + "*" + Index.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "AccountID":
                    if (String.IsNullOrWhiteSpace(AccountID))
                        ErrorMsg = "DEBE ESPECIFICAR LA CUENTA CONTABLE";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
        public string AccountName
        {
            get { return _accountname; }
            set { _accountname = value; RaisePropertyChanged("AccountName"); }
        }
        public decimal AmountDeb
        {
            get { return _amountdeb; }
            set
            {
                _amountdeb = value;
                _amount = _amountdeb > 0 ? _amountdeb : _amounthab;
                _isdebit = _amountdeb > 0 ? true : false;
                RaisePropertyChanged("IsDebit");
                RaisePropertyChanged("Amount");
            }
        }
        public decimal AmountHab
        {
            get { return _amounthab; }
            set
            {
                _amounthab = value;
                _amount = _amountdeb > 0 ? _amountdeb : _amounthab;
                _isdebit = _amountdeb > 0 ? true : false;
                RaisePropertyChanged("IsDebit");
                RaisePropertyChanged("Amount");
            }
        }

        public decimal Amount
        {
            get { return _amount; }
            set
            {
                _amount = _amountdeb > 0 ? _amountdeb : _amounthab;
                RaisePropertyChanged("Amount");
            }
        }
        public bool IsDebit
        {
            get { return _isdebit; }
            set
            {
                _isdebit = _amountdeb > 0 ? true : false;
                RaisePropertyChanged("IsDebit");
            }
        }
    }
    #endregion

    #region cmDocEntries
    public class cmDocEntries : cmEntry
    {
        public Edl256.FullObservableCollection<dgEntriesDetail> Detail = new Edl256.FullObservableCollection<dgEntriesDetail>();
        public cmDocEntries()
        {
            Detail.CollectionChanged += Detail_CollectionChanged;
        }

        private void Detail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumDeb");
            RaisePropertyChanged("SumHab");
        }

        public decimal SumDeb
        {
            get { return Detail.Where(x => x.IsDebit).Select(x => x.AmountDeb).Sum(); }
        }
        public decimal SumHab
        {
            get { return Detail.Where(x => !x.IsDebit).Select(x => x.AmountHab).Sum(); }
        }

        #region ResetList
        public override void ResetList()
        {
            if (Detail != null) Detail.Clear();
        }
        #endregion
    }
    #endregion

    #region rfEntry
    public class rfEntry : Edl256.cmReps
    {
        private string _acciniid = "";
        private string _accendid = "";
        private int _EntryIni;
        private int _EntryEnd;
        private string _entdesc = "";
        private string _accountid = "";
        public int SubDiaID { get; set; }
        public string AccIniID
        {
            get { return _acciniid; }
            set { _acciniid = value; RaisePropertyChanged("AccIniID"); }
        }
        public string AccEndID
        {
            get { return _accendid; }
            set { _accendid = value; RaisePropertyChanged("AccEndID"); }
        }
        public int EntryIni
        {
            get { return _EntryIni; }
            set { _EntryIni = value; RaisePropertyChanged("EntryIni"); }
        }
        public int EntryEnd
        {
            get { return _EntryEnd; }
            set { _EntryEnd = value; RaisePropertyChanged("EntryEnd"); }
        }
        public string EntDesc
        {
            get { return _entdesc; }
            set { _entdesc = value; RaisePropertyChanged("EntDesc"); }
        }
        public string AccountID
        {
            get { return _accountid; }
            set { _accountid = value; RaisePropertyChanged("AccountID"); }
        }
    }
    #endregion

    #region rpSubDiariosR
    public class rpSubDiariosR
    {
        public int SubDiaID { get; set; }
        public string SubDiaName { get; set; }
        public string AccountID { get; set; }
        public string AccountName { get; set; }
        public decimal AmountDeb { get; set; }
        public decimal AmountHab { get; set; }
    }
    #endregion

    #region rpSubDiariosL
    public class rpSubDiariosL
    {
        public int SubDiaID { get; set; }
        public string SubDiaName { get; set; }
        public DateTime EntDate { get; set; }
        public int EntryID { get; set; }
        public string Description { get; set; }
        public string AccountID { get; set; }
        public string AccountName { get; set; }
        public bool IsDebit { get; set; }
        public decimal AmountDeb { get; set; }
        public decimal AmountHab { get; set; }
    }
    #endregion

    #region rpCtasMayor
    public class rpCtasMayor
    {
        public int SubDiaID { get; set; }
        public string SubDiaName { get; set; }
        public DateTime EntDate { get; set; }
        public int EntryID { get; set; }
        public string Description { get; set; }
        public string AccountID { get; set; }
        public string AccountName { get; set; }
        public decimal AmountDeb { get; set; }
        public decimal AmountHab { get; set; }
    }
    #endregion

    #region rpCtasSaldos
    public class rpCtasSaldos
    {
        public string AccountID { get; set; }
        public string AccountName { get; set; }
        public decimal AmountDeb { get; set; }
        public decimal AmountHab { get; set; }
        public decimal AmountSalDeu { get; set; }
        public decimal AmountSalAcr { get; set; }
    }
    #endregion

    #region rpCtasBalance
    public class rpCtasBalance
    {
        public string AccountID { get; set; }
        public string AccountName { get; set; }
        public decimal AmountDeb { get; set; }
        public decimal AmountHab { get; set; }
    }
    #endregion
}
