using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Finanzas
{
    public class cmDocDeposits : EdlERP.Finanzas.cmDocFincBInv
    {
        #region Fields
        private int _bankid;
        private string _bankname;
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
        #endregion

        public cmDocDeposits()
        {
            Entity = new EdlERP.cmBankAccount();
        }

        #region SetTotal
        public override void SetTotal()
        {
            Amount = SumChecTTot + SumChecPTot + SumCashsTot;
            UpdEntry();
        }
        #endregion

        #region UpdEntry
        public decimal subtotal = 0;
        public override void UpdEntry()
        {
            if (Edl256.Helper.ConvertToBool(InEdition))
            {
                // Subdiario Financiero
                SubDiaID = 2;
                EntDate = DocDate;
                EntDesc = Doc + DocLet + Edl256.Helper.StrZero(DocPto, 4) + Edl256.Helper.StrZero(DocNum, 8) + " (" + Edl256.Helper.StrZero(BankID, 5) + ") " + BankName;
                if (Doc != "" & Amount != 0)
                {
                    SetEntry(Doc, Amount, 0, null, ValEntry());
                }
            }
        }
        #endregion
    }
}

