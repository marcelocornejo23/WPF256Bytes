using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Ventas
{
    public class brRegDevRejected
    {
        #region GetWorkOrdersRej
        public void GetWorkOrdersDev(EdlDRO.Ventas.cmRegDevRejected oEntity,
            string WorkNum, int CustomerID, int StockID, string UserLog)
        {
            int DocID = 0;
            if (!String.IsNullOrWhiteSpace(WorkNum))
            {
                DocID = Convert.ToInt32(WorkNum);
            }
            DalDRO.Ventas.daRegDevRejected oDal = new DalDRO.Ventas.daRegDevRejected();
            try
            {
                oEntity.RejOrders.Clear();
                DataTable dt = oDal.GetWorkOrdersRej(DocID, CustomerID, StockID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Ventas.enWorkOrderRej oItem = new EdlDRO.Ventas.enWorkOrderRej();
                    oItem.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oItem.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oItem.DocCauseID = Bdl256.fnHelper.ConvertToInt32(dr["DocCauseID"]);
                    oItem.DocCauseName = dr["DocCauseName"].ToString().Trim();
                    oItem.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oItem.CustomerName = dr["CustomerName"].ToString().Trim();
                    oItem.CityName = dr["CityName"].ToString().Trim();
                    oItem.Address = dr["Address"].ToString().Trim();
                    oItem.PostalCode = dr["PostalCode"].ToString().Trim();
                    oItem.Cuit = dr["Cuit"].ToString().Trim();
                    oItem.IvaName = dr["IvaName"].ToString().Trim();
                    oItem.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oItem.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                    oItem.DOrdTypeID = Bdl256.fnHelper.ConvertToInt32(dr["DOrdTypeID"]);
                    oItem.DOrdTypeName = dr["DOrdTypeName"].ToString().Trim();
                    oItem.PackID = Bdl256.fnHelper.ConvertToInt32(dr["PackID"]);
                    oItem.LabelPack = dr["LabelPack"].ToString().Trim();
                    oItem.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oItem.ProductName = dr["ProductName"].ToString().Trim();
                    oItem.Detail = dr["Detail"].ToString().Trim();
                    oItem.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oItem.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oItem.BarCode = dr["BarCode"].ToString().Trim();
                    oItem.BatchID = Bdl256.fnHelper.ConvertToInt32(dr["BatchID"]);
                    oItem.BatchName = dr["BatchName"].ToString().Trim();
                    oItem.VtoDate = Bdl256.fnHelper.ConvertToDateTime(dr["VtoDate"]);
                    oItem.SerialID = Bdl256.fnHelper.ConvertToInt32(dr["SerialID"]);
                    oItem.TraceCode = dr["TraceCode"].ToString().Trim();
                    oItem.LabelCode = dr["LabelCode"].ToString().Trim();
                    oItem.SerieLength = Bdl256.fnHelper.ConvertToInt32(dr["SerieLength"]);
                    oItem.UnitItem = Bdl256.fnHelper.ConvertToInt32(dr["UnitItem"]);
                    oItem.SNTInf = Bdl256.fnHelper.ConvertToBool(dr["SNTInf"]);
                    oItem.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                    oItem.CTempName = dr["CTempName"].ToString().Trim();
                    oItem.CTempNote = dr["CTempNote"].ToString().Trim();
                    oItem.QtyOrd = Bdl256.fnHelper.ConvertToInt32(dr["QtyOrd"]);
                    oEntity.RejOrders.Add(oItem);
                }
                oEntity.Orders.Clear();
                oEntity.Orders.AddRange(oEntity.RejOrders.GroupBy(x => new { x.DocID })
                    .Select(y => new EdlDRO.Ventas.dgOrdRej
                    {
                        DocID = y.First().DocID,
                        Description = y.First().DocCauseName,
                        QtyOrd = oEntity.RejOrders.Where(x => x.DocID == y.First().DocID).Sum(x => x.QtyOrd)
                    }).ToList().OrderBy(x => x.DocID));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region UpdWorkOrdersRej
        public int UpdWorkOrdersRej(EdlDRO.Ventas.cmRegDevRejected oEntity, string UserLog)
        {
            int RetVal = 0;
            DalDRO.Ventas.daRegDevRejected oDal = new DalDRO.Ventas.daRegDevRejected();
            try
            {
                EdlDRO.Ventas.cmRegDevRejected objReg = (EdlDRO.Ventas.cmRegDevRejected)oEntity;
                EdlDRO.Ventas.xmRegDevRejected obj = new EdlDRO.Ventas.xmRegDevRejected();
                obj.CustomerID = objReg.CustomerID;
                obj.AgentID = objReg.AgentID;
                obj.CarrierID = objReg.CarrierID;
                obj.ColdType = objReg.ColdType;
                obj.Priority = objReg.Priority;
                obj.Fragile = objReg.Fragile;
                obj.NotDispatch = objReg.NotDispatch;
                obj.LargeVolumes = objReg.LargeVolumes;
                obj.RemPto = objReg.RemPto;
                obj.Remitos = objReg.Remitos;
                obj.DevRejected.AddRange(objReg.DevRejected);
                obj.DevRejectedDetails.AddRange(objReg.DevRejectedDetails);
                obj.ProdReEnt.AddRange(objReg.ProdReEnt);
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(obj);
                string XmlPath = "xmRegSDevRejected";
                string XmlPathDocs = XmlPath + "/DevRejected/dgDevRejected";
                string XmlPathDetail = XmlPath + "/DevRejectedDetails/dgDevRejectedDetail";
                string XmlPathProdReEnt = XmlPath + "/ProdReEnt/dgProductReEnt";
                DataTable dt = oDal.UpdWorkOrdersRej(XmlPath, XmlEntity, XmlPathDocs,
                    XmlPathDetail, XmlPathProdReEnt, UserLog);
                int WorkID = 0;
                foreach (DataRow dr in dt.Rows)
                {
                    int EventTypeID = Bdl256.fnHelper.ConvertToInt32(dr["EventTypeID"]);
                    WorkID = Bdl256.fnHelper.ConvertToInt32(dr["WorkID"]);
                    foreach (EdlDRO.Ventas.dgDevRejected item in oEntity.DevRejected.Where(x => x.EventTypeID == EventTypeID))
                    {
                        item.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                        item.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                        item.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                        item.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                        item.Cai = dr["Cai"].ToString().Trim();
                        item.CaiExp = Bdl256.fnHelper.ConvertToDateTime(dr["CaiExp"]);
                    }
                }
                objReg.Package.Detail.Clear();
                objReg.Package.Detail.Add(new EdlDRO.enPackageDetail() { SendID=WorkID });
                RetVal = dt.Rows.Count;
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
