using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO
{
    public class brAnmatDisposiciones
    {
        #region GetList
        public List<EdlDRO.enAnmatDisposiciones> GetList(string UserLog)
        {
            List<EdlDRO.enAnmatDisposiciones> oEntities = new List<EdlDRO.enAnmatDisposiciones>();
            try
            {
                DalDRO.daAnmatDisposiciones oDal = new DalDRO.daAnmatDisposiciones();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enAnmatDisposiciones oEntity = new EdlDRO.enAnmatDisposiciones();
                    oEntity.DisposicionID = Bdl256.fnHelper.ConvertToInt32(dr["DisposicionID"]);
                    oEntity.Descripcion = dr["Descripcion"].ToString().Trim();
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

    public class brCrudAnmatDisposiciones : Brl256.brINPC
    {
        public brCrudAnmatDisposiciones()
        {
            _oDal = new DalDRO.daAnmatDisposiciones();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmAnmatDisposiciones oEntity = new EdlDRO.cmAnmatDisposiciones();
                    oEntity.DisposicionID = Bdl256.fnHelper.ConvertToInt32(dr["DisposicionID"]);
                    oEntity.Descripcion = dr["Descripcion"].ToString().Trim();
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
