using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO.Acreedores
{
    public class brFacTypesEnt
    {
        #region GetList
        public List<EdlDRO.Acreedores.cmFacTypesEnt> GetList(int EntityID, string UserLog)
        {
            List<EdlDRO.Acreedores.cmFacTypesEnt> oEntities = new List<EdlDRO.Acreedores.cmFacTypesEnt>();
            try
            {
                DalDRO.Acreedores.daFacTypesEnt oDal = new DalDRO.Acreedores.daFacTypesEnt();
                DataTable dt = oDal.GetList(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Acreedores.cmFacTypesEnt oEntity = new EdlDRO.Acreedores.cmFacTypesEnt();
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
                    oEntity.TemplateID = Bdl256.fnHelper.ConvertToInt32(dr["TemplateID"]);
                    oEntity.DecPrice = Bdl256.fnHelper.ConvertToInt32(dr["DecPrice"]);
                    oEntity.PriceUnit = Bdl256.fnHelper.ConvertToBool(dr["PriceUnit"]);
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
                    #endregion

                    #region FacAccounting
                    oEntity.GciaTypeID = Convert.ToInt32(dr["GciaTypeID"].ToString());
                    oEntity.GciaTypeName = dr["GciaTypeName"].ToString().Trim();
                    oEntity.AccDeuID = dr["AccDeuID"].ToString().Trim();
                    oEntity.AccDeuName = dr["AccDeuName"].ToString().Trim();
                    oEntity.AccAcrID = dr["AccAcrID"].ToString().Trim();
                    oEntity.AccAcrName = dr["AccAcrName"].ToString().Trim();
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
        public List<EdlDRO.Acreedores.enFacTypeMod> GetList(string UserLog)
        {
            List<EdlDRO.Acreedores.enFacTypeMod> oEntities = new List<EdlDRO.Acreedores.enFacTypeMod>();
            try
            {
                DalDRO.Acreedores.daFacTypesMod oDal = new DalDRO.Acreedores.daFacTypesMod();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Acreedores.enFacTypeMod oEntity = new EdlDRO.Acreedores.enFacTypeMod();
                    oEntity.FacTypeID = Convert.ToInt32(dr["FacTypeID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.InvTypeID = Convert.ToInt32(dr["InvTypeID"].ToString());

                    #region Drogueria
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.TemplateID = Bdl256.fnHelper.ConvertToInt32(dr["TemplateID"]);
                    oEntity.DecPrice = Bdl256.fnHelper.ConvertToInt32(dr["DecPrice"]);
                    oEntity.PriceUnit = Bdl256.fnHelper.ConvertToBool(dr["PriceUnit"]);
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
                    #endregion

                    #region FacAccounting
                    oEntity.FacAccID = Bdl256.fnHelper.ConvertToInt32(dr["FacAccID"]);
                    oEntity.FacAccRO = Bdl256.fnHelper.ConvertToBool(dr["FacAccRO"]);
                    oEntity.GciaTypeID = Convert.ToInt32(dr["GciaTypeID"].ToString());
                    oEntity.AccDeuID = dr["AccDeuID"].ToString().Trim();
                    oEntity.AccDeuName = dr["AccDeuName"].ToString().Trim();
                    oEntity.AccAcrID = dr["AccAcrID"].ToString().Trim();
                    oEntity.AccAcrName = dr["AccAcrName"].ToString().Trim();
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
            _oDal = new DalDRO.Acreedores.daFacTypes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Acreedores.cdFacType oEntity = new EdlDRO.Acreedores.cdFacType();

                    oEntity.FacTypeID = Convert.ToInt32(dr["FacTypeID"].ToString());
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
                    oEntity.TemplateID = Bdl256.fnHelper.ConvertToInt32(dr["TemplateID"]);
                    oEntity.DecPrice = Bdl256.fnHelper.ConvertToInt32(dr["DecPrice"]);
                    oEntity.PriceUnit = Bdl256.fnHelper.ConvertToBool(dr["PriceUnit"]);
                    #endregion

                    #region FacCommercial
                    oEntity.FacComID = Convert.ToInt32(dr["FacComID"].ToString());
                    oEntity.FacComRO = Bdl256.fnHelper.ConvertToBoolean(dr["FacComRO"]);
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
                    #endregion

                    #region FacAccounting
                    oEntity.FacAccID = Convert.ToInt32(dr["FacAccID"].ToString());
                    oEntity.FacAccRO = Bdl256.fnHelper.ConvertToBoolean(dr["FacAccRO"]);
                    oEntity.GciaTypeID = Convert.ToInt32(dr["GciaTypeID"].ToString());
                    oEntity.GciaTypeName = dr["GciaTypeName"].ToString().Trim();
                    oEntity.AccDeuID = dr["AccDeuID"].ToString().Trim();
                    oEntity.AccDeuName = dr["AccDeuName"].ToString().Trim();
                    oEntity.AccAcrID = dr["AccAcrID"].ToString().Trim();
                    oEntity.AccAcrName = dr["AccAcrName"].ToString().Trim();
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
}
