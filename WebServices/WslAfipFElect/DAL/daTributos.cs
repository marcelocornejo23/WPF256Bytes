using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WslInt
{
    public class daTributos
    {
        #region GetData
        public List<enTributoTipo> GetData(string Condition, string UserLog)
        {
            List<enTributoTipo> Collection = new List<enTributoTipo>();
            try
            {
                string SpName = "[afi].[uspGetTributos]";
                DataTable dt = WslAfipLogin.bdHelper.GetData(Condition, UserLog, SpName);
                foreach (DataRow dr in dt.Rows)
                {
                    enTributoTipo Entity = new enTributoTipo();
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
        public int UpdData(List<enTributoTipo> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                string SpName = "[afi].[uspUpdTributos]";
                string XmlCollection = WslAfipLogin.bdHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfEnTributoTipo/enTributoTipo";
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
