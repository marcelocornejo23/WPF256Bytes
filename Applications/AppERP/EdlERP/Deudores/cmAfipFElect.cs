using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Afip
{
    #region enFCETesting
    public class enFCETesting
    {
        public int PtoVta { get; set; }
        public int CbteNro { get; set; }
        public string CAE { get; set; }
        public string CAEVto { get; set; }
    }
    #endregion

    #region enFCERespuesta
    public class enFCERespuesta
    {
        public bool Autorizado { get; set; }
        public bool WSError { get; set; }
        public string Errores { get; set; }
        public string Observaciones { get; set; }
        public string CAE { get; set; }
        public string CAEVto { get; set; }
        public int PtoVta { get; set; }
        public string Cbte { get; set; }
        public int CbteTipo { get; set; }
        public int CbteNro { get; set; }
        public int ClienteID { get; set; }

        public DateTime FechaFac { get; set; }
        public string Cuit { get; set; }
        public decimal ImporteNeto { get; set; }
        public decimal ImportePerIB { get; set; }
        public decimal ImporteTotal { get; set; }
        public int RemPto { get; set; }
        public int RemNum { get; set; }
        public int DocID { get; set; }
    }
    #endregion
}
