using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Trazabilidad
{
    public class brRegTransacErr
    {
        #region GetData
        public void GetData(EdlDRO.Trazabilidad.rgTransacErr obj, string UserLog)
        {
            try
            {
                DalDRO.Trazabilidad.daRegTransacErr oDal = new DalDRO.Trazabilidad.daRegTransacErr();
                DataTable dt = oDal.GetData(obj.FindType, obj.Doc, obj.DocPto, obj.DocNum,
                    obj.SLogAgentID, obj.PLogAgentID, obj.ProductID, obj.SerialID, 
                    obj.TransNum, obj.ErrorID, UserLog);
                Edl256.FullObservableCollection<SntDRO.dgTransmission> oEntities = new Edl256.FullObservableCollection<SntDRO.dgTransmission>();
                foreach (DataRow dr in dt.Rows)
                {
                    SntDRO.dgTransmission oEntity = new SntDRO.dgTransmission();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.TransNum = Bdl256.fnHelper.ConvertToInt32(dr["TransNum"]);
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.Convenio = dr["Convenio"].ToString().Trim();
                    oEntity.f_evento = dr["f_evento"].ToString().Trim();
                    oEntity.h_evento = dr["h_evento"].ToString().Trim();
                    oEntity.id_evento = dr["id_evento"].ToString().Trim();
                    oEntity.EventName = dr["evento"].ToString().Trim();
                    oEntity.ErrMsg = dr["ErrMsg"].ToString().Trim();
                    oEntity.State = dr["State"].ToString().Trim();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntidadID"]);
                    oEntity.EntityName = dr["Entidad"].ToString().Trim();
                    oEntity.LogAgentID = Bdl256.fnHelper.ConvertToInt32(dr["OperadorID"]);
                    oEntity.LogAgentName = dr["Operador"].ToString().Trim();
                    if (oEntity.Doc == "IC" || oEntity.Doc == "DV")
                    {
                        oEntity.gln_origen = dr["GLN"].ToString().Trim();
                        oEntity.cuit_origen = dr["CUIT"].ToString().Trim();
                        oEntity.gln_destino = System.Configuration.ConfigurationManager.AppSettings["EmpresaGLN"];
                        oEntity.cuit_destino = System.Configuration.ConfigurationManager.AppSettings["EmpresaCUIT"];
                    }
                    else
                    {
                        oEntity.gln_origen = System.Configuration.ConfigurationManager.AppSettings["EmpresaGLN"];
                        oEntity.cuit_origen = System.Configuration.ConfigurationManager.AppSettings["EmpresaCUIT"];
                        oEntity.gln_destino = dr["GLN"].ToString().Trim();
                        oEntity.cuit_destino = dr["CUIT"].ToString().Trim();
                    }
                    oEntity.n_remito = dr["n_remito"].ToString().Trim();
                    oEntity.n_factura = dr["n_factura"].ToString().Trim();
                    oEntity.SerialID = Bdl256.fnHelper.ConvertToInt32(dr["SerialID"]);
                    oEntity.gtin = dr["GTIN"].ToString().Trim();
                    oEntity.numero_serial = dr["numero_serial"].ToString().Trim();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.lote = dr["lote"].ToString().Trim();
                    oEntity.vencimiento = dr["vencimiento"].ToString().Trim();
                    oEntities.Add(oEntity);
                }
                obj.Detail.AddRange(oEntities.OrderBy(x => x.DocDate).ThenBy(x => x.Doc).
                    ThenBy(x => x.DocPto).ThenBy(x => x.DocNum).ThenBy(x => x.ProductName).
                    ThenBy(x => x.gtin).ThenBy(x => x.numero_serial));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region UpdData
        public void UpdData(Edl256.FullObservableCollection<SntDRO.dgTransmission> oCollection, string UserLog)
        {
            DalDRO.Trazabilidad.daRegTransacErr oDal = new DalDRO.Trazabilidad.daRegTransacErr();
            try
            {
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection.Where(x => x.Process).ToList());
                string XmlPath = "ArrayOfDgTransmission/dgTransmission";
                int Flag = oDal.UpdData(XmlPath, XmlCollection, UserLog);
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
