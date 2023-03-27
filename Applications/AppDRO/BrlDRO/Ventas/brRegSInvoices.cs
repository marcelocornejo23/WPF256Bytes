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
            bool StopFacturas = objReg.StopFacturas;
            DalDRO.daRegSInvoices oDal = new DalDRO.daRegSInvoices();
            try
            {
                bool GenInvoices = false;
                int WorkID = objReg.WorkID;
                Edl256.FullObservableCollection<EdlDRO.Ventas.cmWorkOrder> oEntities = new Edl256.FullObservableCollection<EdlDRO.Ventas.cmWorkOrder>();
                DataTable dt = oDal.GetWorkOrders(objReg.WorkID, objReg.InvTypeID, objReg.CustomerID, objReg.AgentID, objReg.CarrierID, UserLog);
                dt = Bdl256.bdHelper.SortDataTable(dt, "WorkID ASC, DocID ASC");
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
                        oWorkOrder.StopFacturas = StopFacturas;
                        oWorkOrder.WorkID = Bdl256.fnHelper.ConvertToInt32(dr["WorkID"]);
                        oWorkOrder.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                        oWorkOrder.InvTypeName = dr["InvTypeName"].ToString().Trim();
                        oWorkOrder.FacTypeID = Bdl256.fnHelper.ConvertToInt32(dr["FacTypeID"]);
                        oWorkOrder.FacTypeName = dr["FacTypeName"].ToString().Trim();
                        oWorkOrder.FacItemID = Bdl256.fnHelper.ConvertToInt32(dr["FacItemID"]);
                        oWorkOrder.FacItemName = dr["FacItemName"].ToString().Trim();
                        oWorkOrder.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                        oWorkOrder.StockName = dr["StockName"].ToString().Trim();
                        oWorkOrder.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                        oWorkOrder.CustInvID = Bdl256.fnHelper.ConvertToInt32(dr["CustInvID"]);
                        oWorkOrder.CustPayID = Bdl256.fnHelper.ConvertToInt32(dr["CustPayID"]);
                        oWorkOrder.CustomerName = dr["CustomerName"].ToString().Trim();
                        oWorkOrder.CustCityName = dr["CustCityName"].ToString().Trim();
                        oWorkOrder.CustProvCode = dr["CustProvCode"].ToString().Trim();
                        oWorkOrder.CustProvinceName = dr["CustProvinceName"].ToString().Trim();
                        oWorkOrder.CustAddress = dr["CustAddress"].ToString().Trim();
                        oWorkOrder.CustPostalCode = dr["CustPostalCode"].ToString().Trim();
                        oWorkOrder.CustCuit = dr["CustCuit"].ToString().Trim();
                        oWorkOrder.CustIvaID = Bdl256.fnHelper.ConvertToInt32(dr["CustIvaID"]);
                        oWorkOrder.CustIvaName = dr["CustIvaName"].ToString().Trim();
                        oWorkOrder.InvCustomerName = dr["InvCustomerName"].ToString().Trim();
                        oWorkOrder.InvCityName = dr["InvCityName"].ToString().Trim();
                        oWorkOrder.InvProvCode = dr["InvProvCode"].ToString().Trim();
                        oWorkOrder.InvProvinceName = dr["InvProvinceName"].ToString().Trim();
                        oWorkOrder.InvAddress = dr["InvAddress"].ToString().Trim();
                        oWorkOrder.InvPostalCode = dr["InvPostalCode"].ToString().Trim();
                        oWorkOrder.InvCuit = dr["InvCuit"].ToString().Trim();
                        oWorkOrder.InvIvaID = Bdl256.fnHelper.ConvertToInt32(dr["InvIvaID"]);
                        oWorkOrder.InvIvaName = dr["InvIvaName"].ToString().Trim();
                        oWorkOrder.FCE = Bdl256.fnHelper.ConvertToBool(dr["FCE"]);
                        oWorkOrder.AgentID = Bdl256.fnHelper.ConvertToInt32(dr["AgentID"]);
                        oWorkOrder.AgentName = dr["AgentName"].ToString().Trim();
                        oWorkOrder.AgentCityID = Bdl256.fnHelper.ConvertToInt32(dr["AgentCityID"]);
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
                        oWorkOrder.DocFormID = Bdl256.fnHelper.ConvertToInt32(dr["DocFormID"]);
                        oWorkOrder.RemCopies = Bdl256.fnHelper.ConvertToInt32(dr["RemCopies"]);
                        oWorkOrder.RemCopDif = Bdl256.fnHelper.ConvertToInt32(dr["RemCopDif"]);
                        oWorkOrder.InvCopies = Bdl256.fnHelper.ConvertToInt32(dr["InvCopies"]);
                        oWorkOrder.InvCopDif = Bdl256.fnHelper.ConvertToInt32(dr["InvCopDif"]);
                        oWorkOrder.DecPrice = Bdl256.fnHelper.ConvertToInt32(dr["DecPrice"]);
                        oWorkOrder.FixPrice = Bdl256.fnHelper.ConvertToInt32(dr["FixPrice"]);
                        oWorkOrder.FinPrice = Bdl256.fnHelper.ConvertToBool(dr["FinPrice"]);
                        oWorkOrder.DiscountG = Bdl256.fnHelper.ConvertToDecimal(dr["DiscountG"]);
                        oWorkOrder.FDiscount = Bdl256.fnHelper.ConvertToBool(dr["FDiscount"]);
                        oWorkOrder.TemplateID = Bdl256.fnHelper.ConvertToInt32(dr["TemplateID"]);
                        oWorkOrder.AccDeuID = dr["AccDeuID"].ToString().Trim();
                        oWorkOrder.AccAcrID = dr["AccAcrID"].ToString().Trim();
                        oWorkOrder.ConceptoID = Bdl256.fnHelper.ConvertToInt32(dr["ConceptoID"]);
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
                        oWorkOrder.RemObsAdicionales1 = dr["RemObsAdicionales1"].ToString().Trim();
                        oWorkOrder.RemObsAdicionales2 = dr["RemObsAdicionales2"].ToString().Trim();
                        oWorkOrder.RemObsAdicionales3 = dr["RemObsAdicionales3"].ToString().Trim();
                        oWorkOrder.RemObsAdicionales4 = dr["RemObsAdicionales4"].ToString().Trim();
                        oWorkOrder.InvObsAdicionales1 = dr["InvObsAdicionales1"].ToString().Trim();
                        oWorkOrder.InvObsAdicionales2 = dr["InvObsAdicionales2"].ToString().Trim();
                        oWorkOrder.InvObsAdicionales3 = dr["InvObsAdicionales3"].ToString().Trim();
                        oWorkOrder.InvObsAdicionales4 = dr["InvObsAdicionales4"].ToString().Trim();
                        oWorkOrder.InvObsAdicionales5 = dr["InvObsAdicionales5"].ToString().Trim();
                        oWorkOrder.InvObsAdicionales6 = dr["InvObsAdicionales6"].ToString().Trim();
                        if (oWorkOrder.InvPrn) GenInvoices = true;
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
                        oOrder.DisNum = Bdl256.fnHelper.ConvertToInt32(dr["DisNum"]);
                        oOrder.CustomerName = dr["CustomerName"].ToString().Trim();
                        oOrder.PurchaseOrder = dr["PurchaseOrder"].ToString().Trim();
                        oOrder.Fragile = Bdl256.fnHelper.ConvertToBool(dr["Fragile"]);
                        oOrder.DeliveryPayment = Bdl256.fnHelper.ConvertToBool(dr["DeliveryPayment"]);
                        oOrder.LargeVolumes = Bdl256.fnHelper.ConvertToBool(dr["LargeVolumes"]);
                        oOrder.Note = dr["Note"].ToString().Trim();
                        oOrder.NoteHeader = dr["NoteHeader"].ToString().Trim();
                        oOrder.NoteFooter = dr["NoteFooter"].ToString().Trim();
                        oOrder.ShipNote = dr["ShipNote"].ToString().Trim();
                        oOrder.FacTypeName = dr["FacTypeName"].ToString().Trim();
                        oOrder.ObsAdicionales1 = dr["OrdObsAdicionales1"].ToString().Trim();
                        oOrder.ObsAdicionales2 = dr["OrdObsAdicionales2"].ToString().Trim();
                        oOrder.ObsAdicionales3 = dr["OrdObsAdicionales3"].ToString().Trim();
                        oOrder.ObsAdicionales4 = dr["OrdObsAdicionales4"].ToString().Trim();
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
                    int FixPrice = Bdl256.fnHelper.ConvertToInt32(dr["FixPrice"]);
                    oOrdDetail.FixPrice = FixPrice < 2 ? false : true;
                    oOrdDetail.UnitPCost = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPCost"]);
                    oOrdDetail.AverageCost = Bdl256.fnHelper.ConvertToDecimal(dr["AverageCost"]);
                    oOrdDetail.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                    oOrdDetail.CTempName = dr["CTempName"].ToString().Trim();
                    oOrdDetail.CTempNote = dr["CTempNote"].ToString().Trim();
                    oOrdDetail.Serialized = Bdl256.fnHelper.ConvertToBool(dr["Serialized"]);
                    oOrdDetail.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    oOrdDetail.CTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CTypeID"]);
                    oOrdDetail.Certificate = dr["Certificate"].ToString().Trim();
                    oOrdDetail.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oOrdDetail.DrugName = dr["DrugName"].ToString().Trim();
                    oOrdDetail.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oOrdDetail.Power = dr["Power"].ToString().Trim();
                    oOrdDetail.MUnitName = dr["MUnitName"].ToString().Trim();
                    oOrdDetail.DosageName = dr["DosageName"].ToString().Trim();
                    oOrdDetail.DosageUnit = dr["DosageUnit"].ToString().Trim();
                    oOrdDetail.Note = dr["ItemNote"].ToString().Trim();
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
                    objReg.Package.PackID = 0;
                    objReg.StopFacturas = StopFacturas;
                    objReg.WorkID = objReg.WorkOrders[0].WorkID;
                    objReg.InvTypeID = objReg.WorkOrders[0].InvTypeID;
                    objReg.FacTypeID = objReg.WorkOrders[0].FacTypeID;
                    objReg.WorkNum = Bdl256.fnHelper.StrZero(objReg.InvTypeID, 3) + Bdl256.fnHelper.StrZero(objReg.WorkID, 10);
                    objReg.CustomerID = objReg.WorkOrders[0].CustomerID;
                    objReg.CustInvID = objReg.WorkOrders[0].CustInvID;
                    objReg.AgentID = objReg.WorkOrders[0].AgentID;
                    objReg.CarrierID = objReg.WorkOrders[0].CarrierID;
                    objReg.StockID = objReg.WorkOrders[0].StockID;
                    objReg.StockName = objReg.WorkOrders[0].StockName;
                    objReg.NoteDoc = objReg.WorkOrders[0].NoteDoc;
                    objReg.DocFormID = objReg.WorkOrders[0].DocFormID;
                    objReg.RemCopies = objReg.WorkOrders[0].RemCopies;
                    objReg.RemCopDif = objReg.WorkOrders[0].RemCopDif;
                    objReg.InvCopies = objReg.WorkOrders[0].InvCopies;
                    objReg.InvCopDif = objReg.WorkOrders[0].InvCopDif;
                    objReg.ShipTypeID = objReg.WorkOrders[0].ShipTypeID;
                    objReg.GenInvoices = GenInvoices;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetWorkOrderChk
        public string GetWorkOrderChk(int WorkID, string UserLog)
        {
            string RetVal = "";
            string MsgWork = "LA ORDEN DE TRABAJO " + Edl256.Helper.StrZero(WorkID, 10) + " ";
            DalDRO.daRegSInvoices oDal = new DalDRO.daRegSInvoices();
            try
            {
                EdlDRO.Ventas.enWorkOrder oWorkOrder = new EdlDRO.Ventas.enWorkOrder();
                DataTable dt = oDal.GetWorkOrderChk(WorkID, UserLog);
                if (dt.Rows.Count == 1)
                {
                    DataRow dr = dt.Rows[0];
                    oWorkOrder.PrnDate = Bdl256.fnHelper.ConvertToDateTime(dr["PrnDate"]);
                    oWorkOrder.PrnUser = dr["PrnUser"].ToString().Trim();
                    oWorkOrder.PrepType = Bdl256.fnHelper.ConvertToInt32(dr["PrepType"]);
                    oWorkOrder.PreUser = dr["PreUser"].ToString().Trim();
                    oWorkOrder.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oWorkOrder.UpdUser = dr["UpdUser"].ToString().Trim();
                    oWorkOrder.Orders = Bdl256.fnHelper.ConvertToInt32(dr["Orders"]);
                    RetVal = "ESTA REGISTRADA CON ERRORES";
                    if (!String.IsNullOrEmpty(oWorkOrder.UpdUser))
                        RetVal = "YA FUE FACTURADA POR " + oWorkOrder.UpdUser.Trim() + " " +
                            Edl256.Helper.DateToDD_MM_YY_HH_MM(oWorkOrder.UpdDate);
                    else
                    {
                        if (oWorkOrder.Orders == 0)
                            RetVal = "NO TIENE PEDIDOS PENDIENTES PARA FACTURAR";
                        else
                        {
                            if (oWorkOrder.PrepType != 2)
                            {
                                if (String.IsNullOrEmpty(oWorkOrder.PrnUser))
                                {
                                    RetVal = "ESTA PENDIENTE DE IMPRESION PARA SU PREPARADO";
                                }
                                else
                                {
                                    if (String.IsNullOrEmpty(oWorkOrder.PreUser))
                                    {
                                        RetVal = "FUE IMPRESA POR " + oWorkOrder.PrnUser.Trim() + " " +
                                            Edl256.Helper.DateToDD_MM_YY_HH_MM(oWorkOrder.PrnDate) +
                                            " PERO AUN NO HA SIDO MARCADA COMO PREPARADA";
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    RetVal = "NO SE ENCUENTRA REGISTRADA";
                }
                RetVal = MsgWork + RetVal;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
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

        #region UpdWorkOrdersDis
        public void UpdWorkOrdersDis(List<EdlDRO.Ventas.rgDocDispatchNote> oCollection, string UserLog)
        {
            DalDRO.daRegSInvoices oDal = new DalDRO.daRegSInvoices();
            try
            {
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfRgDocDispatchNote/rgDocDispatchNote";
                string XmlPathDetail = XmlPath + "/Detail/dgDispatchNoteDetail";
                DataTable dt = oDal.UpdWorkOrdersDis(XmlPath, XmlPathDetail, XmlCollection, UserLog);
                if (dt.Rows.Count > 0)
                {
                    int DocQty = oCollection.Count;
                    int DocBas = Bdl256.fnHelper.ConvertToInt32(dt.Rows[0]["DocNum"]);
                    foreach (DataRow dr in dt.Rows)
                    {
                        int DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                        int DocID = DocNum - DocBas + 1;
                        foreach (EdlDRO.Ventas.rgDocDispatchNote item in oCollection.Where(x => x.DocID == DocID))
                        {
                            item.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                            item.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                            item.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                            item.Cai = dr["Cai"].ToString().Trim();
                            item.CaiExp = Bdl256.fnHelper.ConvertToDateTime(dr["CaiExp"]);
                            foreach (EdlDRO.Ventas.dgDispatchNoteDetail itep in item.Detail)
                            {
                                itep.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oDal = null;
            }
        }
        #endregion

        #region UpdWorkOrdersAut
        public void UpdWorkOrdersAut(List<EdlDRO.Ventas.rgDocInvoice> oCollection,
            List<EdlERP.cmVarParams> wsAfipParams, Edl256.Srv.Service Service,
            bool AfipTesting, string UserLog)
        {
            DalDRO.daRegSInvoices oDal = new DalDRO.daRegSInvoices();
            try
            {
                BrlERP.Afip.brFacElect oBrl = new BrlERP.Afip.brFacElect();
                foreach (EdlDRO.Ventas.rgDocInvoice item in oCollection)
                {
                    string RetVal = oBrl.Autorizar(item, wsAfipParams, Service,
                        AfipTesting, UserLog);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oDal = null;
            }
        }
        #endregion

        #region UpdWorkOrdersInv
        public void UpdWorkOrdersInv(List<EdlDRO.Ventas.rgDocInvoice> oCollection, string UserLog)
        {
            DalDRO.daRegSInvoices oDal = new DalDRO.daRegSInvoices();
            try
            {
                List<EdlDRO.Ventas.xgDocInvoice> xCollection = new List<EdlDRO.Ventas.xgDocInvoice>();
                foreach (EdlDRO.Ventas.rgDocInvoice item in oCollection)
                {
                    EdlDRO.Ventas.xgDocInvoice itex = new EdlDRO.Ventas.xgDocInvoice();
                    itex.DocFull = item.DocFull;
                    itex.CbteTipo = item.CbteTipo;

                    #region Properties
                    itex.InvTypeID = item.InvTypeID;
                    itex.FacTypeID = item.FacTypeID;
                    itex.FacItemID = item.FacItemID;
                    itex.DocTypeID = item.DocTypeID;
                    itex.DocLet = item.DocLet;
                    itex.Doc = item.Doc;
                    itex.DocPto = item.DocPto;
                    itex.DocNum = item.DocNum;
                    itex.Trans = item.Trans;
                    itex.EntDesc = item.Doc + item.DocLet + Edl256.Helper.StrZero(item.DocPto, 5) + 
                        Edl256.Helper.StrZero(item.DocNum, 8) + " (" + 
                        Edl256.Helper.StrZero(item.CustomerID, 5) + ") " + item.CustomerName;
                    itex.CustomerID = item.CustomerID;
                    itex.CustPayID = item.CustPayID;
                    itex.DocDate = item.DocDate;
                    itex.DueDate = item.DueDate;
                    itex.FinDate = item.FinDate;
                    itex.DiscDue = item.DiscDue;
                    itex.DiscFin = item.DiscFin;
                    itex.PayTypeID = item.PayTypeID;
                    itex.PayMethID = item.PayMethID;
                    itex.DaysVal = item.DaysVal;
                    itex.SPersonID = item.SPersonID;
                    itex.PerSale = item.PerSale;
                    itex.PerPaid = item.PerPaid;
                    itex.Concepto = item.Concepto;
                    itex.Amount = item.Amount;
                    itex.AmountGrav = item.AmountGrav;
                    itex.AmountIFac = item.AmountIFac;
                    itex.AmountIInt = item.AmountIInt;
                    itex.AmountIva = item.AmountIva;
                    itex.AmountNGra = item.AmountNGra;
                    itex.AmountOtri = item.AmountOTri;
                    itex.AmountPIBr = item.AmountPIBr;
                    itex.AmountPIva = item.AmountPIva;
                    itex.AmountPMun = item.AmountPMun;
                    itex.IvaTasas = item.IvaTasas;
                    itex.DiscountG = item.DiscountG;
                    itex.DiscFinc = item.DiscFinc;
                    itex.Cai = item.Cai;
                    itex.CaiExp = item.CaiExp;
                    itex.WorkID = item.WorkID;
                    itex.StockID = item.StockID;
                    itex.EventTypeID = item.EventTypeID;
                    itex.AgentID = item.AgentID;
                    itex.TemplateID = item.TemplateID;
                    itex.PurchaseOrder = item.PurchaseOrder;
                    itex.Note = item.Note;
                    itex.NoteHeader = item.NoteHeader;
                    itex.NoteFooter = item.NoteFooter;
                    itex.Copies = item.Copies;
                    #endregion

                    #region EntriesDetail
                    foreach (EdlERP.enEntriesDetail itec in item.EntriesDetail)
                    {
                        itex.EntriesDetail.Add(new EdlDRO.Ventas.xnEntriesDetail 
                        {
                            DocFull = item.DocFull,
                            CbteTipo = item.CbteTipo,
                            AccountID=itec.AccountID,
                            IsDebit=itec.IsDebit,
                            Amount=itec.Amount
                        });
                    }
                    #endregion

                    #region TaxBook
                    foreach (EdlERP.enTaxBook itet in item.TaxBook)
                    {
                        itex.TaxBook.Add(new EdlDRO.Ventas.xnTaxBook
                        {
                            DocFull = item.DocFull,
                            CbteTipo = item.CbteTipo,
                            TaxID=itet.TaxID,
                            Tasa=itet.Tasa,
                            Coeficiente=itet.Coeficiente,
                            AmountGrav=itet.AmountGrav,
                            AmountTax=itet.AmountTax
                        });
                    }
                    #endregion

                    #region Detail
                    foreach (EdlDRO.Ventas.dgInvoiceDetail itep in item.Detail)
                    {
                        itex.Detail.Add(new EdlDRO.Ventas.xgInvoiceDetail 
                        { 
                            DocFull=item.DocFull,
                            CbteTipo=item.CbteTipo,
                            DisID=itep.DisID,
                            OrdID=itep.OrdID,
                            DesTyp=itep.DesTyp,
                            DesID=itep.DesID,
                            Item=itep.Item,
                            PackID=itep.PackID,
                            ProductID=itep.ProductID,
                            BatchID=itep.BatchID,
                            SerialID=itep.SerialID,
                            WarehID=itep.WarehID,
                            UnitPrice=itep.UnitPrice,
                            Disc1=itep.Disc1,
                            Disc2=itep.Disc2,
                            UnitPCost=itep.UnitPCost,
                            AverageCost=itep.AverageCost,
                            PriceUnit=itep.PriceUnit,
                            Quantity=itep.Quantity,
                            SNTInf=itep.SNTInf,
                            Note=itep.Note
                        });
                    }
                    #endregion

                    xCollection.Add(itex);
                }
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(xCollection);
                string XmlPath = "ArrayOfXgDocInvoice/xgDocInvoice";
                string XmlPathEntry = XmlPath + "/EntriesDetail/xnEntriesDetail";
                string XmlPathTaxes = XmlPath + "/TaxBook/xnTaxBook";
                string XmlPathDetail = XmlPath + "/Detail/xgInvoiceDetail";
                DataTable dt = oDal.UpdWorkOrdersInv(XmlPath, XmlPathDetail,
                    XmlPathEntry, XmlPathTaxes, XmlCollection, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    string DocFull = dr["DocFull"].ToString().Trim();
                    int CbteTipo = Bdl256.fnHelper.ConvertToInt32(dr["CbteTipo"]);
                    int DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    foreach (EdlDRO.Ventas.rgDocInvoice item in 
                        oCollection.Where(x => x.DocFull == DocFull & x.CbteTipo == CbteTipo))
                    {
                        item.DocID = DocID;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oDal = null;
            }
        }
        #endregion
    }
}