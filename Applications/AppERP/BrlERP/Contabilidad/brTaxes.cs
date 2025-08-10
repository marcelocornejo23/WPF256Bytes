using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlERP
{
    public class brTaxes
    {
        #region GetList
        public List<EdlERP.enTaxes> GetList(int TaxGroupID, int TaxTypeID)
        {
            List<EdlERP.enTaxes> oEntities = new List<EdlERP.enTaxes>();
            try
            {
                DalERP.daTaxes oDal = new DalERP.daTaxes();
                DataTable dt = oDal.GetList(TaxGroupID,TaxTypeID);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enTaxes oEntity = new EdlERP.enTaxes();
                    oEntity.TaxID = Bdl256.fnHelper.ConvertToInt32(dr["TaxID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.ShortName = dr["ShortName"].ToString().Trim();
                    oEntity.TaxTypeID = Bdl256.fnHelper.ConvertToInt32(dr["TaxTypeID"]);
                    oEntity.General = Bdl256.fnHelper.ConvertToBool(dr["General"]);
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

    public class brCrudTaxes : Brl256.brINPC
    {
        public brCrudTaxes()
        {
            _oDal = new DalERP.daTaxes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmTaxes oEntity = new EdlERP.cmTaxes();
                    oEntity.TaxID = Bdl256.fnHelper.ConvertToInt32(dr["TaxID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.ShortName = dr["ShortName"].ToString().Trim();
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.TaxTypeID = Bdl256.fnHelper.ConvertToInt32(dr["TaxTypeID"]);
                    oEntity.TaxGroupID = Bdl256.fnHelper.ConvertToInt32(dr["TaxGroupID"]);
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.General = Bdl256.fnHelper.ConvertToBool(dr["General"]);
                    oEntity.ProvinceID = Bdl256.fnHelper.ConvertToInt32(dr["ProvinceID"]);
                    oEntity.Comprobante = dr["Comprobante"].ToString().Trim();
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
