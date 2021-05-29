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
        public void GetWorkOrders(EdlDRO.Ventas.cmRegWorkOrder objReg, string UserLog)
        {
            DalDRO.daRegSInvoices oDal = new DalDRO.daRegSInvoices();
            try
            {
                int WorkID = objReg.WorkID;
                Edl256.FullObservableCollection<EdlDRO.Ventas.cmWorkOrder> oEntities = new Edl256.FullObservableCollection<EdlDRO.Ventas.cmWorkOrder>();
                DataTable dt = oDal.GetWorkOrders(objReg.WorkID, objReg.InvTypeID, objReg.CustomerID, objReg.AgentID, objReg.CarrierID, UserLog);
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
                            oOrder.FacTypeName = null;
                        }
                        FlagWorkID = Bdl256.fnHelper.ConvertToInt32(dr["WorkID"]);
                        oWorkOrder = new EdlDRO.Ventas.cmWorkOrder();
                        oWorkOrder.WorkID = Bdl256.fnHelper.ConvertToInt32(dr["WorkID"]);
                        oWorkOrder.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                        oWorkOrder.InvTypeName = dr["InvTypeName"].ToString().Trim();
                        oWorkOrder.FacTypeID = Bdl256.fnHelper.ConvertToInt32(dr["FacTypeID"]);
                        oWorkOrder.FacTypeName = dr["FacTypeName"].ToString().Trim();
                        oWorkOrder.FacItemID = Bdl256.fnHelper.ConvertToInt32(dr["FacItemID"]);
                        oWorkOrder.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                        oWorkOrder.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                        oWorkOrder.CustomerName = dr["CustomerName"].ToString().Trim();
                        oWorkOrder.CustCityName = dr["CustCityName"].ToString().Trim();
                        oWorkOrder.CustAddress = dr["CustAddress"].ToString().Trim();
                        oWorkOrder.CustPostalCode = dr["CustPostalCode"].ToString().Trim();
                        oWorkOrder.CustCuit = dr["CustCuit"].ToString().Trim();
                        oWorkOrder.CustIvaName = dr["CustIvaName"].ToString().Trim();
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
                        oWorkOrder.PrepType = Bdl256.fnHelper.ConvertToInt32(dr["PrepType"]);
                        oWorkOrder.PreDate = Bdl256.fnHelper.ConvertToDateTime(dr["PreDate"]);
                        oWorkOrder.PreUser = dr["PreUser"].ToString().Trim();
                        oWorkOrder.NoteDoc = dr["NoteDoc"].ToString().Trim();
                        oWorkOrder.DocTypeID = Bdl256.fnHelper.ConvertToInt32(dr["DocTypeID"]);
                        oWorkOrder.RemCopies = Bdl256.fnHelper.ConvertToInt32(dr["RemCopies"]);
                        oWorkOrder.RemCopDif = Bdl256.fnHelper.ConvertToInt32(dr["RemCopDif"]);
                        oWorkOrder.InvCopies = Bdl256.fnHelper.ConvertToInt32(dr["InvCopies"]);
                        oWorkOrder.InvCopDif = Bdl256.fnHelper.ConvertToInt32(dr["InvCopDif"]);
                        oWorkOrder.DecPrice = Bdl256.fnHelper.ConvertToInt32(dr["DecPrice"]);
                        oWorkOrder.FixPrice = Bdl256.fnHelper.ConvertToInt32(dr["FixPrice"]);
                        oWorkOrder.FinPrice = Bdl256.fnHelper.ConvertToBool(dr["FinPrice"]);
                        oWorkOrder.TemplateID = Bdl256.fnHelper.ConvertToInt32(dr["TemplateID"]);
                        oWorkOrder.AccDeuID= dr["AccDeuID"].ToString().Trim();
                        oWorkOrder.AccAcrID= dr["AccAcrID"].ToString().Trim();
                        oWorkOrder.ConceptoID= Bdl256.fnHelper.ConvertToInt32(dr["ConceptoID"]);
                        oWorkOrder.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
                        oWorkOrder.PayTypeName = dr["PayTypeName"].ToString().Trim();
                        oWorkOrder.DaysDue = Bdl256.fnHelper.ConvertToInt32(dr["DaysDue"]);
                        oWorkOrder.PayMethID = Bdl256.fnHelper.ConvertToInt32(dr["PayMethID"]);
                        oWorkOrder.PayMethName = dr["PayMethName"].ToString().Trim();
                        oWorkOrder.DaysVal = Bdl256.fnHelper.ConvertToInt32(dr["DaysVal"]);
                        oWorkOrder.SPersonID = Bdl256.fnHelper.ConvertToInt32(dr["SPersonID"]);
                        oWorkOrder.PerSale = Bdl256.fnHelper.ConvertToDecimal(dr["PerSale"]);
                        oWorkOrder.PerPaid = Bdl256.fnHelper.ConvertToDecimal(dr["PerPaid"]);
                        oWorkOrder.ShipTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ShipTypeID"]);
                    }
                    if (FlagOrderID != Bdl256.fnHelper.ConvertToInt32(dr["DocID"]))
                    {
                        if (oOrder.FacTypeName != null)
                        {
                            oWorkOrder.Orders.Add(oOrder);
                        }
                        FlagOrderID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                        oOrder = new EdlDRO.Ventas.cmDocOrder();
                        oOrder.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                        oOrder.WorkID = Bdl256.fnHelper.ConvertToInt32(dr["WorkID"]);
                        oOrder.CustomerName = dr["CustomerName"].ToString().Trim();
                        oOrder.PurchaseOrder = dr["PurchaseOrder"].ToString().Trim();
                        oOrder.Fragile = Bdl256.fnHelper.ConvertToBool(dr["Fragile"]);
                        oOrder.DeliveryPayment = Bdl256.fnHelper.ConvertToBool(dr["DeliveryPayment"]);
                        oOrder.LargeVolumes = Bdl256.fnHelper.ConvertToBool(dr["LargeVolumes"]);
                        oOrder.ShipNote = dr["ShipNote"].ToString().Trim();
                        oOrder.FacTypeName = dr["FacTypeName"].ToString().Trim();
                    }
                    EdlDRO.Ventas.dgOrderDetail oOrdDetail = new EdlDRO.Ventas.dgOrderDetail();
                    oOrdDetail.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oOrdDetail.DesTyp = dr["DesTyp"].ToString().Trim();
                    oOrdDetail.DesID = Bdl256.fnHelper.ConvertToInt32(dr["DesID"]);
                    oOrdDetail.Item = Bdl256.fnHelper.ConvertToInt32(dr["Item"]);
                    oOrdDetail.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oOrdDetail.ProductName = dr["ProductName"].ToString().Trim();
                    oOrdDetail.Detail = dr["Detail"].ToString().Trim();
                    oOrdDetail.ExpDate = dr["ExpDate"].ToString().Trim();
                    oOrdDetail.QtyOrd = Bdl256.fnHelper.ConvertToInt32(dr["Quantity"]);
                    oOrdDetail.UnitPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPrice"]);
                    oOrdDetail.Disc1 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc1"]);
                    oOrdDetail.Disc2 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc2"]);
                    oOrdDetail.DecPrice = Bdl256.fnHelper.ConvertToInt32(dr["DecPrice"]);
                    int FixPrice= Bdl256.fnHelper.ConvertToInt32(dr["FixPrice"]);
                    oOrdDetail.FixPrice = FixPrice < 2 ? false : true;
                    oOrdDetail.UnitPCost = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPCost"]);
                    oOrdDetail.AverageCost = Bdl256.fnHelper.ConvertToDecimal(dr["AverageCost"]);
                    oOrdDetail.Note = dr["ItemNote"].ToString().Trim();
                    oOrdDetail.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                    oOrdDetail.CTempName = dr["CTempName"].ToString().Trim();
                    oOrdDetail.CTempNote = dr["CTempNote"].ToString().Trim();
                    oOrdDetail.Serialized = Bdl256.fnHelper.ConvertToBool(dr["Serialized"]);
                    oOrdDetail.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    oOrdDetail.CTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CTypeID"]);
                    oOrdDetail.Certificate = dr["Certificate"].ToString().Trim();
                    oOrdDetail.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oOrdDetail.DrugName = dr["DrugName"].ToString().Trim();
                    oOrdDetail.Note = dr["ProdNote"].ToString().Trim();
                    oOrder.Detail.Add(oOrdDetail);
                }
                if (oWorkOrder.CustomerName != null)
                {
                    oWorkOrder.Orders.Add(oOrder);
                    oEntities.Add(oWorkOrder);
                }
                Edl256.InpcHelper.ResetProperties(objReg);
                objReg.WorkOrders.AddRange(oEntities.OrderBy(x => x.WorkID == WorkID ? 0 : 1).ThenBy(x => x.WorkID).ToList());
                if (oEntities.Count > 0)
                {
                    objReg.WorkID = objReg.WorkOrders[0].WorkID;
                    objReg.InvTypeID = objReg.WorkOrders[0].InvTypeID;
                    objReg.WorkNum = Bdl256.fnHelper.StrZero(objReg.InvTypeID, 3) + Bdl256.fnHelper.StrZero(objReg.WorkID, 10);
                    objReg.CustomerID = objReg.WorkOrders[0].CustomerID;
                    objReg.AgentID = objReg.WorkOrders[0].AgentID;
                    objReg.CarrierID = objReg.WorkOrders[0].CarrierID;
                    objReg.StockID = objReg.WorkOrders[0].StockID;
                    objReg.StockName = objReg.WorkOrders[0].StockName;
                    objReg.NoteDoc = objReg.WorkOrders[0].NoteDoc;
                    objReg.RemCopies = objReg.WorkOrders[0].RemCopies;
                    objReg.RemCopDif = objReg.WorkOrders[0].RemCopDif;
                    objReg.InvCopies = objReg.WorkOrders[0].InvCopies;
                    objReg.InvCopDif = objReg.WorkOrders[0].InvCopDif;
                    objReg.ShipTypeID = objReg.WorkOrders[0].ShipTypeID;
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