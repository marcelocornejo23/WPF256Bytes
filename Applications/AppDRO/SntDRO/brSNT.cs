using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WslSNT;
using WslSNT.ServiceReference;

namespace SntDRO
{
    public class brTransInf
    {
        #region GetPendTransmissions
        public void GetPendTransmissions(Edl256.FullObservableCollection<dgTransmission> oCollection,
            DateTime DateIni, DateTime DateEnd, int EventGroupID, int TransTypeID, string UserLog)
        {
            string dateIni = Bdl256.fnHelper.DateToYYYYMMDD(DateIni);
            string dateEnd = Bdl256.fnHelper.DateToYYYYMMDD(DateEnd);
            daTransInf oDal = new daTransInf();
            try
            {
                switch (EventGroupID)
                {
                    case 1:
                        brTransHelper.GetTransCollection(oCollection, oDal.GetPendInfIC(dateIni, dateEnd, UserLog));
                        break;
                    case 2:
                        brTransHelper.GetTransCollection(oCollection, oDal.GetPendInfRV(dateIni, dateEnd, UserLog));
                        brTransHelper.GetTransCollection(oCollection, oDal.GetPendInfFV(dateIni, dateEnd, UserLog));
                        brTransHelper.GetTransCollection(oCollection, oDal.GetPendInfDC(dateIni, dateEnd, UserLog));
                        brTransHelper.GetTransCollection(oCollection, oDal.GetPendInfDE(dateIni, dateEnd, UserLog));
                        break;
                    case 3:
                        brTransHelper.GetTransCollection(oCollection, oDal.GetPendInfID(dateIni, dateEnd, UserLog));
                        break;
                    case 4:
                        brTransHelper.GetTransCollection(oCollection, oDal.GetPendInfPE(dateIni, dateEnd, UserLog));
                        break;
                    case 5:
                        brTransHelper.GetTransCollection(oCollection, oDal.GetPendInfRV(dateIni, dateEnd, UserLog));
                        brTransHelper.GetTransCollection(oCollection, oDal.GetPendInfFV(dateIni, dateEnd, UserLog));
                        break;
                    case 6:
                        brTransHelper.GetTransCollection(oCollection, oDal.GetPendInfDC(dateIni, dateEnd, UserLog));
                        break;
                    case 7:
                        brTransHelper.GetTransCollection(oCollection, oDal.GetPendInfDE(dateIni, dateEnd, UserLog));
                        break;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }

    public class brTransHelper
    {
        #region GetParameter
        public static edParameter GetParameters()
        {
            edParameter oEntity = new edParameter();
            try
            {
                daBaseHelper oDal = new daBaseHelper();
                DataTable dt = oDal.GetParameters();
                DataRow dr = dt.Rows[0];
                oEntity.SNTDateIni = Bdl256.fnHelper.ConvertToDateTime(dr["SNTDateIni"]);
                oEntity.SNTPassword = dr["SNTPassword"].ToString().Trim();
                oEntity.SNTMaxTransmits = Bdl256.fnHelper.ConvertToInt32(dr["SNTMaxTransmits"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntity;
        }
        #endregion

        #region GetTransCollection
        public static void GetTransCollection(Edl256.FullObservableCollection<dgTransmission> oCollection, DataTable dt)
        {
            Edl256.FullObservableCollection<dgTransmission> oEntities = new Edl256.FullObservableCollection<dgTransmission>();
            try
            {
                foreach (DataRow dr in dt.Rows)
                {
                    dgTransmission oEntity = new dgTransmission();
                    oEntity.Doc = dr["DocTyp"].ToString().Trim();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.BatchID = Bdl256.fnHelper.ConvertToInt32(dr["BatchID"]);
                    oEntity.SerialID = Bdl256.fnHelper.ConvertToInt32(dr["SerialID"]);
                    oEntity.EventName = dr["EventName"].ToString().Trim();
                    oEntity.EventType = dr["EventType"].ToString().Trim();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
                    oEntity.AgentID = Bdl256.fnHelper.ConvertToInt32(dr["AgentID"]);
                    oEntity.AgentName = dr["AgentName"].ToString().Trim();
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.f_evento = Bdl256.fnHelper.ConvertToDD_MM_YYYY(dr["DocDate"]);
                    oEntity.h_evento = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]).ToString("hh:mm");
                    if (oEntity.Doc == "IC" || oEntity.Doc == "ID")
                    {
                        oEntity.gln_origen = dr["Gln"].ToString().Trim();
                        oEntity.cuit_origen = dr["Cuit"].ToString().Trim();
                        oEntity.gln_destino = System.Configuration.ConfigurationManager.AppSettings["EmpresaGLN"];
                        oEntity.cuit_destino = System.Configuration.ConfigurationManager.AppSettings["EmpresaCUIT"];
                    }
                    else
                    {
                        oEntity.gln_origen = System.Configuration.ConfigurationManager.AppSettings["EmpresaGLN"];
                        oEntity.cuit_origen = System.Configuration.ConfigurationManager.AppSettings["EmpresaCUIT"];
                        oEntity.gln_destino = dr["Gln"].ToString().Trim();
                        oEntity.cuit_destino = dr["Cuit"].ToString().Trim();
                    }
                    oEntity.id_evento = dr["EventID"].ToString().Trim();
                    oEntity.n_remito = dr["RemLet"].ToString().Trim() == "" ? "" : dr["RemLet"].ToString().Trim() +
                        Bdl256.fnHelper.StrZero(Bdl256.fnHelper.ConvertToInt32(dr["RemPto"]), 5) +
                        Bdl256.fnHelper.StrZero(Bdl256.fnHelper.ConvertToInt32(dr["RemNum"]), 8);
                    oEntity.n_factura = dr["InvLet"].ToString().Trim() == "" ? "" : dr["InvLet"].ToString().Trim() +
                        Bdl256.fnHelper.StrZero(Bdl256.fnHelper.ConvertToInt32(dr["InvPto"]), 5) +
                        Bdl256.fnHelper.StrZero(Bdl256.fnHelper.ConvertToInt32(dr["InvNum"]), 8);
                    oEntity.gtin = dr["Gtin"].ToString().Trim();
                    oEntity.numero_serial = dr["SerialNum"].ToString().Trim();
                    DateTime VtoDate = Bdl256.fnHelper.ConvertToDateTime(dr["VtoDate"]);
                    oEntity.vencimiento = Bdl256.fnHelper.ConvertToDD_MM_YYYY(VtoDate);
                    oEntity.lote = dr["Batch"].ToString().Trim();
                    oEntity.LocUser = dr["LocUser"].ToString().Trim();
                    oEntity.LocDate = Bdl256.fnHelper.ConvertToDateTime(dr["LocDate"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.DocDate).ThenBy(x => x.numero_serial));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }

    public class brTransUpd
    {
        #region InfData
        public void InfData(string ProcType, List<dgTransmission> objTrans,
            bool Testing, string UserLog)
        {
            string[] Result = new string[2];
            string RetVal = "";
            try
            {
                if (objTrans[0].Confirmaciones)
                {
                    #region ChkTransaccionNoConfirmada
                    WsSNTHelper.ChkTransaccionNoConfirmadaPorProducto(objTrans);
                    foreach (dgTransmission item in objTrans.Where(x=>x.ConfTransNum==0 || (!String.IsNullOrEmpty(x.InfErrMsg) && x.InfErrMsg.Substring(1,4)=="9997")))
                    {
                       WsSNTHelper.ChkTransaccionNoConfirmadaPorSerie(item, Testing);
                    }
                    #endregion
                    #region SendConfTransac
                    int Confs = objTrans.Where(x => x.ConfTransNum > 0 & String.IsNullOrEmpty(x.InfErrMsg)).ToList().Count;
                    if (Confs > 0)
                    {
                        int index = 0;
                        confirmacionTransaccionDTO[] confirmaciones = new confirmacionTransaccionDTO[Confs];
                        foreach (dgTransmission obj in objTrans.Where(x => x.ConfTransNum > 0 & String.IsNullOrEmpty(x.InfErrMsg)))
                        {
                            confirmacionTransaccionDTO confirmacion = new confirmacionTransaccionDTO();
                            confirmacion.p_ids_transac = Convert.ToInt64(obj.ConfTransNum);
                            confirmacion.f_operacion = obj.f_evento;
                            confirmacion.p_ids_transacSpecified = true;
                            confirmaciones[index] = confirmacion;
                            index += 1;
                        }
                        Result = WsSNTHelper.SendConfTransc(confirmaciones, Testing);
                        foreach (dgTransmission obj in objTrans.Where(x => x.ConfTransNum > 0))
                        {
                            obj.InfTransNum = Bdl256.fnHelper.ConvertToInt64(Result[0]);
                            obj.InfErrMsg = Result[1];
                        }
                    }
                    #endregion
                    if (ProcType == "R")
                    {
                        //La IDEA ES BUSCAR LA TRANSACCION CONFIRMADA Y ACTUALIZAR LA INFORMACION
                        //SE USA EN LOS CASOS QUE EL SISTEMA CONFIRMO EL INGRESO EN EL ANMAT
                        //PERO AL CORTARSE EL PROCESE NO SE GRABO EN LA BASE DE DATOS
                        //NO LO PUEDO APLICAR PORQUE NO ME FUNCIONA GETTRANSACCIONESWS
                        //foreach (dgTransmission obj in objTrans.Where(x => x.ConfTransNum == 0))
                        //{
                        //    int IdEvento = Edl256.Helper.ConvertToInt32(obj.id_evento);
                        //    int IdEstado = 1;
                        //    DateTime FechaOperacionDesde = new DateTime(2001, 01, 01);
                        //    DateTime FechaOperacionHasta = new DateTime(2001, 01, 01);
                        //    DateTime FechaTransaccionDesde = new DateTime(2001, 01, 01);
                        //    DateTime FechaTransaccionHasta = new DateTime(2001, 01, 01);
                        //    DateTime FechaVencimientoDesde = new DateTime(2001, 01, 01);
                        //    DateTime FechaVencimientoHasta = new DateTime(2001, 01, 01);
                        //    List<SntDRO.transacinformada> oTransInf = new List<transacinformada>();
                        //    oTransInf = WsSNTHelper.GetTransaccionesInformadas(obj.TransNum,
                        //        obj.gln_origen, obj.gln_destino, obj.gtin, IdEvento, IdEstado, 
                        //        obj.n_remito, obj.n_factura,
                        //        FechaOperacionDesde, FechaOperacionHasta,
                        //        FechaTransaccionDesde, FechaTransaccionHasta,
                        //        FechaVencimientoDesde, FechaVencimientoHasta,
                        //        UserLog);
                        //    foreach (SntDRO.transacinformada item in oTransInf.Where(x=>x._gtin==obj.gtin & x._numero_serial==obj.numero_serial & x._id_evento==obj.id_evento))
                        //    {
                        //        obj.InfTransNum = Bdl256.fnHelper.ConvertToInt64(item._id_transaccion);
                        //        obj.InfErrMsg = "";
                        //    }
                        //}
                    }
                }
                else
                {
                    #region Medicamentos
                    medicamentosDTO[] medicamentos = new medicamentosDTO[objTrans.Count];
                    int index = 0;
                    foreach (dgTransmission obj in objTrans)
                    {
                        medicamentosDTO medicamento = new medicamentosDTO();
                        medicamento.f_evento = obj.f_evento;
                        medicamento.h_evento = obj.h_evento;
                        medicamento.gln_origen = obj.gln_origen;
                        medicamento.cuit_origen = obj.cuit_origen;
                        medicamento.gln_destino = obj.gln_destino;
                        medicamento.cuit_destino = obj.cuit_destino;
                        medicamento.n_remito = obj.n_remito;
                        medicamento.n_factura = obj.n_factura;
                        medicamento.vencimiento = obj.vencimiento;
                        medicamento.gtin = obj.gtin;
                        medicamento.lote = obj.lote;
                        medicamento.numero_serial = obj.numero_serial;
                        medicamento.id_evento = obj.id_evento;
                        medicamentos[index] = medicamento;
                        index += 1;
                    }
                    #endregion
                    #region SendTransac
                    Result = WsSNTHelper.SendTransc(medicamentos, Testing);
                    foreach (dgTransmission obj in objTrans)
                    {
                        obj.InfTransNum = Bdl256.fnHelper.ConvertToInt64(Result[0]);
                        obj.InfErrMsg = Result[1];
                    }
                    #endregion
                }

                #region UpdData
                //RetVal = UpdData(ProcType, objTrans, UserLog);
                if (RetVal != "")
                {
                    foreach (dgTransmission obj in objTrans)
                    {
                        obj.InfErrMsg = obj.InfErrMsg != "" ? obj.InfErrMsg + Environment.NewLine + RetVal : RetVal;
                    }
                }
                #endregion
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
        }
        #endregion

        #region AnuData
        public void AnuData(List<dgTransmission> objTrans,
            bool Testing, string UserLog)
        {
            string[] Result = new string[2];
            string RetVal = "";
            try
            {
                foreach (dgTransmission obj in objTrans)
                {
                    Result = WsSNTHelper.CancTransc(Convert.ToInt64(obj.TransNum), Testing);
                    obj.InfTransNum = Bdl256.fnHelper.ConvertToInt64(Result[0]);
                    obj.InfErrMsg = Result[1];
                }
                RetVal = UpdData("A", objTrans, UserLog);
                if (RetVal != "")
                {
                    foreach (dgTransmission obj in objTrans)
                    {
                        obj.InfErrMsg = obj.InfErrMsg != "" ? obj.InfErrMsg + Environment.NewLine + RetVal : RetVal;
                    }
                }
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
        }
        #endregion

        #region UpdData
        private string UpdData(string ProcType, List<dgTransmission> objTrans, string UserLog)
        {
            daTransInf oDal = new daTransInf();
            string RetVal = "";
            try
            {
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(objTrans);
                string XmlPath = "ArrayOfDgTransmission/dgTransmission";
                RetVal = oDal.UpdData(ProcType, XmlPath, XmlCollection, UserLog);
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

        #region LocData
        public void LocData(DateTime LocDate, string LocUser, string Doc, string UserLog)
        {
            daTransInf oDal = new daTransInf();
            int RetVal;
            try
            {
                RetVal = oDal.LocData(LocDate, LocUser, Doc, UserLog);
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

    public class brWebService
    {
        #region UpdData
        public static string[] UpdData(int ProcTypeID, string UserLog)
        {
            string[] Result = new string[2];
            try
            {
                switch (ProcTypeID)
                {
                    case 0:
                        Result = WsSNTHelper.UpdCatalogoElectronicoByGLN(ProcTypeID, UserLog);
                        break;
                    case 1:
                        Result = WsSNTHelper.UpdCatalogoElectronicoByGTIN(ProcTypeID, UserLog);
                        break;
                    case 2:
                        Result = WsSNTHelper.UpdConsultaStock(ProcTypeID, UserLog);
                        break;
                    case 3:
                        Result = WsSNTHelper.UpdTransaccionesAlertadas(ProcTypeID, UserLog);
                        break;
                    case 4:
                        Result = WsSNTHelper.UpdTransaccionesNoConfirmadas(ProcTypeID, UserLog);
                        break;
                    case 5:
                        Result = WsSNTHelper.UpdTransaccionesInformadas(ProcTypeID, UserLog);
                        break;
                }
            }
            catch (Exception ex)
            {
                Result[1] = ex.Message;
            }
            return Result;
        }
        #endregion

        #region GetGtinPropios
        public List<GTIN> GetGtinPropios(string UserLog)
        {
            List<GTIN> oEntities = new List<GTIN>();
            try
            {
                daWebService oDal = new daWebService();
                DataTable dt = oDal.GetGtinPropios(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    GTIN oEntity = new GTIN();
                    oEntity.gtin = dr["GTIN"].ToString().Trim();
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

        #region GetAnmatAgentes
        public List<agente> GetAnmatAgentes(string Gln, string Cuit, string UserLog)
        {
            List<agente> oEntities = new List<agente>();
            try
            {
                daWebService oDal = new daWebService();
                DataTable dt = oDal.GetAnmatAgentes(Gln, Cuit, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    agente oEntity = new agente();
                    oEntity.codigo_postal = dr["CodigoPostal"].ToString().Trim();
                    oEntity.cuit = dr["Cuit"].ToString().Trim();
                    oEntity.direccion = dr["Direccion"].ToString().Trim();
                    oEntity.email = dr["Email"].ToString().Trim();
                    oEntity.entre_calle_1 = dr["EntreCalle1"].ToString().Trim();
                    oEntity.entre_calle_2 = dr["EntreCalle2"].ToString().Trim();
                    oEntity.fecha_alta = dr["FechaAlta"].ToString().Trim();
                    oEntity.fecha_ult_modificacion = dr["FechaModi"].ToString().Trim();
                    oEntity.fecha_baja = dr["FechaBaja"].ToString().Trim();
                    oEntity.gln = dr["Gln"].ToString().Trim();
                    oEntity.telefono = dr["Telefono"].ToString().Trim();
                    oEntity.id_localidad = dr["LocalidadID"].ToString().Trim();
                    oEntity.id_provincia = dr["ProvinciaID"].ToString().Trim();
                    oEntity.id_tipo_agente = dr["ATypeID"].ToString().Trim();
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
