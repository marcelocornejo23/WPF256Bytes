using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlERP
{
    public class brCities
    {
        #region GetList
        public List<EdlERP.enCities> GetList(string SearchText, bool SearchByID, string UserLog)
        {
            List<EdlERP.enCities> oEntities = new List<EdlERP.enCities>();
            try
            {
                DalERP.daCities oDal = new DalERP.daCities();
                DataTable dt = oDal.GetList(SearchText,SearchByID,UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enCities oEntity = new EdlERP.enCities();
                    oEntity.CityID = Bdl256.fnHelper.ConvertToInt32(dr["CityID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString();
                    oEntity.PostalCode = dr["PostalCode"].ToString();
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

    public class brCitiesCust
    {
        #region GetList
        public List<EdlERP.enCitiesItems> GetList(string Filter, string UserLog)
        {
            List<EdlERP.enCitiesItems> oEntities = new List<EdlERP.enCitiesItems>();
            try
            {
                DalERP.daCitiesCust oDal = new DalERP.daCitiesCust();
                DataTable dt = oDal.GetList(Convert.ToInt32(Filter), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enCitiesItems oEntity = new EdlERP.enCitiesItems();
                    oEntity.IdInt = Convert.ToInt32(dr["CityID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.Items = Convert.ToInt32(dr["Items"].ToString());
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

    public class brCitiesSupp
    {
        #region GetList
        public List<EdlERP.enCitiesItems> GetList(string Filter, string UserLog)
        {
            List<EdlERP.enCitiesItems> oEntities = new List<EdlERP.enCitiesItems>();
            try
            {
                DalERP.daCitiesSupp oDal = new DalERP.daCitiesSupp();
                DataTable dt = oDal.GetList(Convert.ToInt32(Filter), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enCitiesItems oEntity = new EdlERP.enCitiesItems();
                    oEntity.IdInt = Convert.ToInt32(dr["CityID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.Items = Convert.ToInt32(dr["Items"].ToString());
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
    public class brCrudCities : Brl256.brINPC
    {
        public brCrudCities()
        {
            _oDal = new DalERP.daCities();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmCities oEntity = new EdlERP.cmCities();
                    oEntity.CityID = Bdl256.fnHelper.ConvertToInt32(dr["CityID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.ProvinceID = Bdl256.fnHelper.ConvertToInt32(dr["ProvinceID"]);
                    oEntity.ProvCode = dr["ProvCode"].ToString();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString();
                    oEntity.PostalCode = dr["PostalCode"].ToString();
                    oEntity.PostalEnabled = Bdl256.fnHelper.ConvertToBool(dr["PostalEnabled"]);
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
