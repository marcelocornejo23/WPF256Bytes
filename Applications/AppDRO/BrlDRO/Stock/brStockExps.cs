using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO
{
    public class brStockExps
    {
        #region RepStockExpsPro
        public List<EdlDRO.rpStockExpPro> RepStockÈxpsPro(DateTime DateIni, DateTime DateEnd,
                int StockID, int WarehID, int LaboratoryID, int DrugID,
                int PTypeID, int CTempID, int GroupID, int ProductID,
                string UserLog)
        {
            List<EdlDRO.rpStockExpPro> oEntities = new List<EdlDRO.rpStockExpPro>();
            try
            {
                DalDRO.daStockExps oDal = new DalDRO.daStockExps();
                DataTable dt = oDal.RepStockExpsPro(Bdl256.fnHelper.DateToYYMM(DateIni),
                    Bdl256.fnHelper.DateToYYMM(DateEnd), StockID, WarehID,
                    LaboratoryID, DrugID, PTypeID, CTempID, GroupID, ProductID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.rpStockExpPro oEntity = new EdlDRO.rpStockExpPro();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.Batch = dr["Batch"].ToString().Trim();
                    oEntity.ExpDate = dr["ExpDate"].ToString().Trim();
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.StockName = dr["StockName"].ToString().Trim();
                    oEntity.WarehID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
                    oEntity.WarehName = dr["WarehName"].ToString().Trim();
                    oEntity.WarehOrd = Bdl256.fnHelper.ConvertToInt32(dr["WarehOrd"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.PTypeName = dr["PTypeName"].ToString().Trim();
                    oEntity.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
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

        #region RepStockExpsSer
        public List<EdlDRO.rpStockExpSer> RepStockExpsSer(DateTime DateIni, DateTime DateEnd,
                int StockID, int WarehID, int LaboratoryID, int DrugID,
                int PTypeID, int CTempID, int GroupID, int ProductID,
                string UserLog)
        {
            List<EdlDRO.rpStockExpSer> oEntities = new List<EdlDRO.rpStockExpSer>();
            try
            {
                DalDRO.daStockExps oDal = new DalDRO.daStockExps();
                DataTable dt = oDal.RepStockExpsSer(Bdl256.fnHelper.DateToYYMM(DateIni),
                    Bdl256.fnHelper.DateToYYMM(DateEnd), StockID, WarehID,
                    LaboratoryID, DrugID, PTypeID, CTempID, GroupID, ProductID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.rpStockExpSer oEntity = new EdlDRO.rpStockExpSer();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.Batch = dr["Batch"].ToString().Trim();
                    oEntity.ExpDate = dr["ExpDate"].ToString().Trim();
                    oEntity.TraceCode = dr["TraceCode"].ToString().Trim();
                    oEntity.LabelCode = dr["LabelCode"].ToString().Trim();
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.StockName = dr["StockName"].ToString().Trim();
                    oEntity.WarehID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
                    oEntity.WarehName = dr["WarehName"].ToString().Trim();
                    oEntity.WarehOrd = Bdl256.fnHelper.ConvertToInt32(dr["WarehOrd"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.PTypeName = dr["PTypeName"].ToString().Trim();
                    oEntity.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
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
    }
}
