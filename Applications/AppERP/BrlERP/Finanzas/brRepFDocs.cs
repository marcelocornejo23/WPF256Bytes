using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP.Finanzas
{
    public class brRepFDocs
    {
        #region RepFDocs
        public List<EdlERP.Finanzas.rpDocs> RepData(int Report,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.Finanzas.rpDocs> oCollection = new List<EdlERP.Finanzas.rpDocs>();
            try
            {
                DalERP.Finanzas.daRepFDocs oDal = new DalERP.Finanzas.daRepFDocs();
                DataTable dt = oDal.RepData(Report,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.rpDocs oEntity = new EdlERP.Finanzas.rpDocs();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.DocTyp = dr["DocTyp"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.Description = dr["Description"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    if(Report<3)
                        oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oCollection.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection;
        }
        #endregion
    }
}
