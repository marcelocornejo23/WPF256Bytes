using System;
using System.Collections.Generic;
using System.Collections.Specialized;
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
                if (Item == 0) Item = Index + 1;
                return Item.ToString() + "*" + AccountID.ToString();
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
    public class cmDocPaymentsVar : EdlERP.Finanzas.cmDocFincBase
    {
        #region Fields
        private string _description;
        private decimal _amountvar;
        #endregion

        #region Properties
        public string Description
        {
            get { return _description; }
            set { _description = value; RaisePropertyChanged("Description"); }
        }
        public decimal AmountVar
        {
            get { return _amountvar; }
            set { _amountvar = value; RaisePropertyChanged("AmountVar"); }
        }
        #endregion

        #region Detail
        public Edl256.FullObservableCollection<dgExpenses> Expenses = new Edl256.FullObservableCollection<dgExpenses>();
        public cmDocPaymentsVar()
        {
            DocTyp = "PG";
            DocLet = "X";
            Expenses.CollectionChanged += Expenses_CollectionChanged;
        }

        private void Expenses_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            ExpensesRaise();
        }

        public void ExpensesRaise()
        {
            RaisePropertyChanged("SumAmountExp");
            UpdEntry();
        }
        public decimal SumAmountExp
        {
            get { return Expenses.Select(x => x.Amount).Sum(); }
        }
        #endregion

        #region SetTotal
        public override void SetTotal()
        {
            AmountVar = CashsBook.Where(x => x.CashID == 0).Sum(x => x.Amount);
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
                EntDesc = DocTyp + DocLet + Edl256.Helper.StrZero(DocPto, 5) + Edl256.Helper.StrZero(DocNum, 8) + " " + Description;
                if (DocTyp != "")
                {
                    if (Amount != 0)
                    {
                        List<enTaxBook> oTaxBook = Expenses.GroupBy(x => new { x.AccountID, x.AccountName })
                            .Select(y => new enTaxBook
                            {
                                AccountID = y.First().AccountID,
                                AccountName = y.First().AccountName,
                                AmountTax = y.Sum(z => z.Amount)
                            }).ToList();
                        SetEntry(DocTyp, 0, 0, 0, oTaxBook, ValEntry());
                    }
                    else
                    {
                        EntriesDetail.Clear();
                    }
                }
            }
        }
        #endregion

        #region ItemsList
        public override void ItemsList()
        {
            if (Edl256.Helper.ConvertToBool(InEdition))
            {
                int i = 0;
                foreach (dgExpenses item in Expenses) item.Item = ++i;
            }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            BaseResetList();
            FincResetList();
            if (Expenses != null) Expenses.Clear();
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
                case "dgExpenses":
                    Expenses.RemoveAt(currIndex);
                    break;
            }
        }
        #endregion
    }
}
