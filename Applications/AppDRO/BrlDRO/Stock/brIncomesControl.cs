using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO
{
    public class brDocsIncomesControl : Brl256.brINPC
    {
        public brDocsIncomesControl()
        {
            _oDal = new DalDRO.daIncomesControl();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmIncomesControl oEntity = new EdlDRO.cmIncomesControl();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.WarehID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.BatchID = Bdl256.fnHelper.ConvertToInt32(dr["BatchID"]);
                    oEntity.BatchName = dr["BatchName"].ToString().Trim();
                    oEntity.VtoDate = Bdl256.fnHelper.ConvertToDateTime(dr["VtoDate"]);
                    oEntity.Ing = dr["Ing"].ToString().Trim();
                    oEntity.IngID = Bdl256.fnHelper.ConvertToInt32(dr["IngID"]);
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.Serialized = Bdl256.fnHelper.ConvertToBoolean(dr["Serialized"]);
                    oEntity.QtyIng = Bdl256.fnHelper.ConvertToInt32(dr["QtyIng"]);
                    oEntity.QtyRet = Bdl256.fnHelper.ConvertToInt32(dr["QtyRet"]);
                    oEntity.Incidence = Bdl256.fnHelper.ConvertToBoolean(dr["Incidence"]);
                    oEntity.DocCauseID = Bdl256.fnHelper.ConvertToInt32(dr["DocCauseID"]);
                    oEntity.DocCauseName = dr["DocCauseName"].ToString().Trim();
                    oEntity.StdID = dr["StdID"].ToString().Trim();
                    oEntity.StdCauseID = Bdl256.fnHelper.ConvertToInt32(dr["StdCauseID"]);
                    oEntity.StdNote = dr["StdNote"].ToString().Trim();
                    oEntity.StdWFlowID = Bdl256.fnHelper.ConvertToInt32(dr["StdWFlowID"]);
                    oEntity.Detour = dr["Detour"].ToString().Trim();
                    oEntity.DetourID = Bdl256.fnHelper.ConvertToInt32(dr["DetourID"]);
                    oEntity.Complaint = dr["Complaint"].ToString().Trim();
                    oEntity.ComplaintID = Bdl256.fnHelper.ConvertToInt32(dr["ComplaintID"]);
                    oEntity.Ticket = dr["Ticket"].ToString().Trim();
                    oEntity.TicketID = Bdl256.fnHelper.ConvertToInt32(dr["TicketID"]);
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntity.Producto = oEntity.ProdDesc;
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

        #region UpdData
        public override int UpdData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalDRO.daIncomesControl oDal = new DalDRO.daIncomesControl();
            int Flag = -1;
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetail = XmlPath + "/Series/dgDocSerie";
                Flag = oDal.UpdData(XmlPath, XmlEntity, XmlPathDetail, UserLog);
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

        #region GetIncomeControl
        public void GetIncomeControl(Edl256.FullObservableCollection<EdlDRO.dgIncomeControl> oCollection, 
            string Ing, int IngID, int ProductID, int BatchID, string UserLog)
        {
            DalDRO.daIncomesControl oDal = new DalDRO.daIncomesControl();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgIncomeControl> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgIncomeControl>();
                DataTable dt = oDal.GetIncomeControl(Ing, IngID, ProductID, BatchID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgIncomeControl oEntity = new EdlDRO.dgIncomeControl();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.QtyIng = Bdl256.fnHelper.ConvertToInt32(dr["QtyIng"]);
                    oEntity.QtyRet = Bdl256.fnHelper.ConvertToInt32(dr["QtyRet"]);
                    oEntity.DocCauseID = Bdl256.fnHelper.ConvertToInt32(dr["DocCauseID"]);
                    oEntity.DocCauseName = dr["DocCauseName"].ToString().Trim();
                    oEntity.Incidence = Bdl256.fnHelper.ConvertToBool(dr["Incidence"]);
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.CreDate));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}
