using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Compras
{
    public class brRegPricesList
    {
        #region GetPricesList
        public int GetPricesList(EdlDRO.Compras.cmRegPricesList objReg, 
            List<EdlDRO.Compras.cmPLabPricesList> oCollection, string UserLog)
        {
            try
            {
                oCollection.Clear();
                string Condition = "StdID='" + objReg.StdID +"'";
                if (objReg.DocID != 0)
                {
                    if (String.IsNullOrEmpty(Condition))
                        Condition += " and ";
                    Condition = "DocID=" + objReg.DocID.ToString().Trim();
                }
                if (objReg.LaboratoryID != 0)
                {
                    if (String.IsNullOrEmpty(Condition))
                        Condition += " and ";
                    Condition = "LaboratoryID=" + objReg.LaboratoryID.ToString().Trim();
                }
                List<EdlDRO.Compras.cmPLabPricesList> oEntities = new List<EdlDRO.Compras.cmPLabPricesList>();
                DalDRO.daPLabPricesList oDal = new DalDRO.daPLabPricesList();
                DataTable dt = oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.cmPLabPricesList oEntity = new EdlDRO.Compras.cmPLabPricesList();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.ListNum = dr["ListNum"].ToString().Trim();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.LListID = Bdl256.fnHelper.ConvertToInt32(dr["LListID"]);
                    oEntity.LListName = dr["LListName"].ToString().Trim();
                    oEntity.PTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PTypeID"]);
                    oEntity.PTypeName = dr["PTypeName"].ToString().Trim();
                    oEntity.PListID = Bdl256.fnHelper.ConvertToInt32(dr["PListID"]);
                    oEntity.PListName = dr["PListName"].ToString().Trim();
                    oEntity.Disc1 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc1"]);
                    oEntity.Disc2 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc2"]);
                    oEntity.Disc3 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc3"]);
                    oEntity.Disc4 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc4"]);
                    oEntity.StdID = dr["StdID"].ToString().Trim();
                    oEntity.StdCauseID = Bdl256.fnHelper.ConvertToInt32(dr["StdCauseID"]);
                    oEntity.StdNote = dr["StdNote"].ToString().Trim();
                    oEntity.StdWFlowID = Bdl256.fnHelper.ConvertToInt32(dr["StdWFlowID"]);
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntity.LastRecord = Bdl256.fnHelper.ConvertToBoolean(dr["LastRecord"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.LaboratoryName).ThenBy(x => x.DocDate));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection.Count;
        }
        #endregion

        #region GetProducts
        public void GetProducts(EdlDRO.Compras.cmRegPricesList objReg, string UserLog)
        {
            DalDRO.Compras.daRegPricesList oDal = new DalDRO.Compras.daRegPricesList();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.Compras.dgPricesListProduct> oEntities = new Edl256.FullObservableCollection<EdlDRO.Compras.dgPricesListProduct>();
                DataTable dt = oDal.GetProducts(objReg.DocID, UserLog);  ;
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.dgPricesListProduct oEntity = new EdlDRO.Compras.dgPricesListProduct();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBool(dr["Enabled"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.PTypeName = dr["PTypeName"].ToString().Trim();
                    oEntity.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                    oEntity.CTempName = dr["CTempName"].ToString().Trim();
                    oEntity.CTempNote = dr["CTempNote"].ToString().Trim();
                    oEntity.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    oEntity.DrugID = Bdl256.fnHelper.ConvertToInt32(dr["DrugID"]);
                    oEntity.DosageID = Bdl256.fnHelper.ConvertToInt32(dr["DosageID"]);
                    oEntity.MUnitID = Bdl256.fnHelper.ConvertToInt32(dr["MUnitID"]);
                    oEntity.Power = dr["Power"].ToString().Trim();
                    oEntity.PriceUnq = Bdl256.fnHelper.ConvertToBool(dr["PriceUnq"]);
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    if (oEntity.Units < 1) oEntity.Units = 1;
                    oEntity.CTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CTypeID"]);
                    oEntity.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                    oEntity.SNTInf = Bdl256.fnHelper.ConvertToBool(dr["SNTInf"]);
                    oEntity.Serialized = Bdl256.fnHelper.ConvertToBool(dr["Serialized"]);
                    oEntity.Labelled = Bdl256.fnHelper.ConvertToBool(dr["Labelled"]);

                    oEntity.Discount1 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount1"]);
                    oEntity.Discount2 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount2"]);
                    oEntity.Discount3 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount3"]);
                    oEntity.ReplCost = Bdl256.fnHelper.ConvertToDecimal(dr["ReplCost"]);
                    oEntity.ReplCostDate = Bdl256.fnHelper.ConvertToDateTime(dr["ReplCostDate"]);
                    oEntity.ReplCostUser = dr["ReplCostUser"].ToString().Trim();
                    oEntity.ReplCostUpdID = Bdl256.fnHelper.ConvertToInt32(dr["ReplCostUpdID"]);
                    oEntity.PAdjCost = Bdl256.fnHelper.ConvertToDecimal(dr["PAdjCost"]);
                    oEntity.PAdjPrec = Bdl256.fnHelper.ConvertToDecimal(dr["PAdjPrec"]);
                    oEntity.PUtiCost = Bdl256.fnHelper.ConvertToDecimal(dr["PUtiCost"]);
                    oEntity.UPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UPrice"]);
                    oEntity.UPriceDate = Bdl256.fnHelper.ConvertToDateTime(dr["UPriceDate"]);
                    oEntity.UPriceUser = dr["UPriceUser"].ToString().Trim();
                    oEntity.UPriceUpdID = Bdl256.fnHelper.ConvertToInt32(dr["UPriceUpdID"]);
                    oEntity.StockMin = Bdl256.fnHelper.ConvertToInt32(dr["StockMin"]);
                    oEntity.StockCri = Bdl256.fnHelper.ConvertToInt32(dr["StockCri"]);
                    oEntity.StockDis = Bdl256.fnHelper.ConvertToInt32(dr["StockDis"]);
                    oEntity.InPriceList = Bdl256.fnHelper.ConvertToBool(dr["InPriceList"]);
                    oEntity.Discontinued = Bdl256.fnHelper.ConvertToBool(dr["Discontinued"]);
                    oEntity.TempLack = Bdl256.fnHelper.ConvertToBool(dr["TempLack"]);
                    oEntity.AllowChg = Bdl256.fnHelper.ConvertToBool(dr["AllowChg"]);
                    oEntity.AllowDev = Bdl256.fnHelper.ConvertToBool(dr["AllowDev"]);
                    oEntity.QuoteReq = Bdl256.fnHelper.ConvertToBool(dr["QuoteReq"]);
                    oEntity.InfNote = dr["InfNote"].ToString().Trim();
                    oEntity.InfDays = Bdl256.fnHelper.ConvertToInt32(dr["InfDays"]);
                    oEntity.InfUser = dr["InfUser"].ToString().Trim();
                    oEntity.InfDate = Bdl256.fnHelper.ConvertToDateTime(dr["InfDate"]);
                    oEntity.LabListRel = Bdl256.fnHelper.ConvertToBool(dr["LabListRel"]);
                    oEntity.ClipperRel = Bdl256.fnHelper.ConvertToBool(dr["ClipperRel"]);
                    oEntity.ClipperCost = Bdl256.fnHelper.ConvertToBool(dr["ClipperCost"]);
                    oEntities.Add(oEntity);
                }
                objReg.Products.AddRange(oEntities.OrderBy(x => x.ProductName).ThenBy(x=>x.Detail));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region UpdProducts
        public string UpdProducts(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalDRO.Compras.daRegPricesList oDal = new DalDRO.Compras.daRegPricesList();
            int RetVal = 0;
            try
            {
                EdlDRO.Compras.cmRegPricesList obj = (EdlDRO.Compras.cmRegPricesList)oEntity;
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathProducts = XmlPath + "/Products/dgPricesListProduct";
                RetVal = oDal.UpdProducts(XmlPath, XmlEntity, XmlPathProducts, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oDal = null;
            }
            return RetVal.ToString();
        }
        #endregion
    }
}
