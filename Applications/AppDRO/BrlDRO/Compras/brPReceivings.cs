using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Compras
{
    public class brReceivings
    {
        #region GetList
        public List<EdlDRO.Compras.enReceiving> GetList()
        {
            List<EdlDRO.Compras.enReceiving> oEntities = new List<EdlDRO.Compras.enReceiving>();
            try
            {
                DalDRO.Compras.daReceivings oDal = new DalDRO.Compras.daReceivings();
                DataTable dt = oDal.GetList();
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.enReceiving oEntity = new EdlDRO.Compras.enReceiving();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
                    oEntity.StdID = dr["StdID"].ToString().Trim();
                    oEntity.Detour = dr["Detour"].ToString().Trim();
                    oEntity.Complaint = dr["Complaint"].ToString().Trim();
                    oEntity.Ticket = dr["Ticket"].ToString().Trim();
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
    }

    public class brDocsReceivings : Brl256.brDocs
    {
        public brDocsReceivings()
        {
            _oDal = new DalDRO.Compras.daReceivings();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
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
                    oEntity.EventTypeID = Bdl256.fnHelper.ConvertToInt32(dr["EventTypeID"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.SuppPayID = Bdl256.fnHelper.ConvertToInt32(dr["SuppPayID"]);
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
                    oEntity.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                    oEntity.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                    oEntity.LogAgentID = Bdl256.fnHelper.ConvertToInt32(dr["LogAgentID"]);
                    //oEntity.OrdID = Bdl256.fnHelper.ConvertToInt32(dr["OrdID"]);
                    oEntity.RemLet = dr["RemLet"].ToString().Trim();
                    oEntity.RemPto = Bdl256.fnHelper.ConvertToInt32(dr["RemPto"]);
                    oEntity.RemNum = Bdl256.fnHelper.ConvertToInt32(dr["RemNum"]);
                    oEntity.InvLet = dr["InvLet"].ToString().Trim();
                    oEntity.InvPto = Bdl256.fnHelper.ConvertToInt32(dr["InvPto"]);
                    oEntity.InvNum = Bdl256.fnHelper.ConvertToInt32(dr["InvNum"]);
                    oEntity.StdID = dr["StdID"].ToString().Trim();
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
                    oEntity.WareHID = Bdl256.fnHelper.ConvertToInt32(dr["WareHID"]);
                    oEntity.Item = Bdl256.fnHelper.ConvertToInt32(dr["Item"]);
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.BatchID = Bdl256.fnHelper.ConvertToInt32(dr["BatchID"]);
                    oEntity.Batch = dr["Batch"].ToString().Trim();
                    oEntity.ExpDate = dr["ExpDate"].ToString().Trim();
                    oEntity.QtyRem = Bdl256.fnHelper.ConvertToInt32(dr["QtyRem"]);
                    oEntity.QtyIng = Bdl256.fnHelper.ConvertToInt32(dr["QtyIng"]);
                    oEntity.QtyDev = Bdl256.fnHelper.ConvertToInt32(dr["QtyDev"]);
                    oEntity.QtySer = Bdl256.fnHelper.ConvertToInt32(dr["QtySer"]);
                    oEntity.Retained = Bdl256.fnHelper.ConvertToBool(dr["Retained"]);
                    oEntity.Controlled = Bdl256.fnHelper.ConvertToBool(dr["Controlled"]);
                    oEntity.ConUser = dr["ConUser"].ToString().Trim();
                    oEntity.ConDate = Bdl256.fnHelper.ConvertToDateTime(dr["ConDate"]);
                    oEntity.SNTInf = Bdl256.fnHelper.ConvertToBool(dr["SNTInf"]);
                    oEntity.Serialized = Bdl256.fnHelper.ConvertToBool(dr["Serialized"]);
                    oEntity.Labelled = Bdl256.fnHelper.ConvertToBool(dr["Labelled"]);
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
    }
}
