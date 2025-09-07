using EdlERP.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Finanzas
{
    public class cmDocDeposits : EdlERP.Finanzas.cmDocFincBase
    {
        #region Properties
        private int _bankid;
        private string _bankname;

        [Edl256.Help(HelpText = "EntityKey")]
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
        public string BankAccount;
        public int CurrencyID;
        public string Currency;
        public string CBU;
        public string BTypeName;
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
        #endregion
        public cmDocDeposits()
        {
            Entity = new EdlERP.cmBankAccount();
            DocTyp = "DP";
            DocLet = "X";
        }

        #region SetTotal
        public override void SetTotal()
        {
            RaisePropertyChanged("SumChecTDep");
            RaisePropertyChanged("QtyChecTDep");
            Amount = SumChecTDep + SumChecPTot + SumCashsTot;
            UpdEntry();
        }
        public void RemoveUnSelected()
        {
            foreach (var item in ChecTBook.Where(c => !c.Selected).ToList())
            {
                ChecTBook.Remove(item);
            }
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
                    SetEntry(DocTyp, Amount, 0, 0, null, ValEntry());
                }
            }
        }
        #endregion
    }
}

