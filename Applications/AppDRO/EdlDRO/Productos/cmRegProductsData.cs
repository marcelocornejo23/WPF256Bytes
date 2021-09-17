using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    #region rgProductstData
    public class rgProductsData : Edl256.cmBaseINPC
    {
        #region Fields
        private int _laboratoryid;
        private int _drugid;
        private int _ptypeid;
        private int _dosageid;
        private int _htypeid;
        private int _amethid;
        private int _ctypeid;
        private int _stypeid;
        private int _tclassid;
        private int _ctempid;
        private bool _facturados;
        private bool _revision;
        private bool _serialized;
        private bool _labelled;
        private bool _sntinf;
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
        public int PTypeID
        {
            get { return _ptypeid; }
            set { _ptypeid = value; RaisePropertyChanged("PTypeID"); }
        }
        public int DosageID
        {
            get { return _dosageid; }
            set { _dosageid = value; RaisePropertyChanged("DosageID"); }
        }
        public int HTypeID
        {
            get { return _htypeid; }
            set { _htypeid = value; RaisePropertyChanged("HTypeID"); }
        }
        public int AMethID
        {
            get { return _amethid; }
            set { _amethid = value; RaisePropertyChanged("AMethID"); }
        }
        public int CTypeID
        {
            get { return _ctypeid; }
            set { _ctypeid = value; RaisePropertyChanged("CTypeID"); }
        }
        public int STypeID
        {
            get { return _stypeid; }
            set { _stypeid = value; RaisePropertyChanged("STypeID"); }
        }
        public int TClassID
        {
            get { return _tclassid; }
            set { _tclassid = value; RaisePropertyChanged("TClassID"); }
        }
        public int CTempID
        {
            get { return _ctempid; }
            set { _ctempid = value; RaisePropertyChanged("CTempID"); }
        }
        public bool Facturados
        {
            get { return _facturados; }
            set { _facturados = value; RaisePropertyChanged("Facturados"); }
        }
        public bool Revision
        {
            get { return _revision; }
            set { _revision = value; RaisePropertyChanged("Revision"); }
        }
        public bool Serialized
        {
            get { return _serialized; }
            set { _serialized = value; RaisePropertyChanged("Discontinued"); }
        }
        public bool Labelled
        {
            get { return _labelled; }
            set { _labelled = value; RaisePropertyChanged("Labelled"); }
        }
        public bool SNTInf
        {
            get { return _sntinf; }
            set { _sntinf = value; RaisePropertyChanged("SNTInf"); }
        }
        #endregion
    }
    #endregion

    #region dgProductData
    public class dgProductData : EdlDRO.dgProductDetail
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
        private bool _discontinued;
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
        public bool Discontinued
        {
            get { return _discontinued; }
            set
            {
                _discontinued = value; RaisePropertyChanged("Discontinued");
                RaisePropertyChanged("Flag");
            }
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
                        ErrorMsg = "LAS UNIDADES DEL PRODUCTO FOXPRO DEBER SER MAYOR QUE CERO";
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
                return ProdCliID > 0 ? ProdCliID.ToString() : ProductID.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region cmRegProductsData
    public class cmRegProductsData : rgProductsData
    {
        public Edl256.FullObservableCollection<dgProductData> Products = new Edl256.FullObservableCollection<dgProductData>();

        public cmRegProductsData()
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
