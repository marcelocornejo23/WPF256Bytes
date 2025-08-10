using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO
{
    public class brEvents
    {
        #region GetList
        public List<EdlDRO.enEvent> GetList(string UserLog)
        {
            List<EdlDRO.enEvent> oEntities = new List<EdlDRO.enEvent>();
            try
            {
                DalDRO.daEvents oDal = new DalDRO.daEvents();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enEvent oEntity = new EdlDRO.enEvent();
                    oEntity.EventID = Bdl256.fnHelper.ConvertToInt32(dr["EventID"]);
                    oEntity.EventTypeID = Bdl256.fnHelper.ConvertToInt32(dr["EventTypeID"]);
                    oEntity.EventTypeName = dr["EventTypeName"].ToString().Trim();
                    oEntity.ATypeNID = Bdl256.fnHelper.ConvertToInt32(dr["ATypeNID"]);
                    oEntity.ATypeNName = dr["ATypeNName"].ToString().Trim();
                    oEntity.ATypeSID = Bdl256.fnHelper.ConvertToInt32(dr["ATypeSID"]);
                    oEntity.ATypeSName = dr["ATypeSName"].ToString().Trim();
                    oEntity.ATypeTID = Bdl256.fnHelper.ConvertToInt32(dr["ATypeTID"]);
                    oEntity.ATypeTName = dr["ATypeTName"].ToString().Trim();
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
    public class brEventsDoc
    {
        #region GetList
        public List<EdlDRO.enEvent> GetList(int EventTypeID, int ATypeID)
        {
            #region Agente Origen y Agente Destino
            int ATypeDD = 1;   // tipo de agente drogueria
            int ATypeSID = 0;
            int ATypeTID = 0;
            switch(EventTypeID)
            {
                // DISTRIBUCION DEL PRODUCTO A UN ESLABON POSTERIOR                                                    
                case 1:
                    ATypeSID = ATypeDD;
                    ATypeTID = ATypeID;
                    break;
                // RECEPCION DE PRODUCTO DESDE UN ESLABON ANTERIOR                                                                                                 
                case 2:
                    ATypeSID = ATypeID;
                    ATypeTID = ATypeDD;
                    break;
                // ENVIO DE PRODUCTO EN CARACTER DEVOLUCION                                                                                                               
                case 5:
                    ATypeSID = ATypeDD;
                    ATypeTID = ATypeID;
                    break;
                // RECEPCION DE PRODUCTO EN CARACTER DE DEVOLUCION                                                                                                                                                 
                case 6:
                    ATypeSID = ATypeID;
                    ATypeTID = ATypeDD;
                    break;
                // CODIGO DETERIORADO DESTRUIDO                                                                                                                          
                case 7:
                    ATypeSID = ATypeDD;
                    ATypeTID = 0;
                    break;
                // PRODUCTO ROBADO EXTRAVIADO                                                                                                                                                                        
                case 8:
                    ATypeSID = ATypeDD;
                    ATypeTID = 0;
                    break;
                // ENVIO DE PRODUCTO EN CARACTER DEVOLUCION POR VENCIMIENTO                                                                                              
                case 18:
                    ATypeSID = ATypeDD;
                    ATypeTID = ATypeID;
                    break;
                // RECEPCION DE PRODUCTO EN CARACTER DE DEVOLUCION POR VENCIMIENTO                                                                                                                        
                case 19:
                    ATypeSID = ATypeID;
                    ATypeTID = ATypeDD;
                    break;
                // ENVIO DE PRODUCTO EN CARACTER DEVOLUCION POR PROHIBICION                                                                                              
                case 20:
                    ATypeSID = ATypeDD;
                    ATypeTID = ATypeID;
                    break;
                // RECEPCION DE PRODUCTO EN CARACTER DE DEVOLUCION POR PROHIBICION                                                                                                                                   
                case 21:
                    ATypeSID = ATypeID;
                    ATypeTID = ATypeDD;
                    break;
                // ENVIO DE PRODUCTO DESTINADO A ENSAYOS CLINICOS                                                                                                         
                case 24:
                    ATypeSID = ATypeDD;
                    ATypeTID = ATypeID;
                    break;
                // RECEPCION INICIO TRAZABILIDAD DROGUERIA                                                                                                                                                             
                case 25:
                    ATypeSID = ATypeID;
                    ATypeTID = ATypeDD;
                    break;
            }
            #endregion

            List<EdlDRO.enEvent> oEntities = new List<EdlDRO.enEvent>();
            try
            {
                DalDRO.daEventsDoc oDal = new DalDRO.daEventsDoc();
                DataTable dt = oDal.GetList(EventTypeID, ATypeSID, ATypeTID);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enEvent oEntity = new EdlDRO.enEvent();
                    oEntity.EventID = Bdl256.fnHelper.ConvertToInt32(dr["EventID"]);
                    oEntity.EventTypeID = Bdl256.fnHelper.ConvertToInt32(dr["EventTypeID"]);
                    oEntity.EventTypeName = dr["EventTypeName"].ToString().Trim();
                    oEntity.ATypeNID = Bdl256.fnHelper.ConvertToInt32(dr["ATypeNID"]);
                    oEntity.ATypeNName = dr["ATypeNName"].ToString().Trim();
                    oEntity.ATypeSID = Bdl256.fnHelper.ConvertToInt32(dr["ATypeSID"]);
                    oEntity.ATypeSName = dr["ATypeSName"].ToString().Trim();
                    oEntity.ATypeTID = Bdl256.fnHelper.ConvertToInt32(dr["ATypeTID"]);
                    oEntity.ATypeTName = dr["ATypeTName"].ToString().Trim();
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

    public class brCrudEvents : Brl256.brINPC
    {
        public brCrudEvents()
        {
            _oDal = new DalDRO.daEvents();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmEvent oEntity = new EdlDRO.cmEvent();
                    oEntity.EventID = Bdl256.fnHelper.ConvertToInt32(dr["EventID"]);
                    oEntity.EventTypeID = Bdl256.fnHelper.ConvertToInt32(dr["EventTypeID"]);
                    oEntity.EventTypeName = dr["EventTypeName"].ToString().Trim();
                    oEntity.ATypeNID = Bdl256.fnHelper.ConvertToInt32(dr["ATypeNID"]);
                    oEntity.ATypeNName = dr["ATypeNName"].ToString().Trim();
                    oEntity.ATypeSID = Bdl256.fnHelper.ConvertToInt32(dr["ATypeSID"]);
                    oEntity.ATypeSName = dr["ATypeSName"].ToString().Trim();
                    oEntity.ATypeTID = Bdl256.fnHelper.ConvertToInt32(dr["ATypeTID"]);
                    oEntity.ATypeTName = dr["ATypeTName"].ToString().Trim();
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntities.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntities.Count;
        }
        #endregion
    }
}
