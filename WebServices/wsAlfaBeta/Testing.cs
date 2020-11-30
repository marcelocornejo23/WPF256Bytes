using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace wsAlfaBeta
{
    public class Prueba
    {
        #region Constructor
        private WebReference.abWsDescargas ws;
        private string WsUrl = "";
        private string WsUser = "";
        private string WsPass = "";
        private string DownLoadFolder = "";
        private string ExtractFolder = "";
        private string UserLog = "";
        public Prueba(string WsUrl, string WsUser, string WsPass, string DownLoadFolder, string UserLog)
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
        public string Testing(int UltimoLogMF, string BaseCompleta)
        {
            string PathNode = BaseCompleta == "S" ? "//respuesta//basecompleta/" : "";
            string RetVal = "";
            try
            {
                string TxtPath = ExtractFolder + "\\datos.txt";
                //XmlDocument XmlDoc = new XmlDocument();
                //XmlDoc.Load(TxtPath);
                //string XmlData = XmlDoc.InnerXml;
                //Brl oBrl = new Brl();
                //string XmlPath = "registros/registro";
                //oBrl.UpdLaboratorios(XmlData, XmlPath, UserLog);
                //RetVal = "ME CONECTE RE BIEN A ALFABETA";
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region Testingxx
        public string Testingxx(int UltimoLogMF, string BaseCompleta)
        {
            string PathNode = BaseCompleta == "S" ? "//respuesta//basecompleta/" : "";
            string RetVal = "";
            try
            {
                //string TxtPath = ExtractFolder + "\\datos.txt";
                //XmlDocument XmlDoc = new XmlDocument();
                //XmlDoc.Load(TxtPath);
                //string XmlData = XmlDoc.SelectSingleNode(PathNode + "Laborato").InnerXml;
                //XmlData = "<?xml version=\"1.0\" encoding=\"ISO - 8859 - 1\"?>" +
                // "< registros xmlns: xsi = \"http://www.w3.org/2001/XMLSchema-instance\" xmlns: xsd = \"http://www.w3.org/2001/XMLSchema\" > " +
                //XmlData + "</registros>";
                //Brl oBrl = new Brl();
                //string XmlPath = "respuesta/basecompleta/Laborato";
                //oBrl.UpdLaboratorios(XmlData, XmlPath, UserLog);
                RetVal = "ME CONECTE RE BIEN A ALFABETA";
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion
    }
}
