using System;
using System.Runtime.Serialization;
using System.ServiceModel;

namespace WebROS
{
    // NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de interfaz "IService1" en el código y en el archivo de configuración a la vez.
    [ServiceContract]
    public interface IWSPedidos
    {
        [OperationContract]
        Pedido SolicitarPedidoPrueba(string Valor);

        [OperationContract]
        string SolicitarPedido(string solicitud);

        [OperationContract]
        string SolicitarRespuestaPedido(string solicitud);

        [OperationContract]
        string SolicitarDatosFacturacion(string solicitud);

        [OperationContract]
        string ConsultarDisponibilidadProductos(string solicitud);
    }

    [DataContract]
    public class Respuesta
    {
        [DataMember]
        public string XmlRta { get; set; }
    }

    [DataContract]
    public class Pedido : BaseRespuesta
    {
        [DataMember]
        public int NroPedido { get; set; }
        [DataMember]
        public DateTime Fecha { get; set; }

        //Esta propiedad al no tener el [DataMember] no debería aparecer en el WebService
        public string Secreto { get; set; }
    }

    [DataContract]
    public class BaseRespuesta
    {
        [DataMember]
        public string MensajeRta { get; set; }
        [DataMember]
        public string Error { get; set; }
    }
}