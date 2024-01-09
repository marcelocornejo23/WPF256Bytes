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
        public string UpdData(EdlDRO.cmDispachSerie objReg, string UserLog)
        {
            string RetVal = "";
            DalDRO.Trazabilidad.daDispatchSeries oDal = new DalDRO.Trazabilidad.daDispatchSeries();
            try
            {
                RetVal = oDal.UpdData(objReg.SerialID, objReg.CustomerID, objReg.DocPto, objReg.DocNum, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oDal = null;
            }
            return RetVal;  
        }
        #endregion
    }
}
