using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP
{
    #region dgAmountGroup
    public class dgAmountGroup : Edl256.dgRowCrud
    {
        private int _amountid;
        private string _amountname;
        private decimal _amountmin;
        private decimal _amountmax;
        private bool? _include;

        #region Properties
        public string AmountName
        {
            get { return _amountname; }
            set { _amountname = value; RaisePropertyChanged("AmountName"); }
        }
        public decimal AmountMin
        {
            get { return _amountmin; }
            set { _amountmin = value; RaisePropertyChanged("AmountMin"); }
        }
        public decimal AmountMax
        {
            get { return _amountmax; }
            set { _amountmax = value; RaisePropertyChanged("AmountMax"); }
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
        public int AmountID
        {
            get { return _amountid; }
            set
            {
                _amountid = value;
                RaisePropertyChanged("AmountID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return AmountID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "AmountID":
                    if (AmountID == 0)
                        ErrorMsg = "DEBE SELECCIONARSE EL TIPO DE CONTROL DE IMPORTE";
                    break;
                case "Include":
                    if (Include == null & (AmountMax>0 || AmountMin >0))
                        ErrorMsg = "DEBE INDICAR SI ESTE RENGLON SE INCLUYE O SE EXCLUYE";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion
}
