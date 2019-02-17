using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP.Deudores
{
    public class dgAdmDocType : Edl256.dgRow
    {
        private int _admdocid;
        private int _custtypeid;

        #region Properties
        public string AdmDocName { get; set; }
        public string CustTypeName { get; set; }
        public bool IsRequired { get; set; }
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
                return AdmDocID.ToString()+ "*" + CustTypeID.ToString();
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
                        ErrorMsg = "EL CAMPO TIPO DE DOCUMENTO NO PUEDE QUEDAR VACIO";
                    break;
                case "CustTypeID":
                    if (CustTypeID == 0)
                        ErrorMsg = "EL CAMPO TIPO DE CLIENTE NO PUEDE QUEDAR VACIO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
}
