using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlDRO.Trazabilidad
{
    public class brDispatchSeries
    {
        #region UpdData
        public void UpdData(EdlDRO.cmDispachSerie objReg, string UserLog)
        {
            DalDRO.Trazabilidad.daDispatchSeries oDal = new DalDRO.Trazabilidad.daDispatchSeries();
            try
            {
                int Flag = oDal.UpdData(objReg.SerialID, objReg.DocPto, objReg.DocNum, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oDal = null;
            }
        }
        #endregion
    }
}
