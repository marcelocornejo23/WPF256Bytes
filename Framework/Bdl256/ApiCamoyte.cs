using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bdl256.ApiCamoyte
{
    #region LoginResponse
    public class LoginResponse : Bdl256.LoginResponse
    {
        public string CodDrog { get; set; }
    }
    #endregion

    #region Autorizacion
    public class Autorizacion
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
        public string Fcomu { get; set; }
        public string Freceta { get; set; }
        public int Troquel1 { get; set; }
        public int Cantidad1 { get; set; }
        public string Medicamento1 { get; set; }
        public int Troquel2 { get; set; }
        public int Cantidad2 { get; set; }
        public string Medicamento2 { get; set; }
        public string GTIN1 { get; set; }
        public string GTIN2 { get; set; }
        public string AlfaBeta1 { get; set; }
        public string AlfaBeta2 { get; set; }
        public string RecetaCompleta { get; set; }
        public string IdRef { get; set; }
        public string Archivo { get; set; }
        public int TotalLinea { get; set; }
    }
    #endregion

    #region Medicamento
    public class Medicament
    {
        public string Medicamento { get; set; }
        public string Presentacion { get; set; }
        public string Troquel { get; set; }
        public string IdAlfaBeta { get; set; }
        public string GTIN { get; set; }
    }
    #endregion

    #region Farmacias
    public class Farmacia
    {
        public string codFar { get; set; }
        public string convenio { get; set; }
        public string gln { get; set; }
        public string cuit { get; set; }
        public string farmacia { get; set; }
        public string direccion { get; set; }
        public string nroDir { get; set; }
        public string cp { get; set; }
        public string provinciaFar { get; set; }
        public string localidadFar { get; set; }
        public string telefonoFar { get; set; }
    }
    #endregion

    #region Convenios
    public class Convenio
    {
        public int cod_Oper { get; set; }
        public string convenio { get; set; }
    }
    #endregion
}
