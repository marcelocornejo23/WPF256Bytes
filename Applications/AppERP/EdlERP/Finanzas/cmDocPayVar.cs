using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Finanzas
{
    #region dgExpenses
    public class dgExpenses : Edl256.dgDocDetail
    {
        private decimal _amount;
        private string _accountid;
        private string _accountname;

        #region Properties
        public decimal Amount
        {
            get { return _amount; }
            set { _amount = value; RaisePropertyChanged("Amount"); }
        }
        public string AccountName
        {
            get { return _accountname; }
            set { _accountname = value; RaisePropertyChanged("AccountName"); }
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
                return AccountID.ToString();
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
                    if (String.IsNullOrEmpty(AccountID))
                        ErrorMsg = "DEBE INGRESARSE LA CUENTA CONTABLE";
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
    public class cmDocPayVar : EdlERP.Finanzas.cmDocFincBase
    {
        #region Fields
        private string _description;
        private string _doclet;
        private string _doc;
        private int _docpto;
        private DateTime _docdate;
        private decimal _amount;
        private int _copies;
        private bool? _closed;
        #endregion

        #region Properties
        public string Description
        {
            get { return _description; }
            set { _description = value; RaisePropertyChanged("Description"); }
        }
        public string DocLet
        {
            get { return _doclet; }
            set { _doclet = value; RaisePropertyChanged("DocLet"); }
        }
        public string Doc
        {
            get { return _doc; }
            set
            {
                _doc = value;
                RaisePropertyChanged("Doc");
                UpdEntry();
            }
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
                if (!String.IsNullOrEmpty(_doc) & !String.IsNullOrEmpty(_doclet))
                {
                    RetVal = _doc + _doclet + Edl256.Helper.StrZero(_docpto, 4) + Edl256.Helper.StrZero(DocNum, 8);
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
                RaisePropertyChanged("Amount");
            }
        }
        public int Copies
        {
            get { return _copies; }
            set { _copies = value; RaisePropertyChanged("Copies"); }
        }
        public bool? Closed
        {
            get { return _closed; }
            set { _closed = value; RaisePropertyChanged("Closed"); }
        }
        #endregion

        #region Detail
        public Edl256.FullObservableCollection<dgExpenses> Expenses = new Edl256.FullObservableCollection<dgExpenses>();
        public cmDocPayVar()
        {
            Expenses.CollectionChanged += Expenses_CollectionChanged;
        }

        private void Expenses_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            ExpensesRaise();
        }

        public void ExpensesRaise()
        {
            RaisePropertyChanged("SumAmountExp");
        }
        public decimal SumAmountExp
        {
            get { return Expenses.Select(x => x.Amount).Sum(); }
        }
        #endregion

        #region SetTotal
        public override void SetTotal()
        {
            Amount = SumChecTTot + SumChecPTot + SumTranTTot + SumTranPTot + SumCashsTot;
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
                EntDesc = Doc + DocLet + Edl256.Helper.StrZero(DocPto, 4) + Edl256.Helper.StrZero(DocNum, 8) + " " + Description;
                if (Doc != "" & Amount != 0)
                {
                    List<enTaxBook> oTaxBook = Expenses.GroupBy(x => new { x.AccountID, x.AccountName })
                        .Select(y => new enTaxBook
                        {
                            AccountID = y.First().AccountID,
                            AccountName = y.First().AccountName,
                            AmountTax = y.Sum(z => z.Amount)
                        }).ToList();
                    SetEntry(Doc, 0, 0, oTaxBook, ValEntry());
                }
            }
        }
        #endregion
    }
}
