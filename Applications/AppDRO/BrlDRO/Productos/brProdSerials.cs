using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO
{
    public class brProdSerials
    {
        #region GetList
        public List<EdlDRO.enProdSerial> GetList(string SearchText, bool SearchByID, string UserLog)
        {
            List<EdlDRO.enProdSerial> oEntities = new List<EdlDRO.enProdSerial>();
            try
            {
                DalDRO.daProdSerials oDal = new DalDRO.daProdSerials();
                DataTable dt = oDal.GetList(SearchText, SearchByID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enProdSerial oEntity = new EdlDRO.enProdSerial();
                    oEntity.SerialID = Bdl256.fnHelper.ConvertToInt32(dr["SerialID"]);
                    oEntity.TraceCode = dr["TraceCode"].ToString().Trim();
                    oEntity.LabelCode = dr["LabelCode"].ToString().Trim();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.BatchID = Bdl256.fnHelper.ConvertToInt32(dr["BatchID"]);
                    oEntity.BatchName = dr["BatchName"].ToString().Trim();
                    oEntity.SerieLength = Bdl256.fnHelper.ConvertToInt32(dr["SerieLength"]);
                    oEntity.VtoDate = Bdl256.fnHelper.ConvertToDateTime(dr["VtoDate"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.StockName = dr["StockName"].ToString().Trim();
                    oEntity.WarehID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
                    oEntity.WarehName = dr["WarehName"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.Troquel = dr["Troquel"].ToString().Trim();
                    oEntity.BarCode = dr["BarCode"].ToString().Trim();
                    oEntity.Gtin = dr["Gtin"].ToString().Trim();
                    oEntity.UnitItem = Bdl256.fnHelper.ConvertToInt32(dr["UnitItem"]);
                    oEntity.UnitPack = Bdl256.fnHelper.ConvertToInt32(dr["UnitPack"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    oEntity.CTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CTypeID"]);
                    oEntity.STypeID = Bdl256.fnHelper.ConvertToInt32(dr["STypeID"]);
                    oEntity.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                    oEntity.CTempName = dr["CTempName"].ToString().Trim();
                    oEntity.CTempNote = dr["CTempNote"].ToString().Trim();
                    oEntity.IngID = Bdl256.fnHelper.ConvertToInt32(dr["IngID"]);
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

    public class brErpProdSerials
    {
        #region GetList
        public List<EdlDRO.enProdSerial> GetList(string SearchText, bool SearchByID, string UserLog)
        {
            List<EdlDRO.enProdSerial> oEntities = new List<EdlDRO.enProdSerial>();
            try
            {
                DalDRO.daErpProdSerials oDal = new DalDRO.daErpProdSerials();
                DataTable dt = oDal.GetList(SearchText, SearchByID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enProdSerial oEntity = new EdlDRO.enProdSerial();
                    oEntity.SerialID = Bdl256.fnHelper.ConvertToInt32(dr["SerialID"]);
                    oEntity.TraceCode = dr["TraceCode"].ToString().Trim();
                    oEntity.LabelCode = dr["LabelCode"].ToString().Trim();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.BatchID = Bdl256.fnHelper.ConvertToInt32(dr["BatchID"]);
                    oEntity.BatchName = dr["BatchName"].ToString().Trim();
                    oEntity.SerieLength = Bdl256.fnHelper.ConvertToInt32(dr["SerieLength"]);
                    oEntity.VtoDate = Bdl256.fnHelper.ConvertToDateTime(dr["VtoDate"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.StockName = dr["StockName"].ToString().Trim();
                    oEntity.WarehID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
                    oEntity.WarehName = dr["WarehName"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.Troquel = dr["Troquel"].ToString().Trim();
                    oEntity.BarCode = dr["BarCode"].ToString().Trim();
                    oEntity.Gtin = dr["Gtin"].ToString().Trim();
                    oEntity.UnitItem = Bdl256.fnHelper.ConvertToInt32(dr["UnitItem"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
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

    public class brCrudProdSerials : Brl256.brINPC
    {
        public brCrudProdSerials()
        {
            _oDal = new DalDRO.daProdSerials();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmProdSerial oEntity = new EdlDRO.cmProdSerial();
                    oEntity.SerialID = Bdl256.fnHelper.ConvertToInt32(dr["SerialID"]);
                    oEntity.PackID = Bdl256.fnHelper.ConvertToInt32(dr["PackID"]);
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.IngID = Bdl256.fnHelper.ConvertToInt32(dr["IngID"]);
                    oEntity.TraceCode = dr["TraceCode"].ToString().Trim();
                    oEntity.LabelCode = dr["LabelCode"].ToString().Trim();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.BatchID = Bdl256.fnHelper.ConvertToInt32(dr["BatchID"]);
                    oEntity.BatchName = dr["BatchName"].ToString().Trim();
                    oEntity.SerieLength = Bdl256.fnHelper.ConvertToInt32(dr["SerieLength"]);
                    oEntity.VtoDate = Bdl256.fnHelper.ConvertToDD_MM_YY(dr["VtoDate"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.StockName = dr["StockName"].ToString().Trim();
                    oEntity.WarehID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
                    oEntity.WarehName = dr["WarehName"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.SNTInf = Bdl256.fnHelper.ConvertToBool(dr["SNTInf"]);
                    oEntity.Labelled = Bdl256.fnHelper.ConvertToBool(dr["Labelled"]);
                    oEntity.Troquel = dr["Troquel"].ToString().Trim();
                    oEntity.BarCode = dr["BarCode"].ToString().Trim();
                    oEntity.Gtin = dr["Gtin"].ToString().Trim();
                    oEntity.UnitItem = Bdl256.fnHelper.ConvertToInt32(dr["UnitItem"]);
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);

                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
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

    public class brDocProdSerials : Brl256.brDocEnt
    {
        public brDocProdSerials()
        {
            _oDal = new DalDRO.daDocProdSerials();
        }

        #region GetData
        public override Edl256.cmBaseINPC GetData(string Id, string UserLog)
        {
            EdlDRO.cmProdSerial oEntity = new EdlDRO.cmProdSerial();
            try
            {
                string Condition = "SerialID=" + Id;
                DataTable dt = _oDal.GetData(Condition, UserLog);
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    if (dr != null)
                    {
                        oEntity.SerialID = Bdl256.fnHelper.ConvertToInt32(dr["SerialID"]);
                        oEntity.PackID = Bdl256.fnHelper.ConvertToInt32(dr["PackID"]);
                        oEntity.Doc = dr["Doc"].ToString().Trim();
                        oEntity.IngID = Bdl256.fnHelper.ConvertToInt32(dr["IngID"]);
                        oEntity.TraceCode = dr["TraceCode"].ToString().Trim();
                        oEntity.LabelCode = dr["LabelCode"].ToString().Trim();
                        oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                        oEntity.ProductName = dr["ProductName"].ToString().Trim();
                        oEntity.Detail = dr["Detail"].ToString().Trim();
                        oEntity.BatchID = Bdl256.fnHelper.ConvertToInt32(dr["BatchID"]);
                        oEntity.BatchName = dr["BatchName"].ToString().Trim();
                        oEntity.SerieLength = Bdl256.fnHelper.ConvertToInt32(dr["SerieLength"]);
                        oEntity.VtoDate = Bdl256.fnHelper.ConvertToDD_MM_YY(dr["VtoDate"]);
                        oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                        oEntity.StockName = dr["StockName"].ToString().Trim();
                        oEntity.WarehID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
                        oEntity.WarehName = dr["WarehName"].ToString().Trim();
                        oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                        oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                        oEntity.SNTInf = Bdl256.fnHelper.ConvertToBool(dr["SNTInf"]);
                        oEntity.Labelled = Bdl256.fnHelper.ConvertToBool(dr["Labelled"]);
                        oEntity.Troquel = dr["Troquel"].ToString().Trim();
                        oEntity.BarCode = dr["BarCode"].ToString().Trim();
                        oEntity.Gtin = dr["Gtin"].ToString().Trim();
                        oEntity.UnitItem = Bdl256.fnHelper.ConvertToInt32(dr["UnitItem"]);
                        oEntity.CreUser = dr["CreUser"].ToString().Trim();
                        oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                        oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                        oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                        oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                        oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntity;
        }
        #endregion
    }
}
