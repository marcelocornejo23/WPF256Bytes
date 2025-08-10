using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlERP.Deudores
{
    public class brAdjustmentsAcc
    {
        #region GetList
        public List<EdlERP.Deudores.enAdjustmentsAcc> GetList(string UserLog)
        {
            List<EdlERP.Deudores.enAdjustmentsAcc> oEntities = new List<EdlERP.Deudores.enAdjustmentsAcc>();
            try
            {
                DalERP.Deudores.daAdjustmentsAcc oDal = new DalERP.Deudores.daAdjustmentsAcc();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.enAdjustmentsAcc oEntity = new EdlERP.Deudores.enAdjustmentsAcc();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.StdID = dr["StdID"].ToString().Trim();
                    oEntity.Detour = dr["Detour"].ToString().Trim();
                    oEntity.Complaint = dr["Complaint"].ToString().Trim();
                    oEntity.Ticket = dr["Ticket"].ToString().Trim();
                    oEntities.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntities;
        }
        #endregion
    }

    public class brDocsAdjustmentsAcc : Brl256.brDocs
    {
        public brDocsAdjustmentsAcc()
        {
            _oDal = new DalERP.Deudores.daAdjustmentsAcc();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.cmAdjustmentsAcc oEntity = new EdlERP.Deudores.cmAdjustmentsAcc();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.StdID = dr["StdID"].ToString().Trim();
                    oEntity.StdCauseID = Bdl256.fnHelper.ConvertToInt32(dr["StdCauseID"]);
                    oEntity.StdWFlowID = Bdl256.fnHelper.ConvertToInt32(dr["StdWFlowID"]);
                    oEntity.StdNote = dr["StdNote"].ToString().Trim();
                    oEntity.Detour = dr["Detour"].ToString().Trim();
                    oEntity.Complaint = dr["Complaint"].ToString().Trim();
                    oEntity.ComplaintID = Bdl256.fnHelper.ConvertToInt32(dr["ComplaintID"]);
                    oEntity.Ticket = dr["Ticket"].ToString().Trim();
                    oEntity.TicketID = Bdl256.fnHelper.ConvertToInt32(dr["TicketID"]);
                    oEntity.DetourID = Bdl256.fnHelper.ConvertToInt32(dr["DetourID"]);
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntities.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntities.Count;
        }
        #endregion
    }
}
