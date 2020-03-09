using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP
{
    #region enEntriesDetail
    public class enEntriesDetail : Edl256.dgRow
    {
        private string _accountid;
        private string _accountname;
        private bool _isdebit;
        private decimal _amount;

        #region Properties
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
        #endregion

        #region Validation Unique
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
                return AccountID;
            }
        }
        #endregion

        #region Validation IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "AccountID":
                    if (string.IsNullOrEmpty(AccountID))
                        ErrorMsg = "DEBE SELECCIONAR EL TIPO DE CUENTA";
                    break;
                case "Amount":
                    if (Amount < 1)
                        ErrorMsg = "DEBE INGRESAR EL IMPORTE";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region enTaxes
    public class enTaxes
    {
        public int TaxID { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }
        public int TaxTypeID { get; set; }
        public bool General { get; set; }
        public string AccountID { get; set; }
        public string AccountName { get; set; }
        public decimal Tasa { get; set; }
        public int IvaTasaID { get; set; }
    }
    #endregion

    #region enTaxBook
    public class enTaxBook
    {
        public int TaxID { get; set; }
        public string TaxName { get; set; }
        public string ShortName { get; set; }
        public bool General { get; set; }
        public int TaxTypeID { get; set; }
        public decimal AmountGrav { get; set; }
        public decimal Tasa { get; set; }
        public int IvaTasaID { get; set; }
        public decimal AmountTax { get; set; }
        public string AccountID { get; set; }
        public string AccountName { get; set; }
        public decimal Coeficiente { get; set; }
        public bool IsModified { get; set; }
        public bool IsDebit { get; set; }
    }
    #endregion

    #region enInvAmount
    public class enInvAmount : Edl256.dgRow
    {
        public string Description { get; set; }
        public int TaxID { get; set; }
        public int TaxTypeID { get; set; }
        public string AccountID { get; set; }
        public string AccountName { get; set; }
        public int IvaTasaID { get; set; }
        public bool IsEnabled { get; set; }
        public bool IsModified { get; set; }

        private decimal _amount;
        public decimal Amount
        {
            get { return _amount; }
            set { _amount = value; RaisePropertyChanged("Amount"); }
        }
    }
    #endregion

    #region cmDocEntry
    public class cmDocEntry : Edl256.cmDocs
    {
        #region Entry
        private int _subdiaid;
        private DateTime _entdate;
        private string _entdesc;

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
        #endregion

        public List<EdlERP.enTaxes> Taxes;
        public List<EdlERP.enTaxBook> TaxBook;

        public string AccDeuID;
        public string AccDeuName;
        public string AccAcrID;
        public string AccAcrName;
        public string AccNgrID;
        public string AccNgrName;

        public Edl256.FullObservableCollection<enEntriesDetail> EntriesDetail = new Edl256.FullObservableCollection<enEntriesDetail>();
        public cmDocEntry()
        {
            EntriesDetail.CollectionChanged += EntriesDetail_CollectionChanged;
        }

        private void EntriesDetail_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("SumDeb");
            RaisePropertyChanged("SumHab");
        }

        public decimal SumDeb
        {
            get { return EntriesDetail.Where(x => x.IsDebit).Select(x => x.AmountDeb).Sum(); }
        }
        public decimal SumHab
        {
            get { return EntriesDetail.Where(x => !x.IsDebit).Select(x => x.AmountHab).Sum(); }
        }

        #region SetEntry
        public virtual void UpdEntry() { }
        public void SetEntry(string Doc, decimal AmountDeu, decimal AmountAcr, decimal AmountNgr, List<enTaxBook> oTaxBook, List<enTaxBook> oValBook = null)
        {
            if (oTaxBook != null || oValBook != null)
            {
                EntriesDetail.Clear();
                List<EdlERP.enEntriesDetail> oEntriesDetail = new List<enEntriesDetail>();
                bool isdebit = ((SubDiaID == 1 & Doc != "NC") || (SubDiaID == 3 & Doc == "NC") || Doc == "RE" || Doc == "PG") ? false : true;
                if (AmountDeu > 0)
                {
                    oEntriesDetail.Add(new EdlERP.enEntriesDetail
                    {
                        AccountID = AccDeuID,
                        AccountName = AccDeuName,
                        IsDebit = isdebit,
                        AlternationIndex = isdebit ? 1 : 0,
                        Amount = AmountDeu
                    });
                }
                isdebit = !isdebit;
                if (AmountAcr > 0)
                {
                    oEntriesDetail.Add(new EdlERP.enEntriesDetail
                    {
                        AccountID = AccAcrID,
                        AccountName = AccAcrName,
                        IsDebit = isdebit,
                        AlternationIndex = isdebit ? 1 : 0,
                        Amount = AmountAcr
                    });
                }
                if (AmountNgr > 0)
                {
                    oEntriesDetail.Add(new EdlERP.enEntriesDetail
                    {
                        AccountID = AccNgrID,
                        AccountName = AccNgrName,
                        IsDebit = isdebit,
                        AlternationIndex = isdebit ? 1 : 0,
                        Amount = AmountNgr
                    });
                }

                if (oTaxBook != null)
                {
                    List<enTaxBook> oTaxes = oTaxBook.Where(x => !String.IsNullOrEmpty(x.AccountID)).GroupBy(x => new { x.AccountID, x.AccountName })
                        .Select(y => new enTaxBook
                        {
                            AccountID = y.First().AccountID,
                            AccountName = y.First().AccountName,
                            AmountTax = y.Sum(z => z.AmountTax)
                        }).ToList();
                    if (oTaxes != null)
                    {
                        oEntriesDetail.AddRange(oTaxes.Where(x => x.AmountTax > 0).Select(x => new EdlERP.enEntriesDetail
                        { AccountID = x.AccountID, AccountName = x.AccountName, IsDebit = isdebit, AlternationIndex = isdebit ? 1 : 0, Amount = x.AmountTax }
                        ).ToList());
                    }
                }

                if (oValBook != null)
                {
                    if (Doc == "CB")
                    {
                        oEntriesDetail.AddRange(oValBook.Where(x => x.AmountTax > 0).Select(x => new EdlERP.enEntriesDetail
                        { AccountID = x.AccountID, AccountName = x.AccountName, IsDebit = x.IsDebit, AlternationIndex = x.IsDebit ? 1 : 0, Amount = x.AmountTax }
                        ).ToList());
                    }
                    else
                    {
                        isdebit = (Doc == "RE" || Doc == "IV") ? true : false;
                        List<enTaxBook> oValue = oValBook.GroupBy(x => new { x.AccountID, x.AccountName })
                            .Select(y => new enTaxBook
                            {
                                AccountID = y.First().AccountID,
                                AccountName = y.First().AccountName,
                                AmountTax = y.Sum(z => z.AmountTax)
                            }).ToList();
                        if (oValue != null)
                        {
                            oEntriesDetail.AddRange(oValue.Where(x => x.AmountTax != 0).Select(x => new EdlERP.enEntriesDetail
                            { AccountID = x.AccountID, AccountName = x.AccountName, IsDebit = isdebit,
                                AlternationIndex = isdebit ? 1 : 0, Amount = x.AmountTax }
                            ).ToList());
                        }
                    }
                }
                EntriesDetail.AddRange(oEntriesDetail.OrderByDescending(x => x.IsDebit));
            }
        }
        #endregion

        #region ResetList
        public void BaseResetList()
        {
            if (EntriesDetail != null) EntriesDetail.Clear();
            if (Taxes != null) Taxes.Clear();
            if (TaxBook != null) TaxBook.Clear();
        }
        public override void ResetList()
        {
            BaseResetList();
        }
        #endregion
    }
    #endregion
}
