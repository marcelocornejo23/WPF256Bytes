using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlROS.IGM
{
    public class brProvincias
    {
        #region GetList
        public List<EdlROS.IGM.enProvincias> GetList(string UserLog)
        {
            List<EdlROS.IGM.enProvincias> oEntities = new List<EdlROS.IGM.enProvincias>();
            try
            {
                DalROS.IGM.daProvincias oDal = new DalROS.IGM.daProvincias();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlROS.IGM.enProvincias oEntity = new EdlROS.IGM.enProvincias();
                    oEntity.CodigoProvincia = Bdl256.fnHelper.ConvertToInt32(dr["CodigoProvincia"]);
                    oEntity.Descripcion = dr["Descripcion"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntities.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntities;
        }
        #endregion
    }
}
