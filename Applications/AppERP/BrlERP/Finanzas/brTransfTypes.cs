using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlERP
{
    public class brTransfTypes
    {
        #region GetList
        public List<EdlERP.enTransfType> GetList(string UserLog)
        {
            List<EdlERP.enTransfType> oEntities = new List<EdlERP.enTransfType>();
            try
            {
                DalERP.daTransfTypes oDal = new DalERP.daTransfTypes();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enTransfType oEntity = new EdlERP.enTransfType();
                    oEntity.TTypeID = Convert.ToInt32(dr["TTypeID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.OrdNum = Convert.ToInt32(dr["OrdNum"].ToString());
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

    public class brCrudTransfTypes : Brl256.brINPC
    {
        public brCrudTransfTypes()
        {
            _oDal = new DalERP.daTransfTypes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmTransfType oEntity = new EdlERP.cmTransfType();
                    oEntity.TTypeID = Bdl256.fnHelper.ConvertToInt32(dr["TTypeID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Idc = Bdl256.fnHelper.ConvertToBoolean(dr["Idc"]);
                    oEntity.BExpID = Bdl256.fnHelper.ConvertToInt32(dr["BExpID"]);
                    oEntity.OrdNum = Convert.ToInt32(dr["OrdNum"].ToString());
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
