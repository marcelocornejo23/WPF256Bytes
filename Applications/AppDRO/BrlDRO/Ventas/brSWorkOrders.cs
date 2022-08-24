using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Ventas
{
    public class brSWorkOrders
    {
        public event ErrorEventHandler ErrorEvent;
        public delegate void ErrorEventHandler(object sender, Brl256.ErrorEventArgs e);

        #region GetWorkOrdersPrn
        public void GetWorkOrdersPrn(EdlDRO.Ventas.cmRegWorkOrderPrn objReg, string UserLog)
        {
            DalDRO.Ventas.daSWorkOrders oDal = new DalDRO.Ventas.daSWorkOrders();
            try
            {
                DataTable dt = oDal.GetWorkOrdersPrn(objReg.CarrierID, objReg.InvTypeID, objReg.ScheduleID,
                    objReg.PrnNum, objReg.PrnQty, UserLog);
                GetWorkOrders(objReg, dt);
            }
            catch (Exception ex)
            {
                if (ErrorEvent != null)
                    ErrorEvent(this, new Brl256.ErrorEventArgs(ex));
                else
                    throw ex;
            }
        }
        #endregion

        #region GetWorkOrdersPen
        public void GetWorkOrdersPen(int WorkID, EdlDRO.Ventas.cmRegWorkOrderPrn objReg, string UserLog)
        {
            DalDRO.Ventas.daSWorkOrders oDal = new DalDRO.Ventas.daSWorkOrders();
            try
            {
                DataTable dt = oDal.GetWorkOrdersPen(WorkID, UserLog);
                GetWorkOrders(objReg, dt);
            }
            catch (Exception ex)
            {
                if (ErrorEvent != null)
                    ErrorEvent(this, new Brl256.ErrorEventArgs(ex));
                else
                    throw ex;
            }
        }
        #endregion

        #region GetWorkOrders
        public void GetWorkOrders(EdlDRO.Ventas.cmRegWorkOrderPrn objReg, DataTable dt)
        {
            DalDRO.Ventas.daSWorkOrders oDal = new DalDRO.Ventas.daSWorkOrders();
            try
            {
                List<EdlDRO.Ventas.dgWorkOrderPrn> oWorkOrders = new List<EdlDRO.Ventas.dgWorkOrderPrn>();
                List<EdlDRO.Ventas.enWorkOrderPrn> oProducts = new List<EdlDRO.Ventas.enWorkOrderPrn>();
                int WorkID = 0;
                dt = Bdl256.bdHelper.SortDataTable(dt, "WorkID ASC");
                foreach (DataRow dr in dt.Rows)
                {
                    if (WorkID != Bdl256.fnHelper.ConvertToInt32(dr["WorkID"]))
                    {
                        EdlDRO.Ventas.dgWorkOrderPrn oWorkOrder = new EdlDRO.Ventas.dgWorkOrderPrn();
                        oWorkOrder.WorkID = Bdl256.fnHelper.ConvertToInt32(dr["WorkID"]);
                        oWorkOrder.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                        oWorkOrder.FacTypeID = Bdl256.fnHelper.ConvertToInt32(dr["FacTypeID"]);
                        oWorkOrder.FacItemID = Bdl256.fnHelper.ConvertToInt32(dr["FacItemID"]);
                        oWorkOrder.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                        oWorkOrder.AgentID = Bdl256.fnHelper.ConvertToInt32(dr["AgentID"]);
                        oWorkOrder.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                        oWorkOrder.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                        oWorkOrder.PrepType = Bdl256.fnHelper.ConvertToInt32(dr["PrepType"]);
                        oWorkOrder.ColdType = Bdl256.fnHelper.ConvertToInt32(dr["ColdType"]);
                        oWorkOrder.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                        oWorkOrder.CreUser = dr["CreUser"].ToString().Trim();
                        oWorkOrder.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                        oWorkOrder.PrnUser = dr["PrnUser"].ToString().Trim();
                        oWorkOrder.PrnDate = Bdl256.fnHelper.ConvertToDateTime(dr["PrnDate"]);
                        oWorkOrder.PrnNum = Bdl256.fnHelper.ConvertToInt32(dr["PrnNum"]);
                        oWorkOrder.PreUser = dr["PreUser"].ToString().Trim();
                        oWorkOrder.PreDate = Bdl256.fnHelper.ConvertToDateTime(dr["PreDate"]);
                        oWorkOrder.InvTypeName = dr["InvTypeName"].ToString().Trim();
                        oWorkOrder.CustomerName = dr["CustomerName"].ToString().Trim();
                        oWorkOrder.AgentName = dr["AgentName"].ToString().Trim();
                        oWorkOrder.AgentGln = dr["AgentGln"].ToString().Trim();
                        oWorkOrder.AgentAddress = dr["AgentAddress"].ToString().Trim();
                        oWorkOrder.AgentProvCode = dr["AgentProvCode"].ToString().Trim();
                        oWorkOrder.AgentCityName = dr["AgentCityName"].ToString().Trim();
                        oWorkOrder.CarrierName = dr["CarrierName"].ToString().Trim();
                        oWorkOrder.StockName = dr["StockName"].ToString().Trim();
                        WorkID = oWorkOrder.WorkID;
                        oWorkOrders.Add(oWorkOrder);
                    }
                    EdlDRO.Ventas.enWorkOrderPrn oProduct = new EdlDRO.Ventas.enWorkOrderPrn();
                    oProduct.WorkID = Bdl256.fnHelper.ConvertToInt32(dr["WorkID"]);
                    oProduct.Location = dr["Location"].ToString().Trim();
                    oProduct.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oProduct.ProductName = dr["ProductName"].ToString().Trim();
                    oProduct.Detail = dr["Detail"].ToString().Trim();
                    oProduct.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oProduct.Automated = Bdl256.fnHelper.ConvertToBool(dr["Automated"]);
                    oProduct.Cold = Bdl256.fnHelper.ConvertToBool(dr["Cold"]);
                    oProduct.ExpDate = dr["ExpDate"].ToString().Trim();
                    oProduct.Quantity = Bdl256.fnHelper.ConvertToInt32(dr["Quantity"]);
                    oProducts.Add(oProduct);
                }
                objReg.Detail.AddRange(oWorkOrders);
                objReg.Products.AddRange(oProducts);
            }
            catch (Exception ex)
            {
                if (ErrorEvent != null)
                    ErrorEvent(this, new Brl256.ErrorEventArgs(ex));
                else
                    throw ex;
            }
        }
        #endregion

        #region UpdWorkOrdersPrn
        public string UpdWorkOrdersPrn(List<EdlDRO.Ventas.enWorkOrder> oCollection, string UserLog)
        {
            DalDRO.Ventas.daSWorkOrders oDal = new DalDRO.Ventas.daSWorkOrders();
            string RetVal = "";
            try
            {
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfEnWorkOrder/enWorkOrder";
                RetVal = oDal.UpdWorkOrdersPrn(XmlPath, XmlCollection, UserLog);
            }
            catch (Exception ex)
            {
                if (ErrorEvent != null)
                    ErrorEvent(this, new Brl256.ErrorEventArgs(ex));
                else
                    throw ex;
            }
            finally
            {
                oDal = null;
            }
            return RetVal;
        }
        #endregion

        #region UpdWorkOrdersPen
        public int UpdWorkOrdersPen(int WorkID, string UserLog)
        {
            DalDRO.Ventas.daSWorkOrders oDal = new DalDRO.Ventas.daSWorkOrders();
            int RetVal = 0;
            try
            {
                RetVal = oDal.UpdWorkOrdersPen(WorkID, UserLog);
            }
            catch (Exception ex)
            {
                if (ErrorEvent != null)
                    ErrorEvent(this, new Brl256.ErrorEventArgs(ex));
                else
                    throw ex;
            }
            finally
            {
                oDal = null;
            }
            return RetVal;
        }
        #endregion

        #region GetWorkOrdersPre
        public void GetWorkOrdersPre(EdlDRO.Ventas.cmRegWorkOrderPre objReg, string UserLog)
        {
            DalDRO.Ventas.daSWorkOrders oDal = new DalDRO.Ventas.daSWorkOrders();
            try
            {
                DataTable dt = oDal.GetWorkOrdersPre(UserLog);
                dt = Bdl256.bdHelper.SortDataTable(dt, "PrnDate ASC");
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Ventas.cmWorkOrderPre oWorkOrder = new EdlDRO.Ventas.cmWorkOrderPre();
                    oWorkOrder.WorkID = Bdl256.fnHelper.ConvertToInt32(dr["WorkID"]);
                    oWorkOrder.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                    oWorkOrder.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oWorkOrder.AgentID = Bdl256.fnHelper.ConvertToInt32(dr["AgentID"]);
                    oWorkOrder.PrnDate = Bdl256.fnHelper.ConvertToDateTime(dr["PrnDate"]);
                    oWorkOrder.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oWorkOrder.CustomerName = dr["CustomerName"].ToString().Trim();
                    oWorkOrder.AgentName = dr["AgentName"].ToString().Trim();
                    oWorkOrder.AgentProvCode = dr["AgentProvCode"].ToString().Trim();
                    oWorkOrder.AgentCityName = dr["AgentCityName"].ToString().Trim();
                    oWorkOrder.QtyPrn = 1;
                    objReg.Orders.Add(oWorkOrder);
                }
            }
            catch (Exception ex)
            {
                if (ErrorEvent != null)
                    ErrorEvent(this, new Brl256.ErrorEventArgs(ex));
                else
                    throw ex;
            }
        }
        #endregion

        #region UpdWorkOrdersPre
        public string UpdWorkOrdersPre(List<EdlDRO.Ventas.enWorkOrder> oCollection, string UserLog)
        {
            DalDRO.Ventas.daSWorkOrders oDal = new DalDRO.Ventas.daSWorkOrders();
            string RetVal = "";
            try
            {
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfEnWorkOrder/enWorkOrder";
                RetVal = oDal.UpdWorkOrdersPre(XmlPath, XmlCollection, UserLog);
            }
            catch (Exception ex)
            {
                if (ErrorEvent != null)
                    ErrorEvent(this, new Brl256.ErrorEventArgs(ex));
                else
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
