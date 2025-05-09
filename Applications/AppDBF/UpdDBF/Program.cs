using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace UpdDBF
{
    class Program
    {
        public static string _UserLog = "SRV";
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
            string Errors = "";
            Brl256.Srv.brServices oSrv = new Brl256.Srv.brServices();
            try
            {
                #region Inicializar Servicio
                Service.ServiceID = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings.Get("ServiceID"));
                SrvLog.ServiceID = Service.ServiceID;
                SrvLog.Params = "";
                oSrv.GetServiceParams(Service, _UserLog);
                #endregion

                string PathDBF = GetDBFPath();
                BrlDBF.brUpdDBF oBrl = new BrlDBF.brUpdDBF();
                //Errors += oBrl.UpdFavBos(PathDBF, _UserLog);

                Errors += oBrl.UpdCliBos(PathDBF, _UserLog);
                Errors += oBrl.UpdCtcBos(PathDBF, _UserLog);
                Errors += oBrl.UpdRecBos(PathDBF, _UserLog);

                BrlDBF.brUpdSQL oBrs = new BrlDBF.brUpdSQL();
                Errors += oBrs.UpdCliSql(PathDBF, _UserLog);
                //Errors += oBrs.UpdFinSql(PathDBF, _UserLog);

                if (!Service.Testing)
                {
                    ProcessStartInfo oDos = new ProcessStartInfo();
                    oDos.UseShellExecute = true;
                    oDos.FileName = "CSQLFAV.EXE";
                    oDos.WorkingDirectory = System.Configuration.ConfigurationManager.AppSettings.Get("SRVPath");
                    System.Diagnostics.Process.Start(oDos);
                }
                #region Notificar Log Sin Novedades
                SrvLog.Msg = String.IsNullOrEmpty(Errors) ? Result : "PROCESO EJECUTADO CON ERRORES" + Environment.NewLine + Environment.NewLine + Errors;
                SrvLog.Response = "";
                SrvLog.ProcOk = String.IsNullOrEmpty(Errors) ? true : false;
                oSrv.UpdServiceLog(Program.Service, SrvLog, Program._UserLog);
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

        #region GetDBFPath
        public static string GetDBFPath()
        {
            string sqlconstr = "";
            if (Environment.UserDomainName.ToUpper() == System.Configuration.ConfigurationManager.AppSettings["testdomain"]
                                || Environment.UserDomainName.ToUpper() == "PCMARSHALL")
                sqlconstr = System.Configuration.ConfigurationManager.AppSettings["DBFtesting"];
            else
                sqlconstr = System.Configuration.ConfigurationManager.AppSettings["DBFPath"];
            return sqlconstr;
        }
        #endregion
    }
}
