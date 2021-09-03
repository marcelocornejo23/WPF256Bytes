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
        private bool _filterlab;
        private bool _filterdro;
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
        private string _drugcliname;
        private int _prodfoxid;
        private string _prodfoxdesc;
        private bool _inpricelist;
        #endregion

        #region Properties
        public int ProdCliID
        {
            get { return _prodcliid; }
            set { _prodcliid = value; RaisePropertyChanged("ProdCliID"); }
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
        public int ProdFoxID
        {
            get { return _prodfoxid; }
            set { _prodfoxid = value; RaisePropertyChanged("ProdFoxID"); }
        }
        public string ProdFoxDesc
        {
            get { return _prodfoxdesc; }
            set { _prodfoxdesc = value; RaisePropertyChanged("ProdFoxDesc"); }
        }
        public bool InPriceList
        {
            get { return _inpricelist; }
            set { _inpricelist = value; RaisePropertyChanged("InPriceList"); }
        }
        #endregion

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return ProdCliID > 0 ? ProdCliID.ToString() : ProductID.ToString();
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
