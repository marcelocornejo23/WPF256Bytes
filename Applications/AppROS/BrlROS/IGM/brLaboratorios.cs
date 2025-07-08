using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlROS.IGM
{
    public class brLaboratorios
    {
        #region GetList
        public List<EdlROS.IGM.enLaboratorios> GetList(string UserLog)
        {
            List<EdlROS.IGM.enLaboratorios> oEntities = new List<EdlROS.IGM.enLaboratorios>();
            try
            {
                DalROS.IGM.daLaboratorios oDal = new DalROS.IGM.daLaboratorios();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlROS.IGM.enLaboratorios oEntity = new EdlROS.IGM.enLaboratorios();
                    oEntity.CodigoLaboratorio = Bdl256.fnHelper.ConvertToInt32(dr["CodigoLaboratorio"]);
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
