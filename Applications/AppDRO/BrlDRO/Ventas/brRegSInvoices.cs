using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO
{
    public class brRegSInvoices
    {
        #region GetWorkOrders
        public void GetWorkOrders(EdlDRO.Ventas.cmRegWorkOrder oCollection,
            int WorkID, int InvTypeID, int CustomerID, int AgentID, int CarrierID, string UserLog)
        {
            DalDRO.daRegSInvoices oDal = new DalDRO.daRegSInvoices();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.Ventas.cmWorkOrder> oEntities = new Edl256.FullObservableCollection<EdlDRO.Ventas.cmWorkOrder>();
                DataTable dt = oDal.GetWorkOrders(WorkID, InvTypeID, CustomerID, AgentID, CarrierID, UserLog);
                int FlagWorkID = 0;
                int FlagOrderID = 0;
                EdlDRO.Ventas.cmWorkOrder oWorkOrder = new EdlDRO.Ventas.cmWorkOrder();
                EdlDRO.Ventas.cmDocOrder oOrder = new EdlDRO.Ventas.cmDocOrder();
                foreach (DataRow dr in dt.Rows)
                {
                    if (FlagWorkID != Bdl256.fnHelper.ConvertToInt32(dr["WorkID"]))
                    {
                        if (oWorkOrder.CustomerName != null)
                        {
                            oWorkOrder.Orders.Add(oOrder);
                            oEntities.Add(oWorkOrder);
                            oOrder.CustomerName = null;
                        }
                        FlagWorkID = Bdl256.fnHelper.ConvertToInt32(dr["WorkID"]);
                        oWorkOrder = new EdlDRO.Ventas.cmWorkOrder();
                        oWorkOrder.WorkID = Bdl256.fnHelper.ConvertToInt32(dr["WorkID"]);
                        oWorkOrder.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                        oWorkOrder.InvTypeName = dr["InvTypeName"].ToString().Trim();
                        oWorkOrder.FacTypeID = Bdl256.fnHelper.ConvertToInt32(dr["FacTypeID"]);
                        oWorkOrder.FacTypeName = dr["FacTypeName"].ToString().Trim();
                        oWorkOrder.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                        oWorkOrder.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                        oWorkOrder.CustomerName = dr["CustomerName"].ToString().Trim();
                        oWorkOrder.CityName = dr["CityName"].ToString().Trim();
                        oWorkOrder.Address = dr["Address"].ToString().Trim();
                        oWorkOrder.PostalCode = dr["PostalCode"].ToString().Trim();
                        oWorkOrder.Cuit = dr["Cuit"].ToString().Trim();
                        oWorkOrder.IvaName = dr["IvaName"].ToString().Trim();
                        oWorkOrder.AgentID = Bdl256.fnHelper.ConvertToInt32(dr["AgentID"]);
                        oWorkOrder.AgentName = dr["AgentName"].ToString().Trim();
                        oWorkOrder.AgentCityName = dr["AgentCityName"].ToString().Trim();
                        oWorkOrder.AgentProvCode = dr["AgentProvCode"].ToString().Trim();
                        oWorkOrder.AgentAddress = dr["AgentAddress"].ToString().Trim();
                        oWorkOrder.AgentAddressNote = dr["AgentAddressNote"].ToString().Trim();
                        oWorkOrder.AgentPostalCode = dr["AgentPostalCode"].ToString().Trim();
                        oWorkOrder.AgentCuit = dr["AgentCuit"].ToString().Trim();
                        oWorkOrder.AgentGln = dr["AgentGln"].ToString().Trim();
                        oWorkOrder.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                        oWorkOrder.ColdType = Bdl256.fnHelper.ConvertToInt32(dr["ColdType"]);
                        oWorkOrder.ShipTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ShipTypeID"]);
                        oWorkOrder.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                        oWorkOrder.CarrierName = dr["CarrierName"].ToString().Trim();
                        oWorkOrder.DeliveryPayment = Bdl256.fnHelper.ConvertToBool(dr["DeliveryPayment"]);
                        oWorkOrder.PreType = Bdl256.fnHelper.ConvertToInt32(dr["PrepType"]);
                        oWorkOrder.PreDate = Bdl256.fnHelper.ConvertToDateTime(dr["PreDate"]);
                        oWorkOrder.PreUser = dr["PreUser"].ToString().Trim();
                        oWorkOrder.NoteDoc = dr["NoteDoc"].ToString().Trim();
                        oWorkOrder.DocTypeID = Bdl256.fnHelper.ConvertToInt32(dr["DocTypeID"]);
                        oWorkOrder.RemCopies = Bdl256.fnHelper.ConvertToInt32(dr["RemCopies"]);
                        oWorkOrder.RemCopDif = Bdl256.fnHelper.ConvertToInt32(dr["RemCopDif"]);
                        oWorkOrder.InvCopies = Bdl256.fnHelper.ConvertToInt32(dr["InvCopies"]);
                        oWorkOrder.InvCopDif = Bdl256.fnHelper.ConvertToInt32(dr["InvCopDif"]);
                    }
                    if (FlagOrderID != Bdl256.fnHelper.ConvertToInt32(dr["DocID"]))
                    {
                        if (oOrder.CustomerName != null)
                        {
                            oWorkOrder.Orders.Add(oOrder);
                        }
                        FlagOrderID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                        oOrder = new EdlDRO.Ventas.cmDocOrder();
                        oOrder.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                        oOrder.WorkID = Bdl256.fnHelper.ConvertToInt32(dr["WorkID"]);
                        oOrder.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                        oOrder.FacTypeID = Bdl256.fnHelper.ConvertToInt32(dr["FacTypeID"]);
                        oOrder.FacTypeName = dr["FacTypeName"].ToString().Trim();
                        oOrder.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                        oOrder.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                        oOrder.CustomerName = dr["CustomerName"].ToString().Trim();
                        oOrder.CityName = dr["CityName"].ToString().Trim();
                        oOrder.Address = dr["Address"].ToString().Trim();
                        oOrder.PostalCode = dr["PostalCode"].ToString().Trim();
                        oOrder.Cuit = dr["Cuit"].ToString().Trim();
                        oOrder.IvaName = dr["IvaName"].ToString().Trim();
                        oOrder.AgentID = Bdl256.fnHelper.ConvertToInt32(dr["AgentID"]);
                        oOrder.AgentName = dr["AgentName"].ToString().Trim();
                        oOrder.AgentCityName = dr["AgentCityName"].ToString().Trim();
                        oOrder.AgentProvCode = dr["AgentProvCode"].ToString().Trim();
                        oOrder.AgentAddress = dr["AgentAddress"].ToString().Trim();
                        oOrder.AgentAddressNote = dr["AgentAddressNote"].ToString().Trim();
                        oOrder.AgentPostalCode = dr["AgentPostalCode"].ToString().Trim();
                        oOrder.AgentCuit = dr["AgentCuit"].ToString().Trim();
                        oOrder.AgentGln = dr["AgentGln"].ToString().Trim();
                        oOrder.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                        oOrder.ColdType = Bdl256.fnHelper.ConvertToInt32(dr["ColdType"]);
                        oOrder.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                        oOrder.CarrierName = dr["CarrierName"].ToString().Trim();
                        oOrder.Fragile = Bdl256.fnHelper.ConvertToBool(dr["Fragile"]);
                        oOrder.DeliveryPayment = Bdl256.fnHelper.ConvertToBool(dr["DeliveryPayment"]);
                        oOrder.NotDispatch = Bdl256.fnHelper.ConvertToBool(dr["NotDispatch"]);
                        oOrder.LargeVolumes = Bdl256.fnHelper.ConvertToBool(dr["LargeVolumes"]);
                    }
                    EdlDRO.Ventas.dgOrderDetail oOrdDetail = new EdlDRO.Ventas.dgOrderDetail();
                    oOrdDetail.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oOrdDetail.DesTyp = dr["DesTyp"].ToString().Trim();
                    oOrdDetail.DesID = Bdl256.fnHelper.ConvertToInt32(dr["DesID"]);
                    oOrdDetail.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oOrdDetail.ProductName = dr["ProductName"].ToString().Trim();
                    oOrdDetail.Detail = dr["Detail"].ToString().Trim();
                    oOrdDetail.ExpDate = dr["ExpDate"].ToString().Trim();
                    oOrdDetail.QtyOrd = Bdl256.fnHelper.ConvertToInt32(dr["QtyOrd"]);
                    oOrdDetail.UnitPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPrice"]);
                    oOrdDetail.Disc1 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc1"]);
                    oOrdDetail.Disc2 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc2"]);
                    oOrdDetail.DecPrice = Bdl256.fnHelper.ConvertToInt32(dr["DecPrice"]);
                    oOrdDetail.FixPrice = Bdl256.fnHelper.ConvertToBool(dr["FixPrice"]);
                    oOrdDetail.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                    oOrdDetail.CTempName = dr["CTempName"].ToString().Trim();
                    oOrdDetail.CTempNote = dr["CTempNote"].ToString().Trim();
                    oOrdDetail.Serialized = Bdl256.fnHelper.ConvertToBool(dr["Serialized"]);
                    oOrdDetail.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    oOrdDetail.CTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CTypeID"]);
                    oOrdDetail.Certificate = dr["Certificate"].ToString().Trim();
                    oOrdDetail.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oOrdDetail.DrugName = dr["DrugName"].ToString().Trim();
                    oOrder.Detail.Add(oOrdDetail);
                }
                if (oWorkOrder.CustomerName != null)
                {
                    oWorkOrder.Orders.Add(oOrder);
                    oEntities.Add(oWorkOrder);
                }
                Edl256.InpcHelper.ResetProperties(oCollection);
                oCollection.WorkOrders.AddRange(oEntities.OrderBy(x => x.WorkID == WorkID ? 0 : 1).ThenBy(x => x.WorkID).ToList());
                if (oEntities.Count > 0)
                {
                    oCollection.WorkID = oCollection.WorkOrders[0].WorkID;
                    oCollection.InvTypeID = oCollection.WorkOrders[0].InvTypeID;
                    oCollection.WorkNum = Bdl256.fnHelper.StrZero(oCollection.InvTypeID, 3) + Bdl256.fnHelper.StrZero(oCollection.WorkID, 10);
                    oCollection.CustomerID = oCollection.WorkOrders[0].CustomerID;
                    oCollection.AgentID = oCollection.WorkOrders[0].AgentID;
                    oCollection.CarrierID = oCollection.WorkOrders[0].CarrierID;
                    oCollection.StockID = oCollection.WorkOrders[0].StockID;
                    oCollection.DocTyp = "FV";
                    oCollection.FacTypeID = oCollection.WorkOrders[0].FacTypeID;
                    oCollection.NoteDoc = oCollection.WorkOrders[0].NoteDoc;
                    oCollection.RemCopies = oCollection.WorkOrders[0].RemCopies;
                    oCollection.RemCopDif = oCollection.WorkOrders[0].RemCopDif;
                    oCollection.InvCopies = oCollection.WorkOrders[0].InvCopies;
                    oCollection.InvCopDif = oCollection.WorkOrders[0].InvCopDif;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetWorkOrdersPro
        public List<EdlDRO.Ventas.dgWorkOrderProduct> GetWorkOrdersPro(int WorkID, string UserLog)
        {
            List<EdlDRO.Ventas.dgWorkOrderProduct> oEntities = new List<EdlDRO.Ventas.dgWorkOrderProduct>();
            try
            {
                DalDRO.daRegSInvoices oDal = new DalDRO.daRegSInvoices();
                DataTable dt = oDal.GetWorkOrdersPro(WorkID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Ventas.dgWorkOrderProduct oEntity = new EdlDRO.Ventas.dgWorkOrderProduct();
                    oEntity.PackID = Bdl256.fnHelper.ConvertToInt32(dr["PackID"]);
                    oEntity.LabelPack = dr["LabelPack"].ToString().Trim();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.BatchID = Bdl256.fnHelper.ConvertToInt32(dr["BatchID"]);
                    oEntity.Batch = dr["Batch"].ToString().Trim();
                    oEntity.VtoDate = Bdl256.fnHelper.ConvertToDateTime(dr["VtoDate"]);
                    oEntity.BarCode = dr["BarCode"].ToString().Trim();
                    oEntity.Troquel = dr["Troquel"].ToString().Trim();
                    oEntity.Gtin = dr["Gtin"].ToString().Trim();
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.StockName = dr["StockName"].ToString().Trim();
                    oEntity.WarehID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
                    oEntity.WarehName = dr["WarehName"].ToString().Trim();
                    oEntity.SerialID = Bdl256.fnHelper.ConvertToInt32(dr["SerialID"]);
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.SNTInf = Bdl256.fnHelper.ConvertToBool(dr["SNTInf"]);
                    oEntity.Serialized = Bdl256.fnHelper.ConvertToBool(dr["Serialized"]);
                    oEntity.Labelled = Bdl256.fnHelper.ConvertToBool(dr["Labelled"]);
                    oEntity.TraceCode = dr["TraceCode"].ToString().Trim();
                    oEntity.LabelCode = dr["LabelCode"].ToString().Trim();
                    oEntity.SerieLength = Bdl256.fnHelper.ConvertToInt32(dr["SerieLength"]);
                    oEntity.UnitItem = Bdl256.fnHelper.ConvertToInt32(dr["UnitItem"]);
                    oEntity.Quantity = Bdl256.fnHelper.ConvertToInt32(dr["Quantity"]);
                    oEntity.QtyDisp = oEntity.Quantity;
                    oEntity.IsLocked = true;
                    oEntity.ApprovedPro = true;
                    oEntity.ApprovedExp = true;
                    oEntity.ApprovedQty = true;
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

        #region UpdWorkOrders
        public int UpdWorkOrders(EdlDRO.Ventas.cmRegWorkOrder oEntity, string UserLog)
        {
            int RetVal = 0;
            DalDRO.daRegSInvoices oDal = new DalDRO.daRegSInvoices();
            try
            {
                //EdlDRO.Compras.cmRegPDevolution objReg = (EdlDRO.Compras.cmRegPDevolution)oEntity;
                //EdlDRO.Compras.xmRegPDevolution obj = new EdlDRO.Compras.xmRegPDevolution();
                //obj.SupplierID = objReg.SupplierID;
                //obj.AgentID = objReg.AgentID;
                //obj.CarrierID = objReg.CarrierID;
                //obj.ColdType = objReg.ColdType;
                //obj.Priority = objReg.Priority;
                //obj.Fragile = objReg.Fragile;
                //obj.NotDispatch = objReg.NotDispatch;
                //obj.LargeVolumes = objReg.LargeVolumes;
                //obj.RemPto = objReg.RemPto;
                //obj.Remitos = objReg.Remitos;
                //obj.Devolutions.AddRange(objReg.Devolutions);
                //obj.DevolutionDetails.AddRange(objReg.DevolutionDetails);
                //obj.ProdReEnt.AddRange(objReg.ProdReEnt);
                //string XmlEntity = Brl256.brHelper.SerializeObjectToXML(obj);
                //string XmlPath = "xmRegPDevolution";
                //string XmlPathDocs = XmlPath + "/Devolutions/dgDevolution";
                //string XmlPathDetail = XmlPath + "/DevolutionDetails/dgDevolutionDetail";
                //string XmlPathProdReEnt = XmlPath + "/ProdReEnt/dgProductReEnt";
                //DataTable dt = oDal.UpdWorkOrdersDev(XmlPath, XmlEntity, XmlPathDocs,
                //    XmlPathDetail, XmlPathProdReEnt, UserLog);
                //int WorkID = 0;
                //foreach (DataRow dr in dt.Rows)
                //{
                //    int EventTypeID = Bdl256.fnHelper.ConvertToInt32(dr["EventTypeID"]);
                //    WorkID = Bdl256.fnHelper.ConvertToInt32(dr["WorkID"]);
                //    foreach (EdlDRO.Compras.dgDevolution item in oEntity.Devolutions.Where(x => x.EventTypeID == EventTypeID))
                //    {
                //        item.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                //        item.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                //        item.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                //        item.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                //        item.Cai = dr["Cai"].ToString().Trim();
                //        item.CaiExp = Bdl256.fnHelper.ConvertToDateTime(dr["CaiExp"]);
                //    }
                //    foreach (EdlDRO.Compras.dgDevolutionDetail item in oEntity.DevolutionDetails.Where(x => x.EventTypeID == EventTypeID))
                //    {
                //        item.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                //    }
                //}
                //objReg.Package.Detail.Clear();
                //objReg.Package.Detail.Add(new EdlDRO.enPackageDetail() { SendID = WorkID });
                //RetVal = dt.Rows.Count;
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