using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Threading;

namespace BrlDRO
{
    public class brStockProducts
    {
        #region RepStocksUniWPro
        public async Task<List<EdlDRO.rpStockUniPro>> RepStocksUniWPro(int Report, int Detail, 
            int Filter, int ProductID, int BatchID, int StockID, int WarehID, 
            int LaboratoryID, int DrugID, int PTypeID, int CTempID, 
            int GroupID, DateTime DateIni, DateTime DateEnd, 
            string UserLog, CancellationToken token)
        {
            List<EdlDRO.rpStockUniPro> oEntities = new List<EdlDRO.rpStockUniPro>();
            try
            {
                DalDRO.daStockProducts oDal = new DalDRO.daStockProducts();
                DataTable dt=new DataTable();
                if(Detail==0)
                    dt= await oDal.RepStockUniWgPro(Report, Filter, ProductID, 
                        BatchID, StockID, WarehID,
                        LaboratoryID, DrugID, PTypeID, CTempID, GroupID,
                        Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                        Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                else
                    dt = await oDal.RepStockUniWhPro(Report, Filter, ProductID,
                        BatchID, StockID, WarehID,
                        LaboratoryID, DrugID, PTypeID, CTempID, GroupID,
                        Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                        Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.rpStockUniPro oEntity = new EdlDRO.rpStockUniPro();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.StockName = dr["StockName"].ToString().Trim();
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.PTypeName = dr["PTypeName"].ToString().Trim();
                    oEntity.CTempName = dr["CTempName"].ToString().Trim();
                    if (Detail == 1)
                    {
                        oEntity.WarehID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
                        oEntity.WarehName = dr["WarehName"].ToString().Trim();
                    }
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

        #region RepStocksUniWExp
        public async Task<List<EdlDRO.rpStockUniExp>> RepStocksUniWExp(int Report, int Detail,
            int Filter, int ProductID, int BatchID, int StockID, int WarehID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID,
            int GroupID, DateTime DateIni, DateTime DateEnd, 
            string UserLog, CancellationToken token)
        {
            List<EdlDRO.rpStockUniExp> oEntities = new List<EdlDRO.rpStockUniExp>();
            try
            {
                DalDRO.daStockProducts oDal = new DalDRO.daStockProducts();
                DataTable dt = new DataTable();
                if (Detail == 0)
                    dt = await oDal.RepStockUniWgExp(Report, Filter, ProductID,
                        BatchID, StockID, WarehID,
                        LaboratoryID, DrugID, PTypeID, CTempID, GroupID,
                        Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                        Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                else
                    dt = await oDal.RepStockUniWhExp(Report, Filter, ProductID,
                        BatchID, StockID, WarehID,
                        LaboratoryID, DrugID, PTypeID, CTempID, GroupID,
                        Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                        Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.rpStockUniExp oEntity = new EdlDRO.rpStockUniExp();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.ExpDate = dr["ExpDate"].ToString().Trim();
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.StockName = dr["StockName"].ToString().Trim();
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.PTypeName = dr["PTypeName"].ToString().Trim();
                    oEntity.CTempName = dr["CTempName"].ToString().Trim();
                    if (Detail == 1)
                    {
                        oEntity.WarehID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
                        oEntity.WarehName = dr["WarehName"].ToString().Trim();
                    }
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

        #region RepStocksUniWBat
        public async Task<List<EdlDRO.rpStockUniBat>> RepStocksUniWBat(int Report, int Detail,
            int Filter, int ProductID, int BatchID, int StockID, int WarehID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID,
            int GroupID, DateTime DateIni, DateTime DateEnd, 
            string UserLog, CancellationToken token)
        {
            List<EdlDRO.rpStockUniBat> oEntities = new List<EdlDRO.rpStockUniBat>();
            try
            {
                DalDRO.daStockProducts oDal = new DalDRO.daStockProducts();
                DataTable dt = new DataTable();
                if (Detail == 0)
                    dt = await oDal.RepStockUniWgBat(Report, Filter, ProductID,
                        BatchID, StockID, WarehID,
                        LaboratoryID, DrugID, PTypeID, CTempID, GroupID,
                        Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                        Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                else
                    dt = await oDal.RepStockUniWhBat(Report, Filter, ProductID,
                        BatchID, StockID, WarehID,
                        LaboratoryID, DrugID, PTypeID, CTempID, GroupID,
                        Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                        Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.rpStockUniBat oEntity = new EdlDRO.rpStockUniBat();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.BatchName = dr["BatchName"].ToString().Trim();
                    oEntity.ExpDate = dr["ExpDate"].ToString().Trim();
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.StockName = dr["StockName"].ToString().Trim();
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.PTypeName = dr["PTypeName"].ToString().Trim();
                    oEntity.CTempName = dr["CTempName"].ToString().Trim();
                    if (Detail == 1)
                    {
                        oEntity.WarehID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
                        oEntity.WarehName = dr["WarehName"].ToString().Trim();
                    }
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

        #region RepStocksValWPro
        public async Task<List<EdlDRO.rpStockValPro>> RepStocksValWPro(int Report, int Detail,
            int Filter, int ProductID, int BatchID, int StockID, int WarehID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID,
            int GroupID, DateTime DateIni, DateTime DateEnd, 
            string UserLog, CancellationToken token)
        {
            List<EdlDRO.rpStockValPro> oEntities = new List<EdlDRO.rpStockValPro>();
            try
            {
                DalDRO.daStockProducts oDal = new DalDRO.daStockProducts();
                DataTable dt = new DataTable();
                if (Detail == 0)
                    dt = await oDal.RepStockValWgPro(Report, Filter, ProductID,
                        BatchID, StockID, WarehID,
                        LaboratoryID, DrugID, PTypeID, CTempID, GroupID,
                        Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                        Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                else
                    dt = await oDal.RepStockValWhPro(Report, Filter, ProductID,
                        BatchID, StockID, WarehID,
                        LaboratoryID, DrugID, PTypeID, CTempID, GroupID,
                        Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                        Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.rpStockValPro oEntity = new EdlDRO.rpStockValPro();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.PPrice = Bdl256.fnHelper.ConvertToDecimal(dr["PPrice"]);
                    oEntity.UPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UPrice"]);
                    oEntity.DPrice = Bdl256.fnHelper.ConvertToDecimal(dr["DPrice"]);
                    oEntity.LastCost = Bdl256.fnHelper.ConvertToDecimal(dr["LastCost"]);
                    oEntity.AverageCost = Bdl256.fnHelper.ConvertToDecimal(dr["AverageCost"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.StockName = dr["StockName"].ToString().Trim();
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.PTypeName = dr["PTypeName"].ToString().Trim();
                    oEntity.CTempName = dr["CTempName"].ToString().Trim();
                    if (Detail == 1)
                    {
                        oEntity.WarehID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
                        oEntity.WarehName = dr["WarehName"].ToString().Trim();
                        oEntity.WarehOrd = Bdl256.fnHelper.ConvertToInt32(dr["WarehOrd"]);
                    }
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

        #region RepStocksValWExp
        public async Task<List<EdlDRO.rpStockValExp>> RepStocksValWExp(int Report, int Detail,
            int Filter, int ProductID, int BatchID, int StockID, int WarehID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID,
            int GroupID, DateTime DateIni, DateTime DateEnd, 
            string UserLog, CancellationToken token)
        {
            List<EdlDRO.rpStockValExp> oEntities = new List<EdlDRO.rpStockValExp>();
            try
            {
                DalDRO.daStockProducts oDal = new DalDRO.daStockProducts();
                DataTable dt = new DataTable();
                if (Detail == 0)
                    dt = await oDal.RepStockValWgExp(Report, Filter, ProductID,
                        BatchID, StockID, WarehID,
                        LaboratoryID, DrugID, PTypeID, CTempID, GroupID,
                        Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                        Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                else
                    dt = await oDal.RepStockValWhExp(Report, Filter, ProductID,
                        BatchID, StockID, WarehID,
                        LaboratoryID, DrugID, PTypeID, CTempID, GroupID,
                        Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                        Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.rpStockValExp oEntity = new EdlDRO.rpStockValExp();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.ExpDate = dr["ExpDate"].ToString().Trim();
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.PPrice = Bdl256.fnHelper.ConvertToDecimal(dr["PPrice"]);
                    oEntity.UPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UPrice"]);
                    oEntity.DPrice = Bdl256.fnHelper.ConvertToDecimal(dr["Drice"]);
                    oEntity.LastCost = Bdl256.fnHelper.ConvertToDecimal(dr["LastCost"]);
                    oEntity.AverageCost = Bdl256.fnHelper.ConvertToDecimal(dr["AverageCost"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.StockName = dr["StockName"].ToString().Trim();
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.PTypeName = dr["PTypeName"].ToString().Trim();
                    oEntity.CTempName = dr["CTempName"].ToString().Trim();
                    if (Detail == 1)
                    {
                        oEntity.WarehID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
                        oEntity.WarehName = dr["WarehName"].ToString().Trim();
                        oEntity.WarehOrd = Bdl256.fnHelper.ConvertToInt32(dr["WarehOrd"]);
                    }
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

        #region RepStocksValWBat
        public async Task<List<EdlDRO.rpStockValBat>> RepStocksValWBat(int Report, int Detail,
            int Filter, int ProductID, int BatchID, int StockID, int WarehID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID,
            int GroupID, DateTime DateIni, DateTime DateEnd, 
            string UserLog, CancellationToken token)
        {
            List<EdlDRO.rpStockValBat> oEntities = new List<EdlDRO.rpStockValBat>();
            try
            {
                DalDRO.daStockProducts oDal = new DalDRO.daStockProducts();
                DataTable dt = new DataTable();
                if (Detail == 0)
                    dt = await oDal.RepStockValWgBat(Report, Filter, ProductID,
                        BatchID, StockID, WarehID,
                        LaboratoryID, DrugID, PTypeID, CTempID, GroupID,
                        Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                        Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                else
                    dt = await oDal.RepStockValWhBat(Report, Filter, ProductID,
                        BatchID, StockID, WarehID,
                        LaboratoryID, DrugID, PTypeID, CTempID, GroupID,
                        Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                        Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.rpStockValBat oEntity = new EdlDRO.rpStockValBat();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.BatchName = dr["BatchName"].ToString().Trim();
                    oEntity.ExpDate = dr["ExpDate"].ToString().Trim();
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.PPrice = Bdl256.fnHelper.ConvertToDecimal(dr["PPrice"]);
                    oEntity.UPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UPrice"]);
                    oEntity.DPrice = Bdl256.fnHelper.ConvertToDecimal(dr["Drice"]);
                    oEntity.LastCost = Bdl256.fnHelper.ConvertToDecimal(dr["LastCost"]);
                    oEntity.AverageCost = Bdl256.fnHelper.ConvertToDecimal(dr["AverageCost"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.StockName = dr["StockName"].ToString().Trim();
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.PTypeName = dr["PTypeName"].ToString().Trim();
                    oEntity.CTempName = dr["CTempName"].ToString().Trim();
                    if (Detail == 1)
                    {
                        oEntity.WarehID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
                        oEntity.WarehName = dr["WarehName"].ToString().Trim();
                        oEntity.WarehOrd = Bdl256.fnHelper.ConvertToInt32(dr["WarehOrd"]);
                    }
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

        #region RepStockMovProdB
        public async Task<List<EdlDRO.rpStockMovPro>> RepStockMovProdB(int ProductID, int BatchID,
                int StockID, DateTime DateIni, DateTime DateEnd, 
                string UserLog, CancellationToken token)
        {
            List<EdlDRO.rpStockMovPro> oEntities = new List<EdlDRO.rpStockMovPro>();
            try
            {
                DalDRO.daStockProducts oDal = new DalDRO.daStockProducts();
                DataTable dt = await oDal.RepStockMovProdB(ProductID, BatchID, StockID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.rpStockMovPro oEntity = new EdlDRO.rpStockMovPro();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.Quantity = Bdl256.fnHelper.ConvertToInt32(dr["Quantity"]);
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.BatchID = Bdl256.fnHelper.ConvertToInt32(dr["BatchID"]);
                    oEntity.BatchName = dr["BatchName"].ToString().Trim();
                    oEntity.ExpDate = dr["ExpDate"].ToString();
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.StockName = dr["StockName"].ToString().Trim();
                    oEntity.WarehID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
                    oEntity.WarehName = dr["WarehName"].ToString().Trim();
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.DocTip = dr["DocTip"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
                    oEntity.AgentID = Bdl256.fnHelper.ConvertToInt32(dr["AgentID"]);
                    oEntity.AgentName = dr["AgentName"].ToString().Trim();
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
