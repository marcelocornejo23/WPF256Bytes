using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;


namespace BrlDRO
{
    public class brProductGroups
    {
        #region GetList
        public List<EdlERP.enEntityGroup> GetList(string UserLog)
        {
            List<EdlERP.enEntityGroup> oEntities = new List<EdlERP.enEntityGroup>();
            try
            {
                DalDRO.daProductGroups oDal = new DalDRO.daProductGroups();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enEntityGroup oEntity = new EdlERP.enEntityGroup();
                    oEntity.GroupID = Convert.ToInt32(dr["GroupID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.GroupTypeName = dr["GroupTypeName"].ToString().Trim();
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

    public class brCrudProductGroups : Brl256.brINPC
    {
        public brCrudProductGroups()
        {
            _oDal = new DalDRO.daProductGroups();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmEntityGroup oEntity = new EdlERP.cmEntityGroup();
                    oEntity.GroupID = Convert.ToInt32(dr["GroupID"].ToString());
                    oEntity.GroupTypeID = Convert.ToInt32(dr["GroupTypeID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.GroupTypeName = dr["GroupTypeName"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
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

        #region GetDetail
        public void GetDetail(EdlDRO.cmCrudProductGroup Entity, string UserLog)
        {
            try
            {
                Entity.ResetList();
                Edl256.FullObservableCollection<EdlERP.dgEntityGroup> oGroups = new Edl256.FullObservableCollection<EdlERP.dgEntityGroup>();
                Edl256.FullObservableCollection<EdlERP.dgEntityGroup> oEntities = new Edl256.FullObservableCollection<EdlERP.dgEntityGroup>();
                Edl256.FullObservableCollection<EdlERP.dgEntityGroup> oLaboratories = new Edl256.FullObservableCollection<EdlERP.dgEntityGroup>();
                Edl256.FullObservableCollection<EdlERP.dgEntityGroup> oDrugs = new Edl256.FullObservableCollection<EdlERP.dgEntityGroup>();
                DalDRO.daProductGroups oDal = new DalDRO.daProductGroups();
                DataTable dt = oDal.GetDetail(Entity.GroupID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgEntityGroup oEntity = new EdlERP.dgEntityGroup();
                    if (dr["GroupName"].ToString().Trim() != "PRODUCTOS" 
                        & dr["GroupName"].ToString().Trim() != "LABORATORIOS" 
                        & dr["GroupName"].ToString().Trim() != "DROGAS")
                    {
                        oEntity.GroupName = dr["GroupName"].ToString().Trim();
                        oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                        oEntity.EntityName = dr["EntityName"].ToString().Trim();
                        oEntity.Exclude = Bdl256.fnHelper.ConvertToBoolean(dr["Exclude"]);
                        oEntity.Include = Bdl256.fnHelper.ConvertToBoolean(dr["Include"]);
                        oGroups.Add(oEntity);
                    }
                }
                Entity.Groups.AddRange(oGroups.OrderBy(x => x.OrdNum).ThenBy(x => x.GroupName).ThenBy(x => x.EntityName));
                string groupname = "";
                int alternationindex = 1;
                for (int i = 0; i < Entity.Groups.Count; i++)
                {
                    if (Entity.Groups[i].GroupName != groupname)
                    {
                        groupname = Entity.Groups[i].GroupName;
                        alternationindex = alternationindex == 0 ? 1 : 0;
                    }
                    Entity.Groups[i].AlternationIndex = alternationindex;
                }
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgEntityGroup oEntity = new EdlERP.dgEntityGroup();
                    if (dr["GroupName"].ToString().Trim() == "PRODUCTOS")
                    {
                        oEntity.GroupName = dr["GroupName"].ToString().Trim();
                        oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                        oEntity.EntityName = dr["EntityName"].ToString().Trim();
                        oEntity.Exclude = Bdl256.fnHelper.ConvertToBoolean(dr["Exclude"]);
                        oEntity.Include = Bdl256.fnHelper.ConvertToBoolean(dr["Include"]);
                        oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                        oEntities.Add(oEntity);
                    }
                }
                Entity.Entities.AddRange(oEntities.OrderBy(x => x.EntityName));
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgEntityGroup oEntity = new EdlERP.dgEntityGroup();
                    if (dr["GroupName"].ToString().Trim() == "LABORATORIOS")
                    {
                        oEntity.GroupName = dr["GroupName"].ToString().Trim();
                        oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                        oEntity.EntityName = dr["EntityName"].ToString().Trim();
                        oEntity.Exclude = Bdl256.fnHelper.ConvertToBoolean(dr["Exclude"]);
                        oEntity.Include = Bdl256.fnHelper.ConvertToBoolean(dr["Include"]);
                        oLaboratories.Add(oEntity);
                    }
                }
                Entity.Laboratories.AddRange(oLaboratories.OrderBy(x => x.EntityName));
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgEntityGroup oEntity = new EdlERP.dgEntityGroup();
                    if (dr["GroupName"].ToString().Trim() == "DROGAS")
                    {
                        oEntity.GroupName = dr["GroupName"].ToString().Trim();
                        oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                        oEntity.EntityName = dr["EntityName"].ToString().Trim();
                        oEntity.Exclude = Bdl256.fnHelper.ConvertToBoolean(dr["Exclude"]);
                        oEntity.Include = Bdl256.fnHelper.ConvertToBoolean(dr["Include"]);
                        oDrugs.Add(oEntity);
                    }
                }
                Entity.Drugs.AddRange(oDrugs.OrderBy(x => x.EntityName));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region AddData
        public new string AddData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            string RetVal = "";
            DalDRO.daProductGroups oDal = new DalDRO.daProductGroups();
            try
            {
                EdlERP.cmCrudEntityGroup oEnt = (EdlERP.cmCrudEntityGroup)oEntity;
                oEnt.SetDetail();
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathGroupsDetail = XmlPath + "/Detail/dgEntityGroup";
                RetVal = oDal.AddData(XmlPath, XmlEntity,
                    XmlPathGroupsDetail, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oDal = null;
            }
            return RetVal;
        }
        #endregion

        #region UpdData
        public new int UpdData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            int Flag = -1;
            DalDRO.daProductGroups oDal = new DalDRO.daProductGroups();
            try
            {
                EdlERP.cmCrudEntityGroup oEnt = (EdlERP.cmCrudEntityGroup)oEntity;
                oEnt.SetDetail();
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathGroupsDetail = XmlPath + "/Detail/dgEntityGroup";
                Flag = oDal.UpdData(XmlPath, XmlEntity,
                    XmlPathGroupsDetail, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oDal = null;
            }
            return Flag;
        }
        #endregion
    }
}
