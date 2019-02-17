using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WslInt
{
    public class daConceptoTipos
    {
        #region GetData
        public List<enConceptoTipo> GetData(string Condition, string UserLog)
        {
            List<enConceptoTipo> Collection = new List<enConceptoTipo>();
            try
            {
                string SpName = "[afi].[uspGetConceptoTipos]";
                DataTable dt = WslAfipLogin.bdHelper.GetData(Condition, UserLog, SpName);
                foreach (DataRow dr in dt.Rows)
                {
                    enConceptoTipo Entity = new enConceptoTipo();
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
        public int UpdData(List<enConceptoTipo> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                string SpName = "[afi].[uspUpdConceptoTipos]";
                string XmlCollection = WslAfipLogin.bdHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfEnConceptoTipo/enConceptoTipo";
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
