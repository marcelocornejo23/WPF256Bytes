using System.Collections.Generic;

namespace WebROS.Models
{
    #region enDatosFacturacion
    public class enDatosFacturacion
    {
        public int CodigoCliente { get; set; }
        public int CodigoFacturacion { get; set; }
    }
    #endregion

    #region enDatosFacturacionPedido
    public class enDatosFacturacionPedido
    {
        public int NumeroPedido { get; set; }
        public int NumeroReferencia { get; set; }
    }
    #endregion
    public class enDocDatosFacturacion : enDatosFacturacion
    {
        public List<enDatosFacturacionPedido> Pedidos = new List<enDatosFacturacionPedido>();
    }
}