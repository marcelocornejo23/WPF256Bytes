using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO
{
    public class brBoxes
    {
        #region GetList
        public List<EdlDRO.enBox> GetList(string UserLog)
        {
            List<EdlDRO.enBox> oEntities = new List<EdlDRO.enBox>();
            try
            {
                DalDRO.daBoxes oDal = new DalDRO.daBoxes();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enBox oEntity = new EdlDRO.enBox();
                    oEntity.BoxID = Bdl256.fnHelper.ConvertToInt32(dr["BoxID"]);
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

    public class brCrudBoxes : Brl256.brINPC
    {
        public brCrudBoxes()
        {
            _oDal = new DalDRO.daBoxes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmBox oEntity = new EdlDRO.cmBox();
                    oEntity.BoxID = Bdl256.fnHelper.ConvertToInt32(dr["BoxID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.BoxTypeID = Bdl256.fnHelper.ConvertToInt32(dr["BoxTypeID"]);
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.Cold = Bdl256.fnHelper.ConvertToBool(dr["Cold"]);
                    oEntity.SizeHeight = Bdl256.fnHelper.ConvertToInt32(dr["SizeHeight"]);
                    oEntity.SizeLength = Bdl256.fnHelper.ConvertToInt32(dr["SizeLength"]);
                    oEntity.SizeWeight = Bdl256.fnHelper.ConvertToInt32(dr["SizeWeight"]);
                    oEntity.SizeWidth = Bdl256.fnHelper.ConvertToInt32(dr["SizeWidth"]);
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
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
