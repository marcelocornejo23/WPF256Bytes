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
    }
}
