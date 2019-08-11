using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlERP
{
    public class brProvinces
    {
        #region GetList
        public List<EdlERP.enProvince> GetList(string UserLog)
        {
            List<EdlERP.enProvince> oEntities = new List<EdlERP.enProvince>();
            try
            {
                DalERP.daProvinces oDal = new DalERP.daProvinces();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enProvince oEntity = new EdlERP.enProvince();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString();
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
        //        DalERP.daProvinces oDal = new DalERP.daProvinces();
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

    public class brCrudProvinces : Brl256.brINPC
    {
        public brCrudProvinces()
        {
            _oDal = new DalERP.daProvinces();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmProvince oEntity = new EdlERP.cmProvince();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString();
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.RegionID = Bdl256.fnHelper.ConvertToInt32(dr["RegionID"]);
                    oEntity.RegionName = dr["RegionName"].ToString().Trim();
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
