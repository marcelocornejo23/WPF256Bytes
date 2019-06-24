using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Acreedores
{
    #region enOPagoFacturas
    public class enOPagoFacturas : Edl256.cmBaseINot
    {
        public int DocID { get; set; }
        public int Item { get; set; }
        public string Comprobante { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Importe { get; set; }
    }
    #endregion

    #region enOPagoValores
    public class enOPagoValores : Edl256.cmBaseINot
    {
        public int DocID { get; set; }
        public int TBankID { get; set; }
        public int Item { get; set; }
        public string Tipo { get; set; }
        public string Numero { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Importe { get; set; }

        private string _bankname;
        public string BankName
        {
            get { return _bankname; }
            set
            {
                _bankname = value;
                RaisePropertyChanged("BankName");
                RaisePropertyChanged("Descripcion");
            }
        }
        private string _city;
        public string City
        {
            get { return _city; }
            set
            {
                _city = value;
                RaisePropertyChanged("City");
                RaisePropertyChanged("Descripcion");
            }
        }
        public string Descripcion
        {
            get
            {
                string RetVal = BankName.TrimEnd() + "   " + City.Trim();
                return RetVal;
            }
        }
    }
    #endregion

    #region enOPagoOtrosValores
    public class enOPagoOtrosValores
    {
        public int DocID { get; set; }
        public string Descripcion { get; set; }
        public decimal Importe { get; set; }
    }
    #endregion

    #region enOPagoRetIngBrutos
    public class enOPagoRetIngBrutos
    {
        public int DocID { get; set; }
        public string Descripcion { get; set; }
        public decimal Importe { get; set; }
    }
    #endregion

    #region enOPagoCabecera
    public class enOPagoCabecera : EdlERP.Comprobantes.enComprobante
    {
        public int DocID { get; set; }
        public int ComprobanteCopia { get; set; }
        public string Comprobante { get; set; }
        public string ComprobanteLetra { get; set; }
        public int ComprobantePuntoVenta { get; set; }
        public int ComprobanteNumero { get; set; }
        public string ComprobanteCodigoBarras { get; set; }
        public int ProvisorioNumero { get; set; }
        public DateTime ProvisorioFecha { get; set; }
        public DateTime FechaEmision { get; set; }
        public int EntidadCodigo { get; set; }
        public string EntidadCondicionIva { get; set; }
        public string EntidadCuit { get; set; }
        public string EntidadRazonSocial { get; set; }
        public string EntidadDomicilio { get; set; }
        public string EntidadLocalidad { get; set; }
        public string EntidadProvincia { get; set; }
        public string EntidadCodigoPostal { get; set; }
        public string ObservacionesCabecera { get; set; }
        public string ObservacionesPie { get; set; }
        public decimal TotalValores { get; set; }
        public decimal TotalAjuste { get; set; }
        public decimal TotalEfectivo { get; set; }
        public decimal TotalRetGanancias { get; set; }
        public decimal TotalRetIngBrutos { get; set; }
        public decimal TotalOtrosValores { get; set; }
        public decimal TotalPagado { get; set; }
        public decimal TotalCancelado { get; set; }
        public bool Anulado { get; set; }
    }
    #endregion

    #region enDocOPago
    public class enDocOPago : enOPagoCabecera
    {
        public List<enOPagoFacturas> Facturas = new List<enOPagoFacturas>();
        public List<enOPagoValores> Valores = new List<enOPagoValores>();
        public List<enOPagoRetIngBrutos> RetIngBrutos = new List<enOPagoRetIngBrutos>();
        public List<enOPagoOtrosValores> OtrosValores = new List<enOPagoOtrosValores>();
    }
    #endregion

    #region enOPagos
    public class enOPagos
    {
        public List<enOPagoCabecera> Cabecera = new List<enOPagoCabecera>();
        public List<enOPagoFacturas> Facturas = new List<enOPagoFacturas>();
        public List<enOPagoValores> Valores = new List<enOPagoValores>();
        public List<enOPagoRetIngBrutos> RetIngBrutos = new List<enOPagoRetIngBrutos>();
        public List<enOPagoOtrosValores> OtrosValores = new List<enOPagoOtrosValores>();
    }
    #endregion
}
