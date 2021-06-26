using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Deudores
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
    public class enDocFactura: EdlERP.Deudores.enFacturaCabecera
    {
        public List<EdlERP.Deudores.enFacturaDetalle> Detalle = new List<EdlERP.Deudores.enFacturaDetalle>();
        public List<EdlERP.Deudores.enFacturaDesCheck> Cheques = new List<EdlERP.Deudores.enFacturaDesCheck>();
        public List<EdlERP.Deudores.enFacturaTributo> Iva = new List<EdlERP.Deudores.enFacturaTributo>();
        public List<EdlERP.Deudores.enFacturaTributo> Tributos = new List<EdlERP.Deudores.enFacturaTributo>();
        public List<enFacturaDesProd> Productos = new List<enFacturaDesProd>();

        public int Copies { get; set; }
        public int CopDif { get; set; }
    }
    #endregion

    #region enFacturas
    public class enFacturas 
    {
        public List<EdlERP.Deudores.enFacturaCabecera> Cabecera = new List<EdlERP.Deudores.enFacturaCabecera>();
        public List<EdlERP.Deudores.enFacturaDetalle> Detalle = new List<EdlERP.Deudores.enFacturaDetalle>();
        public List<EdlERP.Deudores.enFacturaDesCheck> Cheques = new List<EdlERP.Deudores.enFacturaDesCheck>();
        public List<EdlERP.Deudores.enFacturaTributo> Iva = new List<EdlERP.Deudores.enFacturaTributo>();
        public List<EdlERP.Deudores.enFacturaTributo> Tributos = new List<EdlERP.Deudores.enFacturaTributo>();
        public List<enFacturaDesProd> Productos = new List<enFacturaDesProd>();
    }
    #endregion
}
