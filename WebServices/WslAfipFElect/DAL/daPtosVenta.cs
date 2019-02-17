using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WslInt
{
    public class daPtosVenta
    {
        #region GetData
        public List<enPtoVenta> GetData(string Condition, string UserLog)
        {
            List<enPtoVenta> Collection = new List<enPtoVenta>();
            try
            {
                string SpName = "[afi].[uspGetPtosVenta]";
                DataTable dt = WslAfipLogin.bdHelper.GetData(Condition, UserLog, SpName);
                foreach (DataRow dr in dt.Rows)
                {
                    enPtoVenta Entity = new enPtoVenta();
                    Entity.Nro = WslAfipLogin.BaseHelper.ConvertToInt32(dr["Nro"]);
                    Entity.Bloqueado = dr["Bloqueado"].ToString().Trim();
                    Entity.EmisionTipo = dr["EmisionTipo"].ToString().Trim();
                    Entity.FchBaja = WslAfipLogin.BaseHelper.ConvertToDateTime(dr["FchBaja"]);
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
        public int UpdData(List<enPtoVenta> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                string SpName = "[afi].[uspUpdPtosVenta]";
                string XmlCollection = WslAfipLogin.bdHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfEnPtoVenta/enPtoVenta";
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
