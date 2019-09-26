using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Brl256
{
    public class brAfipFCE
    {
        #region GetValid
        public bool GetValid(string Cuit, DateTime Fecha, decimal Importe, string UserLog)
        {
            bool RetVal = false;
            Dal256.daAfipFCE oDal = new Dal256.daAfipFCE();
            try
            {
                RetVal = oDal.GetValid(Cuit, Fecha, Importe, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region GetOpcionales
        public List<Edl256.enFCEOpcionales> GetOpcionales(string UserLog)
        {
            List<Edl256.enFCEOpcionales> oCollection = new List<Edl256.enFCEOpcionales>();
            Dal256.daAfipFCE oDal = new Dal256.daAfipFCE();
            try
            {
                DataTable dt = oDal.GetOpcionales(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    Edl256.enFCEOpcionales oEntity = new Edl256.enFCEOpcionales();
                    oEntity.id = dr["id"].ToString().Trim();
                    oEntity.valor = dr["valor"].ToString().Trim();
                    oCollection.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection;
        }
        #endregion
    }
}
