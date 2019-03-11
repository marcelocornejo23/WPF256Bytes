using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Finanzas
{
    public class cmDocTransCash : EdlERP.Finanzas.cmDocFincBInv
    {
        #region Fields
        private int _cashid;
        private string _cashname;
        #endregion

        #region Properties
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

        public cmDocTransCash()
        {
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
                // Subdiario Financiero
                SubDiaID = 2;
                EntDate = DocDate;
                EntDesc = Doc + DocLet + Edl256.Helper.StrZero(DocPto, 4) + Edl256.Helper.StrZero(DocNum, 8) + " (" + Edl256.Helper.StrZero(CashID, 5) + ") " + CashName;
                if (Doc != "" & Amount != 0)
                {
                    SetEntry(Doc, Amount, 0, null, ValEntry());
                }
            }
        }
        #endregion
    }
}

