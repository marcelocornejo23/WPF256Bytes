using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    #region rgProductstHosp
    public class rgProductsHosp : Edl256.cmBaseINPC
    {
        #region Fields
        private int _laboratoryid;
        private int _drugid;
        private bool _pendientes;
        private bool _relacionados;
        private bool _nuevos;
        private bool _alfabeta;
        private bool _revision;
        private bool _discontinued;
        private bool _filterlab;
        private bool _filterdro;
        private DateTime _infdate;
        #endregion

        #region Properties
        public int LaboratoryID
        {
            get { return _laboratoryid; }
            set { _laboratoryid = value; RaisePropertyChanged("LaboratoryID"); }
        }
        public int DrugID
        {
            get { return _drugid; }
            set { _drugid = value; RaisePropertyChanged("DrugID"); }
        }
        public bool Pendientes
        {
            get { return _pendientes; }
            set { _pendientes = value; RaisePropertyChanged("Pendientes"); }
        }
        public bool Relacionados
        {
            get { return _relacionados; }
            set { _relacionados = value; RaisePropertyChanged("Relacionados"); }
        }
        public bool Nuevos
        {
            get { return _nuevos; }
            set { _nuevos = value; RaisePropertyChanged("Nuevos"); }
        }
        public bool AlfaBeta
        {
            get { return _alfabeta; }
            set { _alfabeta = value; RaisePropertyChanged("AlfaBeta"); }
        }
        public bool Revision
        {
            get { return _revision; }
            set { _revision = value; RaisePropertyChanged("Revision"); }
        }
        public bool Discontinued
        {
            get { return _discontinued; }
            set { _discontinued = value; RaisePropertyChanged("Discontinued"); }
        }
        public bool FilterLab
        {
            get { return _filterlab; }
            set { _filterlab = value; RaisePropertyChanged("FilterLab"); }
        }
        public bool FilterDro
        {
            get { return _filterdro; }
            set { _filterdro = value; RaisePropertyChanged("FilterDro"); }
        }
        public DateTime InfDate
        {
            get { return _infdate; }
            set { _infdate = value; RaisePropertyChanged("InfDate"); }
        }
        #endregion
    }
    #endregion

    #region dgProductHosp
    public class dgProductHosp : EdlDRO.dgProductDetail
    {
        #region Fields
        private int _prodcliid;
        private string _prodclidesc;
        private int _labcliid;
        private string _labcliname;
        private int _drugcliid;
        private int _unitscli;
        private string _drugcliname;
        private int _prodfoxid;
        private string _prodfoxdesc;
        private int _unitsfox;
        private bool _inpricelist;
        private string _lista;
        private string _codbarras;
        private int _qtyclip;
        private DateTime _ingdate;
        private DateTime _infdate;
        private string _facclip;
        private int _ingid;
        private string _remito;
        private string _factura;
        private int _proveedor;
        private int _cantidad;
        private string _lote;
        #endregion

        #region Properties
        public int ProdCliID
        {
            get { return _prodcliid; }
            set
            {
                _prodcliid = value; RaisePropertyChanged("ProdCliID");
                RaisePropertyChanged("Revprodcli");
            }
        }
        public int Revprodcli
        {
            get
            {
                int RetVal = 0;
                if (ProdCliID == 0)
                {
                    RetVal = ProdFoxID > 0 ? 1 : 2;
                }
                return RetVal;
            }
        }
        public string ProdCliDesc
        {
            get { return _prodclidesc; }
            set { _prodclidesc = value; RaisePropertyChanged("ProdCliDesc"); }
        }
        public int LabCliID
        {
            get { return _labcliid; }
            set { _labcliid = value; RaisePropertyChanged("LabCliID"); }
        }
        public string LabCliName
        {
            get { return _labcliname; }
            set { _labcliname = value; RaisePropertyChanged("LabCliName"); }
        }
        public int DrugCliID
        {
            get { return _drugcliid; }
            set { _drugcliid = value; RaisePropertyChanged("DrugCliID"); }
        }
        public string DrugCliName
        {
            get { return _drugcliname; }
            set { _drugcliname = value; RaisePropertyChanged("DrugCliName"); }
        }
        public int UnitsCli
        {
            get { return _unitscli; }
            set
            {
                _unitscli = value; RaisePropertyChanged("UnitsCli");
                RaisePropertyChanged("Revision");
            }
        }
        public bool Revision
        {
            get { return ProdCliID > 0 & UnitsCli == 0 ? true : false; }
        }
        public int ProdFoxID
        {
            get { return _prodfoxid; }
            set
            {
                _prodfoxid = value; RaisePropertyChanged("ProdFoxID");
                RaisePropertyChanged("Revprodcli");
            }
        }
        public string ProdFoxDesc
        {
            get { return _prodfoxdesc; }
            set { _prodfoxdesc = value; RaisePropertyChanged("ProdFoxDesc"); }
        }
        public int UnitsFox
        {
            get { return _unitsfox; }
            set { _unitsfox = value; RaisePropertyChanged("UnitsFox"); }
        }
        public bool InPriceList
        {
            get { return _inpricelist; }
            set { _inpricelist = value; RaisePropertyChanged("InPriceList"); }
        }
        public string Lista
        {
            get { return _lista; }
            set { _lista = value; RaisePropertyChanged("Lista"); }
        }
        public string CodBarras
        {
            get { return _codbarras; }
            set { _codbarras = value; RaisePropertyChanged("CodBarras"); }
        }
        public int QtyClip
        {
            get { return _qtyclip; }
            set { _qtyclip = value; RaisePropertyChanged("QtyClip"); }
        }
        public DateTime IngDate
        {
            get { return _ingdate; }
            set { _ingdate = value; RaisePropertyChanged("IngDate"); }
        }
        public string ErpDate
        {
            get { return Edl256.Helper.ConvertToYY_MM_DD(_ingdate); }
        }

        public string CliDate
        {
            get { return Edl256.Helper.ConvertToYY_MM_DD(_infdate); }
        }
        public DateTime InfDate
        {
            get { return _infdate; }
            set { _infdate = value; RaisePropertyChanged("InfDate"); }
        }
        public string FacClip
        {
            get { return _facclip; }
            set { _facclip = value; RaisePropertyChanged("FacClip"); }
        }
        public int IngID
        {
            get { return _ingid; }
            set { _ingid = value; RaisePropertyChanged("IngID"); }
        }
        public string Remito
        {
            get { return _remito; }
            set { _remito = value; RaisePropertyChanged("Remito"); }
        }
        public string Factura
        {
            get { return _factura; }
            set { _factura = value; RaisePropertyChanged("Factura"); }
        }
        public int Proveedor
        {
            get { return _proveedor; }
            set { _proveedor = value; RaisePropertyChanged("Proveedor"); }
        }
        public int Cantidad
        {
            get { return _cantidad; }
            set { _cantidad = value; RaisePropertyChanged("Cantidad"); }
        }
        public string Lote
        {
            get { return _lote; }
            set { _lote = value; RaisePropertyChanged("Lote"); }
        }
        public string Flag
        {
            get
            {
                return Discontinued ? "gray" : "white";
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "UntisFox":
                    if (UnitsFox == 0 & ProdFoxID > 0)
                        ErrorMsg = "LAS UNIDADES DEL PRODUCTO FOXPRO DEBE SER MAYOR QUE CERO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return ProdCliID > 0 ? ProdCliID.ToString() + ProductID.ToString() : ProductID.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region cmRegProductsHosp
    public class cmRegProductsHosp : rgProductsHosp
    {
        public Edl256.FullObservableCollection<dgProductHosp> Products = new Edl256.FullObservableCollection<dgProductHosp>();

        public cmRegProductsHosp()
        {
            Products.CollectionChanged += Products_CollectionChanged;
        }

        #region Products_CollectionChanged
        private void Products_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            UpdTotal();
        }

        public void UpdTotal()
        {
            RaisePropertyChanged("SubQtyTot");
            RaisePropertyChanged("SubQtyHos");
            RaisePropertyChanged("SubQtyPen");
        }
        public int SubQtyTot
        {
            get
            {
                return Products.Count();
            }
        }
        public int SubQtyHos
        {
            get
            {
                return Products.Where(x => x.ProductID > 0).Count();
            }
        }
        public int SubQtyPen
        {
            get
            {
                return Products.Count() - Products.Where(x => x.ProductID > 0).Count();
            }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Products != null) Products.Clear();
        }
        #endregion
    }
    #endregion
}
