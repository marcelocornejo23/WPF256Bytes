using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP.Acreedores
{
    public class dgAdmDocType : Edl256.dgRow
    {
        private int _admdocid;
        private int _supptypeid;

        #region Properties
        public string AdmDocName { get; set; }
        public string SuppTypeName { get; set; }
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
                return AdmDocID.ToString() + "*" +SuppTypeID.ToString();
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
                    if (AdmDocID==0)
                        ErrorMsg = "EL CAMPO TIPO DE DOCUMENTO NO PUEDE QUEDAR VACIO";
                    break;
                case "SuppTypeID":
                    if (AdmDocID == 0)
                        ErrorMsg = "EL CAMPO TIPO DE PROVEEDOR NO PUEDE QUEDAR VACIO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
}
