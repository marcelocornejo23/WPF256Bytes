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
        public int CashID;
        public string CashName;
        #endregion

        public cmDocCashTransfer()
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
                SubDiaID = 2;
                EntDate = DocDate;
                EntDesc = DocTyp + DocLet + Edl256.Helper.StrZero(DocPto, 4) + Edl256.Helper.StrZero(DocNum, 8) + " (" + Edl256.Helper.StrZero(CashID, 5) + ") " + CashName;
                if (DocTyp != "" & Amount != 0)
                {
                    SetEntry(DocTyp, Amount, 0, null, ValEntry());
                }
            }
        }
        #endregion
    }
}

