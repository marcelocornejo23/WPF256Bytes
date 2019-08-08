using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP.Acreedores
{
    public class brInvDes
    {
        #region GetList
        public List<EdlERP.Acreedores.enInvoice> GetList()
        {
            List<EdlERP.Acreedores.enInvoice> oEntities = new List<EdlERP.Acreedores.enInvoice>();
            try
            {
                DalERP.Acreedores.daInvDes oDal = new DalERP.Acreedores.daInvDes();
                DataTable dt = oDal.GetList();
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Acreedores.enInvoice oEntity = new EdlERP.Acreedores.enInvoice();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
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

    public class brDocsInvDes : Brl256.brDocs
    {
        public brDocsInvDes()
        {
            _oDal = new DalERP.Acreedores.daInvDes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Acreedores.cmInvoice oEntity = new EdlERP.Acreedores.cmInvoice();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.Trans = Bdl256.fnHelper.ConvertToInt32(dr["Trans"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.ExpDate = Bdl256.fnHelper.ConvertToDateTime(dr["ExpDate"]);
                    oEntity.RegDate = Bdl256.fnHelper.ConvertToDateTime(dr["RegDate"]);
                    oEntity.RecDate = Bdl256.fnHelper.ConvertToDateTime(dr["RecDate"]);
                    oEntity.FinDate = Bdl256.fnHelper.ConvertToDateTime(dr["FinDate"]);
                    oEntity.DaysExp = Bdl256.fnHelper.ConvertToInt32(dr["DaysExp"]);
                    oEntity.DaysFin = Bdl256.fnHelper.ConvertToInt32(dr["DaysFin"]);
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.SuppPayID = Bdl256.fnHelper.ConvertToInt32(dr["SuppPayID"]);
                    oEntity.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                    oEntity.FacTypeID = Bdl256.fnHelper.ConvertToInt32(dr["FacTypeID"]);
                    oEntity.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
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
                    oEntity.AmountDiscf = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDiscf"]);
                    oEntity.DocDiscf = dr["DocDiscf"].ToString().Trim();
                    oEntity.DocIDDiscf = Bdl256.fnHelper.ConvertToInt32(dr["DocIDDiscf"]);
                    oEntity.PurchaseOrder = Bdl256.fnHelper.ConvertToInt32(dr["PurchaseOrder"]);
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
        public void GetDetail(Edl256.FullObservableCollection<EdlERP.Acreedores.dgInvDesDetail> oCollection, int DocID, string UserLog)
        {
            DalERP.Acreedores.daInvDes oDal = new DalERP.Acreedores.daInvDes();
            try
            {
                Edl256.FullObservableCollection<EdlERP.Acreedores.dgInvDesDetail> oEntities = new Edl256.FullObservableCollection<EdlERP.Acreedores.dgInvDesDetail>();
                DataTable dt = oDal.GetDetail(DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Acreedores.dgInvDesDetail oEntity = new EdlERP.Acreedores.dgInvDesDetail();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.Item = Bdl256.fnHelper.ConvertToInt32(dr["Item"]);
                    oEntity.Description = dr["Description"].ToString().Trim();
                    oEntity.IvaTasaID = Bdl256.fnHelper.ConvertToInt32(dr["IvaTasaID"]);
                    oEntity.IvaTasa = Bdl256.fnHelper.ConvertToDecimal(dr["IvaTasa"]);
                    oEntity.IvaTasaName = dr["IvaTasaName"].ToString().Trim();
                    oEntity.Price = Bdl256.fnHelper.ConvertToDecimal(dr["Price"]);
                    oEntity.Quantity = Bdl256.fnHelper.ConvertToInt32(dr["Quantity"]);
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
            DalERP.Acreedores.daInvDes oDal = new DalERP.Acreedores.daInvDes();
            string RetVal = "";
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathEntry = XmlPath + "/EntriesDetail/enEntriesDetail";
                string XmlPathTaxes = XmlPath + "/TaxBook/enTaxBook";
                string XmlPathDetail = XmlPath + "/Detail/dgInvDesDetail";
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
            DalERP.Acreedores.daInvDes oDal = new DalERP.Acreedores.daInvDes();
            int Flag = -1;
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathEntry = XmlPath + "/EntriesDetail/enEntriesDetail";
                string XmlPathTaxes = XmlPath + "/TaxBook/enTaxBook";
                string XmlPathDetail = XmlPath + "/Detail/dgInvDesDetail";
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
