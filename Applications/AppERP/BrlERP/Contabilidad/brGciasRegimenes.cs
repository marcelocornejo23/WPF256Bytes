using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlERP
{
    public class brGciasRegimenes
    {
        #region GetList
        public List<EdlERP.enGciasRegimen> GetList(string UserLog)
        {
            List<EdlERP.enGciasRegimen> oEntities = new List<EdlERP.enGciasRegimen>();
            try
            {
                DalERP.daGciasRegimenes oDal = new DalERP.daGciasRegimenes();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enGciasRegimen oEntity = new EdlERP.enGciasRegimen();
                    oEntity.GciaTypeID = Bdl256.fnHelper.ConvertToInt32(dr["GciaTypeID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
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

    public class brGciasInscTypes
    {
        #region GetList
        public List<EdlERP.enGciasInscType> GetList(string UserLog)
        {
            List<EdlERP.enGciasInscType> oEntities = new List<EdlERP.enGciasInscType>();
            try
            {
                DalERP.daGciasInscTypes oDal = new DalERP.daGciasInscTypes();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enGciasInscType oEntity = new EdlERP.enGciasInscType();
                    oEntity.GciaInscID = Bdl256.fnHelper.ConvertToInt32(dr["GciaInscID"]);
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
    public class brCrudGciasRegimenes : Brl256.brINPC
    {
        public brCrudGciasRegimenes()
        {
            _oDal = new DalERP.daGciasRegimenes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmGciasRegimen oEntity = new EdlERP.cmGciasRegimen();
                    oEntity.GciaTypeID = Bdl256.fnHelper.ConvertToInt32(dr["GciaTypeID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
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
