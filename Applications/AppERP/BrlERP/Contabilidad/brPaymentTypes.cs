using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlERP
{
    public class brPaymentTypes
    {
        #region GetList
        public List<EdlERP.enPaymentType> GetList(string UserLog)
        {
            List<EdlERP.enPaymentType> oEntities = new List<EdlERP.enPaymentType>();
            try
            {
                DalERP.daPaymentTypes oDal = new DalERP.daPaymentTypes();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enPaymentType oEntity = new EdlERP.enPaymentType();
                    oEntity.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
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

    public class brCrudPaymentTypes : Brl256.brINPC
    {
        public brCrudPaymentTypes()
        {
            _oDal = new DalERP.daPaymentTypes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmPaymentType oEntity = new EdlERP.cmPaymentType();
                    oEntity.PayTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PayTypeID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.LimCred = Bdl256.fnHelper.ConvertToBoolean(dr["LimCred"]);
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
