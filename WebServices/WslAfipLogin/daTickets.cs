using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WslAfipLogin
{
    public class daTickets
    {
        #region GetTickets
        public enTicket GetTickets(string Service, bool Testing, string UserLog)
        {
            enTicket enTA = new enTicket();
            try
            {
                string SpName = "[afi].[uspGetTickets]";
                DataTable dt = bdHelper.GetTicket(Service, Testing, UserLog, SpName);
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    enTA.Service = dr["Service"].ToString().Trim();
                    enTA.GenDate = BaseHelper.ConvertToDateTime(dr["GenDate"]);
                    enTA.ExpDate = BaseHelper.ConvertToDateTime(dr["ExpDate"]);
                    enTA.Sign = dr["Sign"].ToString().Trim();
                    enTA.Token = dr["Token"].ToString().Trim();
                    enTA.Testing = BaseHelper.ConvertToBool(dr["Testing"]);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return enTA;
        }
        #endregion

        #region UpdTickets
        public int UpdTickets(enTicket oEntity, string UserLog)
        {
            int Flag = -1;
            try
            {
                string SpName = "[afi].[uspUpdTickets]";
                string XmlEntity = bdHelper.SerializeObjectToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                Flag = bdHelper.UpdData(XmlPath, XmlEntity, UserLog, SpName);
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
