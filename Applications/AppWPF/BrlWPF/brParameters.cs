using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlWPF
{
    public class brParameters : Brl256.brParameters
    {
        public brParameters()
        {
            _oDal = new DalWPF.daParameters();
        }

        #region GetParameters
        public override Edl256.enParameters GetParameters(string Condition)
        {
            Edl256.enParameters oEntity = new Edl256.enParameters();
            try
            {
                DataTable dt = _oDal.GetParameters(Condition);
                if (dt.Rows.Count > 0)
                {
                    DataRow dp = dt.Rows[0];
                    oEntity.SRVFileName = dp["SRVFileName"].ToString().Trim();
                    oEntity.SRVFilePath = dp["SRVFilePath"].ToString().Trim();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntity;
        }
        #endregion
    }
}
