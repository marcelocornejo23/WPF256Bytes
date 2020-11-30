using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;


namespace wsAlfaBeta
{
    public class Client
    {
        #region Constructor
        private WebReference.abWsDescargas ws;
        private string WsUrl = "";
        private string WsUser = "";
        private string WsPass = "";
        private string DownLoadFolder = "";
        private string ExtractFolder = "";
        private string UserLog = "";
        public Client(string WsUrl, string WsUser, string WsPass, string DownLoadFolder, string UserLog)
        {
            try
            {
                this.WsUrl = WsUrl;
                this.WsUser = WsUser;
                this.WsPass = WsPass;
                this.DownLoadFolder = DownLoadFolder;
                this.ExtractFolder = DownLoadFolder + "\\UnZip";
                this.UserLog = UserLog;
                ws = new WebReference.abWsDescargas();
                ws.Url = WsUrl;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region Testing
        public string Testing(string BaseCompleta)
        {
            string RetVal = "";

            Service objSrv = new Service();
            objSrv.ServiceID = 1;
            ServiceLog objLog = new ServiceLog();
            objLog.ServiceID = objSrv.ServiceID;
            objLog.Params = "";
            objLog.Response = "";
            Brl oBrl = new Brl();

            try
            {
                RetVal = oBrl.GetServiceParams(objSrv);

                #region Solicitud
                string PathNode = BaseCompleta == "S" ? "//respuesta//basecompleta/" : "//respuesta/";
                parametros Params = new parametros();
                Params.ultimologMF = objSrv.LogResponse;
                Params.basecompleta = BaseCompleta;
                XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
                ns.Add("", "");
                XmlSerializer xsSubmit = new XmlSerializer(typeof(parametros));
                var subReq = Params;
                var xml = "";
                using (var sww = new StringWriter())
                {
                    using (XmlWriter writer = XmlWriter.Create(sww))
                    {
                        xsSubmit.Serialize(writer, subReq, ns);
                        xml = sww.ToString();
                    }
                }
                xml = xml.Replace("<?xml version=\"1.0\" encoding=\"utf-16\"?>", "");
                #endregion

                #region Procesar
                try
                {
                    string Fecha = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff").Replace(" ", "").Replace("-", "").Replace(":", "").Replace(".", "");
                    Fecha = Fecha.Substring(0, Fecha.Length - 3);
                    string FileName = "ALFABETA" + Fecha + (BaseCompleta == "S" ? "BASE" : "DIARIO") + ".ZIP";

                    #region Descargar del WebService
                    byte[] Descargas = ws.actualizar(Convert.ToInt32(WsUser), true, WsPass, xml);
                    HelperFiles.ExtractFile(DownLoadFolder, FileName, Descargas);
                    #endregion

                    #region Descomprimir Archivo
                    string ZipPath = DownLoadFolder + "\\" + FileName;
                    HelperFiles.UnZipFile(ZipPath, ExtractFolder);
                    #endregion

                    string FilePath = ExtractFolder + "\\datos.txt";
                    respuesta objDoc = HelperBase.DeserializeXMLFileToObject<respuesta>(FilePath);
                    if (objDoc.error.codigo.ToString().Trim() != "0")
                    {
                        RetVal = "WebService " + objDoc.error.codigo.ToString() + " " + objDoc.error.descripcion.ToString(); ;
                    }
                    else
                    {
                        if (objDoc.basecompleta != null)
                        {
                            objLog.Response = objDoc.basecompleta.ultimolog.ToString();
                            RetVal = oBrl.UpdAlfaBAeta(true, FilePath, PathNode, UserLog);
                        }
                        else
                        {
                            RetVal = oBrl.UpdAlfaBAeta(false, FilePath, PathNode, UserLog);
                        }
                    }
                }
                catch (Exception ex)
                {
                    RetVal = "Aplicacion " + ex.Message;
                }
                objLog.Msg = RetVal;
                objLog.ProcOk = RetVal.Length == 0 ? true : false;
                #endregion

                string SqlResult = oBrl.UpdServiceLog(objLog);

                RetVal = RetVal + SqlResult;
            }
            catch (Exception ex)
            {
                RetVal = ex.Message;
            }
            SendMail(objSrv, RetVal, objLog.Response);
            return RetVal;
        }
        #endregion

        private void SendMail(Service objSrv, string Status, string Response)
        {
            try
            {
                string ToAddress = "";
                string Subject = "NOTIFICACION SERVICIO " + objSrv.ServiceName + " RESULTADO " +
                    (Status == "" ? "SATISFACTORIO" : "ERRONEO");
                string Body = Status == "" ? "" : "MENSAJE DEL SERVICIO " + Status + Environment.NewLine + Environment.NewLine;
                    Body=Body+Response == "" ? "" : "RESPUESTA DEL SERVICIO " + Response;
                foreach (Notification item in objSrv.Notifications)
                {
                    if((item.NotifyErr & Status!="") || (item.NotifyOk & Status == ""))
                    {
                        ToAddress = ToAddress + item.Email + ";";
                    }
                }
                if (ToAddress != "")
                {
                    ToAddress = ToAddress.Substring(0, ToAddress.Length - 1);
                    HelperEmail.Send(ToAddress, Subject, Body);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}


