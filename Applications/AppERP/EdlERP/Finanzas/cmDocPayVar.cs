using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Finanzas
{
    public class cmDocPayVar : EdlERP.Finanzas.cmDocFincBInv
    {
        #region Fields
        private string _description;
        private string _doclet;
        private string _doc;
        private int _docpto;
        private DateTime _docdate;
        private decimal _amount;
        private int _copies;
        private bool? _closed;
        #endregion

        #region Properties
        public string Description
        {
            get { return _description; }
            set { _description = value; RaisePropertyChanged("Description"); }
        }
        public string DocLet
        {
            get { return _doclet; }
            set { _doclet = value; RaisePropertyChanged("DocLet"); }
        }
        public string Doc
        {
            get { return _doc; }
            set
            {
                _doc = value;
                RaisePropertyChanged("Doc");
                UpdEntry();
            }
        }
        public int DocPto
        {
            get { return _docpto; }
            set { _docpto = value; RaisePropertyChanged("DocPto"); }
        }

        public string DocFull
        {
            get
            {
                string RetVal = "";
                if (!String.IsNullOrEmpty(_doc) & !String.IsNullOrEmpty(_doclet))
                {
                    RetVal = _doc + _doclet + Edl256.Helper.StrZero(_docpto, 4) + Edl256.Helper.StrZero(DocNum, 8);
                }
                return RetVal;
            }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
         public decimal Amount
        {
            get { return _amount; }
            set
            {
                _amount = value;
                RaisePropertyChanged("Amount");
                RaisePropertyChanged("Amount");
            }
        }
        public int Copies
        {
            get { return _copies; }
            set { _copies = value; RaisePropertyChanged("Copies"); }
        }
        public bool? Closed
        {
            get { return _closed; }
            set { _closed = value; RaisePropertyChanged("Closed"); }
        }
        #endregion
        public cmDocPayVar()
        {

        }
    }
}
