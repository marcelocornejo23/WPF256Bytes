using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO
{
    public class brDestructions
    {
        #region GetList
        public List<EdlDRO.enDestruction> GetList()
        {
            List<EdlDRO.enDestruction> oEntities = new List<EdlDRO.enDestruction>();
            try
            {
                DalDRO.daDestructions oDal = new DalDRO.daDestructions();
                DataTable dt = oDal.GetList();
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enDestruction oEntity = new EdlDRO.enDestruction();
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

    public class brDocsDestructions : Brl256.brDocs
    {
        public brDocsDestructions()
        {
            _oDal = new DalDRO.daDestructions();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmDestruction oEntity = new EdlDRO.cmDestruction();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.WareHID = Bdl256.fnHelper.ConvertToInt32(dr["WareHID"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
                    oEntity.LogAgentID = Bdl256.fnHelper.ConvertToInt32(dr["LogAgentID"]);
                    oEntity.EventTypeID = Bdl256.fnHelper.ConvertToInt32(dr["EventTypeID"]);

                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.Cai = dr["Cai"].ToString().Trim();
                    oEntity.CaiExp = Bdl256.fnHelper.ConvertToDateTime(dr["CaiExp"]);

                    oEntity.ShipTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ShipTypeID"]);
                    oEntity.SignDispatchNotes = Bdl256.fnHelper.ConvertToBool(dr["SignDispatchNotes"]);
                    oEntity.DeliveryPayment = Bdl256.fnHelper.ConvertToBool(dr["DeliveryPayment"]);
                    oEntity.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                    oEntity.NotDispatch = Bdl256.fnHelper.ConvertToBool(dr["NotDispatch"]);
                    oEntity.ColdType = Bdl256.fnHelper.ConvertToInt32(dr["ColdType"]);
                    oEntity.LargeVolume = Bdl256.fnHelper.ConvertToBool(dr["LargeVolume"]);
                    oEntity.FixCarrier = Bdl256.fnHelper.ConvertToBool(dr["FixCarrier"]);
                    oEntity.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                    oEntity.PackID = Bdl256.fnHelper.ConvertToInt32(dr["PackID"]);
                    oEntity.ShipID = Bdl256.fnHelper.ConvertToInt32(dr["ShipID"]);
                    oEntity.ShipDate = Bdl256.fnHelper.ConvertToDateTime(dr["ShipDate"]);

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
        public void GetDetail(Edl256.FullObservableCollection<EdlDRO.dgDestructionDetail> oCollection, int DocID, string UserLog)
        {
            DalDRO.daDestructions oDal = new DalDRO.daDestructions();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgDestructionDetail> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgDestructionDetail>();
                DataTable dt = oDal.GetDetail(DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgDestructionDetail oEntity = new EdlDRO.dgDestructionDetail();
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
                    oEntity.QtyDisp = Bdl256.fnHelper.ConvertToInt32(dr["Quantity"]);
                    oEntity.Quantity = Bdl256.fnHelper.ConvertToInt32(dr["Quantity"]);
                    oEntity.SNTInf = Bdl256.fnHelper.ConvertToBool(dr["SNTInf"]);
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
            DalDRO.daDestructions oDal = new DalDRO.daDestructions();
            string RetVal = "";
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathDetail = XmlPath + "/Detail/dgDestructionDetail";
                RetVal = oDal.AddData(XmlPath, XmlEntity, XmlPathDetail, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion
    }
}
