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
    public class brRepCtrlNumsInv
    {
        #region RepData
        public async Task<List<EdlERP.Deudores.enCtrlNumsInv>> RepData(DateTime DateIni, DateTime DateEnd, 
            int CbteTipo, int DocPto, string UserLog, CancellationToken token)
        {
            List<EdlERP.Deudores.enCtrlNumsInv> Comprobantes = new List<EdlERP.Deudores.enCtrlNumsInv>();
            try
            {
                DalERP.Deudores.daRepCtrlNumsInv oDal = new DalERP.Deudores.daRepCtrlNumsInv();
                DataTable dt = await oDal.RepData(Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), CbteTipo, DocPto, UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.enCtrlNumsInv Entity = new EdlERP.Deudores.enCtrlNumsInv();
                    Entity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    Entity.Doc = dr["Doc"].ToString().Trim();
                    Entity.CbteTipo = Bdl256.fnHelper.ConvertToInt32(dr["CbteTipo"]);
                    Entity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    Entity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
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
    }
}
