using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlDRO.ObrasSociales
{
    public class brMembers
    {
        #region GetList
        public List<EdlDRO.ObrasSociales.enMember> GetList(string SearchText, bool SearchByID, string UserLog)
        {
            List<EdlDRO.ObrasSociales.enMember> oEntities = new List<EdlDRO.ObrasSociales.enMember>();
            try
            {
                DalDRO.ObrasSociales.daMembers oDal = new DalDRO.ObrasSociales.daMembers();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.ObrasSociales.enMember oEntity = new EdlDRO.ObrasSociales.enMember();
                    oEntity.MemberID = Bdl256.fnHelper.ConvertToInt32(dr["MemberID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.MembCode = dr["MembCode"].ToString().Trim();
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

    public class brCrudMembers : Brl256.brINPC
    {
        public brCrudMembers()
        {
            _oDal = new DalDRO.ObrasSociales.daMembers();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.ObrasSociales.cmMember oEntity = new EdlDRO.ObrasSociales.cmMember();
                    oEntity.MemberID = Bdl256.fnHelper.ConvertToInt32(dr["MemberID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.MembCode = dr["MembCode"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.Cuil = dr["Cuil"].ToString().Trim();
                    oEntity.Dni = dr["Dni"].ToString().Trim();
                    oEntity.AddressStreet = dr["AddressStreet"].ToString().Trim();
                    oEntity.AddressNumber = dr["AddressNumber"].ToString().Trim();
                    oEntity.AddressFloor = Bdl256.fnHelper.ConvertToInt32(dr["AddressFloor"]);
                    oEntity.AddressNote = dr["AddressNote"].ToString().Trim();
                    oEntity.CityID = Bdl256.fnHelper.ConvertToInt32(dr["CityID"]);
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.CityPostalCode = dr["CityPostalCode"].ToString().Trim();
                    oEntity.PostalCode = dr["PostalCode"].ToString().Trim();
                    oEntity.Email = dr["Email"].ToString().Trim();
                    oEntity.Phone = dr["Phone"].ToString().Trim();
                    oEntity.WhatsApp = dr["WhatsApp"].ToString().Trim();
                    oEntity.Contact = dr["Contact"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.DiagnoseID = Bdl256.fnHelper.ConvertToInt32(dr["DiagnoseID"]);
                    oEntity.PhysicianID = Bdl256.fnHelper.ConvertToInt32(dr["PhysicianID"]);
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
