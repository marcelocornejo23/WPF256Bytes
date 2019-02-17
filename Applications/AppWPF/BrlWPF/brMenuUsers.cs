using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlWPF
{
    public class brRegsMenuUsers
    {
        #region GetData
        public int GetData(List<EdlWPF.dgMenuUser> oCollection, int UserGroupID, int UserID, string UserLog)
        {
            try
            {
                List<EdlWPF.dgMenuUser> oEntities = new List<EdlWPF.dgMenuUser>();
                DalWPF.daMenuUsers oDal = new DalWPF.daMenuUsers();
                DataTable dt = oDal.GetData(UserGroupID, UserID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.dgMenuUser oEntity = new EdlWPF.dgMenuUser();
                    oEntity.UserGroupID = Bdl256.fnHelper.ConvertToInt32(dr["UserGroupID"]);
                    oEntity.UserID = Bdl256.fnHelper.ConvertToInt32(dr["UserID"]);
                    oEntity.PadID = Bdl256.fnHelper.ConvertToInt32(dr["PadID"]);
                    oEntity.PadOrdNum = Bdl256.fnHelper.ConvertToInt32(dr["PadOrdNum"]);
                    oEntity.PadName = dr["PadName"].ToString().Trim();
                    oEntity.MenuID = Bdl256.fnHelper.ConvertToInt32(dr["MenuID"]);
                    oEntity.MenuName = dr["MenuName"].ToString().Trim();
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                    oEntity.IsShortCut = Bdl256.fnHelper.ConvertToBool(dr["IsShortCut"]);
                    oEntity.OrderUs = Bdl256.fnHelper.ConvertToInt32(dr["OrderUs"]);
                    oEntity.IsOpen = Bdl256.fnHelper.ConvertToBool(dr["IsOpen"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.PadOrdNum).ThenBy(x => x.OrdNum));
                int padid = 0;
                int alternationindex = 1;
                for (int i = 0; i < oCollection.Count; i++)
                {
                    if (oCollection[i].PadID != padid)
                    {
                        padid = oCollection[i].PadID;
                        alternationindex = alternationindex == 0 ? 1 : 0;
                    }
                    oCollection[i].AlternationIndex = alternationindex;
                }
                oEntities = null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection.Count;
        }
        #endregion

        #region UpdData
        public int UpdData(List<EdlWPF.dgMenuUser> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                DalWPF.daMenuUsers oDal = new DalWPF.daMenuUsers();
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfDgMenuUser/dgMenuUser";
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
