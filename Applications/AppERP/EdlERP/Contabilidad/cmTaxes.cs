using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    #region cmTaxes
    public class cmTaxes : Edl256.cmCRUD
    {
        private int _taxid;
        private string _name;
        private string _shortname;
        private bool? _active;
        private bool? _enabled;
        private string _accountid;
        private string _accountname;
        private bool? _general;
        private int _taxtypeid;
        private int _taxgroupid;
        private string _provinceid;
        private string _comprobante;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int TaxID
        {
            get { return _taxid; }
            set { _taxid = value; RaisePropertyChanged("TaxID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public string ShortName
        {
            get { return _shortname; }
            set { _shortname = value; RaisePropertyChanged("ShortName"); }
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
        public string AccountID
        {
            get { return _accountid; }
            set { _accountid = value; RaisePropertyChanged("AccountID"); }
        }
        public string AccountName
        {
            get { return _accountname; }
            set { _accountname = value; RaisePropertyChanged("AccountName"); }
        }
        public bool? General
        {
            get { return _general; }
            set { _general = value; RaisePropertyChanged("General"); }
        }
        public int TaxTypeID
        {
            get { return _taxtypeid; }
            set { _taxtypeid = value; RaisePropertyChanged("TaxTypeID"); }
        }
        public int TaxGroupID
        {
            get { return _taxgroupid; }
            set { _taxgroupid = value; RaisePropertyChanged("TaxGroupID"); }
        }
        public string ProvinceID
        {
            get { return _provinceid; }
            set { _provinceid = value; RaisePropertyChanged("ProvinceID"); }
        }
        public string Comprobante
        {
            get { return _comprobante; }
            set { _comprobante = value; RaisePropertyChanged("Comprobante"); }
        }
    }
    #endregion

    #region dgTaxes
    public class dgTaxes : Edl256.dgRowCrud
    {
        private int _taxid;
        private string _taxname;
        private string _shortname;
        private int _taxtypeid;
        private int _taxgroupid;
        private bool _active;

        #region Properties
        public string TaxName
        {
            get { return _taxname; }
            set { _taxname = value; RaisePropertyChanged("TaxName"); }
        }
        public string ShortName
        {
            get { return _shortname; }
            set { _shortname = value; RaisePropertyChanged("ShortName"); }
        }
        public int TaxTypeID
        {
            get { return _taxtypeid; }
            set { _taxtypeid = value; RaisePropertyChanged("TaxTypeID"); }
        }
        public int TaxGroupID
        {
            get { return _taxgroupid; }
            set { _taxgroupid = value; RaisePropertyChanged("TaxGroupID"); }
        }
        public bool Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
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
                    if (TaxID == 0)
                        ErrorMsg = "DEBE SELECCIONARSE EL TIPO DE IMPUESTO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion
}
