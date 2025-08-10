using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlERP.Deudores
{
    public class brFacTypes
    {
        #region GetList
        public List<EdlERP.Deudores.enFacType> GetList(string UserLog)
        {
            List<EdlERP.Deudores.enFacType> oEntities = new List<EdlERP.Deudores.enFacType>();
            try
            {
                DalERP.Deudores.daFacTypes oDal = new DalERP.Deudores.daFacTypes();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.enFacType oEntity = new EdlERP.Deudores.enFacType();
                    oEntity.FacTypeID = Convert.ToInt32(dr["FacTypeID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.InvTypeID = Convert.ToInt32(dr["InvTypeID"].ToString());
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
        public List<EdlERP.Deudores.enFacTypeMod> GetList(string UserLog)
        {
            List<EdlERP.Deudores.enFacTypeMod> oEntities = new List<EdlERP.Deudores.enFacTypeMod>();
            try
            {
                DalERP.Deudores.daFacTypesMod oDal = new DalERP.Deudores.daFacTypesMod();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.enFacTypeMod oEntity = new EdlERP.Deudores.enFacTypeMod();
                    oEntity.FacTypeID = Convert.ToInt32(dr["FacTypeID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.InvTypeID = Convert.ToInt32(dr["InvTypeID"].ToString());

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

    public class brFacTypesEnt
    {
        #region GetList
        public List<EdlERP.Deudores.cmFacTypesEnt> GetList(int EntityID, string UserLog)
        {
            List<EdlERP.Deudores.cmFacTypesEnt> oEntities = new List<EdlERP.Deudores.cmFacTypesEnt>();
            try
            {
                DalERP.Deudores.daFacTypesEnt oDal = new DalERP.Deudores.daFacTypesEnt();
                DataTable dt = oDal.GetList(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.cmFacTypesEnt oEntity = new EdlERP.Deudores.cmFacTypesEnt();
                    oEntity.FacTypeID = Convert.ToInt32(dr["FacTypeID"].ToString());
                    oEntity.FacItemID = Convert.ToInt32(dr["FacItemID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.IsDefault = Bdl256.fnHelper.ConvertToBool(dr["IsDefault"]);
                    oEntity.InvTypeID = Convert.ToInt32(dr["InvTypeID"].ToString());
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oEntity.OrdNum = Convert.ToInt32(dr["OrdNum"].ToString());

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
    public class brCrudFacTypes : Brl256.brINPC
    {
        public brCrudFacTypes()
        {
            _oDal = new DalERP.Deudores.daFacTypes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.cmFacType oEntity = new EdlERP.Deudores.cmFacType();
                    oEntity.FacTypeID = Convert.ToInt32(dr["FacTypeID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.InvTypeID = Convert.ToInt32(dr["InvTypeID"].ToString());
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);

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

    public class brCrudFacCommercials : Brl256.brINPC
    {
        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.cmFacCommercial oEntity = new EdlERP.Deudores.cmFacCommercial();
                    oEntity.FacComID = Convert.ToInt32(dr["FacComID"].ToString());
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

    public class brCrudFacAccounting : Brl256.brINPC
    {
        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.cmFacAccounting oEntity = new EdlERP.Deudores.cmFacAccounting();
                    oEntity.FacAccID = Convert.ToInt32(dr["FacAccID"].ToString());
                    oEntity.ConceptoID = Convert.ToInt32(dr["ConceptoID"].ToString());
                    oEntity.AccDeuID = dr["AccDeuID"].ToString().Trim();
                    oEntity.AccDeuName = dr["AccDeuName"].ToString().Trim();
                    oEntity.AccAcrID = dr["AccAcrID"].ToString().Trim();
                    oEntity.AccAcrName = dr["AccAcrName"].ToString().Trim();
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

    public class brCrudFacDocuments : Brl256.brINPC
    {
        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.cmFacDocuments oEntity = new EdlERP.Deudores.cmFacDocuments();
                    oEntity.FacDocID = Convert.ToInt32(dr["FacDocID"].ToString());
                    oEntity.DocTypeID = Bdl256.fnHelper.ConvertToInt32(dr["DocTypeID"]);
                    oEntity.InvCopies = Bdl256.fnHelper.ConvertToInt32(dr["InvCopies"]);
                    oEntity.InvCopDif = Bdl256.fnHelper.ConvertToInt32(dr["InvCopDif"]);
                    oEntity.NoteDoc = dr["NoteDoc"].ToString().Trim();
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
    public class brCrudFacCommissions : Brl256.brINPC
    {
        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.cmFacCommission oEntity = new EdlERP.Deudores.cmFacCommission();
                    oEntity.FacSalID = Convert.ToInt32(dr["FacSalID"].ToString());
                    oEntity.SPersonID = Bdl256.fnHelper.ConvertToInt32(dr["SPersonID"]);
                    oEntity.PerSale = Bdl256.fnHelper.ConvertToDecimal(dr["PerSale"]);
                    oEntity.PerPaid = Bdl256.fnHelper.ConvertToDecimal(dr["PerPaid"]);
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
