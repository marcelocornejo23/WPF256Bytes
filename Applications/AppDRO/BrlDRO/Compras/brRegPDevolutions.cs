using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Compras
{
    public class brRegDevolutions
    {
        #region GetWorkOrdersDev
        public void GetWorkOrdersDev(EdlDRO.Compras.cmRegDevolution oEntity,
            string WorkNum, int SupplierID, int StockID, string UserLog)
        {
            int DocID = 0;
            if (!String.IsNullOrWhiteSpace(WorkNum))
            {
                DocID = Convert.ToInt32(WorkNum);
            }
            DalDRO.Compras.daRegDevolutions oDal = new DalDRO.Compras.daRegDevolutions();
            try
            {
                oEntity.DevOrders.Clear();
                DataTable dt = oDal.GetWorkOrdersDev(DocID, SupplierID, StockID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.enWorkOrderDev oItem = new EdlDRO.Compras.enWorkOrderDev();
                    oItem.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oItem.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oItem.DocCauseID = Bdl256.fnHelper.ConvertToInt32(dr["DocCauseID"]);
                    oItem.DocCauseName = dr["DocCauseName"].ToString().Trim();
                    oItem.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oItem.SupplierName = dr["SupplierName"].ToString().Trim();
                    oItem.CityName = dr["CityName"].ToString().Trim();
                    oItem.Address = dr["Address"].ToString().Trim();
                    oItem.PostalCode = dr["PostalCode"].ToString().Trim();
                    oItem.Cuit = dr["Cuit"].ToString().Trim();
                    oItem.IvaName = dr["IvaName"].ToString().Trim();
                    oItem.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oItem.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                    oItem.Recall = Bdl256.fnHelper.ConvertToBool(dr["Recall"]);
                    oItem.DOrdTypeID = Bdl256.fnHelper.ConvertToInt32(dr["DOrdTypeID"]);
                    oItem.DOrdTypeName = dr["DOrdTypeName"].ToString().Trim();
                    oItem.PackID = Bdl256.fnHelper.ConvertToInt32(dr["PackID"]);
                    oItem.LabelPack = dr["LabelPack"].ToString().Trim();
                    oItem.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oItem.ProductName = dr["ProductName"].ToString().Trim();
                    oItem.Detail = dr["Detail"].ToString().Trim();
                    oItem.BarCode = dr["BarCode"].ToString().Trim();
                    oItem.BatchID = Bdl256.fnHelper.ConvertToInt32(dr["BatchID"]);
                    oItem.BatchName = dr["BatchName"].ToString().Trim();
                    oItem.VtoDate = Bdl256.fnHelper.ConvertToDateTime(dr["VtoDate"]);
                    oItem.SerialID = Bdl256.fnHelper.ConvertToInt32(dr["SerialID"]);
                    oItem.TraceCode = dr["TraceCode"].ToString().Trim();
                    oItem.LabelCode = dr["LabelCode"].ToString().Trim();
                    oItem.SerieLength = Bdl256.fnHelper.ConvertToInt32(dr["SerieLength"]);
                    oItem.UnitItem = Bdl256.fnHelper.ConvertToInt32(dr["UnitItem"]);
                    oItem.LaboratoryID= Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oItem.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oItem.SNTInf = Bdl256.fnHelper.ConvertToBool(dr["SNTInf"]);
                    oItem.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                    oItem.CTempName = dr["CTempName"].ToString().Trim();
                    oItem.CTempNote = dr["CTempNote"].ToString().Trim();
                    oItem.CTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CTypeID"]);
                    oItem.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    oItem.STypeID = Bdl256.fnHelper.ConvertToInt32(dr["STypeID"]);
                    oItem.QtyOrd = Bdl256.fnHelper.ConvertToInt32(dr["QtyOrd"]);
                    oEntity.DevOrders.Add(oItem);
                    oEntity.SupplierID = oItem.SupplierID;
                    oEntity.StockID = oItem.StockID;
                }
                oEntity.Orders.Clear();
                oEntity.Orders.AddRange(oEntity.DevOrders.GroupBy(x => new { x.DocID })
                    .Select(y => new EdlDRO.Compras.dgOrdDev
                    {
                        DocID = y.First().DocID,
                        Description = y.First().DocCauseName,
                        Recall = y.First().Recall,
                        QtyOrd = oEntity.DevOrders.Where(x => x.DocID == y.First().DocID).Sum(x => x.QtyOrd)
                    }).ToList().OrderBy(x => x.DocID));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region UpdWorkOrdersDev
        public int UpdWorkOrdersDev(EdlDRO.Compras.cmRegDevolution oEntity, string UserLog)
        {
            int RetVal = 0;
            DalDRO.Compras.daRegDevolutions oDal = new DalDRO.Compras.daRegDevolutions();
            try
            {
                EdlDRO.Compras.cmRegDevolution objReg = (EdlDRO.Compras.cmRegDevolution)oEntity;
                EdlDRO.Compras.xmRegDevolution obj = new EdlDRO.Compras.xmRegDevolution();
                obj.SupplierID = objReg.SupplierID;
                obj.AgentID = objReg.AgentID;
                obj.CarrierID = objReg.CarrierID;
                obj.ColdType = objReg.ColdType;
                obj.Priority = objReg.Priority;
                obj.Fragile = objReg.Fragile;
                obj.NotDispatch = objReg.NotDispatch;
                obj.LargeVolumes = objReg.LargeVolumes;
                obj.RemPto = objReg.RemPto;
                obj.Remitos = objReg.Remitos;
                obj.Devolutions.AddRange(objReg.Devolutions);
                obj.DevolutionDetails.AddRange(objReg.DevolutionDetails);
                obj.ProdReEnt.AddRange(objReg.ProdReEnt);
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(obj);
                string XmlPath = "xmRegDevolution";
                string XmlPathDocs = XmlPath + "/Devolutions/dgDevolution";
                string XmlPathDetail = XmlPath + "/DevolutionDetails/dgDevolutionDetail";
                string XmlPathProdReEnt = XmlPath + "/ProdReEnt/dgProductReEnt";
                DataTable dt = oDal.UpdWorkOrdersDev(XmlPath, XmlEntity, XmlPathDocs,
                    XmlPathDetail, XmlPathProdReEnt, UserLog);
                int WorkID = 0;
                foreach (DataRow dr in dt.Rows)
                {
                    int EventTypeID = Bdl256.fnHelper.ConvertToInt32(dr["EventTypeID"]);
                    WorkID = Bdl256.fnHelper.ConvertToInt32(dr["WorkID"]);
                    foreach (EdlDRO.Compras.dgDevolution item in oEntity.Devolutions.Where(x => x.EventTypeID == EventTypeID))
                    {
                        item.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                        item.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                        item.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                        item.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                        item.Cai = dr["Cai"].ToString().Trim();
                        item.CaiExp = Bdl256.fnHelper.ConvertToDateTime(dr["CaiExp"]);
                    }
                    foreach (EdlDRO.Compras.dgDevolutionDetail item in oEntity.DevolutionDetails.Where(x => x.EventTypeID == EventTypeID))
                    {
                        item.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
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
