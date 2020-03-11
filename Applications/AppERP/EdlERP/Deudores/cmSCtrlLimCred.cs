using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Deudores
{
    #region enCtrlLimCred
    public class enCtrlLimCred: Edl256.cmBaseINPC
    {
        public DateTime DocDate;
        public int CustomerID;
        public string CustomerName;
        public decimal AmountInv;
        public decimal AmountVal;
        public decimal AmountPen;
        public decimal AmountPev;
        public decimal AmountCre;
        public decimal PerTol;
        public decimal AmountExc;
        public decimal AmountCreVen;
        public decimal AmountExcVen;

        private string _doc;
        private string _doclet;
        private int _docpto;
        private int _docnum;
        public string DocLet
        {
            get { return _doclet; }
            set { _doclet = value; RaisePropertyChanged("DocLet"); }
        }
        public string Doc
        {
            get { return _doc; }
            set { _doc = value; RaisePropertyChanged("Doc");
            }
        }
        public int DocPto
        {
            get { return _docpto; }
            set { _docpto = value; RaisePropertyChanged("DocPto"); }
        }

        public int DocNum
        {
            get { return _docnum; }
            set
            {
                _docnum = value;
                RaisePropertyChanged("DocNum");
                RaisePropertyChanged("DocFull");
            }
        }
        public string DocFull
        {
            get
            {
                string RetVal = "";
                if (!String.IsNullOrEmpty(_doc) & !String.IsNullOrEmpty(_doclet))
                {
                    RetVal = _doc + _doclet + Edl256.Helper.StrZero(_docpto, 5) + Edl256.Helper.StrZero(_docnum, 8);
                }
                return RetVal;
            }
        }
    }
    #endregion
}
