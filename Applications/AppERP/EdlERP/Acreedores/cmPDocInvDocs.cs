using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Acreedores
{
    #region cmDocInvDocs
    public class cmDocInvDocs : cmInvoice
    {
        public cmDocInvDocs()
        {
        }

        #region UpdEntry
        private decimal subtotal = 0;
        public override void UpdEntry()
        {
            if (Edl256.Helper.ConvertToBool(InEdition))
            {
                // Subdiario Compras
                SubDiaID = 1;
                EntDate = RegDate;
                EntDesc = Doc + DocLet + Edl256.Helper.StrZero(DocPto, 4) + Edl256.Helper.StrZero(DocNum, 8) + " (" + Edl256.Helper.StrZero(SupplierID, 5) + ") " + SupplierName;
                if (Doc != "" & Amount != 0 & TaxBook != null)
                {
                    SetEntry(Doc, Amount, Amount - TaxBook.Sum(x => x.AmountTax), TaxBook);
                }
            }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            BaseResetList();
            Entity = new EdlERP.cmCustomer();
        }
        #endregion
    }
    #endregion
}
