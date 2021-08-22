using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Ventas
{
    public class brRegPricesList
    {
        #region GetData
        public void GetData(EdlDRO.Ventas.cmRegPricesList objReg, string UserLog)
        {
            DalDRO.Ventas.daRegPricesList oDal = new DalDRO.Ventas.daRegPricesList();
            try
            {
                DataTable dt = oDal.GetData(objReg.GPListID, objReg.PListID1, objReg.PListID2, 
                    objReg.PListID3, objReg.PListID4, objReg.PListID5,
                    objReg.LaboratoryID, objReg.DrugID, objReg.PTypeID,
                    objReg.HTypeID, objReg.GroupID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Ventas.enProductPricesList oItem = new EdlDRO.Ventas.enProductPricesList();
                    oItem.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oItem.ProductName = dr["ProductName"].ToString().Trim();
                    oItem.Detail = dr["Detail"].ToString().Trim();
                    oItem.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oItem.DrugName = dr["DrugName"].ToString().Trim();
                    oItem.PTypeName = dr["PTypeName"].ToString().Trim();
                    oItem.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    oItem.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    if (oItem.Units < 1) oItem.Units = 1;
                    oItem.PListID = Bdl256.fnHelper.ConvertToInt32(dr["PListID"]);
                    oItem.BasListID = Bdl256.fnHelper.ConvertToInt32(dr["BasListID"]);
                    oItem.PurListID = Bdl256.fnHelper.ConvertToInt32(dr["PurListID"]);
                    oItem.Cost = Bdl256.fnHelper.ConvertToDecimal(dr["DaysDue"]);
                    oItem.Cost = Bdl256.fnHelper.ConvertToDecimal(dr["Cost"]);
                    oItem.UPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UPrice"]);
                    oItem.UPriceDate = Bdl256.fnHelper.ConvertToDateTime(dr["UPriceDate"]);
                    oItem.Disc1 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc1"]);
                    oItem.Disc2 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc2"]);
                    oItem.PTope = Bdl256.fnHelper.ConvertToDecimal(dr["PTope"]);
                    oItem.ApplyPTope = Bdl256.fnHelper.ConvertToBool(dr["ApplyPTope"]);
                    oItem.PerAdj = Bdl256.fnHelper.ConvertToDecimal(dr["PerAdj"]);
                    objReg.Details.Add(oItem);
                }
                objReg.SetProducts();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region UpdWorkOrdersDev
        public int UpdWorkOrdersDev(EdlDRO.Ventas.cmRegDevolution oEntity, string UserLog)
        {
            int RetVal = 0;
            DalDRO.Ventas.daRegDevolutions oDal = new DalDRO.Ventas.daRegDevolutions();
            try
            {
                EdlDRO.Ventas.cmRegDevolution objReg = (EdlDRO.Ventas.cmRegDevolution)oEntity;
                EdlDRO.Ventas.xmRegDevolution obj = new EdlDRO.Ventas.xmRegDevolution();
                obj.CustomerID = objReg.CustomerID;
                obj.AgentID = objReg.AgentID;
                obj.CarrierID = objReg.CarrierID;
                obj.Devolutions.AddRange(objReg.Devolutions);
                obj.DevolutionDetails.AddRange(objReg.DevolutionDetails);
                obj.ProdReEnt.AddRange(objReg.ProdReEnt);
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(obj);
                string XmlPath = "xmRegDevolution";
                string XmlPathDocs = XmlPath + "/Devolutions/dgDevolution";
                string XmlPathDetail = XmlPath + "/DevolutionDetails/dgDevReceivingDetail";
                string XmlPathProdReEnt = XmlPath + "/ProdReEnt/dgProductReEnt";
                RetVal = oDal.UpdWorkOrdersDev(XmlPath, XmlEntity, XmlPathDocs,
                    XmlPathDetail, XmlPathProdReEnt, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oDal = null;
            }
            return RetVal;
        }
        #endregion
    }
}
