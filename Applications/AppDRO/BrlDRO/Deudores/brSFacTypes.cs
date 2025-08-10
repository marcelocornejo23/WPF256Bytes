using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO.Deudores
{
    public class brFacTypesEnt
    {
        #region GetList
        public List<EdlDRO.Deudores.cmFacTypesEnt> GetList(int EntityID, string UserLog)
        {
            List<EdlDRO.Deudores.cmFacTypesEnt> oEntities = new List<EdlDRO.Deudores.cmFacTypesEnt>();
            try
            {
                DalDRO.Deudores.daFacTypesEnt oDal = new DalDRO.Deudores.daFacTypesEnt();
                DataTable dt = oDal.GetList(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Deudores.cmFacTypesEnt oEntity = new EdlDRO.Deudores.cmFacTypesEnt();
                    oEntity.FacTypeID = Convert.ToInt32(dr["FacTypeID"].ToString());
                    oEntity.FacItemID = Convert.ToInt32(dr["FacItemID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.IsDefault = Bdl256.fnHelper.ConvertToBool(dr["IsDefault"]);
                    oEntity.InvTypeID = Convert.ToInt32(dr["InvTypeID"].ToString());
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oEntity.OrdNum = Convert.ToInt32(dr["OrdNum"].ToString());

                    #region Drogueria
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.CustInvID = Bdl256.fnHelper.ConvertToInt32(dr["CustInvID"]);
                    oEntity.CustPayID = Bdl256.fnHelper.ConvertToInt32(dr["CustPayID"]);
                    oEntity.TemplateID = Bdl256.fnHelper.ConvertToInt32(dr["TemplateID"]);
                    oEntity.DecPrice = Bdl256.fnHelper.ConvertToInt32(dr["DecPrice"]);
                    oEntity.PriceUnit = Bdl256.fnHelper.ConvertToBool(dr["PriceUnit"]);
                    oEntity.FixPrice = Bdl256.fnHelper.ConvertToInt32(dr["FixPrice"]);
                    oEntity.PurTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PurTypeID"]);
                    #endregion

                    #region FacCommercial
                    oEntity.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
                    oEntity.PayTypeName = dr["PayTypeName"].ToString().Trim();
                    oEntity.PayMethID = Bdl256.fnHelper.ConvertToInt32(dr["PayMethID"]);
                    oEntity.PayMethName = dr["PayMethName"].ToString().Trim();
                    oEntity.DaysVal = Bdl256.fnHelper.ConvertToInt32(dr["DaysVal"]);
                    oEntity.DaysDue = Bdl256.fnHelper.ConvertToInt32(dr["DaysDue"]);
                    oEntity.DiscDue = Bdl256.fnHelper.ConvertToDecimal(dr["DiscDue"]);
                    oEntity.DaysFin = Bdl256.fnHelper.ConvertToInt32(dr["DaysFin"]);
                    oEntity.DiscFin = Bdl256.fnHelper.ConvertToDecimal(dr["DiscFin"]);
                    oEntity.FDiscount = Bdl256.fnHelper.ConvertToBool(dr["FDiscount"]);
                    oEntity.Discount1 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount1"]);
                    oEntity.Discount2 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount2"]);
                    oEntity.DiscountG = Bdl256.fnHelper.ConvertToDecimal(dr["DiscountG"]);
                    #endregion

                    #region DroCommercial
                    oEntity.Discount3 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount3"]);
                    oEntity.Discount4 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount4"]);
                    oEntity.PListID = Bdl256.fnHelper.ConvertToInt32(dr["PListID"]);
                    oEntity.PerUtiMin= Bdl256.fnHelper.ConvertToDecimal(dr["PerUtiMin"]);
                    oEntity.PerUtiSug = Bdl256.fnHelper.ConvertToDecimal(dr["PerUtiSug"]);
                    #endregion

                    #region FacAccounting
                    oEntity.ConceptoID = Convert.ToInt32(dr["ConceptoID"].ToString());
                    oEntity.AccDeuID = dr["AccDeuID"].ToString().Trim();
                    oEntity.AccDeuName = dr["AccDeuName"].ToString().Trim();
                    oEntity.AccAcrID = dr["AccAcrID"].ToString().Trim();
                    oEntity.AccAcrName = dr["AccAcrName"].ToString().Trim();
                    #endregion

                    #region FacDocuments
                    oEntity.DocTypeID = Bdl256.fnHelper.ConvertToInt32(dr["DocTypeID"]);
                    oEntity.InvCopies = Bdl256.fnHelper.ConvertToInt32(dr["InvCopies"]);
                    oEntity.InvCopDif = Bdl256.fnHelper.ConvertToInt32(dr["InvCopDif"]);
                    oEntity.NoteDoc = dr["NoteDoc"].ToString().Trim();
                    #endregion

                    #region DroDocuments
                    oEntity.RemCopies = Bdl256.fnHelper.ConvertToInt32(dr["RemCopies"]);
                    oEntity.RemCopDif = Bdl256.fnHelper.ConvertToInt32(dr["RemCopDif"]);
                    oEntity.FinPrice = Bdl256.fnHelper.ConvertToBool(dr["FinPrice"]);
                    oEntity.DocFormID = Bdl256.fnHelper.ConvertToInt32(dr["DocFormID"]);
                    #endregion

                    #region FacCommission
                    oEntity.SPersonID = Bdl256.fnHelper.ConvertToInt32(dr["SPersonID"]);
                    oEntity.PerSale = Bdl256.fnHelper.ConvertToDecimal(dr["PerSale"]);
                    oEntity.PerPaid = Bdl256.fnHelper.ConvertToDecimal(dr["PerPaid"]);
                    #endregion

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

    public class brFacTypesMod
    {
        #region GetList
        public List<EdlDRO.Deudores.enFacTypeMod> GetList(string UserLog)
        {
            List<EdlDRO.Deudores.enFacTypeMod> oEntities = new List<EdlDRO.Deudores.enFacTypeMod>();
            try
            {
                DalDRO.Deudores.daFacTypesMod oDal = new DalDRO.Deudores.daFacTypesMod();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Deudores.enFacTypeMod oEntity = new EdlDRO.Deudores.enFacTypeMod();
                    oEntity.FacTypeID = Convert.ToInt32(dr["FacTypeID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.InvTypeID = Convert.ToInt32(dr["InvTypeID"].ToString());

                    #region Drogueria
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.CustInvID = Bdl256.fnHelper.ConvertToInt32(dr["CustInvID"]);
                    oEntity.CustPayID = Bdl256.fnHelper.ConvertToInt32(dr["CustPayID"]);
                    oEntity.TemplateID = Bdl256.fnHelper.ConvertToInt32(dr["TemplateID"]);
                    oEntity.DecPrice = Bdl256.fnHelper.ConvertToInt32(dr["DecPrice"]);
                    oEntity.PriceUnit = Bdl256.fnHelper.ConvertToBool(dr["PriceUnit"]);
                    oEntity.FixPrice = Bdl256.fnHelper.ConvertToInt32(dr["FixPrice"]);
                    oEntity.PurTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PurTypeID"]);
                    #endregion

                    #region FacCommercial
                    oEntity.FacComID = Bdl256.fnHelper.ConvertToInt32(dr["FacComID"]);
                    oEntity.FacComRO = Bdl256.fnHelper.ConvertToBool(dr["FacComRO"]);
                    oEntity.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
                    oEntity.PayMethID = Bdl256.fnHelper.ConvertToInt32(dr["PayMethID"]);
                    oEntity.DaysVal = Bdl256.fnHelper.ConvertToInt32(dr["DaysVal"]);
                    oEntity.DaysDue = Bdl256.fnHelper.ConvertToInt32(dr["DaysDue"]);
                    oEntity.DiscDue = Bdl256.fnHelper.ConvertToDecimal(dr["DiscDue"]);
                    oEntity.DaysFin = Bdl256.fnHelper.ConvertToInt32(dr["DaysFin"]);
                    oEntity.DiscFin = Bdl256.fnHelper.ConvertToDecimal(dr["DiscFin"]);
                    oEntity.FDiscount = Bdl256.fnHelper.ConvertToBool(dr["FDiscount"]);
                    oEntity.Discount1 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount1"]);
                    oEntity.Discount2 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount2"]);
                    oEntity.DiscountG = Bdl256.fnHelper.ConvertToDecimal(dr["DiscountG"]);
                    #endregion

                    #region DroCommercial
                    oEntity.Discount3 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount3"]);
                    oEntity.Discount4 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount4"]);
                    oEntity.PListID = Bdl256.fnHelper.ConvertToInt32(dr["PListID"]);
                    #endregion

                    #region FacAccounting
                    oEntity.FacAccID = Bdl256.fnHelper.ConvertToInt32(dr["FacAccID"]);
                    oEntity.FacAccRO = Bdl256.fnHelper.ConvertToBool(dr["FacAccRO"]);
                    oEntity.ConceptoID = Convert.ToInt32(dr["ConceptoID"].ToString());
                    oEntity.AccDeuID = dr["AccDeuID"].ToString().Trim();
                    oEntity.AccDeuName = dr["AccDeuName"].ToString().Trim();
                    oEntity.AccAcrID = dr["AccAcrID"].ToString().Trim();
                    oEntity.AccAcrName = dr["AccAcrName"].ToString().Trim();
                    #endregion

                    #region FacDocuments
                    oEntity.FacDocID = Bdl256.fnHelper.ConvertToInt32(dr["FacDocID"]);
                    oEntity.FacDocRO = Bdl256.fnHelper.ConvertToBool(dr["FacDocRO"]);
                    oEntity.DocTypeID = Bdl256.fnHelper.ConvertToInt32(dr["DocTypeID"]);
                    oEntity.InvCopies = Bdl256.fnHelper.ConvertToInt32(dr["InvCopies"]);
                    oEntity.InvCopDif = Bdl256.fnHelper.ConvertToInt32(dr["InvCopDif"]);
                    oEntity.NoteDoc = dr["NoteDoc"].ToString().Trim();
                    #endregion

                    #region DroDocuments
                    oEntity.RemCopies = Bdl256.fnHelper.ConvertToInt32(dr["RemCopies"]);
                    oEntity.RemCopDif = Bdl256.fnHelper.ConvertToInt32(dr["RemCopDif"]);
                    oEntity.FinPrice = Bdl256.fnHelper.ConvertToBool(dr["FinPrice"]);
                    oEntity.DocFormID = Bdl256.fnHelper.ConvertToInt32(dr["DocFormID"]);
                    #endregion

                    #region FacCommission
                    oEntity.FacSalID = Bdl256.fnHelper.ConvertToInt32(dr["FacSalID"]);
                    oEntity.FacSalRO = Bdl256.fnHelper.ConvertToBool(dr["FacSalRO"]);
                    oEntity.SPersonID = Bdl256.fnHelper.ConvertToInt32(dr["SPersonID"]);
                    oEntity.PerSale = Bdl256.fnHelper.ConvertToDecimal(dr["PerSale"]);
                    oEntity.PerPaid = Bdl256.fnHelper.ConvertToDecimal(dr["PerPaid"]);
                    #endregion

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

    public class brCrudFacTypes : Brl256.brINPC
    {
        public brCrudFacTypes()
        {
            _oDal = new DalDRO.Deudores.daFacTypes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Deudores.cdFacType oEntity = new EdlDRO.Deudores.cdFacType();
                    oEntity.FacTypeID = Bdl256.fnHelper.ConvertToInt32(dr["FacTypeID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.InvTypeID = Convert.ToInt32(dr["InvTypeID"].ToString());
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);

                    #region Drogueria
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.CustInvID = Bdl256.fnHelper.ConvertToInt32(dr["CustInvID"]);
                    oEntity.CustPayID = Bdl256.fnHelper.ConvertToInt32(dr["CustPayID"]);
                    oEntity.TemplateID = Bdl256.fnHelper.ConvertToInt32(dr["TemplateID"]);
                    oEntity.DecPrice = Bdl256.fnHelper.ConvertToInt32(dr["DecPrice"]);
                    oEntity.PriceUnit = Bdl256.fnHelper.ConvertToBool(dr["PriceUnit"]);
                    oEntity.FixPrice = Bdl256.fnHelper.ConvertToInt32(dr["FixPrice"]);
                    oEntity.PurTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PurTypeID"]);
                    #endregion

                    #region FacCommercial
                    oEntity.FacComID = Convert.ToInt32(dr["FacComID"].ToString());
                    oEntity.FacComRO = Bdl256.fnHelper.ConvertToBoolean(dr["FacComRO"]);
                    oEntity.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
                    oEntity.PayMethID = Bdl256.fnHelper.ConvertToInt32(dr["PayMethID"]);
                    oEntity.DaysVal = Bdl256.fnHelper.ConvertToInt32(dr["DaysVal"]);
                    oEntity.DaysDue = Bdl256.fnHelper.ConvertToInt32(dr["DaysDue"]);
                    oEntity.DiscDue = Bdl256.fnHelper.ConvertToDecimal(dr["DiscDue"]);
                    oEntity.DaysFin = Bdl256.fnHelper.ConvertToInt32(dr["DaysFin"]);
                    oEntity.DiscFin = Bdl256.fnHelper.ConvertToDecimal(dr["DiscFin"]);
                    oEntity.FDiscount = Bdl256.fnHelper.ConvertToBool(dr["FDiscount"]);
                    oEntity.Discount1 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount1"]);
                    oEntity.Discount2 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount2"]);
                    oEntity.DiscountG = Bdl256.fnHelper.ConvertToDecimal(dr["DiscountG"]);
                    #endregion

                    #region DroCommercial
                    oEntity.Discount3 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount3"]);
                    oEntity.Discount4 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount4"]);
                    oEntity.PListID = Bdl256.fnHelper.ConvertToInt32(dr["PListID"]);
                    #endregion

                    #region FacAccounting
                    oEntity.FacAccID = Convert.ToInt32(dr["FacAccID"].ToString());
                    oEntity.FacAccRO = Bdl256.fnHelper.ConvertToBoolean(dr["FacAccRO"]);
                    oEntity.ConceptoID = Convert.ToInt32(dr["ConceptoID"].ToString());
                    oEntity.AccDeuID = dr["AccDeuID"].ToString().Trim();
                    oEntity.AccDeuName = dr["AccDeuName"].ToString().Trim();
                    oEntity.AccAcrID = dr["AccAcrID"].ToString().Trim();
                    oEntity.AccAcrName = dr["AccAcrName"].ToString().Trim();
                    #endregion

                    #region FacDocuments
                    oEntity.FacDocID = Convert.ToInt32(dr["FacDocID"].ToString());
                    oEntity.FacDocRO = Bdl256.fnHelper.ConvertToBoolean(dr["FacDocRO"]);
                    oEntity.DocTypeID = Bdl256.fnHelper.ConvertToInt32(dr["DocTypeID"]);
                    oEntity.InvCopies = Bdl256.fnHelper.ConvertToInt32(dr["InvCopies"]);
                    oEntity.InvCopDif = Bdl256.fnHelper.ConvertToInt32(dr["InvCopDif"]);
                    oEntity.NoteDoc = dr["NoteDoc"].ToString().Trim();
                    #endregion

                    #region DroDocuments
                    oEntity.RemCopies = Bdl256.fnHelper.ConvertToInt32(dr["RemCopies"]);
                    oEntity.RemCopDif = Bdl256.fnHelper.ConvertToInt32(dr["RemCopDif"]);
                    oEntity.FinPrice = Bdl256.fnHelper.ConvertToBool(dr["FinPrice"]);
                    oEntity.DocFormID = Bdl256.fnHelper.ConvertToInt32(dr["DocFormID"]);
                    #endregion

                    #region FacCommission
                    oEntity.FacSalID = Convert.ToInt32(dr["FacSalID"].ToString());
                    oEntity.FacSalRO = Bdl256.fnHelper.ConvertToBoolean(dr["FacSalRO"]);
                    oEntity.SPersonID = Bdl256.fnHelper.ConvertToInt32(dr["SPersonID"]);
                    oEntity.PerSale = Bdl256.fnHelper.ConvertToDecimal(dr["PerSale"]);
                    oEntity.PerPaid = Bdl256.fnHelper.ConvertToDecimal(dr["PerPaid"]);
                    #endregion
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

    public class brFacTypesEntCommercials
    {
        #region GetList
        public List<EdlDRO.Deudores.enFacTypesEntCommercials> GetList(string Filter, string UserLog)
        {
            List<EdlDRO.Deudores.enFacTypesEntCommercials> oEntities = new List<EdlDRO.Deudores.enFacTypesEntCommercials>();
            try
            {
                DalDRO.Deudores.daFacTypesEntCommercials oDal = new DalDRO.Deudores.daFacTypesEntCommercials();
                DataTable dt = oDal.GetList(Convert.ToInt32(Filter), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Deudores.enFacTypesEntCommercials oEntity = new EdlDRO.Deudores.enFacTypesEntCommercials();
                    oEntity.IdStr = dr["IdStr"].ToString().Trim();
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Items = Convert.ToInt32(dr["Items"].ToString());
                    oEntity.PayTypeName = dr["PayTypeName"].ToString().Trim();
                    oEntity.PayMethName = dr["PayMethName"].ToString().Trim();
                    oEntity.DaysDue = Convert.ToInt32(dr["DaysDue"].ToString());
                    oEntity.FDiscount = Bdl256.fnHelper.ConvertToBool(dr["FDiscount"]);
                    oEntity.PListID = Convert.ToInt32(dr["PListID"].ToString());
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

    public class brFacTypesEntPayTypeDays
    {
        #region GetList
        public List<EdlDRO.Deudores.enFacTypesEntCommercials> GetList(string Filter, string UserLog)
        {
            List<EdlDRO.Deudores.enFacTypesEntCommercials> oEntities = new List<EdlDRO.Deudores.enFacTypesEntCommercials>();
            try
            {
                DalDRO.Deudores.daFacTypesEntPayTypeDays oDal = new DalDRO.Deudores.daFacTypesEntPayTypeDays();
                DataTable dt = oDal.GetList(Convert.ToInt32(Filter), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Deudores.enFacTypesEntCommercials oEntity = new EdlDRO.Deudores.enFacTypesEntCommercials();
                    oEntity.IdStr = dr["IdStr"].ToString().Trim();
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Items = Convert.ToInt32(dr["Items"].ToString());
                    oEntity.PayTypeName = dr["PayTypeName"].ToString().Trim();
                    oEntity.DaysDue = Convert.ToInt32(dr["DaysDue"].ToString());
                    oEntity.FDiscount = Bdl256.fnHelper.ConvertToBool(dr["FDiscount"]);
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
}
