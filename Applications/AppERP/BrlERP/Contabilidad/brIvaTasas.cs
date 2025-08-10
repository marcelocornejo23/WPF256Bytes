using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlERP
{
    public class brIvaTasaTypes
    {
        #region GetList
        public List<EdlERP.enIvaTasaType> GetList(string UserLog)
        {
            List<EdlERP.enIvaTasaType> oEntities = new List<EdlERP.enIvaTasaType>();
            try
            {
                DalERP.daIvaTasaTypes oDal = new DalERP.daIvaTasaTypes();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enIvaTasaType oEntity = new EdlERP.enIvaTasaType();
                    oEntity.IvaTypeID = Bdl256.fnHelper.ConvertToInt32(dr["IvaTypeID"]);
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
    public class brIvaTasas
    {
        #region GetList
        public List<EdlERP.enIvaTasa> GetList(int TaxGroupID)
        {
            List<EdlERP.enIvaTasa> oEntities = new List<EdlERP.enIvaTasa>();
            try
            {
                DalERP.daIvaTasas oDal = new DalERP.daIvaTasas();
                DataTable dt = oDal.GetList(TaxGroupID);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enIvaTasa oEntity = new EdlERP.enIvaTasa();
                    oEntity.IvaTasaID = Bdl256.fnHelper.ConvertToInt32(dr["IvaTasaID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Tasa = Bdl256.fnHelper.ConvertToDecimal(dr["Tasa"]);
                    oEntity.IvaTypeID = Bdl256.fnHelper.ConvertToInt32(dr["IvaTypeID"]);
                    oEntity.IvaTypeName = dr["IvaTypeName"].ToString().Trim();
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

    public class brCrudIvaTasas : Brl256.brINPC
    {
        public brCrudIvaTasas()
        {
            _oDal = new DalERP.daIvaTasas();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmIvaTasa oEntity = new EdlERP.cmIvaTasa();
                    oEntity.IvaTasaID = Bdl256.fnHelper.ConvertToInt32(dr["IvaTasaID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Tasa = Bdl256.fnHelper.ConvertToDecimal(dr["Tasa"]);
                    oEntity.ActiveSal = Bdl256.fnHelper.ConvertToBool(dr["ActiveSal"]);
                    oEntity.ActivePur = Bdl256.fnHelper.ConvertToBool(dr["ActivePur"]);
                    oEntity.IvaTypeID = Bdl256.fnHelper.ConvertToInt32(dr["IvaTypeID"]);
                    oEntity.IvaTypeName = dr["IvaTypeName"].ToString().Trim();
                    oEntity.IvaBookGral = Bdl256.fnHelper.ConvertToBool(dr["IvaBookGral"]);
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
