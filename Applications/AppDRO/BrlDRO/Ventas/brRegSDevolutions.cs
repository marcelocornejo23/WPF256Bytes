using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Ventas
{
    public class brRegDevolutions
    {
        #region GetWorkOrdersDev
        public void GetWorkOrdersDev(EdlDRO.Ventas.cmRegDevolution oEntity,
            string WorkNum, int CustomerID, int AgentID, string UserLog)
        {
            int DocID = 0;
            if (!String.IsNullOrWhiteSpace(WorkNum))
            {
                DocID = Convert.ToInt32(WorkNum);
            }
            DalDRO.Ventas.daRegDevolutions oDal = new DalDRO.Ventas.daRegDevolutions();
            try
            {
                oEntity.DevOrders.Clear();
                DataTable dt = oDal.GetWorkOrdersDev(CustomerID, AgentID, DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Ventas.enWorkOrderDev oItem = new EdlDRO.Ventas.enWorkOrderDev();
                    oItem.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oItem.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oItem.DocCauseID = Bdl256.fnHelper.ConvertToInt32(dr["DocCauseID"]);
                    oItem.DocCauseName = dr["DocCauseName"].ToString().Trim();
                    oItem.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oItem.CustomerName = dr["CustomerName"].ToString().Trim();
                    oItem.CityName = dr["CityName"].ToString().Trim();
                    oItem.ProvCode = dr["ProvCode"].ToString().Trim();
                    oItem.AgentID = Bdl256.fnHelper.ConvertToInt32(dr["AgentID"]);
                    oItem.AgentName = dr["AgentName"].ToString().Trim();
                    oItem.AgentAddress = dr["AgentAddress"].ToString().Trim();
                    oItem.AgentCityID = Bdl256.fnHelper.ConvertToInt32(dr["AgentCityID"]);
                    oItem.AgentCityName = dr["AgentCityName"].ToString().Trim();
                    oItem.AgentProvCode = dr["AgentProvCode"].ToString().Trim();
                    oItem.AgentCuit = dr["AgentCuit"].ToString().Trim();
                    oItem.AgentGln = dr["AgentGln"].ToString().Trim();
                    oItem.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                    oItem.CarrierName = dr["CarrierName"].ToString().Trim();
                    oItem.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oItem.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                    oItem.Recall = Bdl256.fnHelper.ConvertToBool(dr["Recall"]);
                    oItem.SNTCancel = Bdl256.fnHelper.ConvertToBool(dr["SNTCancel"]);
                    oItem.InTransit = Bdl256.fnHelper.ConvertToBool(dr["InTransit"]);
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
                    oItem.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oItem.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oItem.SNTInf = Bdl256.fnHelper.ConvertToBool(dr["SNTInf"]);
                    oItem.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                    oItem.CTempName = dr["CTempName"].ToString().Trim();
                    oItem.CTempNote = dr["CTempNote"].ToString().Trim();
                    oItem.CTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CTypeID"]);
                    oItem.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    oItem.STypeID = Bdl256.fnHelper.ConvertToInt32(dr["STypeID"]);
                    oItem.QtyDoc = Bdl256.fnHelper.ConvertToInt32(dr["QtyDoc"]);
                    oItem.QtyOrd = Bdl256.fnHelper.ConvertToInt32(dr["QtyOrd"]);
                    oItem.QtpOrd = Bdl256.fnHelper.ConvertToInt32(dr["QtpOrd"]);
                    oItem.QtyDev = Bdl256.fnHelper.ConvertToInt32(dr["QtyDev"]);
                    oItem.QtpDev = Bdl256.fnHelper.ConvertToInt32(dr["QtpDev"]);
                    oEntity.DevOrders.Add(oItem);
                    oEntity.CustomerID = oItem.CustomerID;
                    oEntity.AgentID = oItem.AgentID;
                    oEntity.CarrierID = oItem.CarrierID;
                    oEntity.StockID = oItem.StockID;
                }
                oEntity.DevQtpOrd.Clear();
                oEntity.DevQtpOrd.AddRange(oEntity.DevOrders.GroupBy(x => new { x.DocID, x.ProductID, x.CTempID, x.BatchID, x.QtpOrd })
                    .Select(y => new EdlDRO.Ventas.enWorkOrderDev
                    {
                        DocID = y.First().DocID,
                        ProductID = y.First().ProductID,
                        CTempID = y.First().CTempID,
                        BatchID = y.First().BatchID,
                        QtpOrd = y.First().QtpOrd
                    }).ToList());
                oEntity.Orders.Clear();
                oEntity.Orders.AddRange(oEntity.DevOrders.GroupBy(x => new { x.DocID })
                    .Select(y => new EdlDRO.Ventas.dgOrdDev
                    {
                        DocID = y.First().DocID,
                        Description = y.First().DocCauseName,
                        Recall = y.First().Recall,
                        QtyOrd = oEntity.DevOrders.Where(x => x.DocID == y.First().DocID).Sum(x => x.QtyOrd)+
                            oEntity.DevQtpOrd.Where(x => x.DocID == y.First().DocID).Sum(x => x.QtpOrd)
                    }).ToList().OrderBy(x => x.DocID));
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
                obj.ColdType = objReg.ColdType;
                obj.Priority = objReg.Priority;
                obj.Fragile = objReg.Fragile;
                obj.LargeVolumes = objReg.LargeVolumes;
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
                    foreach (EdlDRO.Ventas.dgDevolution item in oEntity.Devolutions.Where(x => x.EventTypeID == EventTypeID))
                    {
                        item.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                        item.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                        item.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                        item.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                        item.Cai = dr["Cai"].ToString().Trim();
                        item.CaiExp = Bdl256.fnHelper.ConvertToDateTime(dr["CaiExp"]);
                    }
                    foreach (EdlDRO.Ventas.dgDevolutionDetail item in oEntity.DevolutionDetails.Where(x => x.EventTypeID == EventTypeID))
                    {
                        item.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    }
                }
                objReg.Package.Detail.Clear();
                objReg.Package.Detail.Add(new EdlDRO.enPackageDetail() { SendID = WorkID });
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
