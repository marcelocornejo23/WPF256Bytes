using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Compras
{
    public class brDocsReceivings : Brl256.brDocs
    {
        public brDocsReceivings()
        {
            _oDal = new DalDRO.Compras.daReceivings();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.cmReceiving oEntity = new EdlDRO.Compras.cmReceiving();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                    oEntity.FacTypeID = Bdl256.fnHelper.ConvertToInt32(dr["FacTypeID"]);
                    oEntity.FacItemID = Bdl256.fnHelper.ConvertToInt32(dr["FacItemID"]);
                    oEntity.EventTypeID = Bdl256.fnHelper.ConvertToInt32(dr["EventTypeID"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.SuppPayID = Bdl256.fnHelper.ConvertToInt32(dr["SuppPayID"]);
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                    oEntity.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                    //oEntity.OrdID = Bdl256.fnHelper.ConvertToInt32(dr["OrdID"]);
                    oEntity.RemLet = dr["RemLet"].ToString().Trim();
                    oEntity.RemPto = Bdl256.fnHelper.ConvertToInt32(dr["RemPto"]);
                    oEntity.RemNum = Bdl256.fnHelper.ConvertToInt32(dr["RemNum"]);
                    oEntity.InvLet = dr["InvLet"].ToString().Trim();
                    oEntity.InvPto = Bdl256.fnHelper.ConvertToInt32(dr["InvPto"]);
                    oEntity.InvNum = Bdl256.fnHelper.ConvertToInt32(dr["InvNum"]);
                    oEntity.StdID = dr["StdID"].ToString().Trim();
                    if (oEntity.StdID.Length == 0) oEntity.StdID = " ";
                    oEntity.StdCauseID = Bdl256.fnHelper.ConvertToInt32(dr["StdCauseID"]);
                    oEntity.StdNote = dr["StdNote"].ToString().Trim();
                    oEntity.StdWFlowID = Bdl256.fnHelper.ConvertToInt32(dr["StdWFlowID"]);
                    oEntity.Detour = dr["Detour"].ToString().Trim();
                    oEntity.DetourID = Bdl256.fnHelper.ConvertToInt32(dr["DetourID"]);
                    oEntity.Complaint = dr["Complaint"].ToString().Trim();
                    oEntity.ComplaintID = Bdl256.fnHelper.ConvertToInt32(dr["ComplaintID"]);
                    oEntity.Ticket = dr["Ticket"].ToString().Trim();
                    oEntity.TicketID = Bdl256.fnHelper.ConvertToInt32(dr["TicketID"]);
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);

                    oEntity.AgentID = Bdl256.fnHelper.ConvertToInt32(dr["AgentID"]);
                    oEntity.AgentName = dr["AgentName"].ToString().Trim();
                    oEntity.AgentCityName = dr["AgentCityName"].ToString().Trim();
                    oEntity.AgentProvCode = dr["AgentProvCode"].ToString().Trim();
                    oEntity.AgentAddress = dr["AgentAddress"].ToString().Trim();
                    oEntity.AgentAddressNote = dr["AgentAddressNote"].ToString().Trim();
                    oEntity.AgentPostalCode = dr["AgentPostalCode"].ToString().Trim();
                    oEntity.AgentCuit = dr["AgentCuit"].ToString().Trim();
                    oEntity.AgentGln = dr["AgentGln"].ToString().Trim();
                    oEntity.AgentTypeName = dr["AgentTypeName"].ToString().Trim();

                    oEntity.IngID = Bdl256.fnHelper.ConvertToInt32(dr["IngID"]);
                    oEntity.IngStd = Bdl256.fnHelper.ConvertToBool(dr["IngStd"]);
                    oEntity.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                    oEntity.CarrierName = dr["CarrierName"].ToString().Trim();
                    oEntity.Boxes = Bdl256.fnHelper.ConvertToInt32(dr["Boxes"]);
                    oEntities.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntities.Count;
        }
        #endregion

        #region GetDetail
        public void GetDetail(Edl256.FullObservableCollection<EdlDRO.Compras.dgReceivingDetail> oCollection, int DocID, string UserLog)
        {
            DalDRO.Compras.daReceivings oDal = new DalDRO.Compras.daReceivings();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.Compras.dgReceivingDetail> oEntities = new Edl256.FullObservableCollection<EdlDRO.Compras.dgReceivingDetail>();
                DataTable dt = oDal.GetDetail(DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.dgReceivingDetail oEntity = new EdlDRO.Compras.dgReceivingDetail();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.WarehID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
                    oEntity.Item = Bdl256.fnHelper.ConvertToInt32(dr["Item"]);
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.BatchID = Bdl256.fnHelper.ConvertToInt32(dr["BatchID"]);
                    oEntity.Batch = dr["Batch"].ToString().Trim();
                    oEntity.ExpDate = dr["ExpDate"].ToString().Trim();
                    oEntity.QtyRem = Bdl256.fnHelper.ConvertToInt32(dr["QtyRem"]);
                    oEntity.QtyIng = Bdl256.fnHelper.ConvertToInt32(dr["QtyIng"]);
                    oEntity.QtyRet = Bdl256.fnHelper.ConvertToInt32(dr["QtyRet"]);
                    oEntity.SntApp = Bdl256.fnHelper.ConvertToInt32(dr["SntApp"]);
                    oEntity.SntPen = Bdl256.fnHelper.ConvertToInt32(dr["SntPen"]);
                    oEntity.SntErr = Bdl256.fnHelper.ConvertToInt32(dr["SntErr"]);
                    oEntity.Controlled = Bdl256.fnHelper.ConvertToBool(dr["Controlled"]);
                    oEntity.ConUser = dr["ConUser"].ToString().Trim();
                    oEntity.ConDate = Bdl256.fnHelper.ConvertToDateTime(dr["ConDate"]);
                    oEntity.SNTInf = Bdl256.fnHelper.ConvertToBool(dr["SNTInf"]);
                    oEntity.Serialized = Bdl256.fnHelper.ConvertToBool(dr["Serialized"]);
                    oEntity.Labelled = Bdl256.fnHelper.ConvertToBool(dr["Labelled"]);
                    oEntity.Troquel = dr["Troquel"].ToString().Trim();
                    oEntity.Certificate = dr["Certificate"].ToString().Trim();
                    oEntity.Gtin = dr["Gtin"].ToString().Trim();
                    oEntity.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                    oEntity.CTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CTypeID"]);
                    oEntity.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.Incidence = Bdl256.fnHelper.ConvertToBool(dr["Incidence"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.Item).ThenBy(x=> x.ProdDesc));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetOrders
        public void GetOrders(Edl256.FullObservableCollection<EdlDRO.Compras.dgReceivingOrders> oCollection, int DocID, string UserLog)
        {
            DalDRO.Compras.daReceivings oDal = new DalDRO.Compras.daReceivings();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.Compras.dgReceivingOrders> oEntities = new Edl256.FullObservableCollection<EdlDRO.Compras.dgReceivingOrders>();
                DataTable dt = oDal.GetOrders(DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.dgReceivingOrders oEntity = new EdlDRO.Compras.dgReceivingOrders();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.OrdID = Bdl256.fnHelper.ConvertToInt32(dr["OrdID"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.ProductName = dr["Detail"].ToString().Trim();
                    oEntity.QtyOrd= Bdl256.fnHelper.ConvertToInt32(dr["QtyOrd"]);
                    oEntity.QtyIng = Bdl256.fnHelper.ConvertToInt32(dr["QtyIng"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.OrdID).ThenBy(x => x.ProductName).ThenBy(x => x.Detail));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetPenOrd
        public void GetPenOrd(Edl256.FullObservableCollection<EdlDRO.Compras.dgReceivingOrders> oCollection, 
            int SupplierID, int FacTypeID, int StockID)
        {
            DalDRO.Compras.daReceivings oDal = new DalDRO.Compras.daReceivings();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.Compras.dgReceivingOrders> oEntities = new Edl256.FullObservableCollection<EdlDRO.Compras.dgReceivingOrders>();
                DataTable dt = oDal.GetPenOrd(SupplierID, FacTypeID, StockID);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.dgReceivingOrders oEntity = new EdlDRO.Compras.dgReceivingOrders();
                    oEntity.OrdID = Bdl256.fnHelper.ConvertToInt32(dr["OrdID"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.ProductName = dr["Detail"].ToString().Trim();
                    oEntity.QtyOrd = Bdl256.fnHelper.ConvertToInt32(dr["QtyOrd"]);
                    oEntity.QtyIng = Bdl256.fnHelper.ConvertToInt32(dr["QtyIng"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.OrdID).ThenBy(x=> x.ProductName).ThenBy(x=> x.Detail));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region AddData
        public override string AddData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalDRO.Compras.daReceivings oDal = new DalDRO.Compras.daReceivings();
            string RetVal = "";
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetail = XmlPath + "/Detail/dgReceivingDetail";
                string XmlPathOrders = XmlPath + "/Orders/dgReceivingOrders";
                RetVal = oDal.AddData(XmlPath, XmlEntity, XmlPathDetail, XmlPathOrders, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region UpdData
        public override int UpdData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalDRO.Compras.daReceivings oDal = new DalDRO.Compras.daReceivings();
            int Flag = -1;
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetail = XmlPath + "/Detail/dgReceivingDetail";
                string XmlPathOrders = XmlPath + "/Orders/dgReceivingOrders";
                Flag = oDal.UpdData(XmlPath, XmlEntity, XmlPathDetail, XmlPathOrders, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oDal = null;
            }
            return Flag;
        }
        #endregion

        #region GetProductBatchs
        public List<EdlDRO.Stock.enProductBatchs> GetProductBatchs(List<EdlDRO.Stock.enProductsID> oCollection, string UserLog)
        {
            List<EdlDRO.Stock.enProductBatchs> oEntities = new List<EdlDRO.Stock.enProductBatchs>();
            DalDRO.daInventories oDal = new DalDRO.daInventories();
            try
            {
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfEnProductsID/enProductsID";
                DataTable dt = oDal.GetProductBatchs(XmlPath, XmlCollection, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Stock.enProductBatchs oEntity = new EdlDRO.Stock.enProductBatchs();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.BatchID = Bdl256.fnHelper.ConvertToInt32(dr["BatchID"]);
                    oEntity.Batch = dr["Batch"].ToString().Trim();
                    oEntity.ExpDate = dr["ExpDate"].ToString().Trim();
                    oEntity.VtoDate = Bdl256.fnHelper.ConvertToDateTime(dr["VtoDate"]);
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

        #region GetDocReg
        public EdlDRO.Compras.enDocReg GetDocReg(EdlDRO.Compras.cmDocReceiving objDoc, string UserLog)
        {
            EdlDRO.Compras.enDocReg oEntity = new EdlDRO.Compras.enDocReg();
            DalDRO.Compras.daReceivings oDal = new DalDRO.Compras.daReceivings();
            try
            {
                DataTable dt = oDal.GetDocReg(objDoc.DocID, objDoc.SupplierID, 
                    objDoc.RemPto, objDoc.RemNum, objDoc.InvPto, objDoc.InvNum, UserLog);
                if(dt.Rows.Count==1)
                {
                    DataRow dr = (DataRow)dt.Rows[0];
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.RemPto = Bdl256.fnHelper.ConvertToInt32(dr["RemPto"]);
                    oEntity.RemNum = Bdl256.fnHelper.ConvertToInt32(dr["RemNum"]);
                    oEntity.InvPto = Bdl256.fnHelper.ConvertToInt32(dr["InvPto"]);
                    oEntity.InvNum = Bdl256.fnHelper.ConvertToInt32(dr["InvNum"]);
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntity;
        }
        #endregion
    }
}
