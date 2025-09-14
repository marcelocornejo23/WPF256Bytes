using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Acreedores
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
    public class enDocFactura : EdlERP.Acreedores.enFacturaCabecera
    {
        public List<EdlERP.Acreedores.enFacturaDetalle> Detalle = new List<EdlERP.Acreedores.enFacturaDetalle>();
        public List<enFacturaDesProd> Productos = new List<enFacturaDesProd>();

        public int Copies { get; set; }
        public int CopDif { get; set; }

        private int _diasentrega;
        public int DiasEntrega
        {
            get { return _diasentrega; }
            set
            {
                _diasentrega = value;
                RaisePropertyChanged("DiasEntrega");
                RaisePropertyChanged("PlazoEntrega");
            }
        }
        public string PlazoEntrega
        {
            get
            {
                string RetVal = "";
                if (DiasEntrega > 0)
                    RetVal = DiasEntrega.ToString().Trim() + " DIAS";
                return RetVal;
            }

        }
    }
    #endregion

    #region enFacturas
    public class enFacturas 
    {
        public List<EdlERP.Acreedores.enFacturaCabecera> Cabecera = new List<EdlERP.Acreedores.enFacturaCabecera>();
        public List<EdlERP.Acreedores.enFacturaDetalle> Detalle = new List<EdlERP.Acreedores.enFacturaDetalle>();
        public List<enFacturaDesProd> Productos = new List<enFacturaDesProd>();
    }
    #endregion
}
