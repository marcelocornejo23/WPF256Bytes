using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Compras
{

    public class brDocsInvoices : Brl256.brDocs
    {
        public brDocsInvoices()
        {
            _oDal = new DalDRO.Compras.daInvoices();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.cmInvoice oEntity = new EdlDRO.Compras.cmInvoice();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.FCE = Bdl256.fnHelper.ConvertToBoolean(dr["FCE"]);
                    oEntity.Trans = Bdl256.fnHelper.ConvertToInt32(dr["Trans"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DueDate = Bdl256.fnHelper.ConvertToDateTime(dr["DueDate"]);
                    oEntity.FinDate = Bdl256.fnHelper.ConvertToDateTime(dr["FinDate"]);
                    oEntity.RegDate = Bdl256.fnHelper.ConvertToDateTime(dr["RegDate"]);
                    oEntity.RecDate = Bdl256.fnHelper.ConvertToDateTime(dr["RecDate"]);
                    oEntity.DaysDue = Bdl256.fnHelper.ConvertToInt32(dr["DaysDue"]);
                    oEntity.DiscDue = Bdl256.fnHelper.ConvertToDecimal(dr["DiscDue"]);
                    oEntity.DaysFin = Bdl256.fnHelper.ConvertToInt32(dr["DaysFin"]);
                    oEntity.DiscFin = Bdl256.fnHelper.ConvertToDecimal(dr["DiscFin"]);
                    oEntity.GciaTypeID = Bdl256.fnHelper.ConvertToInt32(dr["GciaTypeID"]);
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.SuppPayID = Bdl256.fnHelper.ConvertToInt32(dr["SuppPayID"]);
                    oEntity.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                    oEntity.FacTypeID = Bdl256.fnHelper.ConvertToInt32(dr["FacTypeID"]);
                    oEntity.FacItemID = Bdl256.fnHelper.ConvertToInt32(dr["FacItemID"]);
                    oEntity.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
                    oEntity.PayMethID = Bdl256.fnHelper.ConvertToInt32(dr["PayMethID"]);
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.AmountGrav = Bdl256.fnHelper.ConvertToDecimal(dr["AmountGrav"]);
                    oEntity.AmountNGra = Bdl256.fnHelper.ConvertToDecimal(dr["AmountNGra"]);
                    oEntity.AmountIva = Bdl256.fnHelper.ConvertToDecimal(dr["AmountIva"]);
                    oEntity.IvaTasas = Bdl256.fnHelper.ConvertToInt32(dr["IvaTasas"]);
                    oEntity.AmountPIva = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPIva"]);
                    oEntity.AmountPIBr = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPIBr"]);
                    oEntity.AmountPMun = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPMun"]);
                    oEntity.AmountIInt = Bdl256.fnHelper.ConvertToDecimal(dr["AmountIInt"]);
                    oEntity.AmountOTri = Bdl256.fnHelper.ConvertToDecimal(dr["AmountOTri"]);
                    oEntity.AmountIFac = Bdl256.fnHelper.ConvertToDecimal(dr["AmountIFac"]);
                    oEntity.DiscountG = Bdl256.fnHelper.ConvertToDecimal(dr["DiscountG"]);
                    oEntity.DiscFinc = Bdl256.fnHelper.ConvertToDecimal(dr["DiscFinc"]);
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.Cai = dr["Cai"].ToString().Trim();
                    oEntity.CaiExp = Bdl256.fnHelper.ConvertToDateTime(dr["CaiExp"]);
                    oEntity.StdID = dr["StdID"].ToString().Trim();
                    oEntity.StdCauseID = Bdl256.fnHelper.ConvertToInt32(dr["StdCauseID"]);
                    oEntity.StdWFlowID = Bdl256.fnHelper.ConvertToInt32(dr["StdWFlowID"]);
                    oEntity.StdNote = dr["StdNote"].ToString().Trim();
                    oEntity.Detour = dr["Detour"].ToString().Trim();
                    oEntity.DetourID = Bdl256.fnHelper.ConvertToInt32(dr["DetourID"]);
                    oEntity.Complaint = dr["Complaint"].ToString().Trim();
                    oEntity.ComplaintID = Bdl256.fnHelper.ConvertToInt32(dr["ComplaintID"]);
                    oEntity.Ticket = dr["Ticket"].ToString().Trim();
                    oEntity.TicketID = Bdl256.fnHelper.ConvertToInt32(dr["TicketID"]);
                    oEntity.Closed = Bdl256.fnHelper.ConvertToBool(dr["Closed"]);
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntity.DaysVal = Bdl256.fnHelper.ConvertToInt32(dr["DaysVal"]);
                    oEntity.TemplateID = Bdl256.fnHelper.ConvertToInt32(dr["TemplateID"]);
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.PurchaseOrder = Bdl256.fnHelper.ConvertToInt32(dr["PurchaseOrder"].ToString().Trim());
                    oEntity.AgentID = Bdl256.fnHelper.ConvertToInt32(dr["AgentID"]);
                    oEntity.AgentName = dr["AgentName"].ToString().Trim();
                    oEntity.AgentCityName = dr["AgentCityName"].ToString().Trim();
                    oEntity.AgentProvCode = dr["AgentProvCode"].ToString().Trim();
                    oEntity.AgentAddress = dr["AgentAddress"].ToString().Trim();
                    oEntity.AgentPostalCode = dr["AgentPostalCode"].ToString().Trim();
                    oEntity.AgentCuit = dr["AgentCuit"].ToString().Trim();
                    oEntity.AgentGln = dr["AgentGln"].ToString().Trim();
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
        public void GetDetail(Edl256.FullObservableCollection<EdlDRO.Compras.dgInvoiceDetail> oCollection, int DocID, string UserLog)
        {
            DalDRO.Compras.daInvoices oDal = new DalDRO.Compras.daInvoices();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.Compras.dgInvoiceDetail> oEntities = new Edl256.FullObservableCollection<EdlDRO.Compras.dgInvoiceDetail>();
                DataTable dt = oDal.GetDetail(DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.dgInvoiceDetail oEntity = new EdlDRO.Compras.dgInvoiceDetail();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DisID = Bdl256.fnHelper.ConvertToInt32(dr["DisID"]);
                    oEntity.OrdID = Bdl256.fnHelper.ConvertToInt32(dr["OrdID"]);
                    oEntity.DesTyp = dr["DesTyp"].ToString().Trim();
                    oEntity.DesID = Bdl256.fnHelper.ConvertToInt32(dr["DesID"]);
                    oEntity.Item = Bdl256.fnHelper.ConvertToInt32(dr["Item"]);
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.BatchID = Bdl256.fnHelper.ConvertToInt32(dr["BatchID"]);
                    oEntity.Batch = dr["Batch"].ToString().Trim();
                    oEntity.VtoDate = Bdl256.fnHelper.ConvertToDateTime(dr["VtoDate"]);
                    oEntity.Quantity = Bdl256.fnHelper.ConvertToInt32(dr["Quantity"]);
                    oEntity.Note = dr["Note"].ToString().Trim();

                    oEntity.UnitPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPrice"]);
                    oEntity.Disc1 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc1"]);
                    oEntity.Disc2 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc2"]);
                    oEntity.DecPrice = Bdl256.fnHelper.ConvertToInt32(dr["DecPrice"]);
                    oEntity.PriceUnit = Bdl256.fnHelper.ConvertToBool(dr["PriceUnit"]);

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

                    oEntity.RemPto = Bdl256.fnHelper.ConvertToInt32(dr["DisDocPto"]);
                    oEntity.RemNum = Bdl256.fnHelper.ConvertToInt32(dr["DisDocNum"]);
                    oEntity.RemDate = Bdl256.fnHelper.ConvertToDateTime(dr["DisDocDate"]);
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

        #region GetReceivings
        public int GetReceivings(List<EdlDRO.Compras.cmReceiving> oEntities, int SupplierID, string UserLog)
        {
            List<EdlDRO.Compras.cmReceiving> oCollection = new List<EdlDRO.Compras.cmReceiving>();
            DalDRO.Compras.daInvoices oDal = new DalDRO.Compras.daInvoices();
            try
            {
                DataTable dt = oDal.GetReceivings(SupplierID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.cmReceiving oEntity = new EdlDRO.Compras.cmReceiving();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.RemLet = dr["RemLet"].ToString().Trim();
                    oEntity.RemPto = Bdl256.fnHelper.ConvertToInt32(dr["RemPto"]);
                    oEntity.RemNum = Bdl256.fnHelper.ConvertToInt32(dr["RemNum"]);
                    oEntity.InvLet = dr["InvLet"].ToString().Trim();
                    oEntity.InvPto = Bdl256.fnHelper.ConvertToInt32(dr["InvPto"]);
                    oEntity.InvNum = Bdl256.fnHelper.ConvertToInt32(dr["InvNum"]);
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.SuppPayID = Bdl256.fnHelper.ConvertToInt32(dr["SuppPayID"]);
                    oEntity.AgentID = Bdl256.fnHelper.ConvertToInt32(dr["AgentID"]);
                    oEntity.AgentName = dr["AgentName"].ToString().Trim();
                    oCollection.Add(oEntity);
                }
                oEntities.Clear();
                oEntities.AddRange(oCollection.OrderBy(x => x.DocDate));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntities.Count;
        }
        #endregion

        #region GetOrders
        public int GetOrders(List<EdlDRO.Compras.cmOrder> oEntities, int SupplierID, string UserLog)
        {
            List<EdlDRO.Compras.cmOrder> oCollection = new List<EdlDRO.Compras.cmOrder>();
            DalDRO.Compras.daInvoices oDal = new DalDRO.Compras.daInvoices();
            try
            {
                DataTable dt = oDal.GetReceivings(SupplierID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.cmOrder oEntity = new EdlDRO.Compras.cmOrder();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.SuppPayID = Bdl256.fnHelper.ConvertToInt32(dr["SuppPayID"]);
                    oEntity.TemplateID = Bdl256.fnHelper.ConvertToInt32(dr["TemplateID"]);
                    oEntity.DesTyp = dr["DesTyp"].ToString().Trim();
                    oEntity.DesID = Bdl256.fnHelper.ConvertToInt32(dr["DesID"]);
                    oEntity.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
                    oEntity.DaysDue = Bdl256.fnHelper.ConvertToInt32(dr["DaysDue"]);
                    oEntity.PayMethID = Bdl256.fnHelper.ConvertToInt32(dr["PayMethID"]);
                    oEntity.DaysVal = Bdl256.fnHelper.ConvertToInt32(dr["DaysVal"]);
                    oEntity.DiscountG = Bdl256.fnHelper.ConvertToDecimal(dr["DiscountG"]);
                    oCollection.Add(oEntity);
                }
                oEntities.Clear();
                oEntities.AddRange(oCollection.OrderBy(x => x.DocDate));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntities.Count;
        }
        #endregion
    }
}
