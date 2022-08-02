using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WslSNT;
using WslSNT.ServiceReference;

namespace SntDRO
{
    public class WsSNTHelper
    {
        #region SendTransc
        public static string[] SendTransc(medicamentosDTO[] parametros, bool Testing)
        {
            string[] Result = new string[2];
            string TransNum = "";
            string ErrMsg = "";
            try
            {
                edParameter oParameter = brTransHelper.GetParameters();
                if (!Testing)
                {
                    WslSNT.Service client = new WslSNT.Service(
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                        oParameter.SNTPassword);
                    sendMedicamentosResponse respuesta = client.SendMedicamentos(parametros);
                    webServiceResult wsResult = respuesta.@return;
                    string Resultado = wsResult.resultado.ToString();
                    if (wsResult.codigoTransaccion != null)
                        TransNum = wsResult.codigoTransaccion.ToString();
                    if (wsResult.errores != null)
                    {
                        foreach (var error in wsResult.errores)
                            ErrMsg += error._c_error.ToString() + " - " + error._d_error.ToString() + Environment.NewLine;
                    }
                }
                else
                {
                    TransNum = "111222333444";
                }
            }
            catch (Exception exCon)
            {
                throw (exCon);
            }
            finally
            {
                Result[0] = TransNum;
                Result[1] = ErrMsg;
            }
            return Result;
        }
        #endregion

        #region CancTransc
        public static string[] CancTransc(long TransNum, bool Testing)
        {
            string[] Result = new string[2];
            string AnnTransNum = "";
            string ErrMsg = "";
            try
            {
                edParameter oParameter = brTransHelper.GetParameters();
                if (!Testing)
                {
                    WslSNT.Service client = new WslSNT.Service(
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                        oParameter.SNTPassword);
                    sendCancelacTransaccResponse respuesta = client.SendCancelacTransacc(TransNum);
                    webServiceResult wsResult = respuesta.@return;
                    string Resultado = wsResult.resultado.ToString();
                    if (wsResult.codigoTransaccion != null)
                        AnnTransNum = wsResult.codigoTransaccion.ToString();
                    if (wsResult.errores != null)
                    {
                        foreach (var error in wsResult.errores)
                            ErrMsg += error._c_error.ToString() + " - " + error._d_error.ToString() + Environment.NewLine;
                    }
                }
                else
                {
                    AnnTransNum = "111222333444";
                }
            }
            catch (Exception exCon)
            {
                throw (exCon);
            }
            finally
            {
                Result[0] = AnnTransNum;
                Result[1] = ErrMsg;
            }
            return Result;
        }
        #endregion

        #region GetTransaccionNoConfirmadaPorSerie
        public static TransacNoConfirmada GetTransaccionNoConfirmada(string GTIN, string Serie, bool Testing)
        {
            TransacNoConfirmada oTransac = new TransacNoConfirmada();
            oTransac.gln_destino = "";
            oTransac.gln_origen = "";
            oTransac.gtin = "";
            oTransac.lote = "";
            oTransac.vencimiento = "";
            oTransac.numero_serial = "";
            oTransac.n_factura = "";
            oTransac.n_remito = "";
            try
            {
                edParameter oParameter = brTransHelper.GetParameters();
                if (!Testing)
                {
                    WslSNT.Service client = new WslSNT.Service(
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                        oParameter.SNTPassword);

                    long idEvento = -1;
                    long idTransaccion = -1;
                    string usr = System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser");
                    string pass = oParameter.SNTPassword;
                    string GLNInformador = "";
                    string GLNOrigen = "";
                    string GLNDestino = "";
                    string FechaOpeDesde = "";
                    string FechaOpeHasta = "";
                    string FechaTranDesde = "";
                    string FechaTranHasta = "";
                    string FechaVencimientoDesde = "";
                    string FechaVencimientoHasta = "";
                    string nroRemito = "";
                    string nroFactura = "";
                    long estadoTransaccion = -1;
                    string lote = "";
                    getTransaccionesNoConfirmadasResponse respuesta = client.GetTransaccionesNoConfirmadas(idTransaccion,
                        GLNInformador, GLNOrigen, GLNDestino, GTIN, idEvento,
                        FechaOpeDesde, FechaOpeHasta, FechaTranDesde, FechaTranHasta,
                        FechaVencimientoDesde, FechaVencimientoHasta, nroRemito, nroFactura,
                        estadoTransaccion, lote, Serie);
                    if (respuesta.@return.list != null)
                    {
                        transaccionPlainWS[] WsPlan = respuesta.@return.list;
                        oTransac.f_evento = WsPlan[0]._f_evento;
                        oTransac.f_transaccion = WsPlan[0]._f_transaccion;
                        oTransac.gln_destino = WsPlan[0]._gln_destino;
                        oTransac.gln_origen = WsPlan[0]._gln_origen;
                        oTransac.gtin = WsPlan[0]._gtin;
                        oTransac.nombre = WsPlan[0]._nombre;
                        oTransac.id_transaccion = WsPlan[0]._id_transaccion;
                        oTransac.id_transaccion_global = WsPlan[0]._id_transaccion_global;
                        oTransac.lote = WsPlan[0]._lote;
                        oTransac.vencimiento = WsPlan[0]._vencimiento;
                        oTransac.numero_serial = WsPlan[0]._numero_serial;
                        oTransac.n_factura = String.IsNullOrEmpty(WsPlan[0]._n_factura) ? "             " : WsPlan[0]._n_factura;
                        oTransac.n_remito = String.IsNullOrEmpty(WsPlan[0]._n_remito) ? "             " : WsPlan[0]._n_remito;
                        oTransac.razon_social_destino = WsPlan[0]._razon_social_destino;
                        oTransac.razon_social_origen = WsPlan[0]._razon_social_origen;
                    }
                }
            }
            catch (Exception exCon)
            {
                throw (exCon);
            }
            return oTransac;
        }
        #endregion

