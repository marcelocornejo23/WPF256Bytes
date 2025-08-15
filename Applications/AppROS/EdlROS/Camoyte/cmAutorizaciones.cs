using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlROS.Camoyte
{
    #region AutorizacionDto
    public class AutorizacionDto
    {
        public int ID { get; set; }
        public string Estado { get; set; }
        public string Convenio { get; set; }
        public int Cod_Drog { get; set; }
        public string NroAfiliado { get; set; }
        public string Afiliado { get; set; }
        public string CodFar { get; set; }
        public string Farmacia { get; set; }
        public string Receta { get; set; }
        public string CodAuto { get; set; }
        public string Freceta { get; set; }
        public string Fcomu { get; set; }
        public int Troquel1 { get; set; }
        public int Cantidad1 { get; set; }
        public string Medicamento1 { get; set; }
        public int? Troquel2 { get; set; }
        public int? Cantidad2 { get; set; }
        public string Medicamento2 { get; set; }
        public string Letra { get; set; }
        public string GTIN1 { get; set; }
        public string GTIN2 { get; set; }
        public string AlfaBeta1 { get; set; }
        public string AlfaBeta2 { get; set; }
        public string RecetaCompleta { get; set; }
        public string RecetaCompartida { get; set; }
        public string IdRef { get; set; }
        public string Archivo { get; set; }
        public int TotalLinea { get; set; }
    }
    #endregion
}
