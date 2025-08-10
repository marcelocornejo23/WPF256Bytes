using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP.Finanzas
{
    public class brDocsCashTransfers : BrlERP.Finanzas.brFincBase
    {
        public brDocsCashTransfers()
        {
            _oDal = new DalERP.Finanzas.daCashTransfers();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.cmDocCashTransfer oEntity = new EdlERP.Finanzas.cmDocCashTransfer();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DocTyp = dr["DocTyp"].ToString().Trim();
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.CashID = Bdl256.fnHelper.ConvertToInt32(dr["CashID"]);
                    oEntity.CashName = dr["CashName"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.StdID = dr["StdID"].ToString().Trim();
                    oEntity.StdCauseID = Bdl256.fnHelper.ConvertToInt32(dr["StdCauseID"]);
                    oEntity.StdWFlowID = Bdl256.fnHelper.ConvertToInt32(dr["StdWFlowID"]);
                    oEntity.StdNote = dr["StdNote"].ToString().Trim();
                    oEntity.Detour = dr["Detour"].ToString().Trim();
                    oEntity.DetourID = Bdl256.fnHelper.ConvertToInt32(dr["DetourID"]);
                    oEntity.Complaint = dr["Complaint"].ToString().Trim();
                    oEntity.ComplaintID = Bdl256.fnHelper.ConvertToInt32(dr["ComplaintID"]);
                    oEntity.Ticket = dr["Ticket"].ToString().Trim();
                    oEntity.TicketID = Bdl256.fnHelper.ConvertToInt32(dr["TicketID"]);
                    oEntity.Closed = Bdl256.fnHelper.ConvertToBool(dr["Closed"]);
                    //oEntity.Copies = Bdl256.fnHelper.ConvertToInt32(dr["Copies"]);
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

        #region AddData
        public override string AddData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalERP.Finanzas.daCashTransfers oDal = new DalERP.Finanzas.daCashTransfers();
            string RetVal = "";
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathChecT = XmlPath + "/ChecTBook/dgChecTBook";
                string XmlPathChecP = XmlPath + "/ChecPBook/dgChecPBook";
                string XmlPathTranP = XmlPath + "/TranPBook/dgTranPBook";
                string XmlPathCashs = XmlPath + "/CashsBook/dgCashsBook";
                string XmlPathEntry = XmlPath + "/EntriesDetail/enEntriesDetail";
                RetVal = oDal.AddData(XmlPath, XmlEntity,
                    XmlPathChecT, XmlPathChecP, 
                    XmlPathTranP, XmlPathCashs, 
                    XmlPathEntry, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region UpdData
        public override int UpdData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalERP.Finanzas.daCashTransfers oDal = new DalERP.Finanzas.daCashTransfers();
            int Flag = -1;
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathChecT = XmlPath + "/ChecTBook/dgChecTBook";
                string XmlPathChecP = XmlPath + "/ChecPBook/dgChecPBook";
                string XmlPathTranP = XmlPath + "/TranPBook/dgTranPBook";
                string XmlPathCashs = XmlPath + "/CashsBook/dgCashsBook";
                string XmlPathEntry = XmlPath + "/EntriesDetail/enEntriesDetail";
                Flag = oDal.UpdData(XmlPath, XmlEntity,
                    XmlPathChecT, XmlPathChecP,
                    XmlPathTranP, XmlPathCashs,
                    XmlPathEntry, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oDal = null;
            }
            return Flag;
        }
        #endregion
    }
}