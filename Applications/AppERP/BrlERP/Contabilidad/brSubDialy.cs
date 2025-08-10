using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlERP
{
    public class brSubDialy
    {
        #region GetList
        public List<EdlERP.enSubDialy> GetList(string UserLog)
        {
            List<EdlERP.enSubDialy> oEntities = new List<EdlERP.enSubDialy>();
            try
            {
                DalERP.daSubDialy oDal = new DalERP.daSubDialy();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enSubDialy oEntity = new EdlERP.enSubDialy();
                    oEntity.SubDiaID = Bdl256.fnHelper.ConvertToInt32(dr["SubDiaID"]);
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

    public class brCrudSubDialy : Brl256.brINPC
    {
        public brCrudSubDialy()
        {
            _oDal = new DalERP.daSubDialy();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmSubDialy oEntity = new EdlERP.cmSubDialy();
                    oEntity.SubDiaID = Bdl256.fnHelper.ConvertToInt32(dr["SubDiaID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.EntryNo = Bdl256.fnHelper.ConvertToInt32(dr["EntryNo"]);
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
