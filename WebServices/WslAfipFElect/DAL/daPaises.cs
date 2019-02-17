using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WslInt
{
    public class daPaises
    {
        #region GetData
        public List<enPaisTipo> GetData(string Condition, string UserLog)
        {
            List<enPaisTipo> Collection = new List<enPaisTipo>();
            try
            {
                string SpName = "[afi].[uspGetPaises]";
                DataTable dt = WslAfipLogin.bdHelper.GetData(Condition, UserLog, SpName);
                foreach (DataRow dr in dt.Rows)
                {
                    enPaisTipo Entity = new enPaisTipo();
                    Entity.Id = WslAfipLogin.BaseHelper.ConvertToInt32(dr["Id"]);
                    Entity.Desc = dr["Desc"].ToString().Trim();
                    Collection.Add(Entity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Collection;
        }
        #endregion

        #region UpdData
        public int UpdData(List<enPaisTipo> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                string SpName = "[afi].[uspUpdPaises]";
                string XmlCollection = WslAfipLogin.bdHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfEnPaisTipo/enPaisTipo";
                Flag = WslAfipLogin.bdHelper.UpdCollection(XmlPath, XmlCollection, UserLog, SpName);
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
