using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP.Finanzas
{
    public class brDocsPayVarE : BrlERP.Finanzas.brFincBase
    {
        public brDocsPayVarE()
        {
            _oDal = new DalERP.Finanzas.daPayVarE();
        }

        #region GetExpensesDoc
        public void GetExpensesDoc(Edl256.FullObservableCollection<EdlERP.Finanzas.dgExpenses> oCollection,
            string DocTyp, int DocID, string UserLog)
        {
            DalERP.Finanzas.daPayVarE oDal = new DalERP.Finanzas.daPayVarE();
            try
            {
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgExpenses> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgExpenses>();
                DataTable dt = oDal.GetExpensesDoc(DocTyp, DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgExpenses oEntity = new EdlERP.Finanzas.dgExpenses();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.AccountName));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}