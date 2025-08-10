using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlERP
{
    public class brRegions
    {
        #region GetList
        public List<EdlERP.enRegion> GetList(string UserLog)
        {
            List<EdlERP.enRegion> oEntities = new List<EdlERP.enRegion>();
            try
            {
                DalERP.daRegions oDal = new DalERP.daRegions();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enRegion oEntity = new EdlERP.enRegion();
                    oEntity.RegionID = Bdl256.fnHelper.ConvertToInt32(dr["RegionID"]);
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

        //#region UpdData
        //public int UpdData(string XmlPath, string XmlEntity, string UserLog)
        //{
        //    int Flag = -1;
        //    try
        //    {
        //        DalERP.daRegions oDal = new DalERP.daRegions();
        //        Flag = oDal.UpdData(XmlPath, XmlEntity, UserLog);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    return Flag;
        //}
        //#endregion
    }

    public class brCrudRegions : Brl256.brINPC
    {
        public brCrudRegions()
        {
            _oDal = new DalERP.daRegions();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmRegion oEntity = new EdlERP.cmRegion();
                    oEntity.RegionID = Bdl256.fnHelper.ConvertToInt32(dr["RegionID"]);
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
