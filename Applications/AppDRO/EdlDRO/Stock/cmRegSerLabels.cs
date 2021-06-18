using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    public class cmRegSerLabel : Edl256.cmRegs
    {
        #region Fields
        private int _stockid;
        private int _procid;
        private int _numlabel;
        private int _qtylabel;
        private int _inilabel;
        private string _gln;
        #endregion

        #region Properties
        public int StockID
        {
            get { return _stockid; }
            set { _stockid = value; RaisePropertyChanged("StockID"); }
        }
        public int ProcID
        {
            get { return _procid; }
            set { _procid = value; RaisePropertyChanged("ProcID"); }
        }
        public string Gln
        {
            get { return _gln; }
            set { _gln = value; RaisePropertyChanged("Gln"); }
        }
        public int NumLabel
        {
            get { return _numlabel; }
            set { _numlabel = value; RaisePropertyChanged("NumLabel"); }
        }
        public int QtyLabel
        {
            get { return _qtylabel; }
            set { _qtylabel = value; RaisePropertyChanged("QtyLabel");
                RaisePropertyChanged("EndLabel");
                RaisePropertyChanged("IniLabelGS1");
                RaisePropertyChanged("EndLabelGS1");
            }
        }
        public int IniLabel
        {
            get { return _inilabel; }
            set { _inilabel = value; RaisePropertyChanged("IniLabel");
                RaisePropertyChanged("IniLabelGS1");
            }
        }
        public string IniLabelGS1
        {
            get
            {
                string RetVal = "";
                if (!String.IsNullOrEmpty(Gln) & IniLabel > 0 & EndLabel > 0)
                    RetVal = "(414) " + Gln + " (21) " + Edl256.Helper.StrZero(IniLabel, 7);
                return RetVal;
            }
        }
        public int EndLabel
        {
            get 
            {
                return IniLabel == 0 || QtyLabel == 0 ? 0 : IniLabel + QtyLabel - 1;
            }
        }
        public string EndLabelGS1
        {
            get
            {
                string RetVal = "";
                if (!String.IsNullOrEmpty(Gln) & IniLabel > 0 & EndLabel > 0)
                    RetVal = "(414) " + Gln + " (21) " + Edl256.Helper.StrZero(EndLabel, 7);
                return RetVal;
            }
        }
        #endregion

        private string _printerlab;
        public string PrinterLab
        {
            get { return _printerlab; }
            set { _printerlab = value; RaisePropertyChanged("PrinterLab"); }
        }
    }
}
