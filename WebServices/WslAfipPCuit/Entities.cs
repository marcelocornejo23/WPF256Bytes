using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WslAfipPCuit
{
    #region Domicilio
    public class Domicilio
    {
        public string Direccion { get; set; }
        public string CodigoPostal { get; set; }
        public string Localidad { get; set; }
        public int IdProvincia { get; set; }
        public string Provincia { get; set; }
    }
    #endregion

    #region Actividad
    public class Actividad
    {
        public long IdActividad { get; set; }
        public string Descripcion { get; set; }
        public int Nomenclador { get; set; }
        public int Periodo { get; set; }
        public int Orden { get; set; }
    }
    #endregion

    #region Impuesto
    public class Impuesto
    {
        public int IdImpuesto { get; set; }
        public string Descripcion { get; set; }
        public int Periodo { get; set; }
    }
    #endregion

    #region Regimen
    public class Regimen
    {
        public int IdRegimen { get; set; }
        public string Descripcion { get; set; }
        public int IdImpuesto { get; set; }
        public int Periodo { get; set; }
        public string TipoRegimen { get; set; }
    }
    #endregion

    #region Categoria
    public class Categoria
    {
        public int IdCategoria { get; set; }
        public string Descripcion { get; set; }
        public int IdImpuesto { get; set; }
        public int Periodo { get; set; }
    }
    #endregion

    #region Constancia
    public class Constancia
    {
        public long IdPersona { get; set; }
        public string Estado { get; set; }
        public string RazonSocial { get; set; }
        public string TipoPersona { get; set; }
        public string Regimen { get; set; }
        public string[] ErrorConstancia { get; set; }
        public string[] ErrorRegimen { get; set; }
        public string ErrorMensaje { get; set; }
        public bool IsValid { get; set; }
        public bool WSError { get; set; }

        public Domicilio Domicilio = new Domicilio();
        public Categoria Categoria = new Categoria();
        public List<Actividad> Actvidades = new List<Actividad>();
        public List<Impuesto> Impuestos = new List<Impuesto>();
        public List<Regimen> Regimenes = new List<Regimen>();
    }
    #endregion
}
