using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Brl256
{
    public class brUsers
    {
        #region GetList
        public List<Edl256.edUser> GetList(string UserLog)
        {
            List<Edl256.edUser> oEntities = new List<Edl256.edUser>();
            try
            {
                Dal256.daUsers oDal = new Dal256.daUsers();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    Edl256.edUser oEntity = new Edl256.edUser();
                    oEntity.UserID = Bdl256.fnHelper.ConvertToInt32(dr["UserID"]);
                    oEntity.UserName = dr["UserName"].ToString().Trim();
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

        #region GetData
        public Edl256.cmUser GetData(string UserLog)
        {
            Edl256.cmUser oEntity = new Edl256.cmUser();
            try
            {
                Dal256.daUsers oDal = new Dal256.daUsers();
                DataTable dt = oDal.GetData(UserLog);
                if(dt.Rows.Count>0)
                {
                    DataRow dr=dt.Rows[0];
                    oEntity.UserID = Bdl256.fnHelper.ConvertToInt32(dr["UserID"]);
                    oEntity.UserName = dr["UserName"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBool(dr["Enabled"]);
                    oEntity.OpenMenu = Bdl256.fnHelper.ConvertToBoolean(dr["OpenMenu"]);
                    oEntity.UserGroupID = Bdl256.fnHelper.ConvertToInt32(dr["UserGroupID"]);
                    oEntity.UserProfileID = Bdl256.fnHelper.ConvertToInt32(dr["UserProfileID"]);
                    oEntity.ThemeID = Bdl256.fnHelper.ConvertToInt32(dr["ThemeID"]);
                    oEntity.ThemeSkin = dr["ThemeSkin"].ToString().Trim();
                    oEntity.Resolution = dr["Resolution"].ToString().Trim();
                    oEntity.FormZoom = Bdl256.fnHelper.ConvertToInt32(dr["FormZoom"]);
                    oEntity.DocAdmin = Bdl256.fnHelper.ConvertToBoolean(dr["DocAdmin"]);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntity;
        }
        #endregion

        #region UpdData
        public virtual int UpdData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            int Flag = -1;
            try
            {
                Dal256.daUsers oDal = new Dal256.daUsers();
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
    }
}
