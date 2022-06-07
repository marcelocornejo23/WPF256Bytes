using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlWPF
{
    #region enTemplate
    public class enTemplate
    {
        public int TemplateID { get; set; }
        public string Name { get; set; }
    }
    #endregion

    #region cmTemplate
    public class cmTemplate : Edl256.cmCRUD
    {
        private int _templateid;
        private int _padid;
        private string _padname;
        private int _menuid;
        private string _menuname;
        private string _name;
        private string _usercontrol;
        private bool? _active;
        private bool? _enabled;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int TemplateID
        {
            get { return _templateid; }
            set { _templateid = value; RaisePropertyChanged("TemplateID"); }
        }
        public int PadID
        {
            get { return _padid; }
            set { _padid = value; RaisePropertyChanged("PadID"); }
        }
        public string PadName
        {
            get { return _padname; }
            set { _padname = value; RaisePropertyChanged("PadName"); }
        }
        public int MenuID
        {
            get { return _menuid; }
            set { _menuid = value; RaisePropertyChanged("MenuID"); }
        }
        public string MenuName
        {
            get { return _menuname; }
            set { _menuname = value; RaisePropertyChanged("MenuName"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public string UserControl
        {
            get { return _usercontrol; }
            set { _usercontrol = value; RaisePropertyChanged("UserControl"); }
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
    }
    #endregion

    #region dgTemplate
    public class dgTemplate : Edl256.dgRow
    {
        #region Validation Unique
        private int _templateid;
        public int TemplateID
        {
            get { return _templateid; }
            set
            {
                _templateid = value;
                RaisePropertyChanged("TemplateID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return TemplateID.ToString();
            }
        }
        #endregion
        public string Name { get; set; }
    }
    #endregion

    #region dgTemplateDetails
    public class dgTemplateDetails : Edl256.dgRow
    {
        private string _field;
        private string _label;
        private string _classname;
        private string _stylename;

        #region Properties
        public string Label
        {
            get { return _label; }
            set { _label = value; RaisePropertyChanged("Label"); }
        }
        public string ClassName
        {
            get { return _classname; }
            set { _classname = value; RaisePropertyChanged("ClassName"); }
        }
        public string StyleName
        {
            get { return _stylename; }
            set { _stylename = value; RaisePropertyChanged("StyleName"); }
        }
        public int TemplateID { get; set; }
        public int PageNo { get; set; }
        public string AssemblyName { get; set; }
        public bool CntAddRow { get; set; }
        public bool CntVerticalOrientation { get; set; }
        public bool CntIsRequired { get; set; }
        public bool CntIsGridQuery { get; set; }
        public string CntTipNote { get; set; }
        public bool CntIsReadOnly { get; set; }
        public int LblWidth { get; set; }
        public int LblFontSize { get; set; }
        public string LblAlignment { get; set; }
        public string LblFontStyle { get; set; }
        public string LblForeGround { get; set; }
        public string LblBackGround { get; set; }
        public int ValWidth { get; set; }
        public int ValFontSize { get; set; }
        public bool ValBinding { get; set; }
        public string TxtAlignment { get; set; }
        public string TxtCharacterCasing { get; set; }
        public string TxtDataType { get; set; }
        public string TxtMask { get; set; }
        public int TxtMaxLength { get; set; }
        public string TxtStringFormatEnabled { get; set; }
        public string TxtStringFormatDisabled { get; set; }
        public string TxtValidationRule { get; set; }
        #endregion

        #region Validation Unique
        public string Field
        {
            get { return _field; }
            set
            {
                _field = value;
                RaisePropertyChanged("Field");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return Field;
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "Label":
                    if (string.IsNullOrEmpty(Label))
                        ErrorMsg = "EL CAMPO LABEL NO PUEDE QUEDAR VACIO";
                    break;
                case "ClassName":
                    if (string.IsNullOrEmpty(Label))
                        ErrorMsg = "EL CAMPO CLASSNAME NO PUEDE QUEDAR VACIO";
                    break;
                case "StyleName":
                    if (string.IsNullOrEmpty(Label))
                        ErrorMsg = "EL CAMPO STYLENAME NO PUEDE QUEDAR VACIO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region cmCrudTemplate
    public class cmCrudTemplate: cmTemplate
    {
        public Edl256.FullObservableCollection<dgTemplateDetails> Detail = new Edl256.FullObservableCollection<dgTemplateDetails>();
        public override void ResetList()
        {
            Detail.Clear();
        }
    }
    #endregion
}
