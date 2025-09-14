using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Compras
{
    public class brDocsOrders : Brl256.brDocs
    {
        public brDocsOrders()
        {
            _oDal = new DalDRO.Compras.daOrders();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int MaxRecordsUI)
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
                    oEntity.FacItemID = Bdl256.fnHelper.ConvertToInt32(dr["FacItemID"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.Priority = Bdl256.fnHelper.ConvertToInt32(dr["Priority"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.SuppPayID = Bdl256.fnHelper.ConvertToInt32(dr["SuppPayID"]);
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.IvaName = dr["IvaName"].ToString().Trim();
                    oEntity.Address = dr["Address"].ToString().Trim();
                    oEntity.PostalCode = dr["PostalCode"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
                    oEntity.PayTypeName = dr["PayTypeName"].ToString().Trim();
                    oEntity.DaysDue = Bdl256.fnHelper.ConvertToInt32(dr["DaysDue"]);
                    oEntity.PayMethID = Bdl256.fnHelper.ConvertToInt32(dr["PayMethID"]);
                    oEntity.PayMethName = dr["PayMethName"].ToString().Trim();
                    oEntity.DaysVal = Bdl256.fnHelper.ConvertToInt32(dr["DaysVal"]);
                    oEntity.DaysDel = Bdl256.fnHelper.ConvertToInt32(dr["DaysDel"]);
                    oEntity.DiscountG = Bdl256.fnHelper.ConvertToDecimal(dr["DiscountG"]);
                    oEntity.DecPrice = Bdl256.fnHelper.ConvertToInt32(dr["DecPrice"]);
                    oEntity.TemplateID = Bdl256.fnHelper.ConvertToInt32(dr["TemplateID"]);
                    oEntity.DesTyp = dr["DesTyp"].ToString().Trim();
                    oEntity.DesID = Bdl256.fnHelper.ConvertToInt32(dr["DesID"]);
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.StdID = dr["StdID"].ToString().Trim();
                    if (oEntity.StdID.Length == 0) oEntity.StdID = " ";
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
                    oEntity.UnitPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPrice"]);
                    oEntity.Disc1 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc1"]);
                    oEntity.Disc2 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc2"]);
                    oEntity.DecPrice = Bdl256.fnHelper.ConvertToInt32(dr["DecPrice"]);
                    oEntity.PriceUnit = Bdl256.fnHelper.ConvertToBool(dr["PriceUnit"]);
                    oEntity.QtyRep = Bdl256.fnHelper.ConvertToInt32(dr["QtyRep"]);
                    oEntity.QtySeg = Bdl256.fnHelper.ConvertToInt32(dr["QtySeg"]);
                    oEntity.IngRep = Bdl256.fnHelper.ConvertToInt32(dr["IngRep"]);
                    oEntity.IngSeg = Bdl256.fnHelper.ConvertToInt32(dr["IngSeg"]);
                    oEntity.Canceled = Bdl256.fnHelper.ConvertToBool(dr["Canceled"]);
                    oEntity.Note = dr["Note"].ToString().Trim();

                    oEntity.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugID = Bdl256.fnHelper.ConvertToInt32(dr["DrugID"]);
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    oEntity.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                    oEntity.CTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CTypeID"]);
                    oEntity.SNTInf = Bdl256.fnHelper.ConvertToBool(dr["SNTInf"]);
                    oEntity.Troquel = dr["Troquel"].ToString().Trim();
                    oEntity.Certificate = dr["Certificate"].ToString().Trim();

                    oEntity.BarCode = dr["BarCode"].ToString().Trim();
                    oEntity.Gtin = dr["Gtin"].ToString().Trim();
                    oEntity.CTempName = dr["CTempName"].ToString().Trim();
                    oEntity.CTempNote = dr["CTempNote"].ToString().Trim();
                    oEntity.Serialized = Bdl256.fnHelper.ConvertToBool(dr["Serialized"]);
                    oEntity.Labelled = Bdl256.fnHelper.ConvertToBool(dr["Labelled"]);
                    oEntity.ExpMinMonth = Bdl256.fnHelper.ConvertToInt32(dr["ExpMinMonth"]);
                    oEntity.AverageCost = Bdl256.fnHelper.ConvertToDecimal(dr["AverageCost"]);
                    oEntity.HTypeName = dr["HTypeName"].ToString().Trim();
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.Power = dr["Power"].ToString().Trim();
                    oEntity.DosageID = Bdl256.fnHelper.ConvertToInt32(dr["DosageID"]);
                    oEntity.DosageName = dr["DosageName"].ToString().Trim();
                    oEntity.DosageComp = dr["DosageComp"].ToString().Trim();
                    oEntity.DosageUnit = dr["DosageUnit"].ToString().Trim();
                    oEntity.MUnitID = Bdl256.fnHelper.ConvertToInt32(dr["MUnitID"]);
                    oEntity.MUnitName = dr["MUnitName"].ToString().Trim();
                    oEntity.CTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CTypeID"]);
                    oEntity.CTypeName = dr["CTypeName"].ToString().Trim();
                    oEntity.STypeID = Bdl256.fnHelper.ConvertToInt32(dr["STypeID"]);
                    oEntity.STypeName = dr["STypeName"].ToString().Trim();
                    oEntity.UTypeID = Bdl256.fnHelper.ConvertToInt32(dr["UTypeID"]);
                    oEntity.UTypeName = dr["UTypeName"].ToString().Trim();
                    oEntity.TempLack = Bdl256.fnHelper.ConvertToBool(dr["TempLack"]);
                    oEntity.Fragile = Bdl256.fnHelper.ConvertToBool(dr["Fragile"]);
                    oEntity.PDrugID = Bdl256.fnHelper.ConvertToInt32(dr["PDrugID"]);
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
