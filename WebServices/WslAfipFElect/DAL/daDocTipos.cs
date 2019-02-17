using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WslInt
{
    public class daDocTipos
    {
        #region GetData
        public List<enDocTipo> GetData(string Condition, string UserLog)
        {
            List<enDocTipo> Collection = new List<enDocTipo>();
            try
            {
                string SpName = "[afi].[uspGetDocTipos]";
                DataTable dt = WslAfipLogin.bdHelper.GetData(Condition, UserLog, SpName);
                foreach (DataRow dr in dt.Rows)
                {
                    enDocTipo Entity = new enDocTipo();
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
        public int UpdData(List<enDocTipo> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                string SpName = "[afi].[uspUpdDocTipos]";
                string XmlCollection = WslAfipLogin.bdHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfEnDocTipo/enDocTipo";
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
