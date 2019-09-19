using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP
{
    #region dgAdmDocSupp
    public class dgAdmDocSupp : Edl256.dgRowCrud
    {
        private int _admdocid;
        private string _admdocname;
        private bool _active;
        private DateTime _expdate;

        #region Properties
        public string AdmDocName
        {
            get { return _admdocname; }
            set { _admdocname = value; RaisePropertyChanged("AdmDocName"); }
        }
        public bool Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public DateTime ExpDate
        {
            get { return _expdate; }
            set { _expdate = value; RaisePropertyChanged("ExpDate"); }
        }
        #endregion

        #region Validation Unique
        public int AdmDocID
        {
            get { return _admdocid; }
            set
            {
                _admdocid = value;
                RaisePropertyChanged("AdmDocID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return AdmDocID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "AdmDocID":
                    if (AdmDocID == 0)
                        ErrorMsg = "DEBE SELECCIONARSE EL TIPO DE DOCUMENTO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region dgFacTypeSupp
    public class dgFacTypeSupp : Edl256.dgRowCrud
    {
        private int _factypeid;
        private string _factypename;
        private bool _active;
        private bool _isdefault;
        private string _accacrid;
        private string _accacrname;
        private int _gciatypeid;
        private string _gciatypename;
        private int _ordnum;

        #region Properties
        public string FacTypeName
        {
            get { return _factypename; }
            set { _factypename = value; RaisePropertyChanged("FacTypeName"); }
        }
        public bool Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public bool IsDefault
        {
            get { return _isdefault; }
            set { _isdefault = value; RaisePropertyChanged("IsDefault"); }
        }
        public string AccAcrID
        {
            get { return _accacrid; }
            set { _accacrid = value; RaisePropertyChanged("AccAcrID"); }
        }
        public string AccAcrName
        {
            get { return _accacrname; }
            set { _accacrname = value; RaisePropertyChanged("AccAcrName"); }
        }
        public int GciaTypeID
        {
            get { return _gciatypeid; }
            set { _gciatypeid = value; RaisePropertyChanged("GciaTypeID"); }
        }
        public string GciaTypeName
        {
            get { return _gciatypename; }
            set { _gciatypename = value; RaisePropertyChanged("GciaTypeName"); }
        }
        public int OrdNum
        {
            get { return _ordnum; }
            set { _ordnum = value; RaisePropertyChanged("OrdNum"); }
        }
        #endregion

        #region Validation Unique
        public int FacTypeID
        {
            get { return _factypeid; }
            set
            {
                _factypeid = value;
                RaisePropertyChanged("FacTypeID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return FacTypeID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "FacTypeID":
                    if (FacTypeID == 0)
                        ErrorMsg = "DEBE SELECCIONARSE EL TIPO DE FACTURACION";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region dgRetencionesIBSupp
    public class dgRetencionesIBSupp : Edl256.dgRowCrud
    {
        private int _taxid;
        private string _taxname;
        private decimal _tasa;
        private decimal _coeficiente;

        #region Properties
        public string TaxName
        {
            get { return _taxname; }
            set { _taxname = value; RaisePropertyChanged("TaxName"); }
        }
        public decimal Tasa
        {
            get { return _tasa; }
            set { _tasa = value; RaisePropertyChanged("Tasa"); }
        }
        public decimal Coeficiente
        {
            get { return _coeficiente; }
            set { _coeficiente = value; RaisePropertyChanged("Coeficiente"); }
        }
        #endregion

        #region Validation Unique
        public int TaxID
        {
            get { return _taxid; }
            set
            {
                _taxid = value;
                RaisePropertyChanged("TaxID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return TaxID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "TaxID":
                    if (TaxID ==0)
                        ErrorMsg = "DEBE SELECCIONARSE EL TIPO DE IMPUESTO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion
}
