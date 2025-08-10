using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO.AlfaBeta
{
    public class brAdministrationMethods
    {
        #region GetList
        public List<EdlDRO.AlfaBeta.enAdministrationMethod> GetList(string UserLog)
        {
            List<EdlDRO.AlfaBeta.enAdministrationMethod> oEntities = new List<EdlDRO.AlfaBeta.enAdministrationMethod>();
            try
            {
                DalDRO.AlfaBeta.daAdministrationMethods oDal = new DalDRO.AlfaBeta.daAdministrationMethods();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.AlfaBeta.enAdministrationMethod oEntity = new EdlDRO.AlfaBeta.enAdministrationMethod();
                    oEntity.AMethID = Bdl256.fnHelper.ConvertToInt32(dr["AMethID"]);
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

    public class brCrudAdministrationMethods : Brl256.brINPC
    {
        public brCrudAdministrationMethods()
        {
            _oDal = new DalDRO.AlfaBeta.daAdministrationMethods();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.AlfaBeta.cmAdministrationMethod oEntity = new EdlDRO.AlfaBeta.cmAdministrationMethod();
                    oEntity.AMethID = Bdl256.fnHelper.ConvertToInt32(dr["AMethID"]);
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
