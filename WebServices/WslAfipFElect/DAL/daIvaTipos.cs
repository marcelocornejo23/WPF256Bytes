using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WslInt
{
    public class daIvaTipos
    {
        #region GetData
        public List<enIvaTipo> GetData(string Condition, string UserLog)
        {
            List<enIvaTipo> Collection = new List<enIvaTipo>();
            try
            {
                string SpName = "[afi].[uspGetIvaTipos]";
                DataTable dt = WslAfipLogin.bdHelper.GetData(Condition, UserLog, SpName);
                foreach (DataRow dr in dt.Rows)
                {
                    enIvaTipo Entity = new enIvaTipo();
                    Entity.Id = dr["Id"].ToString().Trim();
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
        public int UpdData(List<enIvaTipo> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                string SpName = "[afi].[uspUpdIvaTipos]";
                string XmlCollection = WslAfipLogin.bdHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfEnIvaTipo/enIvaTipo";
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
