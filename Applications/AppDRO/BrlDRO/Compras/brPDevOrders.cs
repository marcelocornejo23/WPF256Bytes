using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Compras
{
    public class brDevOrders
    {
        #region GetList
        public List<EdlDRO.Compras.enDevOrder> GetList()
        {
            List<EdlDRO.Compras.enDevOrder> oEntities = new List<EdlDRO.Compras.enDevOrder>();
            try
            {
                DalDRO.Compras.daDevOrders oDal = new DalDRO.Compras.daDevOrders();
                DataTable dt = oDal.GetList();
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.enDevOrder oEntity = new EdlDRO.Compras.enDevOrder();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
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

    public class brDocsDevOrders : Brl256.brDocs
    {
        public brDocsDevOrders()
        {
            _oDal = new DalDRO.Compras.daDevOrders();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.cmDevOrder oEntity = new EdlDRO.Compras.cmDevOrder();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DOrdTypeID = Bdl256.fnHelper.ConvertToInt32(dr["DOrdTypeID"]);
                    oEntity.DocCauseID = Bdl256.fnHelper.ConvertToInt32(dr["DocCauseID"]);
                    oEntity.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.WareHID = Bdl256.fnHelper.ConvertToInt32(dr["WareHID"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
                    oEntity.IngDoc = dr["IngDoc"].ToString().Trim();
                    oEntity.IngID = Bdl256.fnHelper.ConvertToInt32(dr["IngID"]);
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
        public void GetDetail(Edl256.FullObservableCollection<EdlDRO.Compras.dgDevOrderDetail> oCollection, int DocID, string UserLog)
        {
            DalDRO.Compras.daDevOrders oDal = new DalDRO.Compras.daDevOrders();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.Compras.dgDevOrderDetail> oEntities = new Edl256.FullObservableCollection<EdlDRO.Compras.dgDevOrderDetail>();
                DataTable dt = oDal.GetDetail(DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.dgDevOrderDetail oEntity = new EdlDRO.Compras.dgDevOrderDetail();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.Item = Bdl256.fnHelper.ConvertToInt32(dr["Item"]);
                    oEntity.PackID = Bdl256.fnHelper.ConvertToInt32(dr["PackID"]);
                    oEntity.LabelPack = dr["LabelPack"].ToString().Trim();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.BarCode = dr["BarCode"].ToString().Trim();
                    oEntity.BatchID = Bdl256.fnHelper.ConvertToInt32(dr["BatchID"]);
                    oEntity.Batch = dr["Batch"].ToString().Trim();
                    oEntity.VtoDate = Bdl256.fnHelper.ConvertToDateTime(dr["VtoDate"]);
                    oEntity.ExpDate = Bdl256.fnHelper.ConvertToYYMM(oEntity.VtoDate);
                    oEntity.WareHID = Bdl256.fnHelper.ConvertToInt32(dr["WareHID"]);
                    oEntity.WareHName = dr["WareHName"].ToString().Trim();
                    oEntity.SerialID = Bdl256.fnHelper.ConvertToInt32(dr["SerialID"]);
                    oEntity.TraceCode = dr["TraceCode"].ToString().Trim();
                    oEntity.LabelCode = dr["LabelCode"].ToString().Trim();
                    oEntity.SerieLength = Bdl256.fnHelper.ConvertToInt32(dr["SerieLength"]);
                    oEntity.UnitItem = Bdl256.fnHelper.ConvertToInt32(dr["UnitItem"]);
                    oEntity.QtyDisp = Bdl256.fnHelper.ConvertToInt32(dr["QtyDev"]);
                    oEntity.QtyDev = Bdl256.fnHelper.ConvertToInt32(dr["QtyDev"]);
                    oEntity.QtyDes = Bdl256.fnHelper.ConvertToInt32(dr["QtyDes"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.Item));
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
            DalDRO.Compras.daDevOrders oDal = new DalDRO.Compras.daDevOrders();
            string RetVal = "";
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetail = XmlPath + "/Detail/dgDevOrderDetail";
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
            DalDRO.Compras.daDevOrders oDal = new DalDRO.Compras.daDevOrders();
            int Flag = -1;
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetail = XmlPath + "/Detail/dgDevOrderDetail";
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