        #region ChkTransaccionNoConfirmadaPorSerie
        public static void ChkTransaccionNoConfirmadaPorSerie(dgTransmission objTran, bool Testing)
        {
            string TransNum = "";
            string ErrMsg = "";
            try
            {
                edParameter oParameter = brTransHelper.GetParameters();
                if (!Testing)
                {
                    #region Control
                    int id_evento = Convert.ToInt32(objTran.id_evento);
                    TransacNoConfirmada oTransac = GetTransaccionNoConfirmada(objTran.gtin, objTran.numero_serial, Testing);
                    TransNum = oTransac.id_transaccion;
                    if (String.IsNullOrEmpty(oTransac.numero_serial))
                        ErrMsg = "9997 - Este Ingreso No esta Pendiente de Confirmacion";
                    else
                    {
                        if (oTransac.gln_origen.Trim() != objTran.gln_origen)
                            ErrMsg = "9994 - Pendiente de Confirmacion Diferencia (GLN Origen) " + oTransac.gln_origen;
                        else
                        {
                            if (oTransac.gln_destino.Trim() != objTran.gln_destino)
                            {
                                if (String.IsNullOrEmpty(ErrMsg))
                                    ErrMsg = "9993 - Pendiente de Confirmacion Diferencia (GLN Destino) " + oTransac.gln_destino;
                                else
                                    ErrMsg = ErrMsg + " (GLN Destino) " + oTransac.gln_destino;
                            }
                            else
                            {
                                if (Edl256.Helper.OnlyLettersAndNumbers(oTransac.lote) != Edl256.Helper.OnlyLettersAndNumbers(objTran.lote))
                                {
                                    if (String.IsNullOrEmpty(ErrMsg))
                                        ErrMsg = "9992 - Pendiente de Confirmacion Diferencia (Lote) " + oTransac.lote;
                                    else
                                        ErrMsg = ErrMsg + " (Lote) " + oTransac.lote;
                                }
                                else
                                {
                                    if (oTransac.vencimiento.Substring(3, 7) != objTran.vencimiento.Substring(3, 7))
                                    {
                                        if (String.IsNullOrEmpty(ErrMsg))
                                            ErrMsg = "9991 - Pendiente de Confirmacion Diferencia (Vencimiento) " + oTransac.vencimiento.Trim();
                                        else
                                            ErrMsg = ErrMsg + " (Vencimiento) " + oTransac.vencimiento.Trim();
                                    }
                                    else
                                    {
                                        if (objTran.n_remito.Length != 0 & (id_evento == 41 || id_evento == 42 || id_evento == 43 || id_evento == 44))
                                        {
                                            int infDocPto = 99999;
                                            int infDocNum = 99999999;
                                            string infRemito = oTransac.n_remito.Trim();
                                            if (infRemito.Substring(0, 1) == "R")
                                            {
                                                infRemito = infRemito.Substring(1, infRemito.Length - 1);
                                            }
                                            int lenRemito = infRemito.Length;
                                            int lenRemPto = lenRemito == 13 ? 5 : 4;
                                            int iniRemNum = lenRemito - 8;
                                            infDocPto = Edl256.Helper.ConvertToInt32(infRemito.Substring(0, lenRemPto));
                                            infDocNum = Edl256.Helper.ConvertToInt32(infRemito.Substring(iniRemNum, 8));
                                            int parDocPto = Edl256.Helper.ConvertToInt32(objTran.n_remito.Substring(1, 5));
                                            int parDocNum = Edl256.Helper.ConvertToInt32(objTran.n_remito.Substring(6, 8));
                                            if (infDocPto != parDocPto || infDocNum != parDocNum)
                                            {
                                                if (String.IsNullOrEmpty(ErrMsg))
                                                    ErrMsg = "9996 - Pendiente de Confirmacion Diferencia (Remito) " + infRemito;
                                                else
                                                    ErrMsg = ErrMsg + " (Remito) " + infRemito;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    if (String.IsNullOrEmpty(ErrMsg))
                    {
                        TransNum = oTransac.id_transaccion;
                    }
                    #endregion
                }
                else
                {
                    TransNum = "111222333444";
                }
            }
            catch (Exception exCon)
            {
                throw (exCon);
            }
            finally
            {
                objTran.ConfTransNum = Edl256.Helper.ConvertToInt64(TransNum);
                objTran.InfErrMsg = ErrMsg;
            }
        }
        #endregion

        #region GetTransaccionNoConfirmadaPorProducto
        public static List<TransacNoConfirmada> GetTransaccionNoConfirmada(string GLNInformador, string GLNOrigen,
            string GLNDestino, string GTIN, DateTime DocDate)
        {
            List<TransacNoConfirmada> oTransacs = new List<TransacNoConfirmada>();
            try
            {
                edParameter oParameter = brTransHelper.GetParameters();
                WslSNT.Service client = new WslSNT.Service(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                    oParameter.SNTPassword);

                long idEvento = -1;
                long idTransaccion = -1;
                string usr = System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser");
                string pass = oParameter.SNTPassword;
                string FechaOpeDesde = DocDate == new DateTime(2001, 01, 01) ? "" : Edl256.Helper.DateToDD_MM_YYYY(DocDate);
                string FechaOpeHasta = "";
                string FechaTranDesde = "";
                string FechaTranHasta = "";
                string FechaVencimientoDesde = "";
                string FechaVencimientoHasta = "";
                string nroRemito = "";
                string nroFactura = "";
                long estadoTransaccion = -1;
                string Lote = "";
                string Serie = "";
                int Pagina = 0;
                while (true)
                {
                    Pagina++;
                    getTransaccionesNoConfirmadasResponse respuesta = client.GetTransaccionesNoConfirmadas(idTransaccion,
                        GLNInformador, GLNOrigen, GLNDestino, GTIN, idEvento,
                        FechaOpeDesde, FechaOpeHasta, FechaTranDesde, FechaTranHasta,
                        FechaVencimientoDesde, FechaVencimientoHasta, nroRemito, nroFactura,
                        estadoTransaccion, Lote, Serie, Pagina);
                    if (respuesta.@return.list != null)
                    {
                        transaccionPlainWS[] WsPlan = respuesta.@return.list;
                        for (int i = 0; i < WsPlan.Length; i++)
                        {
                            TransacNoConfirmada oTransac = new TransacNoConfirmada();
                            oTransac.f_evento = WsPlan[i]._f_evento;
                            oTransac.f_transaccion = WsPlan[i]._f_transaccion;
                            oTransac.gln_destino = WsPlan[i]._gln_destino;
                            oTransac.gln_origen = WsPlan[i]._gln_origen;
                            oTransac.gtin = WsPlan[i]._gtin;
                            oTransac.nombre = WsPlan[i]._nombre;
                            oTransac.id_transaccion = WsPlan[i]._id_transaccion;
                            oTransac.id_transaccion_global = WsPlan[i]._id_transaccion_global;
                            oTransac.lote = WsPlan[i]._lote;
                            oTransac.vencimiento = WsPlan[i]._vencimiento;
                            oTransac.numero_serial = WsPlan[i]._numero_serial;
                            oTransac.n_factura = String.IsNullOrEmpty(WsPlan[i]._n_factura) ? "             " : WsPlan[0]._n_factura;
                            oTransac.n_remito = String.IsNullOrEmpty(WsPlan[i]._n_remito) ? "             " : WsPlan[0]._n_remito;
                            oTransac.razon_social_destino = WsPlan[i]._razon_social_destino;
                            oTransac.razon_social_origen = WsPlan[i]._razon_social_origen;
                            oTransac.numero_serial = WsPlan[i]._numero_serial;
                            oTransacs.Add(oTransac);
                        }
                    }
                    else
                        break;
                }
            }
            catch (Exception exCon)
            {
                throw (exCon);
            }
            return oTransacs;
        }
        #endregion

        #region ChkTransaccionNoConfirmadaPorProducto
        public static void ChkTransaccionNoConfirmadaPorProducto(List<dgTransmission> objTrans)
        {
            List<TransacNoConfirmada> oTransacs = new List<TransacNoConfirmada>();
            try
            {
                int Days = 0;
                while (true)
                {
                    oTransacs = GetTransaccionNoConfirmada(objTrans[0].gln_origen, objTrans[0].gln_origen,
                        objTrans[0].gln_destino, objTrans[0].gtin, objTrans[0].DocDate.AddDays(-Days));
                    if (oTransacs.Count > 0 || Days > 3)
                        break;
                    Days++;
                }
                if (oTransacs.Count > 0)
                {
                    foreach (dgTransmission item in objTrans)
                    {
                        int id_evento = Convert.ToInt32(item.id_evento);
                        item.InfErrMsg = "9997 - Este Ingreso No esta Pendiente de Confirmacion";
                        foreach (TransacNoConfirmada itet in oTransacs.Where(x => x.numero_serial.Trim() == item.numero_serial.Trim()))
                        {
                            item.InfErrMsg = "";
                            item.ConfTransNum = Edl256.Helper.ConvertToInt64(itet.id_transaccion);
                            if (item.gln_origen.Trim() != itet.gln_origen.Trim())
                                item.InfErrMsg = "9994 - Pendiente de Confirmacion Diferencia (GLN Origen) " + itet.gln_origen;
                            else
                            {
                                if (item.gln_destino.Trim() != itet.gln_destino.Trim())
                                {
                                    if (String.IsNullOrEmpty(item.InfErrMsg))
                                        item.InfErrMsg = "9993 - Pendiente de Confirmacion Diferencia (GLN Destino) " + itet.gln_destino;
                                    else
                                        item.InfErrMsg = item.InfErrMsg + " (GLN Destino) " + itet.gln_destino;
                                }
                                else
                                {
                                    if (Edl256.Helper.OnlyLettersAndNumbers(item.lote) != Edl256.Helper.OnlyLettersAndNumbers(itet.lote))
                                    {
                                        if (String.IsNullOrEmpty(item.InfErrMsg))
                                            item.InfErrMsg = "9992 - Pendiente de Confirmacion Diferencia (Lote) " + itet.lote;
                                        else
                                            item.InfErrMsg = item.InfErrMsg + " (Lote) " + itet.lote;
                                    }
                                    else
                                    {
                                        if (item.vencimiento.Substring(3, 7) != itet.vencimiento.Substring(3, 7))
                                        {
                                            if (String.IsNullOrEmpty(item.ErrMsg))
                                                item.ErrMsg = "9991 - Pendiente de Confirmacion Diferencia (Vencimiento) " + itet.vencimiento.Trim();
                                            else
                                                item.ErrMsg = item.ErrMsg + " (Vencimiento) " + itet.vencimiento.Trim();
                                        }
                                        else
                                        {
                                            if (itet.n_remito.Length != 0 & (id_evento == 41 || id_evento == 42 || id_evento == 43 || id_evento == 44))
                                            {
                                                int infDocPto = 99999;
                                                int infDocNum = 99999999;
                                                string infRemito = itet.n_remito.Trim();
                                                if (infRemito.Substring(0, 1) == "R")
                                                {
                                                    infRemito = infRemito.Substring(1, infRemito.Length - 1);
                                                }
                                                int lenRemito = infRemito.Length;
                                                int lenRemPto = lenRemito == 13 ? 5 : 4;
                                                int iniRemNum = lenRemito - 8;
                                                infDocPto = Edl256.Helper.ConvertToInt32(infRemito.Substring(0, lenRemPto));
                                                infDocNum = Edl256.Helper.ConvertToInt32(infRemito.Substring(iniRemNum, 8));
                                                int parDocPto = Edl256.Helper.ConvertToInt32(item.n_remito.Substring(1, 5));
                                                int parDocNum = Edl256.Helper.ConvertToInt32(item.n_remito.Substring(6, 8));
                                                if (infDocPto != parDocPto || infDocNum != parDocNum)
                                                {
                                                    if (String.IsNullOrEmpty(item.InfErrMsg))
                                                        item.InfErrMsg = "9996 - Pendiente de Confirmacion Diferencia (Remito) " + infRemito;
                                                    else
                                                        item.InfErrMsg = item.InfErrMsg + " (Remito) " + infRemito;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception exCon)
            {
                throw (exCon);
            }
        }
        #endregion

        #region SendConfTransc
        public static string[] SendConfTransc(confirmacionTransaccionDTO[] parametros, bool Testing)
        {
            string[] Result = new string[2];
            string TransNum = "";
            string ErrMsg = "";
            try
            {
                edParameter oParameter = brTransHelper.GetParameters();
                if (!Testing)
                {
                    WslSNT.Service client = new WslSNT.Service(
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                        oParameter.SNTPassword);
                    sendConfirmaTransaccResponse respuesta = client.SendConfirmaTransac(parametros);
                    webServiceResult wsResult = respuesta.@return;
                    string Resultado = wsResult.resultado.ToString();
                    if (wsResult.codigoTransaccion != null)
                        TransNum = wsResult.codigoTransaccion.ToString();
                    else
                    {
                        TransNum = (string)Edl256.TypeHelper.GetPropertyValue(wsResult, "id_transac_asociada");
                    }
                    if (wsResult.errores != null)
                    {
                        foreach (var error in wsResult.errores)
                            ErrMsg += error._c_error.ToString() + " - " + error._d_error.ToString() + Environment.NewLine;
                    }
                }
                else
                {
                    TransNum = "111222333444";
                }
            }
            catch (Exception exCon)
            {
                throw (exCon);
            }
            finally
            {
                Result[0] = TransNum;
                Result[1] = ErrMsg;
            }
            return Result;
        }
        #endregion

        #region GetCatalogoElectronicoByGLN
        public static List<agente> GetCatalogoElectronicoByGLN(string Gln, string Cuit,
            string Descripcion, int TipoAgentID, int ProvinciaID, int LocalidadID, string UserLog)
        {
            string ErrMsg = "";
            List<agente> Agentes = new List<agente>();
            try
            {
                edParameter oParameter = brTransHelper.GetParameters();
                WslSNT.Service client = new WslSNT.Service(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                    oParameter.SNTPassword);

                int provinciaini = ProvinciaID == 0 ? 1 : ProvinciaID;
                int provinciaend = ProvinciaID == 0 ? 24 : ProvinciaID;
                int tiposagenteini = TipoAgentID == 0 ? 1 : TipoAgentID;
                int tiposagenteend = TipoAgentID == 0 ? 10 : TipoAgentID;
                int paginas = 1000;
                int maxrenglones = 90;
                string gln = Gln;
                string cuit = Cuit;
                string description = Descripcion;
                for (int x = provinciaini; x <= provinciaend; x++)
                {
                    for (int y = tiposagenteini; y <= tiposagenteend; y++)
                    {
                        int renglones = maxrenglones;
                        bool processpag = true;
                        for (int z = 1; z <= paginas; z++)
                        {
                            int intentos = 1;
                            bool process = true;
                            while (process)
                            {
                                try
                                {
                                    int idprovincia = x;
                                    int idtipoagente = y;
                                    int pagina = z;
                                    getCatalogoElectronicoByGLNResponse response = client.GetCatalogoElectronicoByGLN(gln, cuit,
                                        description, idprovincia, idtipoagente, pagina, renglones);
                                    if (response.@return.errores != null)
                                    {
                                        foreach (var error in response.@return.errores)
                                            ErrMsg += error._c_error.ToString() + " - " + error._d_error.ToString() + Environment.NewLine;
                                    }
                                    else
                                    {
                                        if (response.@return.list != null)
                                        {
                                            string XmlCollection = Brl256.brHelper.SerializeObjectToXML(response.@return.list);
                                            Agentes Catalogo = Bdl256.bdHelper.DeserializeXMLToObject<Agentes>(XmlCollection);
                                            Agentes.AddRange(Catalogo.agentes);
                                        }
                                        else
                                        {
                                            processpag = false;
                                            break;
                                        }
                                    }
                                    process = false;
                                }
                                catch (Exception ex)
                                {
                                    if (ex.Message.Contains("maximum") || ex.Message.Contains("MaxReceived"))
                                    {
                                        renglones -= 10;
                                        if (renglones <= 0)
                                            break;
                                    }
                                    else
                                    {
                                        if (ex.Message.Contains("timed out") || ex.Message.Contains("SendTimeout"))
                                        {
                                            intentos++;
                                            if (intentos > 5) throw ex;
                                        }
                                        else throw ex;
                                    }
                                }
                            }
                            if (!processpag) break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            return Agentes;
        }
        #endregion

        #region UpdCatalogoElectronicoByGLN
        public static string[] UpdCatalogoElectronicoByGLN(int ProcTypeID, string UserLog)
        {
            string[] Result = new string[2];
            string ErrMsg = "";
            List<agente> Agentes = new List<agente>();
            try
            {
                Agentes = GetCatalogoElectronicoByGLN("", "", "", 0, 0, 0, UserLog);
                string XmlCols = Brl256.brHelper.SerializeObjectToXML(Agentes);
                string XmlPath = "ArrayOfAgente/agente";
                ErrMsg = UpdWebService(ProcTypeID, XmlPath, XmlCols, UserLog);
            }
            catch (Exception exCon)
            {
                ErrMsg = exCon.Message;
            }
            finally
            {
                Result[0] = Agentes.Count.ToString();
                Result[1] = ErrMsg;
            }
            return Result;
        }
        #endregion

        #region GetCatalogoElectronicoByGTIN
        public static List<medicamento> GetCatalogoElectronicoByGTIN(string Gtin, string Cuit,
            string Descripcion, int MonodrogaID, string UserLog)
        {
            string ErrMsg = "";
            List<medicamento> Medicamentos = new List<medicamento>();
            try
            {
                edParameter oParameter = brTransHelper.GetParameters();
                WslSNT.Service client = new WslSNT.Service(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                    oParameter.SNTPassword);

                int paginas = 1000;
                int maxrenglones = 90;
                string gtin = Gtin;
                string cuit = Cuit;
                string description = Descripcion;
                string idmonodroga = MonodrogaID == 0 ? "" : MonodrogaID.ToString();
                bool processpag = true;
                for (int z = 1; z <= paginas; z++)
                {
                    int renglones = maxrenglones;
                    int intentos = 1;
                    bool process = true;
                    while (process)
                    {
                        try
                        {
                            int pagina = z;
                            getCatalogoElectronicoByGTINResponse response = client.GetCatalogoElectronicoByGTIN(cuit, gtin,
                                description, idmonodroga, pagina, renglones);
                            if (response.@return.errores != null)
                            {
                                foreach (var error in response.@return.errores)
                                    ErrMsg += error._c_error.ToString() + " - " + error._d_error.ToString() + Environment.NewLine;
                            }
                            else
                            {
                                if (response.@return.list != null)
                                {
                                    string XmlCollection = Brl256.brHelper.SerializeObjectToXML(response.@return.list);
                                    Medicamentos Catalogo = Bdl256.bdHelper.DeserializeXMLToObject<Medicamentos>(XmlCollection);
                                    Medicamentos.AddRange(Catalogo.medicamentos);
                                }
                                else
                                {
                                    processpag = false;
                                    break;
                                }
                            }
                            process = false;
                        }
                        catch (Exception ex)
                        {
                            if (ex.Message.Contains("maximum") || ex.Message.Contains("MaxReceived"))
                            {
                                renglones -= 10;
                                if (renglones <= 0)
                                    break;
                            }
                            else
                            {
                                if (ex.Message.Contains("timed out") || ex.Message.Contains("SendTimeout"))
                                {
                                    intentos++;
                                    if (intentos > 5) throw ex;
                                }
                                else throw ex;
                            }
                        }
                    }
                    if (!processpag) break;
                }
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            return Medicamentos;
        }
        #endregion

        #region UpdCatalogoElectronicoByGTIN
        public static string[] UpdCatalogoElectronicoByGTIN(int ProcTypeID, string UserLog)
        {
            string[] Result = new string[2];
            string ErrMsg = "";
            List<medicamento> Medicamentos = new List<medicamento>();
            try
            {
                Medicamentos = GetCatalogoElectronicoByGTIN("", "", "", 0, UserLog);
                string XmlCols = Brl256.brHelper.SerializeObjectToXML(Medicamentos);
                string XmlPath = "ArrayOfMedicamento/medicamento";
                ErrMsg = UpdWebService(ProcTypeID, XmlPath, XmlCols, UserLog);
            }
            catch (Exception exCon)
            {
                ErrMsg = exCon.Message;
            }
            finally
            {
                Result[0] = Medicamentos.Count.ToString();
                Result[1] = ErrMsg;
            }
            return Result;
        }
        #endregion

        #region GetConsultaStock
        public static List<stock> GetConsultaStock(string Gtin, string Gln,
            string NombreMedicamento, string PresentacionMedicamentos, int CantidadMedicamentos, string UserLog)
        {
            string ErrMsg = "";
            List<stock> Stocks = new List<stock>();
            try
            {
                List<GTIN> GTINS = new List<GTIN>();
                if (String.IsNullOrEmpty(Gtin))
                {
                    brWebService oBiz = new brWebService();
                    GTINS = oBiz.GetGtinPropios(UserLog);
                }
                else
                {
                    GTINS.Add(new GTIN { gtin = Gtin });
                }
                edParameter oParameter = brTransHelper.GetParameters();
                WslSNT.Service client = new WslSNT.Service(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                    oParameter.SNTPassword);
                int paginas = 1000;
                int maxrenglones = 100;
                string gln = Gln;
                string nombremedicamento = NombreMedicamento;
                string presentacionmedicamento = PresentacionMedicamentos;
                long cantidadunidades = CantidadMedicamentos == 0 ? -1 : CantidadMedicamentos;
                string lote = "";
                string serie = "";
                foreach (GTIN item in GTINS)
                {
                    int renglones = maxrenglones;
                    bool processpag = true;
                    for (int z = 1; z <= paginas; z++)
                    {
                        int intentos = 1;
                        bool process = true;
                        while (process)
                        {
                            try
                            {
                                int pagina = z;
                                getConsultaStockResponse response = client.GetConsultaStock(item.gtin,
                                    gln, nombremedicamento, cantidadunidades, presentacionmedicamento,
                                    lote, serie, pagina, renglones);
                                if (response.@return.errores != null)
                                {
                                    foreach (var error in response.@return.errores)
                                        ErrMsg += error._c_error.ToString() + " - " + error._d_error.ToString() + Environment.NewLine;
                                }
                                else
                                {
                                    if (response.@return.list != null)
                                    {
                                        string XmlCollection = Brl256.brHelper.SerializeObjectToXML(response.@return.list);
                                        Stocks Catalogo = Bdl256.bdHelper.DeserializeXMLToObject<Stocks>(XmlCollection);
                                        Stocks.AddRange(Catalogo.stocks);
                                    }
                                    else
                                    {
                                        processpag = false;
                                        break;
                                    }
                                }
                                process = false;
                            }
                            catch (Exception ex)
                            {
                                if (ex.Message.Contains("maximum") || ex.Message.Contains("MaxReceived"))
                                {
                                    renglones -= 10;
                                    if (renglones <= 0)
                                        break;
                                }
                                else
                                {
                                    if (ex.Message.Contains("timed out") || ex.Message.Contains("SendTimeout"))
                                    {
                                        intentos++;
                                        if (intentos > 5)
                                        {
                                            throw ex;
                                        }
                                    }
                                    else throw ex;
                                }
                            }
                        }
                        if (!processpag) break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            return Stocks;
        }
        #endregion

        #region UpdConsultaStock
        public static string[] UpdConsultaStock(int ProcTypeID, string UserLog)
        {
            string[] Result = new string[2];
            string ErrMsg = "";
            List<stock> Stocks = new List<stock>();
            try
            {
                Stocks = GetConsultaStock("", "", "", "", 0, UserLog);
                string XmlCols = Brl256.brHelper.SerializeObjectToXML(Stocks);
                string XmlPath = "ArrayOfStock/stock";
                ErrMsg = UpdWebService(ProcTypeID, XmlPath, XmlCols, UserLog);
            }
            catch (Exception exCon)
            {
                ErrMsg = exCon.Message;
            }
            finally
            {
                Result[0] = Stocks.Count.ToString();
                Result[1] = ErrMsg;
            }
            return Result;
        }
        #endregion

        #region GetTransaccionesAlertadas
        public static List<transacalertada> GetTransaccionesAlertadas(long TransNum,
            string GlnOrigen, string GlnDestino, string Gtin, int IdEvento,
            string Remito, string Factura,
            DateTime FechaOperacionDesde, DateTime FechaOperacionHasta,
            DateTime FechaTransaccionDesde, DateTime FechaTransaccionHasta,
            DateTime FechaVencimientoDesde, DateTime FechaVencimientoHasta, string UserLog)
        {
            List<transacalertada> TransacAlertadas = new List<transacalertada>();
            try
            {
                edParameter oParameter = brTransHelper.GetParameters();
                WslSNT.Service client = new WslSNT.Service(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                    oParameter.SNTPassword);

                int paginas = 1000;
                int renglones = 50;
                long idtransaccion = TransNum == 0 ? -1 : TransNum;
                string glninformador = System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser");
                string glnorigen = GlnOrigen;
                string glndestino = GlnDestino;
                string gtin = Gtin;
                string fechaoperaciondesde = FechaOperacionDesde == new DateTime(2001, 01, 01) ? "" : Edl256.Helper.DateToDD_MM_YYYY(FechaOperacionDesde);
                string fechaoperacionhasta = FechaOperacionHasta == new DateTime(2001, 01, 01) ? "" : Edl256.Helper.DateToDD_MM_YYYY(FechaOperacionHasta);
                string fechatransacciondesde = FechaTransaccionDesde == new DateTime(2001, 01, 01) ? "" : Edl256.Helper.DateToDD_MM_YYYY(FechaTransaccionDesde);
                string fechatranasaccionhasta = FechaTransaccionHasta == new DateTime(2001, 01, 01) ? "" : Edl256.Helper.DateToDD_MM_YYYY(FechaTransaccionHasta);
                string fechavencimientodesde = FechaVencimientoDesde == new DateTime(2001, 01, 01) ? "" : Edl256.Helper.DateToDD_MM_YYYY(FechaVencimientoDesde);
                string fechavencimientohasta = FechaVencimientoHasta == new DateTime(2001, 01, 01) ? "" : Edl256.Helper.DateToDD_MM_YYYY(FechaVencimientoHasta);
                string remito = Remito;
                string factura = Factura;
                int idevento = IdEvento == 0 ? -1 : IdEvento;
                for (int z = 1; z <= paginas; z++)
                {
                    int pagina = z;
                    getEnviosPropiosAlertadosResponse response = client.GetEnviosPropiosAlertados(idtransaccion,
                        glninformador, glnorigen, glndestino, gtin, idevento,
                        fechaoperaciondesde, fechaoperacionhasta,
                        fechatransacciondesde, fechatranasaccionhasta,
                        fechavencimientodesde, fechavencimientohasta,
                        remito, factura, pagina, renglones);
                    if (response.@return.list != null)
                    {
                        string XmlCollection = Brl256.brHelper.SerializeObjectToXML(response.@return.list);
                        TransacAlertadas Catalogo = Bdl256.bdHelper.DeserializeXMLToObject<TransacAlertadas>(XmlCollection);
                        TransacAlertadas.AddRange(Catalogo.transacalertadas);
                    }
                    else
                    {
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            return TransacAlertadas;
        }
        #endregion

        #region UpdTransaccionesAlertadas
        public static string[] UpdTransaccionesAlertadas(int ProcTypeID, string UserLog)
        {
            string[] Result = new string[2];
            string ErrMsg = "";
            List<transacalertada> TransacAlertadas = new List<transacalertada>();
            try
            {
                TransacAlertadas = GetTransaccionesAlertadas(0,
                    "", "", "", 0, "", "",
                    new DateTime(2001, 01, 01), new DateTime(2001, 01, 01),
                    new DateTime(2001, 01, 01), new DateTime(2001, 01, 01),
                    new DateTime(2001, 01, 01), new DateTime(2001, 01, 01), UserLog);
                string XmlCols = Brl256.brHelper.SerializeObjectToXML(TransacAlertadas);
                string XmlPath = "ArrayOfTransacalertada/transacalertada";
                ErrMsg = UpdWebService(ProcTypeID, XmlPath, XmlCols, UserLog);
            }
            catch (Exception exCon)
            {
                ErrMsg = exCon.Message;
            }
            finally
            {
                Result[0] = TransacAlertadas.Count.ToString();
                Result[1] = ErrMsg;
            }
            return Result;
        }
        #endregion

        #region GetTransaccionesNoConfirmadas
        public static List<transacnoconfirmada> GetTransaccionesNoConfirmadas(long TransNum,
            string GlnInformador, string GlnOrigen, string Gtin, int IdEvento, int IdEstado,
            string Remito, string Factura, string Lote, string Serie,
            DateTime FechaOperacionDesde, DateTime FechaOperacionHasta,
            DateTime FechaTransaccionDesde, DateTime FechaTransaccionHasta,
            DateTime FechaVencimientoDesde, DateTime FechaVencimientoHasta, string UserLog)
        {
            List<transacnoconfirmada> TransacNoConfirmadas = new List<transacnoconfirmada>();
            try
            {
                edParameter oParameter = brTransHelper.GetParameters();
                WslSNT.Service client = new WslSNT.Service(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                    oParameter.SNTPassword);
                long idtransaccion = TransNum == 0 ? -1 : TransNum;
                string glninformador = GlnInformador;
                string glnorigen = GlnOrigen;
                string glndestino = System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser");
                string gtin = Gtin;
                string fechaoperaciondesde = FechaOperacionDesde == new DateTime(2001, 01, 01) ? "" : Edl256.Helper.DateToDD_MM_YYYY(FechaOperacionDesde);
                string fechaoperacionhasta = FechaOperacionHasta == new DateTime(2001, 01, 01) ? "" : Edl256.Helper.DateToDD_MM_YYYY(FechaOperacionHasta);
                string fechatransacciondesde = FechaTransaccionDesde == new DateTime(2001, 01, 01) ? "" : Edl256.Helper.DateToDD_MM_YYYY(FechaTransaccionDesde);
                string fechatranasaccionhasta = FechaTransaccionHasta == new DateTime(2001, 01, 01) ? "" : Edl256.Helper.DateToDD_MM_YYYY(FechaTransaccionHasta);
                string fechavencimientodesde = FechaVencimientoDesde == new DateTime(2001, 01, 01) ? "" : Edl256.Helper.DateToDD_MM_YYYY(FechaVencimientoDesde);
                string fechavencimientohasta = FechaVencimientoHasta == new DateTime(2001, 01, 01) ? "" : Edl256.Helper.DateToDD_MM_YYYY(FechaVencimientoHasta);
                string remito = Remito;
                string factura = Factura;
                long idestado = IdEstado == 0 ? -1 : IdEstado;
                string lote = Lote;
                string serie = Serie;
                int idevento = IdEvento == 0 ? -1 : IdEvento;
                int Pagina = 0;
                while (true)
                {
                    Pagina++;
                    getTransaccionesNoConfirmadasResponse response = client.GetTransaccionesNoConfirmadas(idtransaccion,
                    glninformador, glnorigen, glndestino, gtin, idevento,
                    fechaoperaciondesde, fechaoperacionhasta,
                    fechatransacciondesde, fechatranasaccionhasta,
                    fechavencimientodesde, fechavencimientohasta,
                    remito, factura, idestado, lote, serie,
                    Pagina);
                    if (response.@return.list != null)
                    {
                        string XmlCollection = Brl256.brHelper.SerializeObjectToXML(response.@return.list);
                        TransacNoConfirmadas Catalogo = Bdl256.bdHelper.DeserializeXMLToObject<TransacNoConfirmadas>(XmlCollection);
                        TransacNoConfirmadas.AddRange(Catalogo.transacnoconfirmadas);
                    }
                    else
                    {
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            return TransacNoConfirmadas;
        }
        #endregion

        #region UpdTransaccionesNoConfirmadas
        public static string[] UpdTransaccionesNoConfirmadas(int ProcTypeID, string UserLog)
        {
            string[] Result = new string[2];
            string ErrMsg = "";
            List<transacnoconfirmada> TransacNoConfirmadas = new List<transacnoconfirmada>();
            try
            {
                TransacNoConfirmadas = GetTransaccionesNoConfirmadas(0,
                    "", "", "", 0, 0, "", "", "", "",
                    new DateTime(2001, 01, 01), new DateTime(2001, 01, 01),
                    new DateTime(2001, 01, 01), new DateTime(2001, 01, 01),
                    new DateTime(2001, 01, 01), new DateTime(2001, 01, 01), UserLog);
                string XmlCols = Brl256.brHelper.SerializeObjectToXML(TransacNoConfirmadas);
                string XmlPath = "ArrayOfTransacnoconfirmada/transacnoconfirmada";
                ErrMsg = UpdWebService(ProcTypeID, XmlPath, XmlCols, UserLog);
            }
            catch (Exception exCon)
            {
                ErrMsg = exCon.Message;
            }
            finally
            {
                Result[0] = TransacNoConfirmadas.Count.ToString();
                Result[1] = ErrMsg;
            }
            return Result;
        }
        #endregion

        #region GetTransaccionesInformadas
        public static List<transacinformada> GetTransaccionesInformadas(long TransNum,
            string GlnOrigen, string GlnDestino, string Gtin, int IdEvento, int IdEstado,
            string Remito, string Factura,
            DateTime FechaOperacionDesde, DateTime FechaOperacionHasta,
            DateTime FechaTransaccionDesde, DateTime FechaTransaccionHasta,
            DateTime FechaVencimientoDesde, DateTime FechaVencimientoHasta, string UserLog)
        {
            List<transacinformada> TransacInformadas = new List<transacinformada>();
            try
            {
                edParameter oParameter = brTransHelper.GetParameters();
                WslSNT.Service client = new WslSNT.Service(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                    oParameter.SNTPassword);

                long idtransaccion = TransNum == 0 ? -1 : TransNum;
                string glnorigen = GlnOrigen;
                string glndestino = GlnDestino;
                string gtin = Gtin;
                string fechaoperaciondesde = FechaOperacionDesde == new DateTime(2001, 01, 01) ? "" : Edl256.Helper.DateToDD_MM_YYYY(FechaOperacionDesde);
                string fechaoperacionhasta = FechaOperacionHasta == new DateTime(2001, 01, 01) ? "" : Edl256.Helper.DateToDD_MM_YYYY(FechaOperacionHasta);
                string fechatransacciondesde = FechaTransaccionDesde == new DateTime(2001, 01, 01) ? "" : Edl256.Helper.DateToDD_MM_YYYY(FechaTransaccionDesde);
                string fechatranasaccionhasta = FechaTransaccionHasta == new DateTime(2001, 01, 01) ? "" : Edl256.Helper.DateToDD_MM_YYYY(FechaTransaccionHasta);
                string fechavencimientodesde = FechaVencimientoDesde == new DateTime(2001, 01, 01) ? "" : Edl256.Helper.DateToDD_MM_YYYY(FechaVencimientoDesde);
                string fechavencimientohasta = FechaVencimientoHasta == new DateTime(2001, 01, 01) ? "" : Edl256.Helper.DateToDD_MM_YYYY(FechaVencimientoHasta);
                string remito = Remito;
                string factura = Factura;
                long idestado = IdEstado == 0 ? -1 : IdEstado;
                long idprograma = 50;
                int idevento = IdEvento == 0 ? -1 : IdEvento;
                int Pagina = 0;
                while (true)
                {
                    Pagina++;
                    getTransaccionesWSResponse response = client.GetTransaccionesWS(idtransaccion,
                        glnorigen, glndestino, gtin, idevento,
                        fechaoperaciondesde, fechaoperacionhasta,
                        fechatransacciondesde, fechatranasaccionhasta,
                        fechavencimientodesde, fechavencimientohasta,
                        remito, factura, idestado, Pagina, idprograma);
                    if (response.@return.list != null)
                    {
                        string XmlCollection = Brl256.brHelper.SerializeObjectToXML(response.@return.list);
                        TransacInformadas Catalogo = Bdl256.bdHelper.DeserializeXMLToObject<TransacInformadas>(XmlCollection);
                        TransacInformadas.AddRange(Catalogo.transacinformadas);
                    }
                    else
                    {
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            return TransacInformadas;
        }
        #endregion

        #region GetTransaccionInformadaPorProducto
        public static List<TransacNoConfirmada> GetTransaccionInformada(string GLNInformador, string GLNOrigen,
            string GLNDestino, string GTIN, DateTime IniDate, DateTime EndDate, string nroRemito, string nroFactura,
            int IdEvento, int IdEstado)
        {
            List<TransacNoConfirmada> oTransacs = new List<TransacNoConfirmada>();
            try
            {
                edParameter oParameter = brTransHelper.GetParameters();
                WslSNT.Service client = new WslSNT.Service(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                    oParameter.SNTPassword);

                long idTransaccion = -1;
                string usr = System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser");
                string pass = oParameter.SNTPassword;
                string FechaOpeDesde = IniDate == new DateTime(2001, 01, 01) ? "" : Edl256.Helper.DateToDD_MM_YYYY(IniDate);
                string FechaOpeHasta = EndDate == new DateTime(2001, 01, 01) ? "" : Edl256.Helper.DateToDD_MM_YYYY(EndDate);
                string FechaTranDesde = "";
                string FechaTranHasta = "";
                string FechaVencimientoDesde = "";
                string FechaVencimientoHasta = "";
                long idestado = IdEstado == 0 ? -1 : IdEstado;
                long idprograma = -1;
                int idevento = IdEvento == 0 ? -1 : IdEvento;
                int Pagina = 0;
                while (true)
                {
                    Pagina++;
                    getTransaccionesWSResponse response = client.GetTransaccionesWS(idTransaccion,
                        GLNOrigen, GLNDestino, GTIN, idevento,
                        FechaOpeDesde, FechaOpeHasta, FechaTranDesde, FechaTranHasta,
                        FechaVencimientoDesde, FechaVencimientoHasta, nroRemito, nroFactura,
                        idestado, Pagina, idprograma);
                    if (response.@return.list != null)
                    {
                        transaccionPlainWS[] WsPlan = response.@return.list;
                        for (int i = 0; i < WsPlan.Length; i++)
                        {
                            TransacNoConfirmada oTransac = new TransacNoConfirmada();
                            oTransac.f_evento = WsPlan[i]._f_evento;
                            oTransac.f_transaccion = WsPlan[i]._f_transaccion;
                            oTransac.gln_destino = WsPlan[i]._gln_destino;
                            oTransac.gln_origen = WsPlan[i]._gln_origen;
                            oTransac.gtin = WsPlan[i]._gtin;
                            oTransac.nombre = WsPlan[i]._nombre;
                            oTransac.id_transaccion = WsPlan[i]._id_transaccion;
                            oTransac.id_transaccion_global = WsPlan[i]._id_transaccion_global;
                            oTransac.lote = WsPlan[i]._lote;
                            oTransac.vencimiento = WsPlan[i]._vencimiento;
                            oTransac.numero_serial = WsPlan[i]._numero_serial;
                            oTransac.n_factura = String.IsNullOrEmpty(WsPlan[i]._n_factura) ? "             " : WsPlan[0]._n_factura;
                            oTransac.n_remito = String.IsNullOrEmpty(WsPlan[i]._n_remito) ? "             " : WsPlan[0]._n_remito;
                            oTransac.razon_social_destino = WsPlan[i]._razon_social_destino;
                            oTransac.razon_social_origen = WsPlan[i]._razon_social_origen;
                            oTransac.numero_serial = WsPlan[i]._numero_serial;
                            oTransacs.Add(oTransac);
                        }
                    }
                    else
                        break;
                }
            }
            catch (Exception exCon)
            {
                throw (exCon);
            }
            return oTransacs;
        }
        #endregion

        #region ChkTransaccionInformadaPorProducto
        public static void ChkTransaccionInformadaPorProducto(List<dgTransmission> objTrans)
        {
            List<TransacNoConfirmada> oTransacs = new List<TransacNoConfirmada>();
            try
            {
                int Days = 0;
                while (true)
                {
                    string NroRemito = objTrans[0].Confirmaciones ? "" : objTrans[0].n_remito;
                    string NroFactura = objTrans[0].Confirmaciones ? "" : objTrans[0].n_factura;
                    DateTime IniDate = objTrans[0].DocDate.AddDays(-Days);
                    DateTime EndDate = objTrans[0].Confirmaciones ? new DateTime(2001, 01, 01) : objTrans[0].DocDate;
                    oTransacs = GetTransaccionInformada(objTrans[0].gln_origen, objTrans[0].gln_origen,
                        objTrans[0].gln_destino, objTrans[0].gtin, IniDate, EndDate, 
                        NroRemito,NroFactura,Edl256.Helper.ConvertToInt32(objTrans[0].id_evento),0);
                    if (oTransacs.Count > 0 || (Days > 3 & objTrans[0].Confirmaciones))
                        break;
                    Days++;
                }
                if (oTransacs.Count > 0)
                {
                    foreach (dgTransmission item in objTrans)
                    {
                        foreach (TransacNoConfirmada itet in oTransacs.Where(x => x.numero_serial.Trim() == item.numero_serial.Trim()))
                        {
                            item.InfErrMsg = "";
                            item.InfTransNum = Edl256.Helper.ConvertToInt64(itet.id_transaccion_global);
                        }
                    }
                }
            }
            catch (Exception exCon)
            {
                throw (exCon);
            }
        }
        #endregion

        #region UpdTransaccionesInformadas
        public static string[] UpdTransaccionesInformadas(int ProcTypeID, string UserLog)
        {
            string[] Result = new string[2];
            string ErrMsg = "";
            List<transacinformada> TransacInformadas = new List<transacinformada>();
            try
            {
                TransacInformadas = GetTransaccionesInformadas(0,
                    "", "", "", 0, 0, "", "",
                    new DateTime(2001, 01, 01), new DateTime(2001, 01, 01),
                    new DateTime(2001, 01, 01), new DateTime(2001, 01, 01),
                    new DateTime(2001, 01, 01), new DateTime(2001, 01, 01), UserLog);
                string XmlCols = Brl256.brHelper.SerializeObjectToXML(TransacInformadas);
                string XmlPath = "ArrayOfTransacinformada/transacinformada";
                ErrMsg = UpdWebService(ProcTypeID, XmlPath, XmlCols, UserLog);
            }
            catch (Exception exCon)
            {
                ErrMsg = exCon.Message;
            }
            finally
            {
                Result[0] = TransacInformadas.Count.ToString();
                Result[1] = ErrMsg;
            }
            return Result;
        }
        #endregion

        #region UpdWebService
        public static string UpdWebService(int ProcTypeID, string XmlPath, string XmlCollection, string UserLog)
        {
            string RetVal = "";
            daWebService oDal = new daWebService();
            try
            {
                RetVal = oDal.UpdData(ProcTypeID, XmlPath, XmlCollection, UserLog);
                //RetVal = "";
                //while (true)
                //{
                //    try
                //    {
                //        RetVal = oDal.UpdData(ProcTypeID, XmlPath, XmlCollection, UserLog);
                //        if (RetVal == "")
                //            break;
                //    }
                //    catch (Exception x)
                //    {
                //        string error = x.Message;
                //    }
                //}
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
