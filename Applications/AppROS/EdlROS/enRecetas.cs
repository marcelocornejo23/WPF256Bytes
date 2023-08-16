using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlROS
{
    #region Afiliado
    public class enAfiliado
    {
        public string NroAfiliado { get; set; }
    }
    #endregion

    #region Respuesta03RRecetasProducto
    public class enRespuesta03RRecetasProducto
    {
        public string MsgID { get; set; }
        public string FormularioNumero { get; set; }
        public int NroLinea { get; set; }
        public string GenericoPresentacion { get; set; }
        public int CantidadPrescripta { get; set; }
        public string DrogaCodigo { get; set; }
        public string DrogaDescripcion { get; set; }
        public int NroItem { get; set; }
        public int AlfaBeta { get; set; }
        public string CodTroquel { get; set; }
        public string CodBarras { get; set; }
        public string Descripcion { get; set; }
        public string Estado { get; set; }
    }
    #endregion

    #region Respuesta03SRecetasDetalle
    public class enRespuesta03SRecetasDetalle
    {
        public string MsgID { get; set; }
        public string FormularioNumero { get; set; }
        public string Item { get; set; }
    }
    #endregion

    #region Respuesta03SRecetas
    public class enRespuesta03SRecetas
    {
        public string MsgID { get; set; }
        public string FormularioNumero { get; set; }
        public string FormularioFecha { get; set; }
        public string FormularioTipo { get; set; }
        public string FormularioSerie { get; set; }
        public string NroReceta { get; set; }
        public string Prescriptor { get; set; }

        public List<enRespuesta03SRecetasDetalle> Detalle = new List<enRespuesta03SRecetasDetalle>();
        public List<enRespuesta03RRecetasProducto> Productos = new List<enRespuesta03RRecetasProducto>();
    }
    #endregion

    #region Respuesta03S
    public class enRespuesta03S
    {
        public string Credencial { get; set; }
        public string Fecha { get; set; }
        public string Hora { get; set; }
        public string MsgID { get; set; }
        public string PrestadorCuit { get; set; }
        public string RtaCod { get; set; }
        public string RtaDescripcion { get; set; }
        public string NroReferencia { get; set; }

        public List<enRespuesta03SRecetas> Recetas = new List<enRespuesta03SRecetas>();
    }
    #endregion
}
