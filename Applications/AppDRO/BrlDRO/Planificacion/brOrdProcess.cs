using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Planificacion
{
    public class brOrdProcess
    {
        public event ErrorEventHandler ErrorEvent;
        public delegate void ErrorEventHandler(object sender, Brl256.ErrorEventArgs e);

        #region GetOrdInvTypes
        public void GetOrdInvTypes(EdlDRO.Planificacion.cmOrdProcess objPro, string UserLog)
        {
            DalDRO.Planificacion.daOrdProcess oDal = new DalDRO.Planificacion.daOrdProcess();
            try
            {
                List<EdlDRO.Planificacion.dgOrdInvTypes> oCollection = new List<EdlDRO.Planificacion.dgOrdInvTypes>();
                DataTable dt = oDal.GetOrdInvTypes(Bdl256.fnHelper.DateToYYYYMMDD(objPro.DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(objPro.DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Planificacion.dgOrdInvTypes oEntity = new EdlDRO.Planificacion.dgOrdInvTypes();
                    oEntity.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oEntity.QtyCol = Bdl256.fnHelper.ConvertToInt32(dr["QtyCol"]);
                    oEntity.QtyNat = Bdl256.fnHelper.ConvertToInt32(dr["QtyNat"]);
                    oCollection.Add(oEntity);
                }
                objPro.OrdInvTypes.AddRange(oCollection.OrderByDescending(x => x.QtyOrd + x.QtyNat).ThenBy(x => x.InvTypeName));
            }
            catch (Exception ex)
            {
                if (ErrorEvent != null)
                    ErrorEvent(this, new Brl256.ErrorEventArgs(ex));
                else
                    throw ex;
            }
        }
        #endregion

        #region GetOrdCarriers
        public void GetOrdCarriers(EdlDRO.Planificacion.cmOrdProcess objPro, string UserLog)
        {
            DalDRO.Planificacion.daOrdProcess oDal = new DalDRO.Planificacion.daOrdProcess();
            try
            {
                List<EdlDRO.Planificacion.dgOrdCarriers> oCollection = new List<EdlDRO.Planificacion.dgOrdCarriers>();
                DataTable dt = oDal.GetOrdCarriers(Bdl256.fnHelper.DateToYYYYMMDD(objPro.DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(objPro.DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Planificacion.dgOrdCarriers oEntity = new EdlDRO.Planificacion.dgOrdCarriers();
                    oEntity.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                    oEntity.CarrierName = dr["CarrierName"].ToString().Trim();
                    oEntity.QtyCol = Bdl256.fnHelper.ConvertToInt32(dr["QtyCol"]);
                    oEntity.QtyNat = Bdl256.fnHelper.ConvertToInt32(dr["QtyNat"]);
                    oCollection.Add(oEntity);
                }
                objPro.OrdCarriers.AddRange(oCollection.OrderByDescending(x => x.QtyOrd + x.QtyNat).ThenBy(x => x.CarrierName));
            }
            catch (Exception ex)
            {
                if (ErrorEvent != null)
                    ErrorEvent(this, new Brl256.ErrorEventArgs(ex));
                else
                    throw ex;
            }
        }
        #endregion
    }
}
