using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlROS.IGM
{
    #region enFarmacias
    public class enFarmacias
    {
        public int CodigoCliente { get; set; }
        public int CustomerID { get; set; }
        public string Descripcion { get; set; }
        public string Cuit { get; set; }
        public string Gln { get; set; }
        public string CodigoPami { get; set; }
        public bool Active { get; set; }
        public string Direccion { get; set; }
        public string Localidad { get; set; }
        public string Prv { get; set; }
        public string Provincia { get; set; }
        public bool ErpVinculado { get; set; }
        public bool ErpDiferencias { get; set; }
    }
    #endregion

    #region cmFarmacias
    public class cmFarmacias : Edl256.cmCRUD
    {
        private int _codigocliente;
        private int _codigofacturacion;
        private string _descripcion;
        private bool? _active;
        private bool? _enabled;
        private int _customerid;
        private string _direccion;
        private string _localidad;
        private string _prv;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int CodigoCliente
        {
            get { return _codigocliente; }
            set { _codigocliente = value; RaisePropertyChanged("CodigoCliente"); }
        }
        public int CodigoFacturacion
        {
            get { return _codigofacturacion; }
            set { _codigofacturacion = value; RaisePropertyChanged("CodigoFacturacion"); }
        }
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; RaisePropertyChanged("Descripcion"); }
        }
        public int CustomerID
        {
            get { return _customerid; }
            set { _customerid = value; RaisePropertyChanged("CustomerID"); }
        }
        public string Direccion
        {
            get { return _direccion; }
            set { _direccion = value; RaisePropertyChanged("Direccion"); }
        }
        public string Localidad
        {
            get { return _localidad; }
            set { _localidad = value; RaisePropertyChanged("Localidad"); }
        }
        public string Prv
        {
            get { return _prv; }
            set { _prv = value; RaisePropertyChanged("Prv"); }
        }
        public bool? Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public bool? Enabled
        {
            get { return _enabled; }
            set { _enabled = value; RaisePropertyChanged("Enabled"); }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (!(bool)_enabled) retval = "darkslategray";
                else
                {
                    if (_active != true) retval = "gray";
                }
                return retval;
            }
        }
    }
    #endregion

    #region rfFarmacias
    public class rfFarmacias : Edl256.cmReps
    {
        public int CodigoLocalidad { get; set; }
        public int CodigoProvincia { get; set; }
    }
    #endregion
}
