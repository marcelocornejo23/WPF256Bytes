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
    public class dgProductData : EdlDRO.dgProductDetail
    {
        #region Fields
        private bool _discontinued;
        private string _power;
        private bool _revision;
        private string _revuser;
        private DateTime _revdate;
        private int _ptypeid;
        private string _ptypename;
        private int _dosageid;
        private string _dosagename;
        private string _dosageunit;
        private int _munitid;
        private string _munitname;
        private int _utypeid;
        private string _utypename;
        private int _amethid;
        private string _amethname;
        private string _ctypename;
        private string _stypename;
        private int _tclassid;
        private string _tclassname;
        #endregion

        #region Properties
        public bool Discontinued
        {
            get { return _discontinued; }
            set { _discontinued = value; RaisePropertyChanged("Discontinued");}
        }
        public string Power
        {
            get { return _power; }
            set { _power = value; RaisePropertyChanged("Power"); }
        }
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
        public int DosageID
        {
            get { return _dosageid; }
            set { _dosageid = value; RaisePropertyChanged("DosageID"); }
        }
        public string DosageName
        {
            get { return _dosagename; }
            set { _dosagename = value; RaisePropertyChanged("DosageName"); }
        }
        public string DosageUnit
        {
            get { return _dosageunit; }
            set { _dosageunit = value; RaisePropertyChanged("DosageUnit"); }
        }
        public int MUnitID
        {
            get { return _munitid; }
            set { _munitid = value; RaisePropertyChanged("MUnitID"); }
        }
        public string MUnitName
        {
            get { return _munitname; }
            set { _munitname = value; RaisePropertyChanged("MUnitName"); }
        }
        public int UTypeID
        {
            get { return _utypeid; }
            set { _utypeid = value; RaisePropertyChanged("UTypeID"); }
        }
        public string UTypeName
        {
            get { return _utypename; }
            set { _utypename = value; RaisePropertyChanged("MUnitName"); }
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
        public string CTypeName
        {
            get { return _ctypename; }
            set { _ctypename = value; RaisePropertyChanged("CTypeName"); }
        }
        public string STypeName
        {
            get { return _stypename; }
            set { _stypename = value; RaisePropertyChanged("STypeName"); }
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
                _discontinued = value; RaisePropertyChanged("Revision");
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

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "Untis":
                    if (Units == 0)
                        ErrorMsg = "LAS UNIDADES DEL PRODUCTO DEBE SER MAYOR QUE CERO";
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
        }
        #endregion
    }
    #endregion
}
