using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Ventas
{
    public class brDocsInvProds : brDocsInvoices
    {
        public brDocsInvProds()
        {
            _oDal = new DalDRO.Ventas.daInvProds();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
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
                    oEntity.CbteTipo = Bdl256.fnHelper.ConvertToInt32(dr["CbteTipo"]);
                    oEntity.FCE = Bdl256.fnHelper.ConvertToBoolean(dr["FCE"]);
                    oEntity.Trans = Bdl256.fnHelper.ConvertToInt32(dr["Trans"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DueDate = Bdl256.fnHelper.ConvertToDateTime(dr["DueDate"]);
                    oEntity.FinDate = Bdl256.fnHelper.ConvertToDateTime(dr["FinDate"]);
                    oEntity.DaysDue = Bdl256.fnHelper.ConvertToInt32(dr["DaysDue"]);
                    oEntity.Concepto = Bdl256.fnHelper.ConvertToInt32(dr["Concepto"]);
                    oEntity.PerSerIni = Bdl256.fnHelper.ConvertToDateTime(dr["PerSerIni"]);
                    oEntity.PerSerEnd = Bdl256.fnHelper.ConvertToDateTime(dr["PerSerEnd"]);
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.CustPayID = Bdl256.fnHelper.ConvertToInt32(dr["CustPayID"]);
                    oEntity.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                    oEntity.FacTypeID = Bdl256.fnHelper.ConvertToInt32(dr["FacTypeID"]);
                    oEntity.FacItemID = Bdl256.fnHelper.ConvertToInt32(dr["FacItemID"]);
                    oEntity.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
                    oEntity.PayMethID = Bdl256.fnHelper.ConvertToInt32(dr["PayMethID"]);
                    oEntity.DocTypeID = Bdl256.fnHelper.ConvertToInt32(dr["DocTypeID"]);
                    oEntity.SPersonID = Bdl256.fnHelper.ConvertToInt32(dr["SPersonID"]);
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
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.NoteHeader = dr["NoteHeader"].ToString().Trim();
                    oEntity.NoteFooter = dr["NoteFooter"].ToString().Trim();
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
                    oEntity.Gln = dr["Gln"].ToString().Trim();
                    oEntity.IvaName = dr["IvaName"].ToString().Trim();
                    oEntity.PayTypeName = dr["PayTypeName"].ToString().Trim();
                    oEntity.PayMethName = dr["PayMethName"].ToString().Trim();
                    oEntity.DaysVal = Bdl256.fnHelper.ConvertToInt32(dr["DaysVal"]);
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

        #region GetDetail
        public void GetDetail(Edl256.FullObservableCollection<EdlDRO.Deudores.dgInvDesProd> oCollection, int DocID, string UserLog)
        {
            DalDRO.Ventas.daInvProds oDal = new DalDRO.Ventas.daInvProds();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.Deudores.dgInvDesProd> oEntities = new Edl256.FullObservableCollection<EdlDRO.Deudores.dgInvDesProd>();
                DataTable dt = oDal.GetDetail(DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Deudores.dgInvDesProd oEntity = new EdlDRO.Deudores.dgInvDesProd();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DisID = Bdl256.fnHelper.ConvertToInt32(dr["DisID"]);
                    oEntity.Item = Bdl256.fnHelper.ConvertToInt32(dr["Item"]);
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProdDesc = dr["ProdDesc"].ToString().Trim();
                    oEntity.ProdDesc = dr["ProdDesc"].ToString().Trim();
                    oEntity.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugID = Bdl256.fnHelper.ConvertToInt32(dr["DrugID"]);
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.Batch = dr["Batch"].ToString().Trim();
                    oEntity.ExpDate = dr["ExpDate"].ToString().Trim();
                    oEntity.Obs = dr["Obs"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.IvaTasaID = Bdl256.fnHelper.ConvertToInt32(dr["IvaTasaID"]);
                    oEntity.IvaTasa = Bdl256.fnHelper.ConvertToDecimal(dr["IvaTasa"]);
                    oEntity.IvaTasaName = dr["IvaTasaName"].ToString().Trim();
                    oEntity.UnitPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPrice"]);
                    oEntity.Disc1 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc1"]);
                    oEntity.Disc2 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc2"]);
                    oEntity.DecPrice = Bdl256.fnHelper.ConvertToInt32(dr["DecPrice"]);
                    oEntity.Quantity = Bdl256.fnHelper.ConvertToInt32(dr["Quantity"]);
                    oEntity.DiscFinc = Bdl256.fnHelper.ConvertToBool(dr["DiscFinc"]);
                    oEntity.AverageCost = Bdl256.fnHelper.ConvertToDecimal(dr["AverageCost"]);
                    oEntity.RemDate = Bdl256.fnHelper.ConvertToDateTime(dr["RemDate"]);
                    oEntity.RemPto = Bdl256.fnHelper.ConvertToInt32(dr["RemPto"]);
                    oEntity.RemNum = Bdl256.fnHelper.ConvertToInt32(dr["RemNum"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.RemDate).ThenBy(x=>x.RemNum).ThenBy(x=>x.Item));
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
            DalDRO.Ventas.daInvProds oDal = new DalDRO.Ventas.daInvProds();
            string RetVal = "";
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathEntry = XmlPath + "/EntriesDetail/enEntriesDetail";
                string XmlPathTaxes = XmlPath + "/TaxBook/enTaxBook";
                string XmlPathDetail = XmlPath + "/Detail/dgInvDesProds";
                RetVal = oDal.AddData(XmlPath, XmlEntity,
                    XmlPathEntry, XmlPathTaxes, XmlPathDetail, UserLog);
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
            DalDRO.Ventas.daInvProds oDal = new DalDRO.Ventas.daInvProds();
            int Flag = -1;
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathEntry = XmlPath + "/EntriesDetail/enEntriesDetail";
                string XmlPathTaxes = XmlPath + "/TaxBook/enTaxBook";
                string XmlPathDetail = XmlPath + "/Detail/dgInvDesProds";
                Flag = oDal.UpdData(XmlPath, XmlEntity,
                    XmlPathEntry, XmlPathTaxes, XmlPathDetail, UserLog);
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
