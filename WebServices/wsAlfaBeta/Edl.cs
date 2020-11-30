using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace wsAlfaBeta
{
    #region Parametros
    public class parametros
    {
        public string ultimologMF;
        public string basecompleta;
    }
    #endregion

    #region AlfaBetaXml
    [XmlRoot("respuesta")]
    public class respuesta
    {
        public AlfaBetaError error;
        public basecompleta basecompleta;
    }
    #endregion

    #region AlfaBetaError
    public class AlfaBetaError
    {
        public string codigo { get; set; }
        public string descripcion { get; set; }
    }
    #endregion

    #region BaseCompleta

    public class basecompleta
    {
        public string ultimolog { get; set; }
    }
    #endregion

    #region Articulo

    public class articulo
    {
        public string log { get; set; }
        public string tipo { get; set; }
        public int id { get; set; }
        public string producto { get; set; }
        public string presentacion { get; set; }
        public decimal preciopublico { get; set; }
        public DateTime vigencia { get; set; }
        public string troquel { get; set; }
        public string codigobarras { get; set; }
        public string gtin { get; set; }
        public int idlaboratorio { get; set; }
        public int idtipoven { get; set; }
        public int idcontrol { get; set; }
        public int idtamanio { get; set; }
        public int idforma { get; set; }
        public int idvia { get; set; }
        public int idmonodroga { get; set; }
        public int idaccion { get; set; }
        public string potencia { get; set; }
        public int idpotencia { get; set; }
        public int unidades { get; set; }
        public int idcantidad { get; set; }
        public bool activo { get; set; }
        public bool importado  { get; set; }
        public bool frio { get; set; }
        public bool iva { get; set; }
        public bool gravamen { get; set; }
        public bool celiaco { get; set; }
    }
    #endregion

    #region Registro
    public class registro
    {
        public int id { get; set; }
        public string des { get; set; }
    }
    #endregion

    #region Notification
    public class Notification
    {
        public string Email { get; set; }
        public bool NotifyOk { get; set; }
        public bool NotifyErr { get; set; }
    }
    #endregion

    #region Service
    public class Service
    {
      public int ServiceID  { get; set; }
      public string ServiceName { get; set; }
      public string LogResponse { get; set; }

      public List<Notification> Notifications = new List<Notification>();
    }
    #endregion

    #region ServiceLog
    public class ServiceLog
    {
        public int ServiceID { get; set; }
        public string Params { get; set; }
        public string Response { get; set; }
        public bool ProcOk { get; set; }
        public string Msg { get; set; }
    }
    #endregion
}
