using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    #region enSupplierType
    public class enSupplierType
    {
        public int SuppTypeID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
    }
    #endregion

    #region cmSupplierType
    public class cmSupplierType : Edl256.cmCRUD
    {
        private int _supptypeid;
        private string _name;
        private bool? _active;
        private bool? _enabled;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int SuppTypeID
        {
            get { return _supptypeid; }
            set { _supptypeid = value; RaisePropertyChanged("SuppTypeID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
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

    #region dgSupplierType
    public class dgSupplierType : Edl256.dgRowCrud
    {
        private int _supptypeid;
        private string _supptypename;
        private bool? _include;

        #region Properties
        public string SuppTypeName
        {
            get { return _supptypename; }
            set { _supptypename = value; RaisePropertyChanged("SuppTypeName"); }
        }
        public bool? Include
        {
            get { return _include; }
            set
            {
                _include = value;
                RaisePropertyChanged("Include");
                RaisePropertyChanged("Exclude");
            }
        }
        public bool? Exclude
        {
            get { return !_include; }
        }
        #endregion

        #region Validation Unique
        public int SuppTypeID
        {
            get { return _supptypeid; }
            set
            {
                _supptypeid = value;
                RaisePropertyChanged("SuppTypeID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return SuppTypeID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "SuppTypeID":
                    if (SuppTypeID == 0)
                        ErrorMsg = "DEBE SELECCIONARSE EL TIPO DE PROVEEDOR";
                    break;
                case "Include":
                    if (Include == null)
                        ErrorMsg = "DEBE INDICAR SI ESTE RENGLON SE INCLUYE O SE EXCLUYE";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion
}
