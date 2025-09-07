using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Finanzas
{
    public class cmDocCashTransfer : EdlERP.Finanzas.cmDocFincBInv
    {
        #region Properties
        private int _cashid;
        private string _cashname;

        [Edl256.Help(HelpText = "EntityKey")]
        public int CashID
        {
            get { return _cashid; }
            set { _cashid = value; RaisePropertyChanged("CashID"); }
        }
        public string CashName
        {
            get { return _cashname; }
            set { _cashname = value; RaisePropertyChanged("CashName"); }
        }
        #endregion
        public cmDocCashTransfer()
        {
            DocTyp = "TC";
            DocLet = "X";
            Entity = new EdlERP.cmCash();
        }

        #region SetTotal
        public override void SetTotal()
        {
            Amount = SumChecTTot + SumChecPTot + SumTranPTot + SumCashsTot;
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
                EntDesc = DocTyp + DocLet + Edl256.Helper.StrZero(DocPto, 5) + Edl256.Helper.StrZero(DocNum, 8) + " (" + Edl256.Helper.StrZero(CashID, 5) + ") " + CashName;
                if (DocTyp != "" & Amount != 0)
                {
                    SetEntry(DocTyp, Amount, 0, 0, null, ValEntry());
                }
            }
        }
        #endregion
    }
}

