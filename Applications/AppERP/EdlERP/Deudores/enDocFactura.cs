using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Deudores
{
    #region enFacturaDetalle
    public class enFacturaDetalle : Edl256.cmBaseINot
    {
        public int DocID { get; set; }
        public int Item { get; set; }
        public string Descripcion { get; set; }
        public string Observaciones { get; set; }
        private decimal _precio;
        public decimal Precio
        {
            get { return _precio; }
            set
            {
                _precio = value;
                RaisePropertyChanged("Precio");
                RaisePropertyChanged("Total");
            }
        }
        private int _cantidad;
        public int Cantidad
        {
            get { return _cantidad; }
            set
            {
                _cantidad = value;
                RaisePropertyChanged("Cantidad");
                RaisePropertyChanged("Total");
            }
        }
        public decimal Total
        {
            get
            {
                decimal RetVal = Math.Round(Precio * Cantidad, 2);
                return RetVal;
            }
        }
    }
    #endregion

    #region enFacturaDesCheck
    public class enFacturaDesCheck : Edl256.cmBaseINot
    {
        public int DocID { get; set; }
        public int Item { get; set; }
        public string BankName { get; set; }
        public string City { get; set; }
        public string CheckNum { get; set; }
        public DateTime CheckDate { get; set; }
        private decimal _amount;
        public decimal Amount
        {
            get { return _amount; }
            set
            {
                _amount = value;
                RaisePropertyChanged("Amount");
                RaisePropertyChanged("Total");
            }
        }
        private decimal _amountexp;
        public decimal AmountExp
        {
            get { return _amountexp; }
            set
            {
                _amountexp = value;
                RaisePropertyChanged("AmountExp");
                RaisePropertyChanged("Total");
            }
        }
        public decimal Total
        {
            get
            {
                decimal RetVal = Amount + AmountExp;
                return RetVal;
            }
        }
    }
    #endregion

    #region enFacturaCabecera
    public class enFacturaCabecera : EdlERP.Comprobantes.enComprobante
    {
        public int DocID { get; set; }
        public int ComprobanteConcepto { get; set; }
        public int ComprobanteCopia { get; set; }

        private string _comprobanteletra;
        public string ComprobanteLetra
        {
            get { return _comprobanteletra; }
            set
            {
                _comprobanteletra = value;
                RaisePropertyChanged("ComprobanteLetra");
                RaisePropertyChanged("ComprobanteCodigo");
            }
        }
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
        public int ComprobantePuntoVenta { get; set; }
        public int ComprobanteNumero { get; set; }
        public string ComprobanteCodigoBarras { get; set; }

        private DateTime _fechaemision;
        public DateTime FechaEmision
        {
            get { return _fechaemision; }
            set
            {
                _fechaemision = value;
                RaisePropertyChanged("FechaEmision");
                RaisePropertyChanged("PlazoVencimiento");
            }
        }
        private DateTime _fechavencimiento;
        public DateTime FechaVencimiento
        {
            get { return _fechavencimiento; }
            set
            {
                _fechavencimiento = value;
                RaisePropertyChanged("FechaVencimiento");
                RaisePropertyChanged("PlazoVencimiento");
            }
        }
        public string PlazoVencimiento
        {
            get
            {
                string RetVal = "";
                int daysdiff = Edl256.Helper.DaysDiff(FechaEmision, FechaVencimiento);
                if (daysdiff > 0 & Comprobante == "FC")
                    RetVal = daysdiff.ToString().Trim() + " DIAS FECHA DE FACTURA";
                return RetVal;
            }
        }
        public string CondicionVenta { get; set; }
        public string FormaPago { get; set; }
        public int ClienteCodigo { get; set; }
        public DateTime FechaPeriodoDesde { get; set; }
        public DateTime FechaPeriodoHasta { get; set; }

        private int _diasvalores;
        public int DiasValores
        {
            get { return _diasvalores; }
            set
            {
                _diasvalores = value;
                RaisePropertyChanged("DiasValores");
                RaisePropertyChanged("PlazoValores");
            }
        }
        public string PlazoValores
        {
            get
            {
                string RetVal = "";
                if (DiasValores > 0 & Comprobante == "FC")
                    RetVal = DiasValores.ToString().Trim() + " DIAS FECHA DE FACTURA";
                return RetVal;
            }
        }

        public string ClienteCondicionIva { get; set; }
        public string ClienteCuit { get; set; }
        public string ClienteGln { get; set; }
        public string ClienteRazonSocial { get; set; }
        public string ClienteDomicilio { get; set; }
        public string ClienteLocalidad { get; set; }
        public string ClienteProvincia { get; set; }
        public string ClienteCodigoPostal { get; set; }
        public string ObservacionesCabecera { get; set; }
        public string ObservacionesPie { get; set; }
        public decimal SubTotalDetalle { get; set; }
        public decimal DescuentoImporte1 { get; set; }
        public decimal DescuentoImporte2 { get; set; }
        public decimal DescuentoGeneral { get; set; }
        public decimal DescuentoGeneralImporte { get; set; }
        public decimal DescuentoFinanciero { get; set; }
        public decimal DescuentoFinancieroImporte { get; set; }
        public string DescuentoFinancieroLeyenda { get; set; }

        private decimal _impuestosinternos;
        public decimal ImpuestosInternos
        {
            get { return _impuestosinternos; }
            set
            {
                _impuestosinternos = value;
                RaisePropertyChanged("ImpuestosInternos");
                RaisePropertyChanged("SubTotal");
            }
        }
        private decimal _importeiva;
        public decimal ImporteIva
        {
            get { return _importeiva; }
            set
            {
                _importeiva = value;
                RaisePropertyChanged("ImporteIva");
                RaisePropertyChanged("SubTotal");
            }
        }
        private decimal _percepcioniva;
        public decimal PercepcionIva
        {
            get { return _percepcioniva; }
            set
            {
                _percepcioniva = value;
                RaisePropertyChanged("PercepcionIva");
                RaisePropertyChanged("SubTotal");
            }
        }
        private decimal _percepcioningresosbrutos;
        public decimal PercepcionIngresosBrutos
        {
            get { return _percepcioningresosbrutos; }
            set
            {
                _percepcioningresosbrutos = value;
                RaisePropertyChanged("PercepcionIngresosBrutos");
                RaisePropertyChanged("SubTotal");
            }
        }
        private decimal _percepcionmunicipal;
        public decimal PercepcionMunicipal
        {
            get { return _percepcionmunicipal; }
            set
            {
                _percepcionmunicipal = value;
                RaisePropertyChanged("PercepcionMunicipal");
                RaisePropertyChanged("SubTotal");
            }
        }
        private decimal _otrostributos;
        public decimal OtrosTributos
        {
            get { return _otrostributos; }
            set
            {
                _otrostributos = value;
                RaisePropertyChanged("OtrosTributos");
                RaisePropertyChanged("SubTotal");
            }
        }

        private decimal _total;
        public decimal Total
        {
            get { return _total; }
            set
            {
                _total = value;
                RaisePropertyChanged("Total");
                RaisePropertyChanged("SubTotal");
            }
        }

        public decimal SubTotal
        {
            get
            {
                decimal RetVal = Total - ImpuestosInternos -
                    OtrosTributos - PercepcionIngresosBrutos -
                    PercepcionIva - PercepcionMunicipal -
                    (ComprobanteLetra != "A" ? 0 : ImporteIva);
                return RetVal;
            }
        }

        public decimal IvaTasa1 { get; set; }
        public decimal IvaImporte1 { get; set; }
        public decimal IvaTasa2 { get; set; }
        public decimal IvaImporte2 { get; set; }
        public string CAE { get; set; }
        public DateTime CAEFechaVencimiento { get; set; }
        public string CAECodificado { get; set; }
        public string CAECodigoBarras { get; set; }
        public string CAECodigoQR { get; set; }
        public int DetalleTipo { get; set; }
        public string ObsAdicionales1 { get; set; }
        public string ObsAdicionales2 { get; set; }
        public string ObsAdicionales3 { get; set; }
        public string ObsAdicionales4 { get; set; }
        public string ObsAdicionales5 { get; set; }
        public string ObsAdicionales6 { get; set; }
        public bool Anulado { get; set; }
        public int Remito { get; set; }
        public int ComprobanteCodigo { get; set; }

        //public int ComprobanteCodigo
        //{
        //    get
        //    {
        //        int RetVal = 0;
        //        switch (ComprobanteLetra)
        //        {
        //            case "A":
        //                switch (Comprobante)
        //                {
        //                    case "FC":
        //                        RetVal = 1;
        //                        break;
        //                    case "ND":
        //                        RetVal = 2;
        //                        break;
        //                    case "NC":
        //                        RetVal = 3;
        //                        break;
        //                    case "RE":
        //                        RetVal = 4;
        //                        break;
        //                    case "VC":
        //                        RetVal = 5;
        //                        break;
        //                }
        //                break;
        //            case "B":
        //                switch (Comprobante)
        //                {
        //                    case "FC":
        //                        RetVal = 6;
        //                        break;
        //                    case "ND":
        //                        RetVal = 7;
        //                        break;
        //                    case "NC":
        //                        RetVal = 8;
        //                        break;
        //                    case "RE":
        //                        RetVal = 9;
        //                        break;
        //                    case "VC":
        //                        RetVal = 10;
        //                        break;
        //                }
        //                break;
        //            case "C":
        //                switch (Comprobante)
        //                {
        //                    case "FC":
        //                        RetVal = 11;
        //                        break;
        //                    case "ND":
        //                        RetVal = 12;
        //                        break;
        //                    case "NC":
        //                        RetVal = 13;
        //                        break;
        //                    case "RE":
        //                        RetVal = 15;
        //                        break;
        //                }
        //                break;
        //        }
        //        return RetVal;
        //    }
        //}
    }
    #endregion

    #region enFacturaTributo
    public class enFacturaTributo
    {
        public int DocID { get; set; }
        public string Descripcion { get; set; }
        public string Observaciones { get; set; }
        public decimal BaseImponible { get; set; }
        public decimal Alicuota { get; set; }
        public decimal Importe { get; set; }
    }
    #endregion

    #region enDocFactura
    public class enDocFactura : enFacturaCabecera
    {
        public List<enFacturaDetalle> Detalle = new List<enFacturaDetalle>();
        public List<enFacturaDesCheck> Cheques = new List<enFacturaDesCheck>();
        public List<enFacturaTributo> Iva = new List<enFacturaTributo>();
        public List<enFacturaTributo> Tributos = new List<enFacturaTributo>();
    }
    #endregion

    #region enFacturas
    public class enFacturas
    {
        public List<enFacturaCabecera> Cabecera = new List<enFacturaCabecera>();
        public List<enFacturaDetalle> Detalle = new List<enFacturaDetalle>();
        public List<enFacturaDesCheck> Cheques = new List<enFacturaDesCheck>();
        public List<enFacturaTributo> Iva = new List<enFacturaTributo>();
        public List<enFacturaTributo> Tributos = new List<enFacturaTributo>();
    }
    #endregion

    #region cmQRBarCodeAfip
    public class cmQRBarCodeAfip : Edl256.cmBaseINPC
    {
        #region Fields
        private string _version = "1";
        private DateTime _docdate;
        private string _cuitemisor;
        private int _docpto;
        private int _docnum;
        private int _cbtetipo;
        private decimal _amount;
        private string _currency = "PES";
        private decimal _quotation = 1;
        private string _doctype = "80";
        private string _cuitreceptor;
        private string _tipocodaut = "E";
        private string _cae;
        #endregion

        #region Properties
        public string Version
        {
            get { return _version; }
            set { _version = value; RaisePropertyChanged("Version"); }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        public string CuitEmisor
        {
            get { return _cuitemisor; }
            set { _cuitemisor = value; RaisePropertyChanged("CuitEmisor"); }
        }
        public int DocPto
        {
            get { return _docpto; }
            set { _docpto = value; RaisePropertyChanged("DocPto"); }
        }
        public int DocNum
        {
            get { return _docnum; }
            set { _docnum = value; RaisePropertyChanged("DocNum"); }
        }
        public int CbteTipo
        {
            get { return _cbtetipo; }
            set { _cbtetipo = value; RaisePropertyChanged("CbteTipo"); }
        }
        public decimal Amount
        {
            get { return _amount; }
            set { _amount = value; RaisePropertyChanged("Amount"); }
        }
        public string Currency
        {
            get { return _currency; }
            set { _currency = value; RaisePropertyChanged("Currency"); }
        }
        public decimal Quotation
        {
            get { return _quotation; }
            set { _quotation = value; RaisePropertyChanged("Quotation"); }
        }
        public string DocType
        {
            get { return _doctype; }
            set { _doctype = value; RaisePropertyChanged("DocType"); }
        }
        public string CuitReceptor
        {
            get { return _cuitreceptor; }
            set { _cuitreceptor = value; RaisePropertyChanged("CuitReceptor"); }
        }
        public string TipoCodAut
        {
            get { return _tipocodaut; }
            set { _tipocodaut = value; RaisePropertyChanged("TipoCodAut"); }
        }
        public string Cae
        {
            get { return _cae; }
            set
            {
                _cae = value; RaisePropertyChanged("Cae");
                RaisePropertyChanged("QRAfipText");
            }
        }
        #endregion

        #region QRText
        public string QRText
        {
            get
            {
                string RetVal = "";
                string URL = "https://www.afip.gob.ar/fe/qr/?p=";
                string JSonText = "{" +
                    "\"ver\":" + Version.ToString().Trim() + "," +
                    "\"fecha\":\"" + Edl256.Helper.DateToYYYY_MM_DD(DocDate).Replace("/", "-") + "\"," +
                    "\"cuit\":" + CuitEmisor.ToString().Trim() + "," +
                    "\"ptoVta\":" + DocPto.ToString().Trim() + "," +
                    "\"tipoCmp\":" + CbteTipo.ToString().Trim() + "," +
                    "\"nroCmp\":" + DocNum.ToString().Trim() + "," +
                    "\"importe\":" + Amount.ToString().Trim().Replace(",", ".") + "," +
                    "\"moneda\":\"" + Currency.ToString().Trim() + "\"," +
                    "\"ctz\":" + DocPto.ToString().Trim() + "," +
                    "\"tipoDocRec\":" + DocType.ToString().Trim() + "," +
                    "\"nroDocRec\":" + CuitReceptor.ToString().Trim() + "," +
                    "\"tipoCodAut\":\"" + TipoCodAut.ToString().Trim() + "\"," +
                    "\"codAut\":" + Cae.ToString().Trim() + "," +
                    "}";
                string Base64Text = Edl256.Helper.Base64Encode(JSonText);
                RetVal = URL + Base64Text;
                return RetVal;
            }
        }
        #endregion
    }
    #endregion
}
