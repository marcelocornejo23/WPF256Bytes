using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP
{
    #region cmRegEntry
    public class cmRegEntry : Edl256.cmBaseINPC
    {
        private DateTime _dateini;
        private DateTime _dateend;
        private int _subdiaid;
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
        public int SubDiaID
        {
            get { return _subdiaid; }
            set { _subdiaid = value; RaisePropertyChanged("SubDiaID"); }
        }
    }
    #endregion

    #region dgRegEntriesDetail
    public class dgRegEntriesDetail : Edl256.dgRow
    {
        private int _docid;
        private string _accountid;
        private string _accountname;
        private decimal _amount;
        private bool _isdebit;

        public int DocID
        {
            get { return _docid; }
            set { _docid = value; RaisePropertyChanged("DocID"); }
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
        public bool IsDebit
        {
            get { return _isdebit; }
            set
            {
                _isdebit = value;
                RaisePropertyChanged("IsDebit");
                RaisePropertyChanged("AmountDeb");
                RaisePropertyChanged("AmountHab");
            }
        }
        public decimal Amount
        {
            get { return _amount; }
            set
            {
                _amount = value;
                RaisePropertyChanged("Amount");
                RaisePropertyChanged("AmountDeb");
                RaisePropertyChanged("AmountHab");
            }
        }
        public decimal AmountDeb
        {
            get { return _isdebit ? _amount : 0; }
        }
        public decimal AmountHab
        {
            get { return _isdebit ? 0 : _amount; }
        }
    }
    #endregion

    #region dgRegEntries
    public class dgRegEntries : Edl256.dgRow
    {
        private int _docid;
        private DateTime _entdate;
        private string _entdesc;
        private int _subdiaid;
        private string _subdianame;
        private decimal _amount;
        private decimal _amountdeb;
        private decimal _amounthab;
        public int DocID
        {
            get { return _docid; }
            set { _docid = value; RaisePropertyChanged("DocID"); }
        }
        public DateTime EntDate
        {
            get { return _entdate; }
            set { _entdate = value; RaisePropertyChanged("EntDate"); }
        }
        public string EntDesc
        {
            get { return _entdesc; }
            set { _entdesc = value; RaisePropertyChanged("EntDesc"); }
        }
        public int SubDiaID
        {
            get { return _subdiaid; }
            set { _subdiaid = value; RaisePropertyChanged("SubDiaID"); }
        }
        public string SubDiaName
        {
            get { return _subdianame; }
            set { _subdianame = value; RaisePropertyChanged("SubDiaName"); }
        }
        public decimal Amount
        {
            get { return _amount; }
            set
            {
                _amount = value;
                RaisePropertyChanged("Amount");
                RaisePropertyChanged("Flag");
            }
        }
        public decimal AmountDeb
        {
            get { return _amountdeb; }
            set
            {
                _amountdeb = value;
                RaisePropertyChanged("AmountDeb");
                RaisePropertyChanged("Flag");
            }
        }
        public decimal AmountHab
        {
            get { return _amounthab; }
            set
            {
                _amounthab = value;
                RaisePropertyChanged("AmountHab");
                RaisePropertyChanged("Flag");
            }
        }
        public string Flag
        {
            get
            {
                string RetVal = "";
                decimal amount = Amount < 0 ? Amount * -1 : Amount;
                if (amount != AmountDeb || amount != AmountHab)
                    RetVal = "red";
                else
                    RetVal= AmountDeb != AmountHab ? "red" : "";
                return RetVal;
            }
        }
    }
    #endregion

    #region cmRegEntries
    public class cmRegEntries : cmRegEntry
    {
        public Edl256.FullObservableCollection<dgRegEntries> Entries = new Edl256.FullObservableCollection<dgRegEntries>();
        public Edl256.FullObservableCollection<dgRegEntriesDetail> EntriesDetail = new Edl256.FullObservableCollection<dgRegEntriesDetail>();
        public Edl256.FullObservableCollection<dgRegEntriesDetail> EntryDetail = new Edl256.FullObservableCollection<dgRegEntriesDetail>();
        public cmRegEntries()
        {
            Entries.CollectionChanged += Entries_CollectionChanged;
        }

        private void Entries_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumAmount");
            RaisePropertyChanged("SumDeb");
            RaisePropertyChanged("SumHab");
        }
        public decimal SumAmount
        {
            get { return Entries.Select(x => x.Amount).Sum(); }
        }
        public decimal SumDeb
        {
            get { return Entries.Select(x => x.AmountDeb).Sum(); }
        }
        public decimal SumHab
        {
            get { return Entries.Select(x => x.AmountHab).Sum(); }
        }

        #region ResetList
        public override void ResetList()
        {
            if (Entries != null) Entries.Clear();
            if (EntriesDetail != null) EntriesDetail.Clear();
        }
        #endregion
    }
    #endregion

    #region enRegDocEntry
    public class enRegDocEntry
    {
        public int DocID;
        public string Doc;
        public string DocLet;
        public int DocPto;
        public int DocNum;
        public decimal Amount;
        public DateTime EntDate;
        public int EntityID;
        public string EntityName;
        public string AccDeuID;
        public string AccDeuName;
        public string AccAcrID;
        public string AccAcrName;
        public string TaxAccID;
        public string TaxAccName;
        public decimal AmountTax;
        public int SubDiaID;
        public string SubDiaName;
    }
    #endregion
}
