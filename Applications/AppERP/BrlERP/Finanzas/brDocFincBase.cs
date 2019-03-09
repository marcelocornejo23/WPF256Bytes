using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;


namespace BrlERP.Finanzas
{
    public class brDocFincBase : Brl256.brDocs
    {
        #region GetDocsCash
        public void GetDocsCash(Edl256.FullObservableCollection<EdlERP.Finanzas.dgCashsBook> oCollection, 
            string DocTyp, int DocID, string UserLog)
        {
            DalERP.Finanzas.daDocFincBase oDal = new DalERP.Finanzas.daDocFincBase();
            try
            {
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgCashsBook> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgCashsBook>();
                DataTable dt = oDal.GetDocsCash(DocTyp, DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgCashsBook oEntity = new EdlERP.Finanzas.dgCashsBook();
                    oEntity.CashID = Bdl256.fnHelper.ConvertToInt32(dr["CashID"]);
                    oEntity.CashName = dr["CashName"].ToString().Trim();
                    oEntity.ShortName = dr["ShortName"].ToString().Trim();
                    oEntity.Currency = dr["Currency"].ToString().Trim();
                    oEntity.CurrencyName = dr["CurrencyName"].ToString().Trim();
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.OrdNum = oEntity.CashID == 0 ? 1 : 0;
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.OrdNum).ThenBy(x=>x.CashID));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}
