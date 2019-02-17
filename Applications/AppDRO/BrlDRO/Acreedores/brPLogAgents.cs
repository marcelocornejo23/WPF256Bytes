using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO
{
    public class brPLogAgents
    {
        #region GetList
        public List<EdlDRO.enPLogAgent> GetList(string SearchText, bool SearchByID, string UserLog)
        {
            List<EdlDRO.enPLogAgent> oEntities = new List<EdlDRO.enPLogAgent>();
            try
            {
                DalDRO.daPLogAgents oDal = new DalDRO.daPLogAgents();
                DataTable dt = oDal.GetList(SearchText, SearchByID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enPLogAgent oEntity = new EdlDRO.enPLogAgent();
                    oEntity.LogAgentID = Convert.ToInt32(dr["LogAgentID"].ToString());
                    oEntity.Name = dr["LogAgentName"].ToString().Trim();
                    oEntity.CityID = Convert.ToInt32(dr["CityID"].ToString());
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
                    oEntity.PostalCode = dr["PostalCode"].ToString().Trim();
                    oEntity.Address = dr["Address"].ToString().Trim();
                    oEntity.AddressNote = dr["AddressNote"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.Cuit = dr["Cuit"].ToString().Trim();
                    oEntity.Gln = dr["Gln"].ToString().Trim();
                    oEntity.GlnActive = Bdl256.fnHelper.ConvertToBool(dr["GlnActive"]);
                    oEntity.ATypeID = Convert.ToInt32(dr["ATypeID"].ToString());
                    oEntity.ATypeName = dr["ATypeName"].ToString().Trim();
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
    public class brLogAgentSupp
    {
        #region GetList
        public List<EdlDRO.enPLogAgent> GetList(int EntityID, string UserLog)
        {
            List<EdlDRO.enPLogAgent> oEntities = new List<EdlDRO.enPLogAgent>();
            try
            {
                DalDRO.daLogAgentSupp oDal = new DalDRO.daLogAgentSupp();
                DataTable dt = oDal.GetList(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enPLogAgent oEntity = new EdlDRO.enPLogAgent();
                    oEntity.LogAgentID = Convert.ToInt32(dr["LogAgentID"].ToString());
                    oEntity.Name = dr["LogAgentName"].ToString().Trim();
                    oEntity.CityID = Convert.ToInt32(dr["CityID"].ToString());
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
                    oEntity.Address = dr["Address"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.Gln = dr["Gln"].ToString().Trim();
                    oEntity.GlnActive = Bdl256.fnHelper.ConvertToBool(dr["GlnActive"]);
                    oEntity.ATypeID = Bdl256.fnHelper.ConvertToInt32(dr["ATypeID"].ToString());
                    oEntity.ATypeName = dr["ATypeName"].ToString().Trim();
                    oEntity.PostalCode = dr["PostalCode"].ToString().Trim();
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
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

    public class brDocPLogAgents : Brl256.brDocEnt
    {
        public brDocPLogAgents()
        {
            _oDal = new DalDRO.daDocPLogAgents();
        }

        #region GetData
        public override Edl256.cmBaseINPC GetData(string Id, string UserLog)
        {
            EdlDRO.cmPLogAgent oEntity = new EdlDRO.cmPLogAgent();
            try
            {
                string Condition = "LogAgentID=" + Id;
                DataTable dt = _oDal.GetData(Condition, UserLog);
                DataRow dr = dt.Rows[0];
                if (dr != null)
                {
                    oEntity.LogAgentID = Convert.ToInt32(dr["LogAgentID"].ToString());
                    oEntity.Name = dr["LogAgentName"].ToString().Trim();
                    oEntity.CityID = Convert.ToInt32(dr["CityID"].ToString());
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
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
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntity;
        }
        #endregion
    }
    public class brLaboratoriesSupp
    {
        #region GetList
        public List<EdlDRO.AlfaBeta.enLaboratory> GetList(int EntityID, string UserLog)
        {
            List<EdlDRO.AlfaBeta.enLaboratory> oEntities = new List<EdlDRO.AlfaBeta.enLaboratory>();
            try
            {
                DalDRO.daLaboratoriesSupp oDal = new DalDRO.daLaboratoriesSupp();
                DataTable dt = oDal.GetList(EntityID,UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.AlfaBeta.enLaboratory oEntity = new EdlDRO.AlfaBeta.enLaboratory();
                    oEntity.LaboratoryID = Convert.ToInt32(dr["LaboratoryID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.SuppPayID = Bdl256.fnHelper.ConvertToInt32(dr["SuppPayID"]);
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
}