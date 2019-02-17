using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlWPF
{
    public class brRegsKeyBindings
    {
        #region GetData
        public int GetData(Edl256.FullObservableCollection<EdlWPF.dgKeyBinding> oCollection, int UserGroupID, int UserID, string UserLog)
        {
            try
            {
                Edl256.FullObservableCollection<EdlWPF.dgKeyBinding> oEntities = new Edl256.FullObservableCollection<EdlWPF.dgKeyBinding>();
                DalWPF.daKeyBindings oDal = new DalWPF.daKeyBindings();
                DataTable dt = oDal.GetData(UserGroupID, UserID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.dgKeyBinding oEntity = new EdlWPF.dgKeyBinding();
                    oEntity.UserGroupID = Bdl256.fnHelper.ConvertToInt32(dr["UserGroupID"]);
                    oEntity.UserID = Bdl256.fnHelper.ConvertToInt32(dr["UserID"]);
                    oEntity.KeyGesture = dr["KeyGesture"].ToString().Trim();
                    oEntity.WriteText = dr["WriteText"].ToString().Trim();
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.KeyGesture));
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
        public int UpdData(Edl256.FullObservableCollection<EdlWPF.dgKeyBinding> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                DalWPF.daKeyBindings oDal = new DalWPF.daKeyBindings();
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfDgKeyBinding/dgKeyBinding";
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
