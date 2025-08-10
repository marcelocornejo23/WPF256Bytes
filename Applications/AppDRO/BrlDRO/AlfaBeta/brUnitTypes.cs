using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO.AlfaBeta
{
    public class brUnitTypes
    {
        #region GetList
        public List<EdlDRO.AlfaBeta.enUnitType> GetList(string SearchText, bool SearchByID, string UserLog)
        {
            List<EdlDRO.AlfaBeta.enUnitType> oEntities = new List<EdlDRO.AlfaBeta.enUnitType>();
            try
            {
                DalDRO.AlfaBeta.daUnitTypes oDal = new DalDRO.AlfaBeta.daUnitTypes();
                DataTable dt = oDal.GetList(SearchText, SearchByID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.AlfaBeta.enUnitType oEntity = new EdlDRO.AlfaBeta.enUnitType();
                    oEntity.UTypeID = Bdl256.fnHelper.ConvertToInt32(dr["UTypeID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntities.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntities;
        }
        //public List<EdlDRO.AlfaBeta.enUnitType> GetList(string UserLog)
        //{
        //    List<EdlDRO.AlfaBeta.enUnitType> oEntities = new List<EdlDRO.AlfaBeta.enUnitType>();
        //    try
        //    {
        //        DalDRO.AlfaBeta.daUnitTypes oDal = new DalDRO.AlfaBeta.daUnitTypes();
        //        DataTable dt = oDal.GetList(UserLog);
        //        foreach (DataRow dr in dt.Rows)
        //        {
        //            EdlDRO.AlfaBeta.enUnitType oEntity = new EdlDRO.AlfaBeta.enUnitType();
        //            oEntity.UTypeID = Bdl256.fnHelper.ConvertToInt32(dr["UTypeID"]);
        //            oEntity.Name = dr["Name"].ToString().Trim();
        //            oEntities.Add(oEntity);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    return oEntities;
        //}
        #endregion
    }

    public class brCrudUnitTypes : Brl256.brINPC
    {
        public brCrudUnitTypes()
        {
            _oDal = new DalDRO.AlfaBeta.daUnitTypes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.AlfaBeta.cmUnitType oEntity = new EdlDRO.AlfaBeta.cmUnitType();
                    oEntity.UTypeID = Bdl256.fnHelper.ConvertToInt32(dr["UTypeID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.UnitName = dr["UnitName"].ToString().Trim();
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
