using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace SrvERP
{
    class Program
    {
        public static string _UserLog = "SRV";
        public static EdlSRV.Service Service = new EdlSRV.Service();
        public static EdlSRV.ServiceLog SrvLog = new EdlSRV.ServiceLog();
        // registros en proceso en otras instancias
        public static List<EdlSRV.ServiceProcess> SrvInProc = new List<EdlSRV.ServiceProcess>();
        // registro a procesar en esta instancia
        public static List<EdlSRV.ServiceProcess> SrvProces = new List<EdlSRV.ServiceProcess>();
        public static bool _SendMail = false;
        [DllImport("kernel32.dll")]
        static extern bool AllocConsole();

        [DllImport("kernel32.dll")]
        public static extern Boolean FreeConsole();

        static void Main(string[] args)
        {
            string Result = "PROCESO TERMINADO EXITOSAMENTE";
            string Errors = "";
            BrlSRV.brServices oSrv = new BrlSRV.brServices();
            try
            {
                #region Inicializar Servicio
                Service.ServiceID = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings.Get("ServiceID"));
                SrvLog.ServiceID = Service.ServiceID;
                SrvLog.Params = "";
                oSrv.GetServiceParams(Service, _UserLog);
                Service.Testing = true;
                #endregion

                Errors += UpdLogistica();
                                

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

        #region Logistica
        private static string UpdLogistica()
        {
            string Errors = "";
            try
            {
                Errors += UpdateFromERP("[log].[uspUpdFromErpCarriers]");
                Errors += UpdateFromERP("[log].[uspUpdFromErpCarrierZones]");
                Errors += UpdateFromERP("[log].[uspUpdFromErpDeliveryPerson]");
                Errors += UpdateFromERP("[log].[uspUpdFromErpCarrierCoverage]");
                Errors += UpdateFromERP("[log].[uspUpdFromErpCarrierDelivery]");
                Errors += UpdateFromERP("[log].[uspUpdFromErpPackages]");
                Errors += UpdateFromERP("[log].[uspUpdFromErpShipments]");
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Errors;
        }
        #endregion

        #region UpdateFromERP
        private static string UpdateFromERP(string SpName)
        {
            string RetVal = "";
            try
            {
                DalSrvERP oDal = new DalSrvERP();
                int Rows = oDal.UpdData(SpName, "SRV");
                oDal = null;
            }
            catch (Exception ex)
            {
                RetVal = SpName + " " + ex.Message + Environment.NewLine;
            }
            return RetVal;
        }
        #endregion
    }
}
