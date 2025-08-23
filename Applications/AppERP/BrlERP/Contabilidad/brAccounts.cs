using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Threading;

namespace BrlERP
{
    public class brAccounts
    {
        #region GetList
        public List<EdlERP.enAccount> GetList(string SearchText, bool SearchByID, string UserLog)
        {
            List<EdlERP.enAccount> oEntities = new List<EdlERP.enAccount>();
            try
            {
                DalERP.daAccounts oDal = new DalERP.daAccounts();
                DataTable dt = oDal.GetList(SearchText, SearchByID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enAccount oEntity = new EdlERP.enAccount();
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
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

    public class brCrudAccounts : Brl256.brINPC
    {
        public brCrudAccounts()
        {
            _oDal = new DalERP.daAccounts();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmAccount oEntity = new EdlERP.cmAccount();
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.Entries = Bdl256.fnHelper.ConvertToBoolean(dr["Entries"]);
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

    public class brRepAccounts
    {
        #region RepData
        public async Task<List<EdlERP.enAccount>> RepData(string UserLog, CancellationToken token)
        {
            List<EdlERP.enAccount> oCollection = new List<EdlERP.enAccount>();
            try
            {
                DalERP.daRepAccounts oDal = new DalERP.daRepAccounts();
                DataTable dt = await oDal.RepData(UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enAccount oEntity = new EdlERP.enAccount();
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Entries = Bdl256.fnHelper.ConvertToBool(dr["Entries"]);
                    oCollection.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection;
        }
        #endregion
    }
}
