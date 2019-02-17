using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO
{
    public class brStockSerials
    {
        #region RepStockSerialsAct
        public List<EdlDRO.rpStockSerialAct> RepStockSerialsAct(int ProductID, int BatchID,
                int StockID, int WareHID, int LaboratoryID, int DrugID,
                int PTypeID, int CTempID, int ProdGroupID,
                string UserLog)
        {
            List<EdlDRO.rpStockSerialAct> oEntities = new List<EdlDRO.rpStockSerialAct>();
            try
            {
                DalDRO.daStockSerials oDal = new DalDRO.daStockSerials();
                DataTable dt = oDal.RepStockSerialsAct(ProductID, BatchID, StockID, WareHID,
                    LaboratoryID, DrugID, PTypeID, CTempID, ProdGroupID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.rpStockSerialAct oEntity = new EdlDRO.rpStockSerialAct();
                    oEntity.SerialID = Bdl256.fnHelper.ConvertToInt32(dr["SerialID"]);
                    oEntity.UnitItem = Bdl256.fnHelper.ConvertToInt32(dr["UnitItem"]);
                    oEntity.PackID = Bdl256.fnHelper.ConvertToInt32(dr["PackID"]);
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.BatchID = Bdl256.fnHelper.ConvertToInt32(dr["BatchID"]);
                    oEntity.BatchName = dr["BatchName"].ToString().Trim();
                    oEntity.VtoDate = Bdl256.fnHelper.ConvertToDD_MM_YY(dr["VtoDate"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.StockName = dr["StockName"].ToString().Trim();
                    oEntity.WareHID = Bdl256.fnHelper.ConvertToInt32(dr["WareHID"]);
                    oEntity.WareHName = dr["WareHName"].ToString().Trim();
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.PTypeName = dr["PTypeName"].ToString().Trim();
                    oEntity.CTempName = dr["CTempName"].ToString().Trim();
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

        #region RepStockSerialsTra
        public List<EdlDRO.rpStockSerialMov> RepStockSerialsTra(int SerialID,
                string UserLog)
        {
            List<EdlDRO.rpStockSerialMov> oEntities = new List<EdlDRO.rpStockSerialMov>();
            try
            {
                DalDRO.daStockSerials oDal = new DalDRO.daStockSerials();
                DataTable dt = oDal.RepStockSerialsTra(SerialID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.rpStockSerialMov oEntity = new EdlDRO.rpStockSerialMov();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.SerialID = Bdl256.fnHelper.ConvertToInt32(dr["SerialID"]);
                    oEntity.UnitItem = Bdl256.fnHelper.ConvertToInt32(dr["UnitItem"]);
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.BatchID = Bdl256.fnHelper.ConvertToInt32(dr["BatchID"]);
                    oEntity.BatchName = dr["BatchName"].ToString().Trim();
                    oEntity.VtoDate = Bdl256.fnHelper.ConvertToDD_MM_YY(dr["VtoDate"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.StockName = dr["StockName"].ToString().Trim();
                    oEntity.WareHID = Bdl256.fnHelper.ConvertToInt32(dr["WareHID"]);
                    oEntity.WareHName = dr["WareHName"].ToString().Trim();
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.DocTip = dr["DocTip"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
                    oEntity.LogAgentID = Bdl256.fnHelper.ConvertToInt32(dr["LogAgentID"]);
                    oEntity.LogAgentName = dr["LogAgentName"].ToString().Trim();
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

        #region RepStockSerialsPro
        public List<EdlDRO.rpStockSerialMov> RepStockSerialsPro(int ProductID, int BatchID,
                int StockID, DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlDRO.rpStockSerialMov> oEntities = new List<EdlDRO.rpStockSerialMov>();
            try
            {
                DalDRO.daStockSerials oDal = new DalDRO.daStockSerials();
                DataTable dt = oDal.RepStockSerialsPro(ProductID, BatchID, StockID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.rpStockSerialMov oEntity = new EdlDRO.rpStockSerialMov();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.SerialID = Bdl256.fnHelper.ConvertToInt32(dr["SerialID"]);
                    oEntity.UnitItem = Bdl256.fnHelper.ConvertToInt32(dr["UnitItem"]);
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.BatchID = Bdl256.fnHelper.ConvertToInt32(dr["BatchID"]);
                    oEntity.BatchName = dr["BatchName"].ToString().Trim();
                    oEntity.VtoDate = Bdl256.fnHelper.ConvertToDD_MM_YY(dr["VtoDate"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.StockName = dr["StockName"].ToString().Trim();
                    oEntity.WareHID = Bdl256.fnHelper.ConvertToInt32(dr["WareHID"]);
                    oEntity.WareHName = dr["WareHName"].ToString().Trim();
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.DocTip = dr["DocTip"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
                    oEntity.LogAgentID = Bdl256.fnHelper.ConvertToInt32(dr["LogAgentID"]);
                    oEntity.LogAgentName = dr["LogAgentName"].ToString().Trim();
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
}
