using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    #region enCustomerType
    public class enCustomerType
    {
        public int CustTypeID { get; set; }
        public string Name { get; set; }
    }
    #endregion

    #region cmCustomerType
    public class cmCustomerType : Edl256.cmCRUD
    {
        private int _custtypeid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int CustTypeID
        {
            get { return _custtypeid; }
            set { _custtypeid = value; RaisePropertyChanged("CustTypeID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
    }
    #endregion

    #region dgCustomerType
    public class dgCustomerType : Edl256.dgRowCrud
    {
        private int _custtypeid;
        private string _custtypename;
        private bool? _include;

        #region Properties
        public string CustTypeName
        {
            get { return _custtypename; }
            set { _custtypename = value; RaisePropertyChanged("CustTypeName"); }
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
        public int CustTypeID
        {
            get { return _custtypeid; }
            set
            {
                _custtypeid = value;
                RaisePropertyChanged("CustTypeID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return CustTypeID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "CustTypeID":
                    if (CustTypeID == 0)
                        ErrorMsg = "DEBE SELECCIONARSE EL TIPO DE CLIENTE";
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
