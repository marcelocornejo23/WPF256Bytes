using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO
{
    public class brSAgents
    {
        #region GetList
        public List<EdlDRO.enAgent> GetList(string SearchText, bool SearchByID, string UserLog)
        {
            List<EdlDRO.enAgent> oEntities = new List<EdlDRO.enAgent>();
            try
            {
                DalDRO.daSAgents oDal = new DalDRO.daSAgents();
                DataTable dt = oDal.GetList(SearchText, SearchByID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enAgent oEntity = new EdlDRO.enAgent();
                    oEntity.AgentID = Convert.ToInt32(dr["AgentID"].ToString());
                    oEntity.AgentName = dr["AgentName"].ToString().Trim();
                    oEntity.CityID = Convert.ToInt32(dr["CityID"].ToString());
                    oEntity.AgentCityName = dr["CityName"].ToString().Trim();
                    oEntity.AgentProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.AgentPostalCode = dr["PostalCode"].ToString().Trim();
                    oEntity.AgentAddress = dr["Address"].ToString().Trim();
                    oEntity.AgentAddressNote = dr["AddressNote"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.AgentCuit = dr["Cuit"].ToString().Trim();
                    oEntity.AgentGln = dr["Gln"].ToString().Trim();
                    oEntity.GlnActive = Bdl256.fnHelper.ConvertToBool(dr["GlnActive"]);
                    oEntity.ATypeID = Convert.ToInt32(dr["ATypeID"].ToString());
                    oEntity.AgentTypeName = dr["ATypeName"].ToString().Trim();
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

    public class brAgentsCust
    {
        #region GetList
        public List<EdlDRO.enAgent> GetList(int EntityID, int AgentID, string UserLog)
        {
            List<EdlDRO.enAgent> oEntities = new List<EdlDRO.enAgent>();
            try
            {
                DalDRO.daAgentsCust oDal = new DalDRO.daAgentsCust();
                DataTable dt = oDal.GetList(EntityID, AgentID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enAgent oEntity = new EdlDRO.enAgent();
                    oEntity.AgentID = Convert.ToInt32(dr["AgentID"].ToString());
                    oEntity.AgentName = dr["AgentName"].ToString().Trim();
                    oEntity.CityID = Convert.ToInt32(dr["CityID"].ToString());
                    oEntity.AgentCityName = dr["CityName"].ToString().Trim();
                    oEntity.AgentProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.AgentAddress = dr["Address"].ToString().Trim();
                    oEntity.AgentAddressNote = dr["AddressNote"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.AgentCuit = dr["Cuit"].ToString().Trim();
                    oEntity.AgentGln = dr["Gln"].ToString().Trim();
                    oEntity.GlnActive = Bdl256.fnHelper.ConvertToBool(dr["GlnActive"]);
                    oEntity.ATypeID = Convert.ToInt32(dr["ATypeID"].ToString());
                    oEntity.AgentTypeName = dr["ATypeName"].ToString().Trim();
                    oEntity.AgentPostalCode = dr["PostalCode"].ToString().Trim();
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                    oEntity.ExcepVentas = Bdl256.fnHelper.ConvertToBool(dr["ExcepVentas"]);
                    oEntity.ExcepDevVtas = Bdl256.fnHelper.ConvertToBool(dr["ExcepDevVtas"]);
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

    public class brDocSAgents: Brl256.brDocEnt
    {
        public brDocSAgents()
        {
            _oDal = new DalDRO.daDocSAgents();
        }

        #region GetData
        public override Edl256.cmBaseINPC GetData(string Id, string UserLog)
        {
            EdlDRO.cmSAgent oEntity = new EdlDRO.cmSAgent();
            try
            {
                string Condition = "AgentID=" + Id;
                DataTable dt = _oDal.GetData(Condition, UserLog);
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    if (dr != null)
                    {
                        oEntity.AgentID = Convert.ToInt32(dr["AgentID"].ToString());
                        oEntity.Name = dr["AgentName"].ToString().Trim();
                        oEntity.CityID = Convert.ToInt32(dr["CityID"].ToString());
                        oEntity.CityName = dr["CityName"].ToString().Trim();
                        oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                        oEntity.CityPostalCode = dr["CityPostalCode"].ToString().Trim();
                        oEntity.PostalCode = dr["PostalCode"].ToString().Trim();
                        oEntity.AddressStreet = dr["AddressStreet"].ToString().Trim();
                        oEntity.AddressNumber = dr["AddressNumber"].ToString().Trim();
                        oEntity.AddressFloor = Bdl256.fnHelper.ConvertToInt32(dr["AddressFloor"]);
                        oEntity.AddressNote = dr["AddressNote"].ToString().Trim();
                        oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                        oEntity.Cuit = dr["Cuit"].ToString().Trim();
                        oEntity.IvaID = Convert.ToInt32(dr["IvaID"].ToString());
                        oEntity.Gln = dr["Gln"].ToString().Trim();
                        oEntity.GlnActive = Bdl256.fnHelper.ConvertToBool(dr["GlnActive"]);
                        oEntity.ATypeID = Convert.ToInt32(dr["ATypeID"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntity;
        }
        #endregion
    }
}