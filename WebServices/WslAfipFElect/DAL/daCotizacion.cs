using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WslInt
{
    public class daCotizacions
    {
        #region GetData
        public List<enCotizacion> GetData(string Condition, string UserLog)
        {
            List<enCotizacion> Collection = new List<enCotizacion>();
            try
            {
                string SpName = "[afi].[uspGetCotizaciones]";
                DataTable dt = WslAfipLogin.bdHelper.GetData(Condition, UserLog, SpName);
                foreach (DataRow dr in dt.Rows)
                {
                    enCotizacion Entity = new enCotizacion();
                    Entity.MonId = dr["MonID"].ToString().Trim();
                    Entity.MonCotiz = WslAfipLogin.BaseHelper.ConvertToDecimal(dr["MonCotiz"]);
                    Entity.FchCotiz = WslAfipLogin.BaseHelper.ConvertToDateTime(dr["FchCotiz"]);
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
        public int UpdData(enCotizacion oEntity, string UserLog)
        {
            int Flag = -1;
            try
            {
                string SpName = "[afi].[uspUpdCotizaciones]";
                string XmlEntity = WslAfipLogin.bdHelper.SerializeObjectToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                Flag = WslAfipLogin.bdHelper.UpdData(XmlPath, XmlEntity, UserLog, SpName);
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
