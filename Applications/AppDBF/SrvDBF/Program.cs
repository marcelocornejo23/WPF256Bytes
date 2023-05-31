using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.Configuration;
using System.Diagnostics;

namespace SrvDBF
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

        //PARA QUE FUNCIONE
        //ALIBOS, FACBOS, FAVBOS,  VTABOS,  PREBOS, MSTBOS DELETE FOR YEAR(fec)<2018
        //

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
                Service.Testing = true;
                #endregion

                Errors += Process1();
                Errors += Process2();
                Errors += Process3();
                Errors += Process4();
                //Errors += Process5();
                //Errors += Process6();
                //Errors += Process7();
                //Errors += Process8();
                //Errors += Process9();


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

        #region Process1
        private static string Process1()
        {
            string Errors = "";
            try
            {
                Errors += ClipperToSql("ASCBOS", "[dbf].[uspUpdcliASCBOS]");
                //Errors += ClipperToSql("CTCBOS", "[dbf].[uspUpdcliCTCBOS]");
                Errors += ClipperToSql("VENBOS", "[dbf].[uspUpdvenVENBOS]");
                Errors += ClipperToSql("CLIBOS", "[dbf].[uspUpdcliCLIBOS]");
                Errors += ClipperToSql("RUBBOS", "[dbf].[uspUpdcliRUBBOS]");
                Errors += ClipperToSql("ALPBOS", "[dbf].[uspUpdprdALPBOS]");
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Errors;
        }
        #endregion

        #region Process2
        private static string Process2()
        {
            string Errors = "";
            try
            {
                Errors += ClipperToSql("ACFBOS", "[dbf].[uspUpdalfACFBOS]");
                Errors += ClipperToSql("LABBOS", "[dbf].[uspUpdalfLABBOS]");
                Errors += ClipperToSql("MONBOS", "[dbf].[uspUpdalfMONBOS]");

                Errors += ClipperToSql("ANEBOS", "[dbf].[uspUpdprdANEBOS]");
                Errors += ClipperToSql("CPRBOS", "[dbf].[uspUpdprdCPRBOS]");
                Errors += ClipperToSql("GRUBOS", "[dbf].[uspUpdprdGRUBOS]");
                Errors += ClipperToSql("LANBOS", "[dbf].[uspUpdprdLANBOS]");
                Errors += ClipperToSql("LHHBOS", "[dbf].[uspUpdprdLHHBOS]");
                Errors += ClipperToSql("LHOBOS", "[dbf].[uspUpdprdLHOBOS]");
                Errors += ClipperToSql("LISBOS", "[dbf].[uspUpdprdLISBOS]");
                Errors += ClipperToSql("LPGBOS", "[dbf].[uspUpdprdLPGBOS]");
                Errors += ClipperToSql("LPOBOS", "[dbf].[uspUpdprdLPOBOS]");
                Errors += ClipperToSql("PPCBOS", "[dbf].[uspUpdprdPPCBOS]");
                Errors += ClipperToSql("TIPBOS", "[dbf].[uspUpdprdTIPBOS]");
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Errors;
        }
        #endregion

        #region Process3
        private static string Process3()
        {
            string Errors = "";
            try
            {
                Errors += ClipperToSql("LICBOS", "[dbf].[uspUpdvtaLICBOS]");
                //Errors += ClipperToSql("ALIBOS", "[dbf].[uspUpdvtaALIBOS]");
                Errors += ClipperToSql("PEVBOS", "[dbf].[uspUpdvtaPEVBOS]");
                Errors += ClipperToSql("REVBOS", "[dbf].[uspUpdvtaREVBOS]");
                Errors += ClipperToSql("MSTBOS", "[dbf].[uspUpdstoMSTBOS]");
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Errors;
        }
        #endregion

        #region Process4
        private static string Process4()
        {
            string Errors = "";
            try
            {
                Errors += ClipperToSql("STOBOS", "[dbf].[uspUpdprdSTOBOS]");
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Errors;
        }
        #endregion

        #region Process5
        private static string Process5()
        {
            string Errors = "";
            try
            {
                Errors += ClipperToSql("FAVBOS", "[dbf].[uspUpdvtaFAVBOS]");
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Errors;
        }
        #endregion

        #region Process6
        private static string Process6()
        {
            string Errors = "";
            try
            {
                Errors += ClipperToSql("FACBOS", "[dbf].[uspUpdcomFACBOS]");
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Errors;
        }
        #endregion

        #region Process7
        private static string Process7()
        {
            string Errors = "";
            try
            {
                Errors += ClipperToSql("VTABOS", "[dbf].[uspUpdvtaVTABOS]");
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Errors;
        }
        #endregion

        #region Process8
        private static string Process8()
        {
            string Errors = "";
            try
            {
                Errors += ClipperToSql("COMBOS", "[dbf].[uspUpdcomCOMBOS]");
                Errors += ClipperToSql("DECBOS", "[dbf].[uspUpdcomDECBOS]");
                Errors += ClipperToSql("PECBOS", "[dbf].[uspUpdcomPECBOS]");
                Errors += ClipperToSql("RECBOS", "[dbf].[uspUpdcomRECBOS]");

                Errors += ClipperToSql("CREBOS", "[dbf].[uspUpdvtaCREBOS]");
                Errors += ClipperToSql("DEVBOS", "[dbf].[uspUpdvtaDEVBOS]");
                Errors += ClipperToSql("NOTBOS", "[dbf].[uspUpdvtaNOTBOS]");
                Errors += ClipperToSql("NVEBOS", "[dbf].[uspUpdvtaNVEBOS]");

                Errors += ClipperToSql("CLABOS", "[dbf].[uspUpdgenCLABOS]");


                Errors += ClipperToSql("MATBOS", "[dbf].[uspUpdvtaMATBOS]");
                Errors += ClipperToSql("PREBOS", "[dbf].[uspUpdvtaPREBOS]");

                Errors += ClipperToSql("LOTBOS", "[dbf].[uspUpdstoLOTBOS]");
                Errors += ClipperToSql("MALBOS", "[dbf].[uspUpdvarMALBOS]");
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Errors;
        }
        #endregion

        #region Process9
        private static string Process9()
        {
            string Errors = "";
            try
            {
                //Errors += ClipperToSql("ASIBOS", "[dbf].[uspUpdconASIBOS]");
                //Errors += ClipperToSql("CASBOS", "[dbf].[uspUpdconCASBOS]");
                //Errors += ClipperToSql("ASVBOS", "[dbf].[uspUpdvenASVBOS]");
                //Errors += ClipperToSql("CTVBOS", "[dbf].[uspUpdvenCTVBOS]");
                //Errors += ClipperToSql("ZONBOS", "[dbf].[uspUpdcliZONBOS]");
                //Errors += ClipperToSql("BANBOS", "[dbf].[uspUpdfinBANBOS]");
                //Errors += ClipperToSql("BAPBOS", "[dbf].[uspUpdfinBAPBOS]");
                //Errors += ClipperToSql("CHRBOS", "[dbf].[uspUpdfinCHRBOS]");
                //Errors += ClipperToSql("DEPBOS", "[dbf].[uspUpdfinDEPBOS]");
                //Errors += ClipperToSql("GASBOS", "[dbf].[uspUpdfinGASBOS]");
                //Errors += ClipperToSql("INGBOS", "[dbf].[uspUpdfinINGBOS]");
                //Errors += ClipperToSql("LIBBOS", "[dbf].[uspUpdfinLIBBOS]");
                //Errors += ClipperToSql("LIEBOS", "[dbf].[uspUpdfinLIEBOS]");
                //Errors += ClipperToSql("PRVBOS", "[dbf].[uspUpdgenPRVBOS]");
                //Errors += ClipperToSql("ASPBOS", "[dbf].[uspUpdproASPBOS]");
                //Errors += ClipperToSql("PROBOS", "[dbf].[uspUpdproPROBOS]");
                //Errors += ClipperToSql("RUPBOS", "[dbf].[uspUpdproRUPBOS]");
                //Errors += ClipperToSql("CTPBOS", "[dbf].[uspUpdproCTPBOS]");
                //Errors += ClipperToSql("CHEBOS", "[dbf].[uspUpdfinCHEBOS]");

                //Errors += ClipperToSql("CFLBOS", "[dbf].[uspUpdconCFLBOS]");
                //Errors += ClipperToSql("ESRBOS", "[dbf].[uspUpdconESRBOS]");
                //Errors += ClipperToSql("PCOBOS", "[dbf].[uspUpdconPCOBOS]");
                //Errors += ClipperToSql("PLABOS", "[dbf].[uspUpdconPLABOS]");
                //Errors += ClipperToSql("PRGBOS", "[dbf].[uspUpdconPRGBOS]");
                //Errors += ClipperToSql("RETBOS", "[dbf].[uspUpdconRETBOS]");
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Errors;
        }
        #endregion

        #region ClipperToSql
        private static string ClipperToSql(string DbfName, string SpName)
        {
            string RetVal = "";
            try
            {
                string DbfPath = GetDBFPath();
                DalDBF.ClipperSQL oDal = new DalDBF.ClipperSQL();
                int Rows = oDal.UpdData(DbfPath, DbfName, SpName, "SRV");
                oDal = null;
            }
            catch (Exception ex)
            {
                RetVal = SpName + " " + ex.Message + Environment.NewLine;
            }
            return RetVal;
        }
        #endregion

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
