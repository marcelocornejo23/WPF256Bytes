using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlDRO.Ventas
{
    public class brPricesFiles
    {
        #region GetPricesListProd
        public void GetPricesListProd(string FileName,
            List<EdlDRO.Ventas.cmPricesListProd> oCollection, string UserLog)
        {
            DalDRO.Ventas.daPricesFiles oDal = new DalDRO.Ventas.daPricesFiles();
            try
            {
                DataTable dt = oDal.GetPricesListProd(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Ventas.cmPricesListProd oEntity = new EdlDRO.Ventas.cmPricesListProd();
                    oEntity.FileName = FileName;
                    oEntity.PListID = Bdl256.fnHelper.ConvertToInt32(dr["PListID"]);
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.ProdClipID = Bdl256.fnHelper.ConvertToInt32(dr["ProdClipID"]);
                    oEntity.ProdClipName = dr["ProdClipName"].ToString().Trim();
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.UnitPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPrice"]);
                    oEntity.BaseCost = Bdl256.fnHelper.ConvertToDecimal(dr["BaseCost"]);
                    oEntity.PAdjPrec = Bdl256.fnHelper.ConvertToDecimal(dr["PAdjPrec"]);
                    oEntity.Disc1 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc1"]);
                    oEntity.Disc2 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc2"]);
                    oCollection.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetPricesListCust
        public void GetPricesListCust(string FileName, 
            List<EdlDRO.Ventas.cmPricesListCust> oCollection, string UserLog)
        {
            DalDRO.Ventas.daPricesFiles oDal = new DalDRO.Ventas.daPricesFiles();
            try
            {
                DataTable dt = oDal.GetPricesListCust(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Ventas.cmPricesListCust oEntity = new EdlDRO.Ventas.cmPricesListCust();
                    oEntity.FileName = FileName;
                    oEntity.PListID = Bdl256.fnHelper.ConvertToInt32(dr["PListID"]);
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.DtoTro = Bdl256.fnHelper.ConvertToDecimal(dr["DtoTro"]);
                    oEntity.DtoHos = Bdl256.fnHelper.ConvertToDecimal(dr["DtoHos"]);
                    oCollection.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetProductsData
        public void GetProductsData(string FileName,
            List<EdlDRO.Ventas.cmProductData> oCollection, string UserLog)
        {
            DalDRO.Ventas.daPricesFiles oDal = new DalDRO.Ventas.daPricesFiles();
            try
            {
                DataTable dt = oDal.GetProductsData(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Ventas.cmProductData oEntity = new EdlDRO.Ventas.cmProductData();
                    oEntity.FileName = FileName;
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.ProdClipID = Bdl256.fnHelper.ConvertToInt32(dr["ProdClipID"]);
                    oEntity.ProdClipName = dr["ProdClipName"].ToString().Trim();
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    bool upduprice = Bdl256.fnHelper.ConvertToBool(dr["UpdUPrice"]);
                    oEntity.UpdUPrice = upduprice ? "S" : "N";
                    bool updlprice = Bdl256.fnHelper.ConvertToBool(dr["UpdLPrice"]);
                    oEntity.UpdLPrice = updlprice ? "S" : "N";
                    oEntity.LPrice = Bdl256.fnHelper.ConvertToDecimal(dr["LPrice"]);
                    oEntity.LPriceDate = Bdl256.fnHelper.ConvertToDateTime(dr["LPriceDate"]);
                    oEntity.PDisc1 = Bdl256.fnHelper.ConvertToDecimal(dr["PDisc1"]);
                    oEntity.PDisc2 = Bdl256.fnHelper.ConvertToDecimal(dr["PDisc2"]);
                    oEntity.PDisc3 = Bdl256.fnHelper.ConvertToDecimal(dr["PDisc3"]);
                    oEntity.PDiscDate = Bdl256.fnHelper.ConvertToDateTime(dr["PDiscDate"]);
                    oEntity.BaseCostDate = Bdl256.fnHelper.ConvertToDateTime(dr["BaseCostDate"]);
                    bool updbasecost = Bdl256.fnHelper.ConvertToBool(dr["UpdBaseCost"]);
                    oEntity.UpdBaseCost = updbasecost ? "S" : "N";
                    oEntity.BaseCost = Bdl256.fnHelper.ConvertToDecimal(dr["BaseCost"]);
                    oEntity.PAdjPrec = Bdl256.fnHelper.ConvertToDecimal(dr["PAdjPrec"]);
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.UCostCli = Bdl256.fnHelper.ConvertToBool(dr["UCostCli"]);
                    oEntity.UpdReplCosN = Bdl256.fnHelper.ConvertToBool(dr["UpdReplCosN"]);
                    oEntity.CostCtrlDays = Bdl256.fnHelper.ConvertToInt32(dr["CostCtrlDays"]);
                    oEntity.CostCtrlDate = Bdl256.fnHelper.ConvertToDateTime(dr["CostCtrlDate"]);
                    oEntity.ReplCostDate = Bdl256.fnHelper.ConvertToDateTime(dr["ReplCostDate"]);
                    oCollection.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetProductsAlfa
        public void GetProductsAlfa(string FileName,
            List<EdlDRO.Ventas.cmProductAlfa> oCollection, string UserLog)
        {
            DalDRO.Ventas.daPricesFiles oDal = new DalDRO.Ventas.daPricesFiles();
            try
            {
                DataTable dt = oDal.GetProductsAlfa(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Ventas.cmProductAlfa oEntity = new EdlDRO.Ventas.cmProductAlfa();
                    oEntity.FileName = FileName;
                    oEntity.AlfaBetaID = Bdl256.fnHelper.ConvertToInt32(dr["AlfaBetaID"]);
                    oEntity.PPriceDate = Bdl256.fnHelper.ConvertToDD_MM_YYYY(dr["PPriceDate"]);
                    oEntity.PPrice = Bdl256.fnHelper.ConvertToDecimal(dr["PPrice"]);
                    oCollection.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}
