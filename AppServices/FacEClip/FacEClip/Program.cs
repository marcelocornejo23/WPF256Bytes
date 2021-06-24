using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.Configuration;
using System.Diagnostics;

namespace FacEClip
{
    class Program
    {
        public static string _UserLog="WS";
        public static Edl256.Srv.Service Service = new Edl256.Srv.Service();
        public static Edl256.Srv.ServiceLog SrvLog = new Edl256.Srv.ServiceLog();
        // registros en proceso en otras instancias
        public static List<Edl256.Srv.ServiceProcess> SrvInProc = new List<Edl256.Srv.ServiceProcess>();
        // registro a procesar en esta instancia
        public static List<Edl256.Srv.ServiceProcess> SrvProces = new List<Edl256.Srv.ServiceProcess>();
        public static bool _SendMail = false;
        [DllImport("kernel32.dll")]
        static extern bool AllocConsole();

        [DllImport("kernel32.dll")]
        public static extern Boolean FreeConsole();
        static void Main(string[] args)
        {
            string Result = "PROCESO TERMINADO EXITOSAMENTE";
            string Comprobantes = "";
            Brl256.Srv.brServices oSrv = new Brl256.Srv.brServices();
            try
            {
                #region Inicializar Servicio
                Service.ServiceID = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings.Get("ServiceID"));
                SrvLog.ServiceID = Service.ServiceID;
                SrvLog.Params = "";
                oSrv.GetServiceParams(Service, _UserLog);
                #endregion

                #region Obtener Registros en Proceso
                SrvInProc = oSrv.GetServiceProcess(Service.ServiceID, _UserLog);
                #endregion

                #region Obtener Comprobantes
                ProcFacturas oBiz = new ProcFacturas();
                int TmpPto = Bdl256.fnHelper.ConvertToInt32(System.Configuration.ConfigurationManager.AppSettings["TmpPto"]);
                oBiz.GetFacturas(TmpPto, SrvLog.ServiceID, Service.Automatic, SrvInProc, SrvProces);
                Comprobantes = "No se Encontraron Comprobantes Nuevos Para Agregar a la Base de Datos";
                #endregion

                #region Agregar Registros en Proceso y Autorizar Comprobantes
                List<Report.enDocPrinted> oDocClip = new List<Report.enDocPrinted>();
                if (SrvProces.Count > 0)
                {
                    oSrv.AddServiceProcess(SrvProces, _UserLog);
                    oBiz.UpdFacturas(oDocClip);
                    if (SrvProces.Count > 1)
                        Comprobantes = "Se Agregaron " + SrvProces.Count.ToString().Trim() + " Comprobantes a la Base de Datos";
                    else
                        Comprobantes = "Se Agrego un Comprobante a la Base de Datos";
                }
                #endregion

                #region Imprimir Comprobantes Pendientes de Impresion
                // se busca en la base de datos comprobantes pendientes de impresion
                // los mismos pueden proceder de este proceso o de anteriores 
                // donde fallo la impresion
                if (Program.Service.InitParams.Where(x => x.ParamName == "PrnEnabled").First().ParamValue.ToString() == "YES")
                {
                    Impresion oBip = new Impresion();
                    oBip.PrintDocs();
                }
                #endregion

                #region Actualizar Clipper
                // actualiza en clipper comprobantes originados en este proceso
                // o que quedaron sin actualizar en procesos anteriores
                if (oDocClip.Count > 0)
                {
                    Report.brInvDocs oBic = new Report.brInvDocs();
                    oBic.UpdClip(oDocClip);
                    if (Program.Service.InitParams.Where(x => x.ParamName == "UpdClipper").First().ParamValue.ToString() == "YES")
                    {
                        ProcessStartInfo oDos = new ProcessStartInfo();
                        oDos.UseShellExecute = true;
                        oDos.FileName = Program.Service.InitParams.Where(x => x.ParamName == "DOSFileName").First().ParamValue.ToString();
                        oDos.WorkingDirectory = Program.Service.InitParams.Where(x => x.ParamName == "DOSFilePath").First().ParamValue.ToString();
                        Process.Start(oDos);
                    }
                }
                #endregion

                #region Actualizar Registros en Proceso
                if (SrvProces.Count > 0)
                {
                    oSrv.UpdServiceProcess(SrvProces, _UserLog);
                }
                #endregion

                #region Notificar Log Sin Novedades
                    if (!_SendMail)
                {
                    SrvLog.Params = Comprobantes;
                    SrvLog.Msg = "";
                    SrvLog.Response =  "";
                    SrvLog.ProcOk = true;
                    SrvLog.InfLog = true;
                    Service.Prioridad = 2;
                    oSrv.UpdServiceLog(Program.Service, SrvLog, Program._UserLog);
                }
                #endregion
            }
            catch (Exception ex)
            {
                #region Notificar Errores
                Result = "PROCESO FINALIZADO CON ERRORES" + Environment.NewLine + ex.Message;
                try
                {
                    SrvLog.Msg = ex.Message;
                    SrvLog.Response = "";
                    SrvLog.ProcOk = false;
                    oSrv.UpdServiceLog(Program.Service, SrvLog, Program._UserLog);
                }
                catch (Exception exSrv)
                {
                    Result = Result + Environment.NewLine + exSrv.Message;
                }
                #endregion
            }
        }
    }
}
