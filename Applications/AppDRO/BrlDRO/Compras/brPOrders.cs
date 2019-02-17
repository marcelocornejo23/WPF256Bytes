using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Compras
{
    public class brOrders
    {
        #region GetList
        public List<EdlDRO.Compras.enOrder> GetList()
        {
            List<EdlDRO.Compras.enOrder> oEntities = new List<EdlDRO.Compras.enOrder>();
            try
            {
                DalDRO.Compras.daOrders oDal = new DalDRO.Compras.daOrders();
                DataTable dt = oDal.GetList();
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.enOrder oEntity = new EdlDRO.Compras.enOrder();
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

    public class brDocsOrders : Brl256.brDocs
    {
        public brDocsOrders()
        {
            _oDal = new DalDRO.Compras.daOrders();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.cmOrder oEntity = new EdlDRO.Compras.cmOrder();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                    oEntity.FacTypeID = Bdl256.fnHelper.ConvertToInt32(dr["FacTypeID"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.SuppPayID = Bdl256.fnHelper.ConvertToInt32(dr["SuppPayID"]);
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
                    oEntity.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
                    oEntity.DaysExp = Bdl256.fnHelper.ConvertToInt32(dr["DaysExp"]);
                    oEntity.DaysFin = Bdl256.fnHelper.ConvertToInt32(dr["DaysFin"]);
                    oEntity.Discount1 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount1"]);
                    oEntity.Discount2 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount2"]);
                    oEntity.DiscFinc = Bdl256.fnHelper.ConvertToDecimal(dr["DiscFinc"]);
                    oEntity.DecPrice = Bdl256.fnHelper.ConvertToInt32(dr["DecPrice"]);
                    oEntity.Note = dr["Note"].ToString().Trim();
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
        public void GetDetail(Edl256.FullObservableCollection<EdlDRO.Compras.dgOrderDetail> oCollection, int DocID, string UserLog)
        {
            DalDRO.Compras.daOrders oDal = new DalDRO.Compras.daOrders();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.Compras.dgOrderDetail> oEntities = new Edl256.FullObservableCollection<EdlDRO.Compras.dgOrderDetail>();
                DataTable dt = oDal.GetDetail(DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.dgOrderDetail oEntity = new EdlDRO.Compras.dgOrderDetail();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.Item = Bdl256.fnHelper.ConvertToInt32(dr["Item"]);
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.ExpDate = dr["ExpDate"].ToString().Trim();
                    oEntity.BasePrice = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPrice"]);
                    oEntity.Disc1 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc1"]);
                    oEntity.Disc2 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc2"]);
                    oEntity.DecPrice = Bdl256.fnHelper.ConvertToInt32(dr["DecPrice"]);
                    oEntity.QtyRep = Bdl256.fnHelper.ConvertToInt32(dr["QtyRep"]);
                    oEntity.QtySeg = Bdl256.fnHelper.ConvertToInt32(dr["QtySeg"]);
                    oEntity.IngRep = Bdl256.fnHelper.ConvertToInt32(dr["IngRep"]);
                    oEntity.IngSeg = Bdl256.fnHelper.ConvertToInt32(dr["IngSeg"]);
                    oEntity.NoCost = Bdl256.fnHelper.ConvertToBool(dr["NoCost"]);
                    oEntity.Canceled = Bdl256.fnHelper.ConvertToBool(dr["Canceled"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.Item).ThenBy(x => x.ProdDesc));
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
            DalDRO.Compras.daOrders oDal = new DalDRO.Compras.daOrders();
            string RetVal = "";
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetail = XmlPath + "/Detail/dgOrderDetail";
                RetVal = oDal.AddData(XmlPath, XmlEntity, XmlPathDetail, UserLog);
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
            DalDRO.Compras.daOrders oDal = new DalDRO.Compras.daOrders();
            int Flag = -1;
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetail = XmlPath + "/Detail/dgOrderDetail";
                Flag = oDal.UpdData(XmlPath, XmlEntity, XmlPathDetail, UserLog);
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
