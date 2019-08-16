using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Brl256
{
    public class brRegsKeyBindings
    {
        #region GetData
        public int GetData(Edl256.FullObservableCollection<Edl256.dgKeyBinding> oCollection, int UserID, string UserLog)
        {
            try
            {
                Edl256.FullObservableCollection<Edl256.dgKeyBinding> oEntities = new Edl256.FullObservableCollection<Edl256.dgKeyBinding>();
                Dal256.daKeyBindings oDal = new Dal256.daKeyBindings();
                DataTable dt = oDal.GetData(UserID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    Edl256.dgKeyBinding oEntity = new Edl256.dgKeyBinding();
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
        public int UpdData(Edl256.FullObservableCollection<Edl256.dgKeyBinding> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                Dal256.daKeyBindings oDal = new Dal256.daKeyBindings();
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
