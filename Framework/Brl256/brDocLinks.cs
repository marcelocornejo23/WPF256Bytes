using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Brl256
{
    public class brDocLinks
    {
        #region GetApps
        public List<Edl256.cmDocLink> GetApps(string LinkID, string UserLog)
        {
            List<Edl256.cmDocLink> oEntities = new List<Edl256.cmDocLink>();
            try
            {
                Dal256.daDocLinks oDal = new Dal256.daDocLinks();
                DataTable dt = oDal.GetApps(LinkID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    Edl256.cmDocLink oEntity = new Edl256.cmDocLink();
                    oEntity.LinkID = dr["LinkID"].ToString().Trim();
                    oEntity.DataSource = dr["DataSource"].ToString().Trim();
                    oEntity.DataID = Bdl256.fnHelper.ConvertToInt32(dr["DataID"]);
                    oEntity.FieldName = dr["FieldName"].ToString().Trim();
                    oEntity.UrlAddress = dr["UrlAddress"].ToString().Trim();
                    oEntity.UrlIniLink = dr["UrlAddress"].ToString().Trim();
                    oEntity.UrlNavigate = dr["UrlAddress"].ToString().Trim();
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Header = dr["Header"].ToString().Trim();
                    oEntity.UserGroupID = Bdl256.fnHelper.ConvertToInt32(dr["UserGroupID"]);
                    oEntity.UserProfileID = Bdl256.fnHelper.ConvertToInt32(dr["UserProfileID"]);
                    oEntity.UserLevelID = Bdl256.fnHelper.ConvertToInt32(dr["UserLevelID"]);
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                    oEntity.DocGroupID = Bdl256.fnHelper.ConvertToInt32(dr["DocGroupID"]);
                    oEntity.DocGroupName = dr["DocGroupName"].ToString().Trim();
                    oEntity.Duplicate = Bdl256.fnHelper.ConvertToBool(dr["Duplicate"]);
                    oEntity.DocTypeID = Bdl256.fnHelper.ConvertToInt32(dr["DocTypeID"]);
                    oEntity.DocTypeName = dr["DocTypeName"].ToString().Trim();
                    oEntity.UrlNewLink = dr["UrlNewLink"].ToString().Trim();
                    oEntity.ExpDate = Bdl256.fnHelper.ConvertToDateTime(dr["ExpDate"]);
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

        #region GetDocs
        public List<Edl256.cmDocLink> GetDocs(string LinkID, string UserLog)
        {
            List<Edl256.cmDocLink> oEntities = new List<Edl256.cmDocLink>();
            try
            {
                Dal256.daDocLinks oDal = new Dal256.daDocLinks();
                DataTable dt = oDal.GetDocs(LinkID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    Edl256.cmDocLink oEntity = new Edl256.cmDocLink();
                    oEntity.LinkID = dr["LinkID"].ToString().Trim();
                    oEntity.DataSource = dr["DataSource"].ToString().Trim();
                    oEntity.DataID = Bdl256.fnHelper.ConvertToInt32(dr["DataID"]);
                    oEntity.FieldName = dr["FieldName"].ToString().Trim();
                    oEntity.UrlAddress = dr["UrlAddress"].ToString().Trim();
                    oEntity.UrlIniLink = dr["UrlAddress"].ToString().Trim();
                    oEntity.UrlNavigate = dr["UrlAddress"].ToString().Trim();
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Header = dr["Header"].ToString().Trim();
                    oEntity.UserGroupID = Bdl256.fnHelper.ConvertToInt32(dr["UserGroupID"]);
                    oEntity.UserProfileID = Bdl256.fnHelper.ConvertToInt32(dr["UserProfileID"]);
                    oEntity.UserLevelID = Bdl256.fnHelper.ConvertToInt32(dr["UserLevelID"]);
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                    oEntity.DocGroupID = Bdl256.fnHelper.ConvertToInt32(dr["DocGroupID"]);
                    oEntity.DocGroupName = dr["DocGroupName"].ToString().Trim();
                    oEntity.Duplicate = Bdl256.fnHelper.ConvertToBool(dr["Duplicate"]);
                    oEntity.DocTypeID = Bdl256.fnHelper.ConvertToInt32(dr["DocTypeID"]);
                    oEntity.DocTypeName = dr["DocTypeName"].ToString().Trim();
                    oEntity.UrlNewLink = dr["UrlNewLink"].ToString().Trim();
                    oEntity.ExpDate = Bdl256.fnHelper.ConvertToDateTime(dr["ExpDate"]);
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

        #region GetData
        public List<Edl256.cmDocLink> GetData(string LinkID, int DataID,
            int UserGroupID, int UserProfileID, int UserLevelID, 
            string UserLog)
        {
            List<Edl256.cmDocLink> oEntities = new List<Edl256.cmDocLink>();
            try
            {
                Dal256.daDocLinks oDal = new Dal256.daDocLinks();
                DataTable dt = oDal.GetData(LinkID, DataID, 
                    UserGroupID, UserProfileID, UserLevelID,
                    UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    Edl256.cmDocLink oEntity = new Edl256.cmDocLink();
                    oEntity.LinkID = dr["LinkID"].ToString().Trim();
                    oEntity.DataSource = dr["DataSource"].ToString().Trim();
                    oEntity.DataID = Bdl256.fnHelper.ConvertToInt32(dr["DataID"]);
                    oEntity.FieldName = dr["FieldName"].ToString().Trim();
                    oEntity.UrlAddress = dr["UrlAddress"].ToString().Trim();
                    oEntity.UrlIniLink = dr["UrlAddress"].ToString().Trim();
                    oEntity.UrlNavigate = dr["UrlAddress"].ToString().Trim();
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Header = dr["Header"].ToString().Trim();
                    oEntity.UserGroupID = Bdl256.fnHelper.ConvertToInt32(dr["UserGroupID"]);
                    oEntity.UserProfileID = Bdl256.fnHelper.ConvertToInt32(dr["UserProfileID"]);
                    oEntity.UserLevelID = Bdl256.fnHelper.ConvertToInt32(dr["UserLevelID"]);
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                    oEntity.DocGroupID = Bdl256.fnHelper.ConvertToInt32(dr["DocGroupID"]);
                    oEntity.DocGroupName = dr["DocGroupName"].ToString().Trim();
                    oEntity.Duplicate = Bdl256.fnHelper.ConvertToBool(dr["Duplicate"]);
                    oEntity.DocTypeID = Bdl256.fnHelper.ConvertToInt32(dr["DocTypeID"]);
                    oEntity.DocTypeName = dr["DocTypeName"].ToString().Trim();
                    oEntity.UrlNewLink = dr["UrlNewLink"].ToString().Trim();
                    oEntity.ExpDate = Bdl256.fnHelper.ConvertToDateTime(dr["ExpDate"]);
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

        #region UpdData
        public virtual int UpdData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            int Flag = -1;
            try
            {
                Dal256.daDocLinks oDal = new Dal256.daDocLinks();
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                Flag = oDal.UpdData(XmlPath, XmlEntity, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion

        #region DelData
        public virtual int DelData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            int Flag = -1;
            try
            {
                Dal256.daDocLinks oDal = new Dal256.daDocLinks();
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                Flag = oDal.DelData(XmlPath, XmlEntity, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion
    }
}
