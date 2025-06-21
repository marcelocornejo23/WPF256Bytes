using System.Collections.Generic;

namespace WebROS.Models
{
    #region enConsultaDisponibilidad
    public class enConsultaDisponibilidad
    {
        public int CodigoCliente { get; set; }
        public int CodigoFacturacion { get; set; }
    }
    #endregion

    #region enConsultaDisponibilidadRenglon
    public class enConsultaDisponibilidadRenglon
    {
        public int CodigoAlfaBeta { get; set; }
        public string CodigoBarras { get; set; }
        public string Troquel { get; set; }
        public int Cantidad { get; set; }
    }
    #endregion
    public class enDocConsultaDisponibilidad : enConsultaDisponibilidad
    {
        public List<enConsultaDisponibilidadRenglon> Renglones = new List<enConsultaDisponibilidadRenglon>();
    }
}