using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Ventas
{
    public class brRegSInvControl
    {
        #region GetData
        public void GetData(EdlDRO.Ventas.cmRegSInvControl objReg, string UserLog)
        {
            DalDRO.Ventas.daRegSInvControl oDal = new DalDRO.Ventas.daRegSInvControl();
            try
            {
                DataTable dt = oDal.GetData(objReg.InvTypeID, objReg.CustomerID, objReg.ProductID,
                    Bdl256.fnHelper.DateToYYYYMMDD(objReg.DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(objReg.DateEnd),
                    UserLog);
                Edl256.FullObservableCollection<EdlDRO.Ventas.dgRegSInvControl> oEntities = new Edl256.FullObservableCollection<EdlDRO.Ventas.dgRegSInvControl>();
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Ventas.dgRegSInvControl oItem = new EdlDRO.Ventas.dgRegSInvControl();
                    oItem.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oItem.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oItem.Doc = dr["Doc"].ToString().Trim();
                    oItem.DocLet = dr["DocLet"].ToString().Trim();
                    oItem.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oItem.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oItem.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oItem.CustomerName = dr["CustomerName"].ToString().Trim();
                    oItem.PListID = Bdl256.fnHelper.ConvertToInt32(dr["PListID"]);
                    oItem.ProdCliID = Bdl256.fnHelper.ConvertToInt32(dr["ProdCliID"]);
                    oItem.ProdCliName = dr["ProdCliName"].ToString().Trim();
                    oItem.UnitsCli = Bdl256.fnHelper.ConvertToInt32(dr["UnitsCli"]);
                    oItem.InvDisc1 = Bdl256.fnHelper.ConvertToDecimal(dr["InvDisc1"]);
                    oItem.InvDisc2 = Bdl256.fnHelper.ConvertToDecimal(dr["InvDisc2"]);
                    oItem.InvPrice = Bdl256.fnHelper.ConvertToDecimal(dr["InvPrice"]);
                    oItem.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oItem.ProductName = dr["ProductName"].ToString().Trim();
                    oItem.Detail = dr["Detail"].ToString().Trim();
                    oItem.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oItem.LisDisc1 = Bdl256.fnHelper.ConvertToDecimal(dr["LisDisc1"]);
                    oItem.LisDisc2 = Bdl256.fnHelper.ConvertToDecimal(dr["LisDisc2"]);
                    oItem.BaseCost = Bdl256.fnHelper.ConvertToDecimal(dr["BaseCost"]);
                    oItem.UPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UPrice"]);
                    oItem.UpdReplCost = Bdl256.fnHelper.ConvertToBool(dr["UpdReplCost"]);
                    oItem.UpdReplCosN = Bdl256.fnHelper.ConvertToBool(dr["UpdReplCosN"]);
                    oItem.UpdBaseCost = Bdl256.fnHelper.ConvertToBool(dr["UpdBaseCost"]);
                    oItem.UpdReplCosN = Bdl256.fnHelper.ConvertToBool(dr["UpdReplCosN"]);
                    oItem.UCostCli = Bdl256.fnHelper.ConvertToBool(dr["UCostCli"]);
                    oItem.CostCtrlDays = Bdl256.fnHelper.ConvertToInt32(dr["CostCtrlDays"]);
                    oItem.CostCtrlDate = Bdl256.fnHelper.ConvertToDateTime(dr["CostCtrlDate"]);
                    oEntities.Add(oItem);
                }
                objReg.Products.AddRange(oEntities.OrderBy(x => x.DocDate).ThenBy(x => x.DocPto).ThenBy(x => x.DocNum).ThenBy(x => x.ProductName).ThenBy(x => x.Detail));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region UpdData
        public int UpdData(EdlDRO.Ventas.cmRegSInvControl oEntity, string UserLog)
        {
            int RetVal = 0;
            DalDRO.Ventas.daRegSInvControl oDal = new DalDRO.Ventas.daRegSInvControl();
            try
            {
                EdlDRO.Ventas.cmRegSInvControl objReg = (EdlDRO.Ventas.cmRegSInvControl)oEntity;
                EdlDRO.Ventas.xmRegDevolution obj = new EdlDRO.Ventas.xmRegDevolution();
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(obj);
                string XmlPath = "cmRegSInvControl";
                string XmlPathProducts = XmlPath + "/Products/dgSInvControl";
                RetVal = oDal.UpdData(XmlPath, XmlEntity, XmlPathProducts, UserLog);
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
