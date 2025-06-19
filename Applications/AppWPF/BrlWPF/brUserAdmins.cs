using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlWPF
{
    public class brRegsUserGroupAdmins
    {
        #region GetData
        public void GetData(EdlWPF.rgUserGroupAdmin oData, string UserLog)
        {
            try
            {
                List<EdlWPF.dgUserGroupAdmin> oEntities = new List<EdlWPF.dgUserGroupAdmin>();
                DalWPF.daUserGroupAdmins oDal = new DalWPF.daUserGroupAdmins();
                DataTable dt = oDal.GetData(oData.UserID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.dgUserGroupAdmin oEntity = new EdlWPF.dgUserGroupAdmin();
                    oEntity.UserID = Bdl256.fnHelper.ConvertToInt32(dr["UserID"]);
                    oEntity.UserGroupID = Bdl256.fnHelper.ConvertToInt32(dr["UserGroupID"]);
                    oEntity.UserGroupName = dr["UserGroupName"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntities.Add(oEntity);
                }
                oData.UserGroupAdmins.Clear();
                oData.UserGroupAdmins.AddRange(oEntities.OrderBy(x => x.UserGroupID));
                oEntities = null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region UpdData
        public int UpdData(Edl256.FullObservableCollection<EdlWPF.dgUserGroupAdmin> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                DalWPF.daUserGroupAdmins oDal = new DalWPF.daUserGroupAdmins();
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfDgUserGroupAdmin/dgUserGroupAdmin";
                Flag = oDal.UpdData(XmlPath, XmlCollection, UserLog);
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
