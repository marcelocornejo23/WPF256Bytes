using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlDRO.Ventas
{
    public class brDocForms
    {
        #region GetList
        public List<EdlDRO.enDocForm> GetList(string UserLog)
        {
            List<EdlDRO.enDocForm> oEntities = new List<EdlDRO.enDocForm>();
            try
            {
                DalDRO.Ventas.daDocForms oDal = new DalDRO.Ventas.daDocForms();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enDocForm oEntity = new EdlDRO.enDocForm();
                    oEntity.DocFormID = Bdl256.fnHelper.ConvertToInt32(dr["DocFormID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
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
