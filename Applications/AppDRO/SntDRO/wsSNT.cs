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
        public static string[] SendTransc(medicamentosDTO[] parametros)
        {
            string[] Result = new string[2];
            string TransNum = "";
            string ErrMsg = "";
            try
            {
                edParameter oParameter = brTransHelper.GetParameters();
                if (System.Configuration.ConfigurationManager.AppSettings["SntTesting"] == "False")
                {
                    WslSNT.Service client = new WslSNT.Service(
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTPass"));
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
        public static string[] CancTransc(long TransNum)
        {
            string[] Result = new string[2];
            string AnnTransNum = "";
            string ErrMsg = "";
            try
            {
                edParameter oParameter = brTransHelper.GetParameters();
                if (System.Configuration.ConfigurationManager.AppSettings["SntTesting"] == "False")
                {
                    WslSNT.Service client = new WslSNT.Service(
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTPass"));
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

        #region GetCatalogoElectronicoByGLN
        public static List<agente> GetCatalogoElectronicoByGLN(string Gln, string Cuit, 
            string Descripcion, int TipoAgentID, int ProvinciaID, int LocalidadID, string UserLog)
        {
            string ErrMsg = "";
            List<agente> Agentes = new List<agente>();
            try
            {
                WslSNT.Service client = new WslSNT.Service(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTPass"));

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
                WslSNT.Service client = new WslSNT.Service(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTPass"));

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
                WslSNT.Service client = new WslSNT.Service(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTPass"));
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
            string ErrMsg = "";
            List<transacalertada> TransacAlertadas = new List<transacalertada>();
            try
            {
                WslSNT.Service client = new WslSNT.Service(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTPass"));

                int paginas = 1000;
                int maxrenglones = 80;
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
                int totaleventos = 30;
                for (int i = 1; i <= totaleventos; i++)
                {
                    int idevento = i;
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
                                getEnviosPropiosAlertadosResponse response = client.GetEnviosPropiosAlertados(idtransaccion,
                                    glninformador, glnorigen, glndestino, gtin, idevento,
                                    fechaoperaciondesde, fechaoperacionhasta,
                                    fechatransacciondesde, fechatranasaccionhasta,
                                    fechavencimientodesde, fechavencimientohasta,
                                    remito, factura, pagina, renglones);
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
                                        TransacAlertadas Catalogo = Bdl256.bdHelper.DeserializeXMLToObject<TransacAlertadas>(XmlCollection);
                                        TransacAlertadas.AddRange(Catalogo.transacalertadas);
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
            string ErrMsg = "";
            List<transacnoconfirmada> TransacNoConfirmadas = new List<transacnoconfirmada>();
            try
            {
                WslSNT.Service client = new WslSNT.Service(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTPass"));

                int paginas = 1000;
                int maxrenglones = 80;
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
                int totaleventos = 30;
                for (int i = 1; i <= totaleventos; i++)
                {
                    int idevento = i;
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
                                getTransaccionesNoConfirmadasResponse response = client.GetTransaccionesNoConfirmadas(idtransaccion,
                                    glninformador, glnorigen, glndestino, gtin, idevento,
                                    fechaoperaciondesde, fechaoperacionhasta,
                                    fechatransacciondesde, fechatranasaccionhasta,
                                    fechavencimientodesde, fechavencimientohasta,
                                    remito, factura, idestado, lote, serie,
                                    pagina, renglones);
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
                                        TransacNoConfirmadas Catalogo = Bdl256.bdHelper.DeserializeXMLToObject<TransacNoConfirmadas>(XmlCollection);
                                        TransacNoConfirmadas.AddRange(Catalogo.transacnoconfirmadas);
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
            string ErrMsg = "";
            List<transacinformada> TransacInformadas = new List<transacinformada>();
            try
            {
                WslSNT.Service client = new WslSNT.Service(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTPass"));

                int paginas = 1000;
                int maxrenglones = 80;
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
                long idprograma = 0;
                int totaleventos = 30;
                for (int i = 1; i <= totaleventos; i++)
                {
                    int idevento = i;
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
                                getTransaccionesWSResponse response = client.GetTransaccionesWS(idtransaccion,
                                    glnorigen, glndestino, gtin, idevento,
                                    fechaoperaciondesde, fechaoperacionhasta,
                                    fechatransacciondesde, fechatranasaccionhasta,
                                    fechavencimientodesde, fechavencimientohasta,
                                    remito, factura, idestado, pagina, idprograma);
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
                                        TransacInformadas Catalogo = Bdl256.bdHelper.DeserializeXMLToObject<TransacInformadas>(XmlCollection);
                                        TransacInformadas.AddRange(Catalogo.transacinformadas);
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
            catch (Exception ex)
            {
                throw (ex);
            }
            return TransacInformadas;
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
