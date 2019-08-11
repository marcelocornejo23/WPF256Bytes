using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO
{
    public class brAnexos
    {
        #region GetList
        public List<EdlDRO.enAnexo> GetList(string UserLog)
        {
            List<EdlDRO.enAnexo> oEntities = new List<EdlDRO.enAnexo>();
            try
            {
                DalDRO.daAnexos oDal = new DalDRO.daAnexos();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enAnexo oEntity = new EdlDRO.enAnexo();
                    oEntity.AnexoID = Bdl256.fnHelper.ConvertToInt32(dr["AnexoID"]);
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

    public class brCrudAnexos : Brl256.brINPC
    {
        public brCrudAnexos()
        {
            _oDal = new DalDRO.daAnexos();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmAnexo oEntity = new EdlDRO.cmAnexo();
                    oEntity.AnexoID = Bdl256.fnHelper.ConvertToInt32(dr["AnexoID"]);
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
