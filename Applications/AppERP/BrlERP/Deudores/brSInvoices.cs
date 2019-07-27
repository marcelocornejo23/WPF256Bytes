using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP.Deudores
{
    public class brInvoices
    {
        #region GetList
        public List<EdlERP.Deudores.enInvoice> GetList()
        {
            List<EdlERP.Deudores.enInvoice> oEntities = new List<EdlERP.Deudores.enInvoice>();
            try
            {
                DalERP.Deudores.daInvoices oDal = new DalERP.Deudores.daInvoices();
                DataTable dt = oDal.GetList();
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.enInvoice oEntity = new EdlERP.Deudores.enInvoice();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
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

    public class brDocsInvoices : Brl256.brDocs
    {
        public brDocsInvoices()
        {
            _oDal = new DalERP.Deudores.daInvoices();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.cmInvoice oEntity = new EdlERP.Deudores.cmInvoice();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.Trans = Bdl256.fnHelper.ConvertToInt32(dr["Trans"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.ExpDate = Bdl256.fnHelper.ConvertToDateTime(dr["ExpDate"]);
                    oEntity.FinDate = Bdl256.fnHelper.ConvertToDateTime(dr["FinDate"]);
                    oEntity.DaysExp = Bdl256.fnHelper.ConvertToInt32(dr["DaysExp"]);
                    oEntity.DaysFin = Bdl256.fnHelper.ConvertToInt32(dr["DaysFin"]);
                    oEntity.Concepto = Bdl256.fnHelper.ConvertToInt32(dr["Concepto"]);
                    oEntity.PerSerIni = Bdl256.fnHelper.ConvertToDateTime(dr["PerSerIni"]);
                    oEntity.PerSerEnd = Bdl256.fnHelper.ConvertToDateTime(dr["PerSerEnd"]);
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.CustPayID = Bdl256.fnHelper.ConvertToInt32(dr["CustPayID"]);
                    oEntity.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                    oEntity.FacTypeID = Bdl256.fnHelper.ConvertToInt32(dr["FacTypeID"]);
                    oEntity.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
                    oEntity.DocTypeID = Bdl256.fnHelper.ConvertToInt32(dr["DocTypeID"]);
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
                    oEntity.Discount1 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount1"]);
                    oEntity.Discount2 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount2"]);
                    oEntity.DiscFinc = Bdl256.fnHelper.ConvertToDecimal(dr["DiscFinc"]);
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.NoteHeader = dr["NoteHeader"].ToString().Trim();
                    oEntity.NoteFooter = dr["NoteFooter"].ToString().Trim();
                    oEntity.CbteTipo = Bdl256.fnHelper.ConvertToInt32(dr["CbteTipo"]);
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
                    oEntity.Copies = Bdl256.fnHelper.ConvertToInt32(dr["Copies"]);
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.IvaName = dr["IvaName"].ToString().Trim();
                    oEntity.PayTypeName = dr["PayTypeName"].ToString().Trim();
                    oEntity.Address = dr["Address"].ToString().Trim();
                    oEntity.PostalCode = dr["PostalCode"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.ObsAdicionales1 = dr["ObsAdicionales1"].ToString().Trim();
                    oEntity.ObsAdicionales2 = dr["ObsAdicionales2"].ToString().Trim();
                    oEntity.ObsAdicionales3 = dr["ObsAdicionales3"].ToString().Trim();
                    oEntity.ObsAdicionales4 = dr["ObsAdicionales4"].ToString().Trim();
                    oEntity.ObsAdicionales5 = dr["ObsAdicionales5"].ToString().Trim();
                    oEntity.ObsAdicionales6 = dr["ObsAdicionales6"].ToString().Trim();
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
    }
}
