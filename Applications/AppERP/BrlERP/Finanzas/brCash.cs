using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlERP
{
    public class brCash
    {
        #region GetList
        public List<EdlERP.enCash> GetList()
        {
            List<EdlERP.enCash> oEntities = new List<EdlERP.enCash>();
            try
            {
                DalERP.daCash oDal = new DalERP.daCash();
                DataTable dt = oDal.GetList();
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enCash oEntity = new EdlERP.enCash();
                    oEntity.CashID = Convert.ToInt32(dr["CashID"].ToString());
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

        #region GetList
        public List<EdlERP.enCash> GetList(string SearchText, bool SearchByID, string UserLog)
        {
            List<EdlERP.enCash> oEntities = new List<EdlERP.enCash>();
            try
            {
                DalERP.daCash oDal = new DalERP.daCash();
                DataTable dt = oDal.GetList(SearchText, SearchByID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enCash oEntity = new EdlERP.enCash();
                    oEntity.CashID = Convert.ToInt32(dr["CashID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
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

    public class brCrudCash : Brl256.brINPC
    {
        public brCrudCash()
        {
            _oDal = new DalERP.daCash();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmCash oEntity = new EdlERP.cmCash();
                    oEntity.CashID = Bdl256.fnHelper.ConvertToInt32(dr["CashID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.CurrencyID = Bdl256.fnHelper.ConvertToInt32(dr["CurrencyID"]);
                    oEntity.CurrencyName = dr["CurrencyName"].ToString().Trim();
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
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

    public class brDocCash : Brl256.brDocEnt
    {
        public brDocCash()
        {
            _oDal = new DalERP.daDocCash();
        }

        #region GetData
        public override Edl256.cmBaseINPC GetData(string Id, string UserLog)
        {
            EdlERP.cmCash oEntity = new EdlERP.cmCash();
            try
            {
                string Condition = "CashID=" + Id;
                DataTable dt = _oDal.GetData(Condition, UserLog);
                DataRow dr = dt.Rows[0];
                if (dr != null)
                {
                    oEntity.CashID = Bdl256.fnHelper.ConvertToInt32(dr["CashID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.CurrencyID = Bdl256.fnHelper.ConvertToInt32(dr["CurrencyID"]);
                    oEntity.CurrencyName = dr["CurrencyName"].ToString().Trim();
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntity;
        }
        #endregion
    }
}
