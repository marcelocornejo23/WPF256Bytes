using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Ventas
{

    public class brDocsDispatchNotes : Brl256.brDocs
    {
        public brDocsDispatchNotes()
        {
            _oDal = new DalDRO.Ventas.daDispatchNotes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Ventas.cmDispatchNote oEntity = new EdlDRO.Ventas.cmDispatchNote();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                    oEntity.FacTypeID = Bdl256.fnHelper.ConvertToInt32(dr["FacTypeID"]);
                    oEntity.FacItemID = Bdl256.fnHelper.ConvertToInt32(dr["FacItemID"]);
                    oEntity.DocTypeID = Bdl256.fnHelper.ConvertToInt32(dr["DocTypeID"]);
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.Trans = Bdl256.fnHelper.ConvertToInt32(dr["Trans"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.CustInvID = Bdl256.fnHelper.ConvertToInt32(dr["CustInvID"]);
                    oEntity.CustPayID = Bdl256.fnHelper.ConvertToInt32(dr["CustPayID"]);
                    oEntity.SPersonID = Bdl256.fnHelper.ConvertToInt32(dr["SPersonID"]);
                    oEntity.TemplateID = Bdl256.fnHelper.ConvertToInt32(dr["TemplateID"]);
                    oEntity.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
                    oEntity.DaysDue = Bdl256.fnHelper.ConvertToInt32(dr["DaysDue"]);
                    oEntity.PayMethID = Bdl256.fnHelper.ConvertToInt32(dr["PayMethID"]);
                    oEntity.DaysVal = Bdl256.fnHelper.ConvertToInt32(dr["DaysVal"]);
                    oEntity.FixPrice = Bdl256.fnHelper.ConvertToInt32(dr["FixPrice"]);
                    oEntity.DecPrice = Bdl256.fnHelper.ConvertToInt32(dr["DecPrice"]);
                    oEntity.DiscountG = Bdl256.fnHelper.ConvertToDecimal(dr["DiscountG"]);
                    oEntity.FDiscount = Bdl256.fnHelper.ConvertToBool(dr["FDiscount"]);
                    oEntity.PayTypeName = dr["PayTypeName"].ToString().Trim();
                    oEntity.PayMethName = dr["PayMethName"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.Cai = dr["Cai"].ToString().Trim();
                    oEntity.CaiExp = Bdl256.fnHelper.ConvertToDateTime(dr["CaiExp"]);
                    oEntity.StdID = dr["StdID"].ToString().Trim();
                    if (oEntity.StdID.Length == 0) oEntity.StdID = " ";
                    oEntity.StdCauseID = Bdl256.fnHelper.ConvertToInt32(dr["StdCauseID"]);
                    oEntity.StdWFlowID = Bdl256.fnHelper.ConvertToInt32(dr["StdWFlowID"]);
                    oEntity.StdNote = dr["StdNote"].ToString().Trim();
                    oEntity.Detour = dr["Detour"].ToString().Trim();
                    oEntity.DetourID = Bdl256.fnHelper.ConvertToInt32(dr["DetourID"]);
                    oEntity.Complaint = dr["Complaint"].ToString().Trim();
                    oEntity.ComplaintID = Bdl256.fnHelper.ConvertToInt32(dr["ComplaintID"]);
                    oEntity.Ticket = dr["Ticket"].ToString().Trim();
                    oEntity.TicketID = Bdl256.fnHelper.ConvertToInt32(dr["TicketID"]);
                    oEntity.Copies = Bdl256.fnHelper.ConvertToInt32(dr["Copies"]);
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.Address = dr["Address"].ToString().Trim();
                    oEntity.PostalCode = dr["PostalCode"].ToString().Trim();
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.IvaName = dr["IvaName"].ToString().Trim();

                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.EventTypeID = Bdl256.fnHelper.ConvertToInt32(dr["EventTypeID"]);
                    oEntity.PurchaseOrder = dr["PurchaseOrder"].ToString().Trim();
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
                    oEntity.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                    oEntity.CarrierName = dr["CarrierName"].ToString().Trim();
                    oEntity.WorkID = Bdl256.fnHelper.ConvertToInt32(dr["WorkID"]);
                    oEntity.PackID = Bdl256.fnHelper.ConvertToInt32(dr["PackID"]);
                    oEntity.ShipID = Bdl256.fnHelper.ConvertToInt32(dr["ShipID"]);
                    oEntity.ShipDate = Bdl256.fnHelper.ConvertToDateTime(dr["ShipDate"]);

                    oEntity.FacLet = dr["FacLet"].ToString().Trim();
                    oEntity.FacDoc = dr["FacDoc"].ToString().Trim();
                    oEntity.FacPto = Bdl256.fnHelper.ConvertToInt32(dr["FacPto"]);
                    oEntity.FacNum = Bdl256.fnHelper.ConvertToInt32(dr["FacNum"]);
                    oEntity.FacDate = Bdl256.fnHelper.ConvertToDateTime(dr["FacDate"]);
                    oEntity.FacStd = dr["FacStd"].ToString().Trim();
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
        public void GetDetail(Edl256.FullObservableCollection<EdlDRO.Ventas.dgDispatchNoteDetail> oCollection, int DocID, string UserLog)
        {
            DalDRO.Ventas.daDispatchNotes oDal = new DalDRO.Ventas.daDispatchNotes();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.Ventas.dgDispatchNoteDetail> oEntities = new Edl256.FullObservableCollection<EdlDRO.Ventas.dgDispatchNoteDetail>();
                DataTable dt = oDal.GetDetail(DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Ventas.dgDispatchNoteDetail oEntity = new EdlDRO.Ventas.dgDispatchNoteDetail();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.OrdID = Bdl256.fnHelper.ConvertToInt32(dr["OrdID"]);
                    oEntity.DesTyp = dr["DesTyp"].ToString().Trim();
                    oEntity.DesID = Bdl256.fnHelper.ConvertToInt32(dr["DesID"]);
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
                    oEntity.WarehID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
                    oEntity.SerialID = Bdl256.fnHelper.ConvertToInt32(dr["SerialID"]);
                    oEntity.TraceCode = dr["TraceCode"].ToString().Trim();
                    oEntity.LabelCode = dr["LabelCode"].ToString().Trim();
                    oEntity.SerieLength = Bdl256.fnHelper.ConvertToInt32(dr["SerieLength"]);
                    oEntity.UnitItem = Bdl256.fnHelper.ConvertToInt32(dr["UnitItem"]);
                    oEntity.Quantity = Bdl256.fnHelper.ConvertToInt32(dr["Quantity"]);
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.SNTInf = Bdl256.fnHelper.ConvertToBool(dr["SNTInf"]);
                    oEntity.TransNum = Bdl256.fnHelper.ConvertToInt64(dr["TransNum"]);

                    oEntity.UnitPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPrice"]);
                    oEntity.Disc1 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc1"]);
                    oEntity.Disc2 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc2"]);
                    oEntity.DecPrice = Bdl256.fnHelper.ConvertToInt32(dr["DecPrice"]);
                    oEntity.PriceUnit = Bdl256.fnHelper.ConvertToBool(dr["PriceUnit"]);
                    oEntity.UnitPCost = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPCost"]);
                    oEntity.AverageCost = Bdl256.fnHelper.ConvertToDecimal(dr["AverageCost"]);

                    oEntity.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    oEntity.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                    oEntity.CTempName = dr["CTempName"].ToString().Trim();
                    oEntity.CTempNote = dr["CTempNote"].ToString().Trim();
                    oEntity.Troquel = dr["Troquel"].ToString().Trim();
                    oEntity.Certificate = dr["Certificate"].ToString().Trim();
                    oEntity.CTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CTypeID"]);
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();

                    oEntity.NotExpand = oEntity.PackID == 0 ? true : false;
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.Item).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.TraceGS1));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDPacks
        public void GetDPacks(Edl256.FullObservableCollection<EdlDRO.Ventas.dgDispatchNoteDetail> oCollection, int DocID, int PackID, string UserLog)
        {
            DalDRO.Ventas.daDispatchNotes oDal = new DalDRO.Ventas.daDispatchNotes();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.Ventas.dgDispatchNoteDetail> oEntities = new Edl256.FullObservableCollection<EdlDRO.Ventas.dgDispatchNoteDetail>();
                DataTable dt = oDal.GetDPacks(DocID, PackID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Ventas.dgDispatchNoteDetail oEntity = new EdlDRO.Ventas.dgDispatchNoteDetail();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.OrdID = Bdl256.fnHelper.ConvertToInt32(dr["OrdID"]);
                    oEntity.DesTyp = dr["DesTyp"].ToString().Trim();
                    oEntity.DesID = Bdl256.fnHelper.ConvertToInt32(dr["DesID"]);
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
                    oEntity.WarehID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
                    oEntity.SerialID = Bdl256.fnHelper.ConvertToInt32(dr["SerialID"]);
                    oEntity.TraceCode = dr["TraceCode"].ToString().Trim();
                    oEntity.LabelCode = dr["LabelCode"].ToString().Trim();
                    oEntity.SerieLength = Bdl256.fnHelper.ConvertToInt32(dr["SerieLength"]);
                    oEntity.UnitItem = Bdl256.fnHelper.ConvertToInt32(dr["UnitItem"]);
                    oEntity.Quantity = Bdl256.fnHelper.ConvertToInt32(dr["Quantity"]);
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.SNTInf = Bdl256.fnHelper.ConvertToBool(dr["SNTInf"]);
                    oEntity.TransNum = Bdl256.fnHelper.ConvertToInt64(dr["TransNum"]);

                    oEntity.UnitPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPrice"]);
                    oEntity.Disc1 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc1"]);
                    oEntity.Disc2 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc2"]);
                    oEntity.DecPrice = Bdl256.fnHelper.ConvertToInt32(dr["DecPrice"]);
                    oEntity.PriceUnit = Bdl256.fnHelper.ConvertToBool(dr["PriceUnit"]);
                    oEntity.UnitPCost = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPCost"]);
                    oEntity.AverageCost = Bdl256.fnHelper.ConvertToDecimal(dr["AverageCost"]);

                    oEntity.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    oEntity.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                    oEntity.CTempName = dr["CTempName"].ToString().Trim();
                    oEntity.CTempNote = dr["CTempNote"].ToString().Trim();
                    oEntity.Troquel = dr["Troquel"].ToString().Trim();
                    oEntity.Certificate = dr["Certificate"].ToString().Trim();
                    oEntity.CTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CTypeID"]);
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.Item).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.TraceGS1));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}
