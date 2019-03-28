using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security;

namespace WslAfipPCuit
{
    public class Client
    {
        #region Constructor
        private WebReference.PersonaServiceA5 ws;
        private string wsBizService = "";
        private string wsLogService = "";
        private string wsLogServiceUrl = "";
        private string wsCertificatePath = "";
        private bool wsTesting = true;
        private string Cuit = "";
        private string appUserLog = "";
        private string proxy;
        private string proxyuser;
        private string proxypass;
        public Client(string wsBizService, string wsLogService, string wsLogServiceUrl, string wsCertificatePath,
            bool wsTesting, string Cuit, string AppUserLog,
            string Proxy = null, string ProxyUser = null, string ProxyPass = null)
        {
            try
            {
                this.wsBizService = wsBizService;
                this.wsLogService = wsLogService;
                this.wsLogServiceUrl = wsLogServiceUrl;
                this.wsCertificatePath = wsCertificatePath;
                this.wsTesting = wsTesting;
                this.Cuit = Cuit;
                this.appUserLog = AppUserLog;
                this.proxy = Proxy;
                this.proxyuser = ProxyUser;
                this.proxypass = ProxyPass;
                ws = new WebReference.PersonaServiceA5();
                WebReference.dummyReturn dummy = new WebReference.dummyReturn();
                dummy = ws.dummy();
                if (String.IsNullOrEmpty(dummy.appserver))
                {
                    throw new Exception("NO SE PUDO ESTABLECER LA CONEXION CON EL SERVIDOR DE AFIP");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region SetClient
        private WslAfipLogin.enTicket SetClient(bool ReConnect)
        {
            WslAfipLogin.enTicket enTA = new WslAfipLogin.enTicket();
            try
            {
                SecureString strPasswordSecureString = new SecureString();
                WslAfipLogin.daTickets oBD = new WslAfipLogin.daTickets();
                enTA = oBD.GetTickets(this.wsBizService, this.wsTesting, this.appUserLog);
                if (ReConnect || DateTime.Now > enTA.ExpDate)
                {
                    WslAfipLogin.Client oBiz = new WslAfipLogin.Client(this.wsBizService, this.wsLogServiceUrl, this.wsCertificatePath, this.appUserLog);
                    enTA = oBiz.GetTicket(strPasswordSecureString, this.proxy, this.proxyuser, this.proxypass);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return enTA;
        }
        #endregion

        #region GetCuit
        public string GetCuit(string Cuit)
        {
            string RetVal = "";
            try
            {
                WslAfipLogin.enTicket enTA = SetClient(false);
                long cuitRepresentada = WslAfipLogin.BaseHelper.ConvertToLong(System.Configuration.ConfigurationManager.AppSettings.Get("Cuit"));
                long idPersona = WslAfipLogin.BaseHelper.ConvertToLong(Cuit);
                WebReference.personaReturn objRetVal = new WebReference.personaReturn();
                try
                {
                    objRetVal = ws.getPersona(enTA.Token, enTA.Sign, cuitRepresentada, idPersona);
                }
                catch
                {
                    enTA = SetClient(true);
                    objRetVal = ws.getPersona(enTA.Token, enTA.Sign, cuitRepresentada, idPersona);
                }
                if (objRetVal.errorConstancia != null)
                {
                    if (!String.IsNullOrEmpty(objRetVal.errorConstancia.error.ToString()))
                    {
                        RetVal = "Estado: INVALIDO" + Environment.NewLine + Environment.NewLine;
                        for (int i = 0; i < objRetVal.errorConstancia.error.Length; i++)
                        {
                            RetVal += objRetVal.errorConstancia.error[i].ToString() + Environment.NewLine;
                        }
                    }
                }
                else
                {
                    string RazonSocial = objRetVal.datosGenerales.razonSocial != null ? objRetVal.datosGenerales.razonSocial :
                        objRetVal.datosGenerales.apellido.Trim() + " " + objRetVal.datosGenerales.nombre;
                    RetVal = "Estado: " + objRetVal.datosGenerales.estadoClave + Environment.NewLine + Environment.NewLine +
                        objRetVal.datosGenerales.tipoClave + " " + idPersona + " " + RazonSocial +
                        Environment.NewLine + Environment.NewLine;
                    if (objRetVal.datosRegimenGeneral != null)
                    {
                        for (int i = 0; i < objRetVal.datosRegimenGeneral.actividad.Length; i++)
                        {
                            RetVal += objRetVal.datosRegimenGeneral.actividad[i].descripcionActividad + Environment.NewLine;
                        }
                    }
                    if (objRetVal.datosMonotributo != null)
                    {
                        RetVal += objRetVal.datosMonotributo.actividadMonotributista.descripcionActividad + Environment.NewLine;
                    }
                    if (objRetVal.errorRegimenGeneral != null)
                    {
                        for (int i = 0; i < objRetVal.errorRegimenGeneral.error.Length; i++)
                        {
                            RetVal += objRetVal.errorRegimenGeneral.error[i].ToString();
                        }
                    }
                    if (objRetVal.errorMonotributo != null)
                    {
                        RetVal += objRetVal.errorMonotributo.ToString() + Environment.NewLine;
                    }
                }
            }
            catch (Exception ex)
            {
                RetVal = "Estado: INVALIDO" + Environment.NewLine + Environment.NewLine + ex.Message;
            }
            return RetVal;
        }
        #endregion

        #region CheckCuit
        public Constancia CheckCuit(string Cuit)
        {
            Constancia RetVal = new Constancia();
            RetVal.RazonSocial = "";
            RetVal.ErrorMensaje = "";
            try
            {
                WslAfipLogin.enTicket enTA = SetClient(false);
                long cuitRepresentada = WslAfipLogin.BaseHelper.ConvertToLong(System.Configuration.ConfigurationManager.AppSettings.Get("Cuit"));
                long idPersona = WslAfipLogin.BaseHelper.ConvertToLong(Cuit);
                WebReference.personaReturn objRetVal = new WebReference.personaReturn();
                try
                {
                    objRetVal = ws.getPersona(enTA.Token, enTA.Sign, cuitRepresentada, idPersona);
                }
                catch
                {
                    enTA = SetClient(true);
                    objRetVal = ws.getPersona(enTA.Token, enTA.Sign, cuitRepresentada, idPersona);
                }
                RetVal.IdPersona = idPersona;
                if (objRetVal.errorConstancia != null)
                {
                    RetVal.IsValid = false;
                    RetVal.Estado = "INVALIDO";
                    RetVal.ErrorMensaje = "ERROR CONSTANCIA";
                    RetVal.RazonSocial = (objRetVal.errorConstancia.nombre != null ? objRetVal.errorConstancia.nombre.Trim()+" " : "") +
                        (objRetVal.errorConstancia.apellido != null ? objRetVal.errorConstancia.apellido : "");
                    RetVal.Regimen = "";
                    RetVal.TipoPersona = "";
                    if (!String.IsNullOrEmpty(objRetVal.errorConstancia.error.ToString()))
                    {
                        RetVal.ErrorConstancia = new string[objRetVal.errorConstancia.error.Length];
                        for (int i = 0; i < objRetVal.errorConstancia.error.Length; i++)
                        {
                            RetVal.ErrorConstancia[i] = objRetVal.errorConstancia.error[i].ToString();
                        }
                    }
                }
                else
                {
                    RetVal.IsValid = true;
                    RetVal.Estado = objRetVal.datosGenerales.estadoClave;
                    RetVal.RazonSocial = objRetVal.datosGenerales.razonSocial != null ? objRetVal.datosGenerales.razonSocial :
                        objRetVal.datosGenerales.nombre.Trim() + " " + objRetVal.datosGenerales.apellido;
                    RetVal.TipoPersona = objRetVal.datosGenerales.tipoPersona;
                    if (objRetVal.datosGenerales.domicilioFiscal != null)
                    {
                        RetVal.Domicilio.Direccion = objRetVal.datosGenerales.domicilioFiscal.direccion;
                        RetVal.Domicilio.CodigoPostal = objRetVal.datosGenerales.domicilioFiscal.codPostal;
                        RetVal.Domicilio.Localidad = String.IsNullOrEmpty(objRetVal.datosGenerales.domicilioFiscal.localidad) ?
                                objRetVal.datosGenerales.domicilioFiscal.descripcionProvincia :
                                objRetVal.datosGenerales.domicilioFiscal.localidad;
                        RetVal.Domicilio.IdProvincia = objRetVal.datosGenerales.domicilioFiscal.idProvincia;
                        RetVal.Domicilio.Provincia = objRetVal.datosGenerales.domicilioFiscal.descripcionProvincia;
                    }
                    if (objRetVal.datosRegimenGeneral != null)
                    {
                        RetVal.Regimen = "GENERAL";
                        if (objRetVal.datosRegimenGeneral.actividad != null)
                        {
                            for (int i = 0; i < objRetVal.datosRegimenGeneral.actividad.Length; i++)
                            {
                                RetVal.Actvidades.Add(new Actividad
                                {
                                    IdActividad = objRetVal.datosRegimenGeneral.actividad[i].idActividad,
                                    Descripcion = objRetVal.datosRegimenGeneral.actividad[i].descripcionActividad,
                                    Nomenclador = objRetVal.datosRegimenGeneral.actividad[i].nomenclador,
                                    Periodo = objRetVal.datosRegimenGeneral.actividad[i].periodo,
                                    Orden = objRetVal.datosRegimenGeneral.actividad[i].orden
                                });
                            }
                        }
                        if (objRetVal.datosRegimenGeneral.impuesto != null)
                        {
                            for (int i = 0; i < objRetVal.datosRegimenGeneral.impuesto.Length; i++)
                            {
                                RetVal.Impuestos.Add(new Impuesto
                                {
                                    IdImpuesto = objRetVal.datosRegimenGeneral.impuesto[i].idImpuesto,
                                    Descripcion = objRetVal.datosRegimenGeneral.impuesto[i].descripcionImpuesto,
                                    Periodo = objRetVal.datosRegimenGeneral.impuesto[i].periodo
                                });
                            }
                        }
                        if (objRetVal.datosRegimenGeneral.categoriaAutonomo != null)
                        {
                            RetVal.Categoria.IdCategoria = objRetVal.datosRegimenGeneral.categoriaAutonomo.idCategoria;
                            RetVal.Categoria.Descripcion = objRetVal.datosRegimenGeneral.categoriaAutonomo.descripcionCategoria;
                            RetVal.Categoria.IdImpuesto = objRetVal.datosRegimenGeneral.categoriaAutonomo.idImpuesto;
                            RetVal.Categoria.Periodo = objRetVal.datosRegimenGeneral.categoriaAutonomo.periodo;
                        }
                        if (objRetVal.datosRegimenGeneral.regimen != null)
                        {
                            for (int i = 0; i < objRetVal.datosRegimenGeneral.regimen.Length; i++)
                            {
                                RetVal.Regimenes.Add(new Regimen
                                {
                                    IdRegimen = objRetVal.datosRegimenGeneral.regimen[i].idRegimen,
                                    Descripcion = objRetVal.datosRegimenGeneral.regimen[i].descripcionRegimen == null ? "" : objRetVal.datosRegimenGeneral.regimen[i].descripcionRegimen,
                                    IdImpuesto = objRetVal.datosRegimenGeneral.regimen[i].idImpuesto,
                                    Periodo = objRetVal.datosRegimenGeneral.regimen[i].periodo,
                                    TipoRegimen = objRetVal.datosRegimenGeneral.regimen[i].tipoRegimen == null ? "" : objRetVal.datosRegimenGeneral.regimen[i].tipoRegimen
                                });
                            }
                        }
                    }
                    else
                    {
                        if (objRetVal.datosMonotributo != null)
                        {
                            RetVal.Regimen = "MONOTRIBUTO";
                            if (objRetVal.datosMonotributo.actividadMonotributista != null)
                            {
                                RetVal.Actvidades.Add(new Actividad
                                {
                                    IdActividad = objRetVal.datosMonotributo.actividadMonotributista.idActividad,
                                    Descripcion = objRetVal.datosMonotributo.actividadMonotributista.descripcionActividad,
                                    Nomenclador = objRetVal.datosMonotributo.actividadMonotributista.nomenclador,
                                    Periodo = objRetVal.datosMonotributo.actividadMonotributista.periodo,
                                    Orden = objRetVal.datosMonotributo.actividadMonotributista.orden
                                });
                            }
                            if (objRetVal.datosMonotributo.impuesto != null)
                            {
                                for (int i = 0; i < objRetVal.datosMonotributo.impuesto.Length; i++)
                                {
                                    RetVal.Impuestos.Add(new Impuesto
                                    {
                                        IdImpuesto = objRetVal.datosMonotributo.impuesto[i].idImpuesto,
                                        Descripcion = objRetVal.datosMonotributo.impuesto[i].descripcionImpuesto,
                                        Periodo = objRetVal.datosMonotributo.impuesto[i].periodo
                                    });
                                }
                            }
                            if (objRetVal.datosMonotributo.categoriaMonotributo != null)
                            {
                                RetVal.Categoria.IdCategoria = objRetVal.datosMonotributo.categoriaMonotributo.idCategoria;
                                RetVal.Categoria.Descripcion = objRetVal.datosMonotributo.categoriaMonotributo.descripcionCategoria;
                                RetVal.Categoria.IdImpuesto = objRetVal.datosMonotributo.categoriaMonotributo.idImpuesto;
                                RetVal.Categoria.Periodo = objRetVal.datosMonotributo.categoriaMonotributo.periodo;
                            }
                        }
                    }
                    if (objRetVal.errorRegimenGeneral != null)
                    {
                        RetVal.Regimen = "GENERAL";
                        RetVal.Estado = "OBSERVADO";
                        RetVal.ErrorMensaje = objRetVal.errorRegimenGeneral.mensaje;
                        RetVal.ErrorRegimen = new string[objRetVal.errorRegimenGeneral.error.Length];
                        for (int i = 0; i < objRetVal.errorRegimenGeneral.error.Length; i++)
                        {
                            RetVal.ErrorRegimen[i] = objRetVal.errorRegimenGeneral.error[i].ToString();
                        }
                    }
                    else
                    {
                        if (objRetVal.errorMonotributo != null)
                        {
                            RetVal.Regimen = "MONOTRIBUTO";
                            RetVal.Estado = "OBSERVADO";
                            RetVal.ErrorMensaje = objRetVal.errorMonotributo.mensaje;
                            RetVal.ErrorRegimen = new string[objRetVal.errorMonotributo.error.Length];
                            for (int i = 0; i < objRetVal.errorMonotributo.error.Length; i++)
                            {
                                RetVal.ErrorRegimen[i] = objRetVal.errorMonotributo.error[i].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                RetVal.IsValid = false;
                RetVal.Estado = "INVALIDO";
                RetVal.ErrorMensaje = ex.Message.ToUpper();
            }
            return RetVal;
        }
        #endregion

        #region xCheckCuit
        public enRetVal xCheckCuit(string Cuit)
        {
            enRetVal RetVal = new enRetVal();
            RetVal.RazonSocial = "";
            RetVal.Actividad = "";
            RetVal.MsgError = "";
            try
            {
                WslAfipLogin.enTicket enTA = SetClient(false);
                long cuitRepresentada = WslAfipLogin.BaseHelper.ConvertToLong(System.Configuration.ConfigurationManager.AppSettings.Get("Cuit"));
                long idPersona = WslAfipLogin.BaseHelper.ConvertToLong(Cuit);
                WebReference.personaReturn objRetVal = new WebReference.personaReturn();
                try
                {
                    objRetVal = ws.getPersona(enTA.Token, enTA.Sign, cuitRepresentada, idPersona);
                }
                catch
                {
                    enTA = SetClient(true);
                    objRetVal = ws.getPersona(enTA.Token, enTA.Sign, cuitRepresentada, idPersona);
                }
                if (objRetVal.errorConstancia != null)
                {
                    RetVal.IsValid = false;
                    RetVal.Estado = "INVALIDO";
                    if (!String.IsNullOrEmpty(objRetVal.errorConstancia.error.ToString()))
                    {
                        for (int i = 0; i < objRetVal.errorConstancia.error.Length; i++)
                        {
                            RetVal.MsgError += objRetVal.errorConstancia.error[i].ToString().ToUpper() + Environment.NewLine;
                        }
                    }
                }
                else
                {
                    RetVal.IsValid = true;
                    RetVal.Estado = objRetVal.datosGenerales.estadoClave;
                    RetVal.RazonSocial = objRetVal.datosGenerales.razonSocial != null ? objRetVal.datosGenerales.razonSocial :
                        objRetVal.datosGenerales.apellido.Trim() + " " + objRetVal.datosGenerales.nombre;
                    if (objRetVal.datosRegimenGeneral != null)
                    {
                        for (int i = 0; i < objRetVal.datosRegimenGeneral.actividad.Length; i++)
                        {
                            RetVal.Actividad += objRetVal.datosRegimenGeneral.actividad[i].descripcionActividad + Environment.NewLine;
                        }
                    }
                    if (objRetVal.datosMonotributo != null)
                    {
                        RetVal.Actividad = objRetVal.datosMonotributo.actividadMonotributista.descripcionActividad;
                    }
                    if (objRetVal.errorRegimenGeneral != null)
                    {
                        RetVal.Estado = "OBSERVADO";
                        for (int i = 0; i < objRetVal.errorRegimenGeneral.error.Length; i++)
                        {
                            RetVal.MsgError += objRetVal.errorRegimenGeneral.error[i].ToString().ToUpper();
                        }
                    }
                    if (objRetVal.errorMonotributo != null)
                    {
                        RetVal.Estado = "OBSERVADO";
                        RetVal.MsgError += objRetVal.errorMonotributo.ToString().ToUpper();
                    }
                }
            }
            catch (Exception ex)
            {
                RetVal.IsValid = false;
                RetVal.Estado = "INVALIDO";
                RetVal.MsgError = ex.Message.ToUpper();
            }
            return RetVal;
        }
        #endregion
    }

    public class enRetVal
    {
        public bool IsValid { get; set; }
        public string Estado { get; set; }
        public string RazonSocial { get; set; }
        public string Actividad { get; set; }
        public string MsgError { get; set; }
    }
}
