using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlWPF
{
    #region enPrintForm
    public class enPrintForm
    {
        public int PrintFormID { get; set; }
        public string Name { get; set; }
        public string PaperSize { get; set; }
        public string PaperType { get; set; }
        public string Orientation { get; set; }
        public string BothSides { get; set; }
        public int PagesPerSheet { get; set; }
    }
    #endregion

    #region cmPrintForm
    public class cmPrintForm : Edl256.cmCRUD
    {
        private int _printformid;
        private string _name;
        private bool? _active;
        private bool? _enabled;
        private int _papersizeid;
        private int _papertypeid;
        private string _orientation;
        private string _bothsides;
        private int _pagespersheet;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int PrintFormID
        {
            get { return _printformid; }
            set { _printformid = value; RaisePropertyChanged("PrinterID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public bool? Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public bool? Enabled
        {
            get { return _enabled; }
            set { _enabled = value; RaisePropertyChanged("Enabled"); }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (!(bool)_enabled) retval = "darkslategray";
                else
                {
                    if (_active != true) retval = "gray";
                }
                return retval;
            }
        }
        public int PaperSizeID
        {
            get { return _papersizeid; }
            set { _papersizeid = value; RaisePropertyChanged("PaperSizeID"); }
        }
        public int PaperTypeID
        {
            get { return _papertypeid; }
            set { _papertypeid = value; RaisePropertyChanged("PaperTypeID"); }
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
    }
    #endregion

    #region dgPrinterForms
    public class dgPrinterForms : Edl256.dgRowCrud
    {
        private int _printformid;
        private string _printformname;
        private string _papersize;
        private string _papertype;
        private string _orientation;
        private string _bothsides;
        private int _pagespersheet;
        private int _printtrayid;
        private string _printername;
        private string _location;

        #region Properties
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
        public int PrintTrayID
        {
            get { return _printtrayid; }
            set { _printtrayid = value; RaisePropertyChanged("PrintTrayID"); 
                if(PrintTrayID==0)
                {
                    PrinterName = "";
                    Location = "";
                    RaisePropertyChanged("PrinterName");
                    RaisePropertyChanged("Location");
                }
            }
        }
        public string PrinterName
        {
            get { return _printername; }
            set { _printername = value; RaisePropertyChanged("PrinterName"); }
        }
        public string Location
        {
            get { return _location; }
            set { _location = value; RaisePropertyChanged("Location"); }
        }
        #endregion

        #region Validation Unique
        public int PrintFormID
        {
            get { return _printformid; }
            set
            {
                _printformid = value;
                RaisePropertyChanged("PrintFormID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return PrintFormID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "PrintFormID":
                    if (PrintFormID == 0)
                        ErrorMsg = "DEBE SELECCIONARSE EL TIPO DE FORMULARIO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion
}
