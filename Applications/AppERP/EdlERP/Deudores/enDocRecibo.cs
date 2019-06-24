using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Deudores
{
    #region enReciboFacturas
    public class enReciboFacturas : Edl256.cmBaseINot
    {
        public int DocID { get; set; }
        public int Item { get; set; }
        public string Comprobante { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Importe { get; set; }
    }
    #endregion

    #region enReciboValores
    public class enReciboValores : Edl256.cmBaseINot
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

    #region enReciboOtrosValores
    public class enReciboOtrosValores
    {
        public int DocID { get; set; }
        public string Descripcion { get; set; }
        public decimal Importe { get; set; }
    }
    #endregion

    #region enReciboRetIngBrutos
    public class enReciboRetIngBrutos
    {
        public int DocID { get; set; }
        public string Descripcion { get; set; }
        public decimal Importe { get; set; }
    }
    #endregion

    #region enReciboCabecera
    public class enReciboCabecera : EdlERP.Comprobantes.enComprobante
    {
        public int DocID { get; set; }
        public int ComprobanteCopia { get; set; }

        private string _comprobante;
        public string Comprobante
        {
            get { return _comprobante; }
            set
            {
                _comprobante = value;
                RaisePropertyChanged("Comprobante");
                RaisePropertyChanged("ComprobanteCodigo");
            }
        }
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
        public int ComprobanteCodigo
        {
            get
            {
                int RetVal = 0;
                switch (Comprobante)
                {
                    case "RE":
                        RetVal = 1;
                        break;
                    case "OP":
                        RetVal = 2;
                        break;
                }
                return RetVal;
            }
        }
    }
    #endregion

    #region enDocRecibo
    public class enDocRecibo : enReciboCabecera
    {
        public List<enReciboFacturas> Facturas = new List<enReciboFacturas>();
        public List<enReciboValores> Valores = new List<enReciboValores>();
        public List<enReciboRetIngBrutos> RetIngBrutos = new List<enReciboRetIngBrutos>();
        public List<enReciboOtrosValores> OtrosValores = new List<enReciboOtrosValores>();
    }
    #endregion

    #region enRecibos
    public class enRecibos
    {
        public List<enReciboCabecera> Cabecera = new List<enReciboCabecera>();
        public List<enReciboFacturas> Facturas = new List<enReciboFacturas>();
        public List<enReciboValores> Valores = new List<enReciboValores>();
        public List<enReciboRetIngBrutos> RetIngBrutos = new List<enReciboRetIngBrutos>();
        public List<enReciboOtrosValores> OtrosValores = new List<enReciboOtrosValores>();
    }
    #endregion
}
