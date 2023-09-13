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
        private bool _revisar;
        private bool _revisado;
        private bool _serialized;
        private bool _labelled;
        private bool _active;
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
        public bool Revisar
        {
            get { return _revisar; }
            set { _revisar = value; RaisePropertyChanged("Revisar"); }
        }
        public bool Revisado
        {
            get { return _revisado; }
            set { _revisado = value; RaisePropertyChanged("Revisado"); }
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
        public bool Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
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
    public class dgProductData : EdlDRO.dgProdInfDetail
    {
        #region Fields
        public bool _inpricelist;
        public bool _enabled;
        //private bool _discontinued;
        private bool _revision;
        private string _revuser;
        private DateTime _revdate;
        private int _ptypeid;
        private string _ptypename;
        private int _amethid;
        private string _amethname;
        private int _tclassid;
        private string _tclassname;
        #endregion

        #region Properties
        public bool InPriceList
        {
            get { return _inpricelist; }
            set { _inpricelist = value; RaisePropertyChanged("InPriceList"); }
        }
        public bool Enabled
        {
            get { return _enabled; }
            set { _enabled = value; RaisePropertyChanged("Enabled"); }
        }
        //public bool Discontinued
        //{
        //    get { return _discontinued; }
        //    set { _discontinued = value; RaisePropertyChanged("Discontinued");}
        //}
        public int PTypeID
        {
            get { return _ptypeid; }
            set { _ptypeid = value; RaisePropertyChanged("PTypeID"); }
        }
        public string PTypeName
        {
            get { return _ptypename; }
            set { _ptypename = value; RaisePropertyChanged("PTypeName"); }
        }
        public int AMethID
        {
            get { return _amethid; }
            set { _amethid = value; RaisePropertyChanged("AMethID"); }
        }
        public string AMethName
        {
            get { return _amethname; }
            set { _amethname = value; RaisePropertyChanged("AMethName"); }
        }
        public int TClassID
        {
            get { return _tclassid; }
            set { _tclassid = value; RaisePropertyChanged("TClassID"); }
        }
        public string TClassName
        {
            get { return _tclassname; }
            set { _tclassname = value; RaisePropertyChanged("TClassName"); }
        }
        public bool Revision
        {
            get { return _revision; }
            set
            {
                _revision = value; RaisePropertyChanged("Revision");
                RaisePropertyChanged("Flag");
            }
        }
        public string RevUser
        {
            get { return _revuser; }
            set { _revuser = value; RaisePropertyChanged("RevUser"); }
        }
        public DateTime RevDate
        {
            get { return _revdate; }
            set { _revdate = value; RaisePropertyChanged("RevDate"); }
        }
        public string Flag
        {
            get
            {
                return Revision ? "green" : "white";
            }
        }
        #endregion

        #region Clipper
        private int _clipid;
        private string _clipname;
        private string _clipunit;
        public int ClipID
        {
            get { return _clipid; }
            set { _clipid = value; RaisePropertyChanged("ClipID"); }
        }
        public string ClipName
        {
            get { return _clipname; }
            set { _clipname = value; RaisePropertyChanged("ClipName"); }
        }
        public string ClipUnit
        {
            get { return _clipunit; }
            set { _clipunit = value; RaisePropertyChanged("ClipUnit"); }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "ProductName":
                    if (String.IsNullOrEmpty(ProductName))
                        ErrorMsg = "EL NOMBRE DEL PRODUCTO NO PUEDE QUEDAR VACIO";
                    break;
                case "Detail":
                    if (String.IsNullOrEmpty(Detail))
                        ErrorMsg = "LA PRESENTACION DEL PRODUCTO NO PUEDE QUEDAR VACIA";
                    break;
                case "UnitName":
                    if (String.IsNullOrEmpty(UnitName))
                        ErrorMsg = "LA DESCRIPCION DEL PRODUCTO POR UNIDAD NO PUEDE QUEDAR VACIA";
                    break;
                case "Untis":
                    if (Units == 0)
                        ErrorMsg = "LAS UNIDADES DEL PRODUCTO DEBE SER MAYOR QUE CERO";
                    break;
                case "DosageID":
                    if (DosageID == 0)
                        ErrorMsg = "DEBE ESPECIFICAR LA FORMA FARMACEUTICA";
                    break;
                case "CTempID":
                    if (CTempID == 0)
                        ErrorMsg = "DEBE ESPECIFICAR LA TEMPERATURA";
                    break;
                case "HTypeID":
                    if (HTypeID == 0)
                        ErrorMsg = "DEBE ESPECIFICAR EL TIPO DE COMERCIALIZACION";
                    break;
                case "LaboratoryID":
                    if (LaboratoryID == 0)
                        ErrorMsg = "DEBE ESPECIFICAR EL LABORATORIO";
                    break;
                case "DrugID":
                    if (DrugID == 0)
                        ErrorMsg = "DEBE ESPECIFICAR LA DROGA";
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
                return ProductID.ToString();
            }
        }
        #endregion
    }
    #endregion

    #region cmRegProductsData
    public class cmRegProductsData : rgProductsData
    {
        public Edl256.FullObservableCollection<dgProductData> Products = new Edl256.FullObservableCollection<dgProductData>();
        public List<dgProductData> ProdBase = new List<dgProductData>();
        public List<dgProductData> ProdUpdt = new List<dgProductData>();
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
            RaisePropertyChanged("SubQtyRev");
            RaisePropertyChanged("SubQtyPen");
        }
        public int SubQtyTot
        {
            get
            {
                return Products.Count();
            }
        }
        public int SubQtyRev
        {
            get
            {
                return Products.Where(x => x.Revision).Count();
            }
        }
        public int SubQtyPen
        {
            get
            {
                return Products.Where(x => !x.Revision).Count();
            }
        }
        #endregion

        #region ResetList
        public override void ResetList()
        {
            if (Products != null) Products.Clear();
            if (ProdBase != null) ProdBase.Clear();
            if (ProdUpdt != null) ProdUpdt.Clear();
        }
        #endregion

        #region Compare
        public bool Compare(bool Valid)
        {
            ProdUpdt.Clear();
            bool RetVal = false;
            for (int i = 0; i < Products.Count; i++)
            {
                if ((Products[i].ProductName != ProdBase[i].ProductName) ||
                    (Products[i].Detail != ProdBase[i].Detail) ||
                    (Products[i].UnitName != ProdBase[i].UnitName) ||
                    (Products[i].Units != ProdBase[i].Units) ||
                    (Products[i].Power != ProdBase[i].Power) ||
                    (Products[i].MUnitID != ProdBase[i].MUnitID) ||
                    (Products[i].UTypeID != ProdBase[i].UTypeID) ||
                    (Products[i].DosageID != ProdBase[i].DosageID) ||
                    (Products[i].CTempID != ProdBase[i].CTempID) ||
                    (Products[i].HTypeID != ProdBase[i].HTypeID) ||
                    (Products[i].CTempID != ProdBase[i].CTempID) ||
                    (Products[i].STypeID != ProdBase[i].STypeID) ||
                    (Products[i].AMethID != ProdBase[i].AMethID) ||
                    (Products[i].TClassID != ProdBase[i].TClassID) ||
                    (Products[i].PTypeID != ProdBase[i].PTypeID) ||
                    (Products[i].LaboratoryID != ProdBase[i].LaboratoryID) ||
                    (Products[i].DrugID != ProdBase[i].DrugID) ||
                    (Products[i].Troquel != ProdBase[i].Troquel) ||
                    (Products[i].BarCode != ProdBase[i].BarCode) ||
                    (Products[i].Gtin != ProdBase[i].Gtin) ||
                    (Products[i].Certificate != ProdBase[i].Certificate) ||
                    (Products[i].InPriceList != ProdBase[i].InPriceList) ||
                    (Products[i].Serialized != ProdBase[i].Serialized) ||
                    (Products[i].Labelled != ProdBase[i].Labelled) ||
                    (Products[i].SNTInf != ProdBase[i].SNTInf) ||
                    (Products[i].Discontinued != ProdBase[i].Discontinued) ||
                    (Products[i].Active != ProdBase[i].Active) ||
                    (Products[i].Enabled != ProdBase[i].Enabled) ||
                    (Products[i].Revision != ProdBase[i].Revision))
                {
                    RetVal = true;
                    if (Valid)
                    {
                        break;
                    }
                    ProdUpdt.Add(Products[i]);
                }
            }
            return RetVal;
        }
        #endregion
    }
    #endregion
}
