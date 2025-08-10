using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlERP
{
    public class brChecksBook
    {
        #region GetList
        public List<EdlERP.cmChecksBook> GetList(string UserLog)
        {
            List<EdlERP.cmChecksBook> oEntities = new List<EdlERP.cmChecksBook>();
            try
            {
                DalERP.daChecksBook oDal = new DalERP.daChecksBook();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmChecksBook oEntity = new EdlERP.cmChecksBook();
                    oEntity.CheckID = Convert.ToInt32(dr["CheckID"].ToString());
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.CheckNumI = dr["CheckNumI"].ToString().Trim();
                    oEntity.CheckNumI = dr["CheckNumE"].ToString().Trim();
                    oEntity.CheckNumI = dr["CheckNumC"].ToString().Trim();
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

    public class brCrudChecksBook : Brl256.brINPC
    {
        public brCrudChecksBook()
        {
            _oDal = new DalERP.daChecksBook();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmChecksBook oEntity = new EdlERP.cmChecksBook();
                    oEntity.CheckID = Convert.ToInt32(dr["CheckID"].ToString());
                    oEntity.BankID = Convert.ToInt32(dr["BankID"].ToString());
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.CheckNumI = dr["CheckNumI"].ToString().Trim();
                    oEntity.CheckNumI = dr["CheckNumE"].ToString().Trim();
                    oEntity.CheckNumI = dr["CheckNumC"].ToString().Trim();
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
