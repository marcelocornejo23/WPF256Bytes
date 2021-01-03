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
            string WorkNum, int InvTypeID, int CustomerID, int AgentID, int CarrierID, string UserAgent)
        {
            int WorkID = 0;
            if(!String.IsNullOrWhiteSpace(WorkNum))
            {
                WorkID = Convert.ToInt32(WorkNum.Substring(3, 10));
            }
            DalDRO.daRegSInvoices oDal = new DalDRO.daRegSInvoices();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.Ventas.cmWorkOrder> oEntities = new Edl256.FullObservableCollection<EdlDRO.Ventas.cmWorkOrder>();
                DataTable dt = oDal.GetWorkOrders(WorkID, InvTypeID, CustomerID, AgentID, CarrierID, UserAgent);
                int FlagWorkID = 0;
                int FlagOrderID = 0;
                EdlDRO.Ventas.cmWorkOrder oWorkOrder = new EdlDRO.Ventas.cmWorkOrder();
                EdlDRO.Ventas.cmDocOrder oOrder = new EdlDRO.Ventas.cmDocOrder();
                foreach (DataRow dr in dt.Rows)
                {
                    if (FlagWorkID != Bdl256.fnHelper.ConvertToInt32(dr["WorkID"]))
                    {
                        if(oWorkOrder.CustomerName != null)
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
                        oWorkOrder.CusCityName = dr["CusCityName"].ToString().Trim();
                        oWorkOrder.CusAddress = dr["CusAddress"].ToString().Trim();
                        oWorkOrder.CusPostalCode = dr["CusPostalCode"].ToString().Trim();
                        oWorkOrder.CusCuit = dr["CusCuit"].ToString().Trim();
                        oWorkOrder.CusIvaName = dr["CusIvaName"].ToString().Trim();
                        oWorkOrder.AgentID = Bdl256.fnHelper.ConvertToInt32(dr["AgentID"]);
                        oWorkOrder.AgentName = dr["AgentName"].ToString().Trim();
                        oWorkOrder.AgentCityName = dr["AgentCityName"].ToString().Trim();
                        oWorkOrder.AgentAddress = dr["AgentAddress"].ToString().Trim();
                        oWorkOrder.AgentPostalCode = dr["AgentPostalCode"].ToString().Trim();
                        oWorkOrder.AgentCuit = dr["AgentCuit"].ToString().Trim();
                        oWorkOrder.AgentGln = dr["AgentGln"].ToString().Trim();
                        oWorkOrder.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                        oWorkOrder.ColdType = Bdl256.fnHelper.ConvertToInt32(dr["ColdType"]);
                        oWorkOrder.ShipTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ShipTypeID"]);
                        oWorkOrder.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                        oWorkOrder.CarrierName = dr["CarrierName"].ToString().Trim();
                        oWorkOrder.Fragile = Bdl256.fnHelper.ConvertToBool(dr["Fragile"]);
                        oWorkOrder.SignDispatchNotes = Bdl256.fnHelper.ConvertToBool(dr["SignDispatchNotes"]);
                        oWorkOrder.DeliveryPayment = Bdl256.fnHelper.ConvertToBool(dr["DeliveryPayment"]);
                        oWorkOrder.NotDispatch = Bdl256.fnHelper.ConvertToBool(dr["NotDispatch"]);
                        oWorkOrder.LargeVolumes = Bdl256.fnHelper.ConvertToBool(dr["LargeVolumes"]);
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
                        oOrder.CusCityName = dr["CusCityName"].ToString().Trim();
                        oOrder.CusAddress = dr["CusAddress"].ToString().Trim();
                        oOrder.CusPostalCode = dr["CusPostalCode"].ToString().Trim();
                        oOrder.CusCuit = dr["CusCuit"].ToString().Trim();
                        oOrder.CusIvaName = dr["CusIvaName"].ToString().Trim();
                        oOrder.AgentID = Bdl256.fnHelper.ConvertToInt32(dr["AgentID"]);
                        oOrder.AgentName = dr["AgentName"].ToString().Trim();
                        oOrder.AgentCityName = dr["AgentCityName"].ToString().Trim();
                        oOrder.AgentAddress = dr["AgentAddress"].ToString().Trim();
                        oOrder.AgentPostalCode = dr["AgentPostalCode"].ToString().Trim();
                        oOrder.AgentCuit = dr["AgentCuit"].ToString().Trim();
                        oOrder.AgentGln = dr["AgentGln"].ToString().Trim();
                        oOrder.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                        oOrder.ColdType = Bdl256.fnHelper.ConvertToInt32(dr["ColdType"]);
                        oOrder.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                        oOrder.CarrierName = dr["CarrierName"].ToString().Trim();
                        oOrder.Fragile = Bdl256.fnHelper.ConvertToBool(dr["Fragile"]);
                        oOrder.SignDispatchNotes = Bdl256.fnHelper.ConvertToBool(dr["SignDispatchNotes"]);
                        oOrder.DeliveryPayment = Bdl256.fnHelper.ConvertToBool(dr["DeliveryPayment"]);
                        oOrder.NotDispatch = Bdl256.fnHelper.ConvertToBool(dr["NotDispatch"]);
                        oOrder.LargeVolumes = Bdl256.fnHelper.ConvertToBool(dr["LargeVolumes"]);
                    }
                    EdlDRO.Ventas.dgOrderDetail oOrdDetail = new EdlDRO.Ventas.dgOrderDetail();
                    oOrdDetail.DocID= Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oOrdDetail.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oOrdDetail.ProductName = dr["ProductName"].ToString().Trim();
                    oOrdDetail.Detail = dr["Detail"].ToString().Trim();
                    oOrdDetail.ExpDate = "";
                        //dr["ExpDate"].ToString().Trim();
                    oOrdDetail.QtyOrd = Bdl256.fnHelper.ConvertToInt32(dr["QtyOrd"]);
                    oOrdDetail.UnitPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPrice"]);
                    oOrdDetail.Disc1 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc1"]);
                    oOrdDetail.Disc2 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc2"]);
                    oOrdDetail.DecPrice = Bdl256.fnHelper.ConvertToInt32(dr["DecPrice"]);
                    oOrdDetail.CTempName = dr["CTempName"].ToString().Trim();
                    oOrdDetail.CTempNote = dr["CTempNote"].ToString().Trim();
                    oOrder.Detail.Add(oOrdDetail);
                }
                if (oWorkOrder.CustomerName != null)
                {
                    oWorkOrder.Orders.Add(oOrder);
                    oEntities.Add(oWorkOrder);
                }
                Edl256.InpcHelper.ResetProperties(oCollection);
                oCollection.WorkOrders.AddRange(oEntities.OrderBy(x=>x.WorkID).ToList());
                if(oEntities.Count>0)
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
    }
}
