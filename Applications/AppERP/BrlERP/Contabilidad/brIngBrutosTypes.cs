using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlERP
{
    public class brIngBrutosTypes
    {
        #region GetList
        public List<EdlERP.enIngBrutosType> GetList(string UserLog)
        {
            List<EdlERP.enIngBrutosType> oEntities = new List<EdlERP.enIngBrutosType>();
            try
            {
                DalERP.daIngBrutosTypes oDal = new DalERP.daIngBrutosTypes();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enIngBrutosType oEntity = new EdlERP.enIngBrutosType();
                    oEntity.IngBTypeID = Bdl256.fnHelper.ConvertToInt32(dr["IngBTypeID"]);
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
        #endregion
    }

    public class brCrudIngBrutosTypes : Brl256.brINPC
    {
        public brCrudIngBrutosTypes()
        {
            _oDal = new DalERP.daIngBrutosTypes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmIngBrutosType oEntity = new EdlERP.cmIngBrutosType();
                    oEntity.IngBTypeID = Bdl256.fnHelper.ConvertToInt32(dr["IngBTypeID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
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
