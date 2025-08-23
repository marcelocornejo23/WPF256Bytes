using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;

namespace BrlERP.Deudores
{
    public class brRepCtrlLimCred
    {
        #region RepData
        public async Task<List<EdlERP.Deudores.enCtrlLimCred>> RepData(DateTime DateIni, DateTime DateEnd, int CustomerID, 
            string UserLog, CancellationToken token)
        {
            List<EdlERP.Deudores.enCtrlLimCred> Comprobantes = new List<EdlERP.Deudores.enCtrlLimCred>();
            try
            {
                DalERP.Deudores.daRepCtrlLimCred oDal = new DalERP.Deudores.daRepCtrlLimCred();
                DataTable dt = await oDal.RepData(Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), CustomerID, UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.enCtrlLimCred Entity = new EdlERP.Deudores.enCtrlLimCred();
                    Entity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    Entity.Doc = dr["Doc"].ToString().Trim();
                    Entity.DocLet = dr["DocLet"].ToString().Trim();
                    Entity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    Entity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    Entity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    Entity.CustomerName = dr["CustomerName"].ToString().Trim();
                    Entity.AmountInv = Bdl256.fnHelper.ConvertToDecimal(dr["AmountInv"]);
                    Entity.AmountVal = Bdl256.fnHelper.ConvertToDecimal(dr["AmountVal"]);
                    Entity.AmountPen = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPen"]);
                    Entity.AmountCre = Bdl256.fnHelper.ConvertToDecimal(dr["AmountCre"]);
                    Entity.AmountPev = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPev"]);
                    Entity.PerTol = Bdl256.fnHelper.ConvertToDecimal(dr["PerTol"]);
                    Entity.AmountExc = Bdl256.fnHelper.ConvertToDecimal(dr["AmountExc"]);
                    Entity.AmountCreVen = Bdl256.fnHelper.ConvertToDecimal(dr["AmountCreVen"]);
                    Entity.AmountExcVen = Bdl256.fnHelper.ConvertToDecimal(dr["AmountExcVen"]);
                    Comprobantes.Add(Entity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Comprobantes;
        }
        #endregion

        #region UpdData
        public int UpdData(List<EdlERP.Deudores.enLimCreDocs> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                DalERP.Deudores.daRepCtrlLimCred oDal = new DalERP.Deudores.daRepCtrlLimCred();
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfEnLimCreDocs/enLimCreDocs";
                Flag = oDal.UpdData(XmlPath, XmlCollection, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion
    }
}
