using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO
{
    public class brIncludeTypes
    {
        #region GetList
        public List<EdlDRO.enIncludeType> GetList(string UserLog)
        {
            List<EdlDRO.enIncludeType> oEntities = new List<EdlDRO.enIncludeType>();
            try
            {
                DalDRO.daIncludeTypes oDal = new DalDRO.daIncludeTypes();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enIncludeType oEntity = new EdlDRO.enIncludeType();
                    oEntity.ITypeID = Bdl256.fnHelper.ConvertToInt32(dr["ITypeID"]);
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

    public class brCrudIncludeTypes : Brl256.brINPC
    {
        public brCrudIncludeTypes()
        {
            _oDal = new DalDRO.daIncludeTypes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmIncludeType oEntity = new EdlDRO.cmIncludeType();
                    oEntity.ITypeID = Bdl256.fnHelper.ConvertToInt32(dr["ITypeID"]);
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
