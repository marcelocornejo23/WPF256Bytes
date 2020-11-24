using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    public class dgAdmDocType : Edl256.dgRow
    {
        private int _admdocid;
        private int _atypeid;

        #region Properties
        public string AdmDocName { get; set; }
        public string ATypeName { get; set; }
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
        public int ATypeID
        {
            get { return _atypeid; }
            set
            {
                _atypeid = value;
                RaisePropertyChanged("ATypeID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return AdmDocID.ToString() + "*" + ATypeID.ToString();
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
                case "ATypeID":
                    if (AdmDocID == 0)
                        ErrorMsg = "EL CAMPO TIPO DE AGENTE NO PUEDE QUEDAR VACIO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
}
