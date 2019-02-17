using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlERP
{
    public class brVarParams
    {
        #region GetVarParams
        public List<EdlERP.cmVarParams> GetVarParams(string ParamGroup, string UserLog)
        {
            List<EdlERP.cmVarParams> oEntities = new List<EdlERP.cmVarParams>();
            try
            {
                DalERP.daVarParams oDal = new DalERP.daVarParams();
                DataTable dt = oDal.GetVarParams(ParamGroup, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmVarParams oEntity = new EdlERP.cmVarParams();
                    oEntity.ParamName = dr["ParamName"].ToString().Trim();
                    oEntity.ParamValue = dr["ParamValue"].ToString().Trim();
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
}