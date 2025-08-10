using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO
{
    public class brDeliveryPerson
    {
        #region GetList
        public List<EdlDRO.enDeliveryPerson> GetList(string UserLog)
        {
            List<EdlDRO.enDeliveryPerson> oEntities = new List<EdlDRO.enDeliveryPerson>();
            try
            {
                DalDRO.daDeliveryPerson oDal = new DalDRO.daDeliveryPerson();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enDeliveryPerson oEntity = new EdlDRO.enDeliveryPerson();
                    oEntity.DPersonID = Bdl256.fnHelper.ConvertToInt32(dr["DPersonID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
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

    public class brCrudDeliveryPerson : Brl256.brINPC
    {
        public brCrudDeliveryPerson()
        {
            _oDal = new DalDRO.daDeliveryPerson();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmDeliveryPerson oEntity = new EdlDRO.cmDeliveryPerson();
                    oEntity.DPersonID = Bdl256.fnHelper.ConvertToInt32(dr["DPersonID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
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
