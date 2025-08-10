using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlERP
{
    public class brIva
    {
        #region GetList
        public List<EdlERP.enIva> GetList(string UserLog)
        {
            List<EdlERP.enIva> oEntities = new List<EdlERP.enIva>();
            try
            {
                DalERP.daIva oDal = new DalERP.daIva();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enIva oEntity = new EdlERP.enIva();
                    oEntity.IvaID = Bdl256.fnHelper.ConvertToInt32(dr["IvaID"]);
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

    public class brCrudIva : Brl256.brINPC
    {
        public brCrudIva()
        {
            _oDal = new DalERP.daIva();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmIva oEntity = new EdlERP.cmIva();
                    oEntity.IvaID = Bdl256.fnHelper.ConvertToInt32(dr["IvaID"]);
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
