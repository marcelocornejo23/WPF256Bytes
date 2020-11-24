using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    #region dgAdmDocs
    public class dgAdmDocs : Edl256.dgRowCrud
    {
        private int _admdocid;
        private string _admdocname;
        private bool _active;
        private DateTime _duedate;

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
        public DateTime DueDate
        {
            get { return _duedate; }
            set { _duedate = value; RaisePropertyChanged("DueDate"); }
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
}
