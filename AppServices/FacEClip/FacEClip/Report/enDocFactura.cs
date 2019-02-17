using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FacEClip.Report
{
    #region enFacturaDesProd
    public class enFacturaDesProd : Edl256.cmBaseINot
    {
        public int DocID { get; set; }
        public int DisID { get; set; }
        public DateTime RemDate { get; set; }
        public int RemPto { get; set; }
        public int RemNum { get; set; }
        public int Item { get; set; }
        public int ProductID { get; set; }
        public string Producto { get; set; }
        public string Laboratorio { get; set; }
        public string Obs { get; set; }
        public string Lote { get; set; }
        public string Vto { get; set; }

        private decimal _preciobase;
        public decimal PrecioBase
        {
            get { return _preciobase; }
            set
            {
                _preciobase = value;
                RaisePropertyChanged("PrecioBase");
                RaisePropertyChanged("Total");
            }
        }
        public decimal Dto1 { get; set; }
        public decimal Dto2 { get; set; }
        public decimal PrecioUnitario { get; set; }
        public int DecPrice { get; set; }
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
                decimal RetVal = Math.Round(PrecioBase * Cantidad, 2);
                return RetVal;
            }
        }
    }
    #endregion

    #region enFactura
    public class enDocFactura : ERP.enFacturaCabecera
    {
        public List<ERP.enFacturaDetalle> Detalle = new List<ERP.enFacturaDetalle>();
        public List<ERP.enFacturaDesCheck> Cheques = new List<ERP.enFacturaDesCheck>();
        public List<ERP.enFacturaTributo> Iva = new List<ERP.enFacturaTributo>();
        public List<ERP.enFacturaTributo> Tributos = new List<ERP.enFacturaTributo>();
        public List<enFacturaDesProd> Productos = new List<enFacturaDesProd>();
    }
    #endregion

    #region enFacturas
    public class enFacturas
    {
        public List<ERP.enFacturaCabecera> Cabecera = new List<ERP.enFacturaCabecera>();
        public List<ERP.enFacturaDetalle> Detalle = new List<ERP.enFacturaDetalle>();
        public List<ERP.enFacturaDesCheck> Cheques = new List<ERP.enFacturaDesCheck>();
        public List<ERP.enFacturaTributo> Iva = new List<ERP.enFacturaTributo>();
        public List<ERP.enFacturaTributo> Tributos = new List<ERP.enFacturaTributo>();
        public List<enFacturaDesProd> Productos = new List<enFacturaDesProd>();
    }
    #endregion

    #region enDocPrinted
    public class enDocPrinted
    {
        public int DocID { get; set; }
        public int CodCli { get; set; }
        public string DocTip { get; set; }
        public int DocPto { get; set; }
        public int DocNum { get; set; }
        public int TmpPto { get; set; }
        public int TmpNum { get; set; }
    }
    #endregion   
}
