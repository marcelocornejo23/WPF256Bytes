using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO.Deudores
{
    public class brFacTypes
    {
        #region GetList
        public List<EdlDRO.Deudores.enFacType> GetList(string UserLog)
        {
            List<EdlDRO.Deudores.enFacType> oEntities = new List<EdlDRO.Deudores.enFacType>();
            try
            {
                DalDRO.Deudores.daFacTypes oDal = new DalDRO.Deudores.daFacTypes();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Deudores.enFacType oEntity = new EdlDRO.Deudores.enFacType();
                    oEntity.FacTypeID = Convert.ToInt32(dr["FacTypeID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.InvTypeID = Convert.ToInt32(dr["InvTypeID"].ToString());
                    oEntity.AccAcrID = dr["AccAcrID"].ToString().Trim();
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

    public class brFacTypeCust
    {
        #region GetList
        public List<EdlDRO.Deudores.enFacTypeCust> GetList(int EntityID, string UserLog)
        {
            List<EdlDRO.Deudores.enFacTypeCust> oEntities = new List<EdlDRO.Deudores.enFacTypeCust>();
            try
            {
                DalDRO.Deudores.daFacTypeCust oDal = new DalDRO.Deudores.daFacTypeCust();
                DataTable dt = oDal.GetList(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Deudores.enFacTypeCust oEntity = new EdlDRO.Deudores.enFacTypeCust();
                    oEntity.FacTypeID = Convert.ToInt32(dr["FacTypeID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.IsDefault = Bdl256.fnHelper.ConvertToBool(dr["IsDefault"]);
                    oEntity.InvTypeID = Convert.ToInt32(dr["InvTypeID"].ToString());
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oEntity.AccAcrID = dr["AccAcrID"].ToString().Trim();
                    oEntity.AccAcrName = dr["AccAcrName"].ToString().Trim();
                    oEntity.OrdNum = Convert.ToInt32(dr["OrdNum"].ToString());
                    oEntity.DatDefault = Bdl256.fnHelper.ConvertToBool(dr["DatDefault"]);
                    oEntity.CustInvID = Bdl256.fnHelper.ConvertToInt32(dr["CustInvID"]);
                    oEntity.CustPayID = Bdl256.fnHelper.ConvertToInt32(dr["CustPayID"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.DocTypeID = Bdl256.fnHelper.ConvertToInt32(dr["DocTypeID"]);
                    oEntity.RemCopies = Bdl256.fnHelper.ConvertToInt32(dr["RemCopies"]);
                    oEntity.InvCopies = Bdl256.fnHelper.ConvertToInt32(dr["InvCopies"]);
                    oEntity.RemCopDif = Bdl256.fnHelper.ConvertToInt32(dr["RemCopDif"]);
                    oEntity.InvCopDif = Bdl256.fnHelper.ConvertToInt32(dr["InvCopDif"]);
                    oEntity.NoteInv = dr["NoteInv"].ToString().Trim();
                    oEntity.NoteDoc = dr["NoteDoc"].ToString().Trim();
                    oEntity.TemplateID = Bdl256.fnHelper.ConvertToInt32(dr["TemplateID"]);
                    oEntity.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
                    oEntity.DaysExp = Bdl256.fnHelper.ConvertToInt32(dr["DaysExp"]);
                    oEntity.DaysFin = Bdl256.fnHelper.ConvertToInt32(dr["DaysFin"]);
                    oEntity.Discount1 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount1"]);
                    oEntity.Discount2 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount2"]);
                    oEntity.DiscFinc = Bdl256.fnHelper.ConvertToDecimal(dr["DiscFinc"]);
                    oEntity.PListID = Bdl256.fnHelper.ConvertToInt32(dr["PListID"]);
                    oEntity.FinPrice = Bdl256.fnHelper.ConvertToBool(dr["FinPrice"]);
                    oEntity.LimCredCtr = Bdl256.fnHelper.ConvertToBool(dr["LimCredCtr"]);
                    oEntity.SignDispatchNotes = Bdl256.fnHelper.ConvertToBool(dr["SignDispatchNotes"]);
                    oEntity.PurTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PurTypeID"]);
                    oEntity.FixPrice = Bdl256.fnHelper.ConvertToInt32(dr["FixPrice"]);
                    oEntity.DecPrice = Bdl256.fnHelper.ConvertToInt32(dr["DecPrice"]);
                    oEntity.DruPrice = Bdl256.fnHelper.ConvertToBool(dr["DruPrice"]);
                    oEntity.UniPrice = Bdl256.fnHelper.ConvertToBool(dr["UniPrice"]);
                    oEntity.UtiPrice = Bdl256.fnHelper.ConvertToBool(dr["UtiPrice"]);
                    oEntity.EnabledPBase = Bdl256.fnHelper.ConvertToBool(dr["EnabledPBase"]);
                    oEntity.EnabledDisc1 = Bdl256.fnHelper.ConvertToBool(dr["EnabledDisc1"]);
                    oEntity.EnabledDisc2 = Bdl256.fnHelper.ConvertToBool(dr["EnabledDisc2"]);
                    oEntity.EnabledPrice = Bdl256.fnHelper.ConvertToBool(dr["EnabledPrice"]);
                    oEntity.EnabledPCost = Bdl256.fnHelper.ConvertToBool(dr["EnabledPCost"]);
                    oEntity.EnabledPUtil = Bdl256.fnHelper.ConvertToBool(dr["EnabledPUtil"]);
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
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Deudores.cdFacType oEntity = new EdlDRO.Deudores.cdFacType();
                    oEntity.FacTypeID = Convert.ToInt32(dr["FacTypeID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.InvTypeID = Convert.ToInt32(dr["InvTypeID"].ToString());
                    oEntity.AccAcrID = dr["AccAcrID"].ToString().Trim();
                    oEntity.AccAcrName = dr["AccAcrName"].ToString().Trim();
                    oEntity.DatDefault = Bdl256.fnHelper.ConvertToBool(dr["DatDefault"]);
                    oEntity.CustInvID = Bdl256.fnHelper.ConvertToInt32(dr["CustInvID"]);
                    oEntity.CustPayID = Bdl256.fnHelper.ConvertToInt32(dr["CustPayID"]);
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.DocTypeID = Bdl256.fnHelper.ConvertToInt32(dr["DocTypeID"]);
                    oEntity.RemCopies = Bdl256.fnHelper.ConvertToInt32(dr["RemCopies"]);
                    oEntity.InvCopies = Bdl256.fnHelper.ConvertToInt32(dr["InvCopies"]);
                    oEntity.RemCopDif = Bdl256.fnHelper.ConvertToInt32(dr["RemCopDif"]);
                    oEntity.InvCopDif = Bdl256.fnHelper.ConvertToInt32(dr["InvCopDif"]);
                    oEntity.NoteInv = dr["NoteInv"].ToString().Trim();
                    oEntity.NoteDoc = dr["NoteDoc"].ToString().Trim();
                    oEntity.TemplateID = Bdl256.fnHelper.ConvertToInt32(dr["TemplateID"]);
                    oEntity.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
                    oEntity.DaysExp = Bdl256.fnHelper.ConvertToInt32(dr["DaysExp"]);
                    oEntity.DaysFin = Bdl256.fnHelper.ConvertToInt32(dr["DaysFin"]);
                    oEntity.Discount1 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount1"]);
                    oEntity.Discount2 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount2"]);
                    oEntity.DiscFinc = Bdl256.fnHelper.ConvertToDecimal(dr["DiscFinc"]);
                    oEntity.PListID = Bdl256.fnHelper.ConvertToInt32(dr["PListID"]);
                    oEntity.FinPrice = Bdl256.fnHelper.ConvertToBoolean(dr["FinPrice"]);
                    oEntity.LimCredCtr = Bdl256.fnHelper.ConvertToBoolean(dr["LimCredCtr"]);
                    oEntity.SignDispatchNotes = Bdl256.fnHelper.ConvertToBoolean(dr["SignDispatchNotes"]);
                    oEntity.PurTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PurTypeID"]);
                    oEntity.FixPrice = Bdl256.fnHelper.ConvertToInt32(dr["FixPrice"]);
                    oEntity.DecPrice = Bdl256.fnHelper.ConvertToInt32(dr["DecPrice"]);
                    oEntity.DruPrice = Bdl256.fnHelper.ConvertToBool(dr["DruPrice"]);
                    oEntity.UniPrice = Bdl256.fnHelper.ConvertToBool(dr["UniPrice"]);
                    oEntity.UtiPrice = Bdl256.fnHelper.ConvertToBool(dr["UtiPrice"]);
                    oEntity.EnabledPBase = Bdl256.fnHelper.ConvertToBool(dr["EnabledPBase"]);
                    oEntity.EnabledDisc1 = Bdl256.fnHelper.ConvertToBool(dr["EnabledDisc1"]);
                    oEntity.EnabledDisc2 = Bdl256.fnHelper.ConvertToBool(dr["EnabledDisc2"]);
                    oEntity.EnabledPrice = Bdl256.fnHelper.ConvertToBool(dr["EnabledPrice"]);
                    oEntity.EnabledPCost = Bdl256.fnHelper.ConvertToBool(dr["EnabledPCost"]);
                    oEntity.EnabledPUtil = Bdl256.fnHelper.ConvertToBool(dr["EnabledPUtil"]);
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
    }
}
