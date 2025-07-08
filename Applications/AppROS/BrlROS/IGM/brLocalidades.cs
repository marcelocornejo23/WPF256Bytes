using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlROS.IGM
{
    public class brLocalidades
    {
        #region GetList
        public List<EdlROS.IGM.enLocalidades> GetList(string UserLog)
        {
            List<EdlROS.IGM.enLocalidades> oEntities = new List<EdlROS.IGM.enLocalidades>();
            try
            {
                DalROS.IGM.daLocalidades oDal = new DalROS.IGM.daLocalidades();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlROS.IGM.enLocalidades oEntity = new EdlROS.IGM.enLocalidades();
                    oEntity.CodigoLocalidad = Bdl256.fnHelper.ConvertToInt32(dr["CodigoLocalidad"]);
                    oEntity.Descripcion = dr["Descripcion"].ToString().Trim();
                    oEntity.Provincia = dr["Provincia"].ToString().Trim();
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
