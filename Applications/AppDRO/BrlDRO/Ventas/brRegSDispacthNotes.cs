using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlDRO
{
    public class brRegSDispacthNotes
    {
        #region GetDispatchNotes
        public void GetDispatchNotes(EdlDRO.Ventas.cmRegDispatchNote objReg, string UserLog)
        {
            DalDRO.daRegSDispatchNotes oDal = new DalDRO.daRegSDispatchNotes();
            try
            {
                DataTable dt = oDal.GetDispatchNotesPen(Bdl256.fnHelper.DateToYYYYMMDD(objReg.DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(objReg.DateEnd), objReg.InvTypeID, objReg.CustomerID, UserLog);
                dt = Bdl256.bdHelper.SortDataTable(dt, "DocNum ASC, DocID ASC");
                int FlagDocID = 0;
                EdlDRO.Ventas.dgDispatchNote oDispatchNote = new EdlDRO.Ventas.dgDispatchNote();
                foreach (DataRow dr in dt.Rows)
                {
                    if (FlagDocID != Bdl256.fnHelper.ConvertToInt32(dr["DocID"]))
                    {
                        if (oDispatchNote.CustomerName != null)
                        {
                            objReg.DispatchNotes.Add(oDispatchNote);
                        }
                        FlagDocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                        oDispatchNote = new EdlDRO.Ventas.dgDispatchNote();
                        oDispatchNote.RemID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                        oDispatchNote.RemPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                        oDispatchNote.RemNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                        oDispatchNote.RemDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                        oDispatchNote.RemNote = dr["NoteHeader"].ToString().Trim();
                        oDispatchNote.DocTypeID = Bdl256.fnHelper.ConvertToInt32(dr["DocTypeID"]);
                        oDispatchNote.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                        oDispatchNote.InvTypeName = dr["InvTypeName"].ToString().Trim();
                        oDispatchNote.FacTypeID = Bdl256.fnHelper.ConvertToInt32(dr["FacTypeID"]);
                        oDispatchNote.FacTypeName = dr["FacTypeName"].ToString().Trim();
                        oDispatchNote.FacItemID = Bdl256.fnHelper.ConvertToInt32(dr["FacItemID"]);
                        oDispatchNote.FacItemName = dr["FacItemName"].ToString().Trim();
                        oDispatchNote.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                        oDispatchNote.WorkID = Bdl256.fnHelper.ConvertToInt32(dr["WorkID"]);
                        oDispatchNote.InvCopies = Bdl256.fnHelper.ConvertToInt32(dr["InvCopies"]);
                        oDispatchNote.InvCopDif = Bdl256.fnHelper.ConvertToInt32(dr["InvCopDif"]);
                        oDispatchNote.TemplateID = Bdl256.fnHelper.ConvertToInt32(dr["TemplateID"]);
                        oDispatchNote.ConceptoID = Bdl256.fnHelper.ConvertToInt32(dr["ConceptoID"]);
                        oDispatchNote.AccDeuID = dr["AccDeuID"].ToString().Trim();
                        oDispatchNote.AccAcrID = dr["AccAcrID"].ToString().Trim();
                        oDispatchNote.PurchaseOrder = dr["PurchaseOrder"].ToString().Trim();
                        oDispatchNote.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                        oDispatchNote.CustInvID = Bdl256.fnHelper.ConvertToInt32(dr["CustInvID"]);
                        oDispatchNote.CustPayID = Bdl256.fnHelper.ConvertToInt32(dr["CustPayID"]);
                        oDispatchNote.CustomerName = dr["CustomerName"].ToString().Trim();
                        oDispatchNote.InvCustomerName = dr["InvCustomerName"].ToString().Trim();
                        oDispatchNote.InvCityName = dr["InvCityName"].ToString().Trim();
                        oDispatchNote.InvPostalCode = dr["InvPostalCode"].ToString().Trim();
                        oDispatchNote.InvProvCode = dr["InvProvCode"].ToString().Trim();
                        oDispatchNote.InvProvinceName = dr["InvProvinceName"].ToString().Trim();
                        oDispatchNote.InvAddress = dr["InvAddress"].ToString().Trim();
                        oDispatchNote.InvCuit = dr["InvCuit"].ToString().Trim();
                        oDispatchNote.InvIvaID = Bdl256.fnHelper.ConvertToInt32(dr["InvIvaID"]);
                        oDispatchNote.InvIvaName = dr["InvIvaName"].ToString().Trim();
                        oDispatchNote.FCE = Bdl256.fnHelper.ConvertToBool(dr["FCE"]);
                        oDispatchNote.AgentID = Bdl256.fnHelper.ConvertToInt32(dr["AgentID"]);
                        oDispatchNote.AgentName = dr["AgentName"].ToString().Trim();
                        oDispatchNote.AgentCityName = dr["AgentCityName"].ToString().Trim();
                        oDispatchNote.AgentProvCode = dr["AgentProvCode"].ToString().Trim();
                        oDispatchNote.AgentAddress = dr["AgentAddress"].ToString().Trim();
                        oDispatchNote.AgentAddressNote = dr["AgentAddressNote"].ToString().Trim();
                        oDispatchNote.AgentPostalCode = dr["AgentPostalCode"].ToString().Trim();
                        oDispatchNote.AgentCuit = dr["AgentCuit"].ToString().Trim();
                        oDispatchNote.AgentGln = dr["AgentGln"].ToString().Trim();
                        oDispatchNote.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
                        oDispatchNote.PayTypeName = dr["PayTypeName"].ToString().Trim();
                        oDispatchNote.DaysDue = Bdl256.fnHelper.ConvertToInt32(dr["DaysDue"]);
                        oDispatchNote.PayMethID = Bdl256.fnHelper.ConvertToInt32(dr["PayMethID"]);
                        oDispatchNote.PayMethName = dr["PayMethName"].ToString().Trim();
                        oDispatchNote.DaysVal = Bdl256.fnHelper.ConvertToInt32(dr["DaysVal"]);
                        oDispatchNote.SPersonID = Bdl256.fnHelper.ConvertToInt32(dr["SPersonID"]);
                        oDispatchNote.PerSale = Bdl256.fnHelper.ConvertToDecimal(dr["PerSale"]);
                        oDispatchNote.PerPaid = Bdl256.fnHelper.ConvertToDecimal(dr["PerPaid"]);
                        oDispatchNote.FinPrice = Bdl256.fnHelper.ConvertToBool(dr["FinPrice"]);
                        oDispatchNote.DiscountG = Bdl256.fnHelper.ConvertToDecimal(dr["DiscountG"]);
                        oDispatchNote.FDiscount = Bdl256.fnHelper.ConvertToBool(dr["FDiscount"]);
                        oDispatchNote.ObsAdicionales1 = dr["ObsAdicionales1"].ToString().Trim();
                        oDispatchNote.ObsAdicionales2 = dr["ObsAdicionales2"].ToString().Trim();
                        oDispatchNote.ObsAdicionales3 = dr["ObsAdicionales3"].ToString().Trim();
                        oDispatchNote.ObsAdicionales4 = dr["ObsAdicionales4"].ToString().Trim();
                        oDispatchNote.ObsAdicionales5 = dr["ObsAdicionales5"].ToString().Trim();
                        oDispatchNote.ObsAdicionales6 = dr["ObsAdicionales6"].ToString().Trim();
                    }
                    EdlDRO.Ventas.cmDispatchNoteDetail oDispatchNoteDetail = new EdlDRO.Ventas.cmDispatchNoteDetail();
                    oDispatchNoteDetail.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oDispatchNoteDetail.DesTyp = dr["DesTyp"].ToString().Trim();
                    oDispatchNoteDetail.DesID = Bdl256.fnHelper.ConvertToInt32(dr["DesID"]);
                    oDispatchNoteDetail.OrdID = Bdl256.fnHelper.ConvertToInt32(dr["OrdID"]);
                    oDispatchNoteDetail.WarehID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
                    oDispatchNoteDetail.RemPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oDispatchNoteDetail.RemNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oDispatchNoteDetail.RemDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);

                    oDispatchNoteDetail.Item = Bdl256.fnHelper.ConvertToInt32(dr["Item"]);
                    oDispatchNoteDetail.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oDispatchNoteDetail.ProductName = dr["ProductName"].ToString().Trim();
                    oDispatchNoteDetail.Detail = dr["Detail"].ToString().Trim();
                    oDispatchNoteDetail.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                    oDispatchNoteDetail.CTempName = dr["CTempName"].ToString().Trim();
                    oDispatchNoteDetail.CTempNote = dr["CTempNote"].ToString().Trim();
                    oDispatchNoteDetail.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    oDispatchNoteDetail.CTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CTypeID"]);
                    oDispatchNoteDetail.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oDispatchNoteDetail.Certificate = dr["Certificate"].ToString().Trim();
                    oDispatchNoteDetail.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oDispatchNoteDetail.DrugName = dr["DrugName"].ToString().Trim();
                    oDispatchNoteDetail.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oDispatchNoteDetail.Power = dr["Power"].ToString().Trim();
                    oDispatchNoteDetail.MUnitName = dr["MUnitName"].ToString().Trim();
                    oDispatchNoteDetail.DosageName = dr["DosageName"].ToString().Trim();
                    oDispatchNoteDetail.DosageUnit = dr["DosageUnit"].ToString().Trim();
                    oDispatchNoteDetail.ItemNote = dr["ItemNote"].ToString().Trim();

                    oDispatchNoteDetail.BatchID = Bdl256.fnHelper.ConvertToInt32(dr["BatchID"]);
                    oDispatchNoteDetail.Batch = dr["Batch"].ToString().Trim();
                    oDispatchNoteDetail.VtoDate = Bdl256.fnHelper.ConvertToDateTime(dr["VtoDate"]);
                    oDispatchNoteDetail.Troquel = dr["Troquel"].ToString().Trim();
                    oDispatchNoteDetail.BarCode = dr["BarCode"].ToString().Trim();

                    oDispatchNoteDetail.SerialID = Bdl256.fnHelper.ConvertToInt32(dr["SerialID"]);
                    oDispatchNoteDetail.TraceCode = dr["TraceCode"].ToString().Trim();
                    oDispatchNoteDetail.LabelCode = dr["LabelCode"].ToString().Trim();
                    oDispatchNoteDetail.SerieLength = Bdl256.fnHelper.ConvertToInt32(dr["SerieLength"]);
                    oDispatchNoteDetail.UnitItem = Bdl256.fnHelper.ConvertToInt32(dr["UnitItem"]);
                    oDispatchNoteDetail.SNTInf = Bdl256.fnHelper.ConvertToBool(dr["SntInf"]);

                    oDispatchNoteDetail.PackID = Bdl256.fnHelper.ConvertToInt32(dr["PackID"]);
                    oDispatchNoteDetail.LabelPack = dr["LabelCode"].ToString().Trim();

                    oDispatchNoteDetail.Quantity = Bdl256.fnHelper.ConvertToInt32(dr["Quantity"]);
                    oDispatchNoteDetail.UnitPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPrice"]);
                    oDispatchNoteDetail.Disc1 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc1"]);
                    oDispatchNoteDetail.Disc2 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc2"]);
                    oDispatchNoteDetail.DecPrice = Bdl256.fnHelper.ConvertToInt32(dr["DecPrice"]);
                    oDispatchNoteDetail.UnitPCost = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPCost"]);
                    oDispatchNoteDetail.AverageCost = Bdl256.fnHelper.ConvertToDecimal(dr["AverageCost"]);
                    objReg.DispatchNotesDetail.Add(oDispatchNoteDetail);
                }
                if (oDispatchNote.CustomerName != null)
                {
                    objReg.DispatchNotes.Add(oDispatchNote);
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
