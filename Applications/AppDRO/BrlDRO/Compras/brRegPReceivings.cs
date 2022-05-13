using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Compras
{
    public class brRegReceivings
    {
        #region GetRegReceivings
        public void GetRegReceivings(EdlDRO.Compras.cmRegReceiving oEntity, string UserLog)
        {
            DalDRO.Compras.daRegReceivings oDal = new DalDRO.Compras.daRegReceivings();
            try
            {
                List<EdlDRO.Compras.dgProductReceiving> oCollection = new List<EdlDRO.Compras.dgProductReceiving>();
                oEntity.Products.Clear();
                DataTable dt = oDal.GetRegReceivings(oEntity.InvTypeID, oEntity.Cold, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.dgProductReceiving oItem = new EdlDRO.Compras.dgProductReceiving();
                    oItem.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                    oItem.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oItem.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oItem.StockName = dr["StockName"].ToString().Trim();
                    oItem.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oItem.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oItem.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                    oItem.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oItem.ProductName = dr["ProductName"].ToString().Trim();
                    oItem.Detail = dr["Detail"].ToString().Trim();
                    oItem.UnitName = dr["UnitName"].ToString().Trim();
                    oItem.BatchID = Bdl256.fnHelper.ConvertToInt32(dr["BatchID"]);
                    oItem.Batch = dr["Batch"].ToString().Trim();
                    oItem.ExpDate = dr["ExpDate"].ToString().Trim();
                    oItem.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                    oItem.CTempName = dr["CTempName"].ToString().Trim();
                    oItem.CTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CTypeID"]);
                    oItem.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    oItem.Labelled = Bdl256.fnHelper.ConvertToBool(dr["Labelled"]);
                    oItem.Serialized = Bdl256.fnHelper.ConvertToBool(dr["Serialized"]);
                    oItem.SNTInf = Bdl256.fnHelper.ConvertToBool(dr["SNTInf"]);
                    oItem.QtyRem = Bdl256.fnHelper.ConvertToInt32(dr["QtyRem"]);
                    oItem.QtyIng = Bdl256.fnHelper.ConvertToInt32(dr["QtyIng"]);
                    oItem.QtyRet = Bdl256.fnHelper.ConvertToInt32(dr["QtyRet"]);
                    oItem.QtyDev = Bdl256.fnHelper.ConvertToInt32(dr["QtyDev"]);
                    oItem.SntApp = Bdl256.fnHelper.ConvertToInt32(dr["SntApp"]);
                    oItem.SntPen = Bdl256.fnHelper.ConvertToInt32(dr["SntPen"]);
                    oItem.SntErr = Bdl256.fnHelper.ConvertToInt32(dr["SntErr"]);
                    oItem.Controlled = Bdl256.fnHelper.ConvertToBool(dr["Controlled"]); 
                    oCollection.Add(oItem);
                }
                oEntity.Products.AddRange(oCollection.OrderBy(x => x.Priority).ThenBy(x => x.DocDate));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region UpdRegReceivings
        public int UpdRegReceivings(EdlDRO.Compras.cmRegReceiving oEntity, string UserLog)
        {
            int Flag = -1;
            try
            {
                DalDRO.Compras.daRegReceivings oDal = new DalDRO.Compras.daRegReceivings();
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oEntity.Products.Where(x => x.Controlled).ToList());
                string XmlPath = "ArrayOfDgProductReceiving/dgProductReceiving";
                Flag = oDal.UpdRegReceivings(XmlPath, XmlCollection, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion
    }
}
