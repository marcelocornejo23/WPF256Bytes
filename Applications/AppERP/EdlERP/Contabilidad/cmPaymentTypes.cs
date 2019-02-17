using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    #region enPaymentType
    public class enPaymentType
    {
        public int PayTypeID { get; set; }
        public string Name { get; set; }
    }
    #endregion

    #region cmPaymentType
    public class cmPaymentType : Edl256.cmCRUD
    {
        private int _paytypeid;
        private string _name;
        private bool? _limcred;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int PayTypeID
        {
            get { return _paytypeid; }
            set { _paytypeid = value; RaisePropertyChanged("PayTypeID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public bool? LimCred
        {
            get { return _limcred; }
            set { _limcred = value; RaisePropertyChanged("LimCred"); }
        }
    }
    #endregion

    #region dgPaymentType
    public class dgPaymentType : Edl256.dgRowCrud
    {
        private int _paytypeid;
        private string _paytypename;
        private bool? _include;

        #region Properties
        public string PayTypeName
        {
            get { return _paytypename; }
            set { _paytypename = value; RaisePropertyChanged("PayTypeName"); }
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
        public int PayTypeID
        {
            get { return _paytypeid; }
            set
            {
                _paytypeid = value;
                RaisePropertyChanged("PayTypeID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return PayTypeID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "PayTypeID":
                    if (PayTypeID == 0)
                        ErrorMsg = "DEBE SELECCIONARSE LA FORMA DE PAGO";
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
