using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlWPF
{
    #region dgPrinterTrays
    public class dgPrinterTrays : Edl256.dgRowCrud
    {
        private int _printtrayid;
        private int _tray;
        private bool _active;
        private bool _isprivate;
        private int _printformid;
        private string _printformname;
        private string _papersize;
        private string _papertype;
        private string _orientation;
        private string _bothsides;
        private int _pagespersheet;


        #region Validation Unique
        public int Tray
        {
            get { return _tray; }
            set
            {
                _tray = value;
                RaisePropertyChanged("Tray");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return Tray.ToString() ;
            }
        }
        #endregion

        #region Properties
        public int PrintTrayID
        {
            get { return _printtrayid; }
            set { _printtrayid = value; RaisePropertyChanged("PrintTrayID"); }
        }
        public bool Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public bool IsPrivate
        {
            get { return _isprivate; }
            set { _isprivate = value; RaisePropertyChanged("IsPrivate"); }
        }
        public int PrintFormID
        {
            get { return _printformid; }
            set { _printformid = value; RaisePropertyChanged("PrintFormID"); }
        }
        public string PrintFormName
        {
            get { return _printformname; }
            set { _printformname = value; RaisePropertyChanged("PrintFormName"); }
        }
        public string PaperSize
        {
            get { return _papersize; }
            set { _papersize = value; RaisePropertyChanged("PaperSize"); }
        }
        public string PaperType
        {
            get { return _papertype; }
            set { _papertype = value; RaisePropertyChanged("PaperType"); }
        }
        public string Orientation
        {
            get { return _orientation; }
            set { _orientation = value; RaisePropertyChanged("Orientation"); }
        }
        public string BothSides
        {
            get { return _bothsides; }
            set { _bothsides = value; RaisePropertyChanged("BothSides"); }
        }
        public int PagesPerSheet
        {
            get { return _pagespersheet; }
            set { _pagespersheet = value; RaisePropertyChanged("PagesPerSheet"); }
        }
        #endregion

    }
    #endregion
}
