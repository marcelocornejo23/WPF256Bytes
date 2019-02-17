using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WslInt
{
    public class daCbteTipos
    {
        #region GetData
        public List<enCbteTipo> GetData(string Condition, string UserLog)
        {
            List<enCbteTipo> Collection = new List<enCbteTipo>();
            try
            {
                string SpName = "[afi].[uspGetCbteTipos]";
                DataTable dt = WslAfipLogin.bdHelper.GetData(Condition, UserLog, SpName);
                foreach (DataRow dr in dt.Rows)
                {
                    enCbteTipo Entity = new enCbteTipo();
                    Entity.Id = WslAfipLogin.BaseHelper.ConvertToInt32(dr["Id"]);
                    Entity.Desc = dr["Desc"].ToString().Trim();
                    Entity.FchDesde = WslAfipLogin.BaseHelper.ConvertToDateTime(dr["FchDesde"]);
                    Entity.FchHasta = WslAfipLogin.BaseHelper.ConvertToDateTime(dr["FchHasta"]);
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
        public int UpdData(List<enCbteTipo> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                string SpName = "[afi].[uspUpdCbteTipos]";
                string XmlCollection = WslAfipLogin.bdHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfEnCbteTipo/enCbteTipo";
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
