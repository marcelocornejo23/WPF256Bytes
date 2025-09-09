using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Wpf256
{
    public class cnChildToolBar : cnChildForm
    {
        #region Fields
        public Edl256.cmEntityContact oContacts = new Edl256.cmEntityContact();
        private List<Edl256.cmDocLink> ColDatLinks = new List<Edl256.cmDocLink>();
        public System.ComponentModel.BackgroundWorker BGW = new System.ComponentModel.BackgroundWorker();
        public List<Edl256.cmBaseINPC> _oEntCollection = new List<Edl256.cmBaseINPC>();
        public List<Edl256.edTemplate> _oCtrCollection = new List<Edl256.edTemplate>();
        public List<ecDataGridColumn> _oGrdCollection = new List<ecDataGridColumn>();
        public List<ecDataGridColumn> _aGrdCollection = new List<ecDataGridColumn>();
        public List<Edl256.cmBaseINPC> _aEntCollection = new List<Edl256.cmBaseINPC>();
        public Edl256.cmBaseINPC _oDefContext;
        public Edl256.cmBaseINPC _oNewContext;
        public Brl256.brINPC _oBrl;
        public string _AddRetVal;
        public bool _MdiFormVisible = false;
        public int IndexQ;
        public bool _ItemActive = true;
        public bool _ItemEnable = true;
        public bool _ItemFinalize = false;
        public bool _ItemWithHold = false;
        public string TabName = "";
        public bool TabIsReadOnly = false;
        public bool _IsCnDocs = false;
        public bool _UpdateTabDetail = false;
        public bool IsFileLoaded = false;
        public bool IsContactLoaded = false;
        public Edl256.enParameters _oParameters;
        public bool _IsSetPrinter = false;
        public bool _IsPrintOtherDocs = false;
        public bool _IsExistPrintOtherDocs = false;
        #endregion

        #region Properties
        public static DependencyProperty cntEvalEnableProperty =
            DependencyProperty.Register("cntEvalEnable", typeof(bool), typeof(cnChildToolBar), new UIPropertyMetadata(true));
        public bool cntEvalEnable
        {
            get { return (bool)base.GetValue(cntEvalEnableProperty); }
            set { SetValue(cntEvalEnableProperty, value); }
        }
        public static DependencyProperty cntIsEditingProperty =
            DependencyProperty.Register("cntIsEditing", typeof(bool), typeof(cnChildToolBar), new UIPropertyMetadata(false));
        public bool cntIsEditing
        {
            get { return (bool)base.GetValue(cntIsEditingProperty); }
            set { SetValue(cntIsEditingProperty, value); }
        }


        public static DependencyProperty cntFormHeightProperty =
            DependencyProperty.Register("cntFormHeight", typeof(double), typeof(cnChildToolBar), new UIPropertyMetadata(100.0));
        public double cntFormHeight
        {
            get { return (double)base.GetValue(cntFormHeightProperty); }
            set { SetValue(cntFormHeightProperty, value); }
        }

        public static DependencyProperty cntAllowBtnQueryProperty =
            DependencyProperty.Register("cntAllowBtnQuery", typeof(bool), typeof(cnChildToolBar), new UIPropertyMetadata(true));
        public bool cntAllowBtnQuery
        {
            get { return (bool)base.GetValue(cntAllowBtnQueryProperty); }
            set { SetValue(cntAllowBtnQueryProperty, value); }
        }

        public static DependencyProperty cntAllowBtnNewProperty =
            DependencyProperty.Register("cntAllowBtnNew", typeof(bool), typeof(cnChildToolBar), new UIPropertyMetadata(true));
        public bool cntAllowBtnNew
        {
            get { return (bool)base.GetValue(cntAllowBtnNewProperty); }
            set { SetValue(cntAllowBtnNewProperty, value); }
        }

        public static DependencyProperty cntAllowBtnEditProperty =
            DependencyProperty.Register("cntAllowBtnEdit", typeof(bool), typeof(cnChildToolBar), new UIPropertyMetadata(true));
        public bool cntAllowBtnEdit
        {
            get { return (bool)base.GetValue(cntAllowBtnEditProperty); }
            set { SetValue(cntAllowBtnEditProperty, value); }
        }

        public static DependencyProperty cntAllowBtnStateProperty =
            DependencyProperty.Register("cntAllowBtnState", typeof(bool), typeof(cnChildToolBar), new UIPropertyMetadata(false));
        public bool cntAllowBtnState
        {
            get { return (bool)base.GetValue(cntAllowBtnStateProperty); }
            set { SetValue(cntAllowBtnStateProperty, value); }
        }

        public static DependencyProperty cntAllowStateProperty =
            DependencyProperty.Register("cntAllowState", typeof(bool), typeof(cnChildToolBar), new UIPropertyMetadata(false));
        public bool cntAllowState
        {
            get { return (bool)base.GetValue(cntAllowStateProperty); }
            set { SetValue(cntAllowStateProperty, value); }
        }

        public static DependencyProperty cntAllowBtnDeleteProperty =
            DependencyProperty.Register("cntAllowBtnDelete", typeof(bool), typeof(cnChildToolBar), new UIPropertyMetadata(true));
        public bool cntAllowBtnDelete
        {
            get { return (bool)base.GetValue(cntAllowBtnDeleteProperty); }
            set { SetValue(cntAllowBtnDeleteProperty, value); }
        }

        public static DependencyProperty cntAllowBtnDuplicateProperty =
            DependencyProperty.Register("cntAllowBtnDuplicate", typeof(bool), typeof(cnChildToolBar), new UIPropertyMetadata(true));
        public bool cntAllowBtnDuplicate
        {
            get { return (bool)base.GetValue(cntAllowBtnDuplicateProperty); }
            set { SetValue(cntAllowBtnDuplicateProperty, value); }
        }

        public static DependencyProperty cntAllowBtnReportProperty =
            DependencyProperty.Register("cntAllowBtnReport", typeof(bool), typeof(cnChildToolBar), new UIPropertyMetadata(false));
        public bool cntAllowBtnReport
        {
            get { return (bool)base.GetValue(cntAllowBtnReportProperty); }
            set { SetValue(cntAllowBtnReportProperty, value); }
        }

        public static DependencyProperty cntPrinterInFormProperty =
            DependencyProperty.Register("cntPrinterInForm", typeof(bool), typeof(cnChildToolBar), new UIPropertyMetadata(false));
        public bool cntPrinterInForm
        {
            get { return (bool)base.GetValue(cntPrinterInFormProperty); }
            set { SetValue(cntPrinterInFormProperty, value); }
        }

        public static DependencyProperty cntAllowBtnAuditProperty =
            DependencyProperty.Register("cntAllowBtnAudit", typeof(bool), typeof(cnChildToolBar), new UIPropertyMetadata(false));
        public bool cntAllowBtnAudit
        {
            get { return (bool)base.GetValue(cntAllowBtnAuditProperty); }
            set { SetValue(cntAllowBtnAuditProperty, value); }
        }
        public static DependencyProperty cntAllowBtnApproveProperty =
            DependencyProperty.Register("cntAllowBtnApprove", typeof(bool), typeof(cnChildToolBar), new UIPropertyMetadata(false));
        public bool cntAllowBtnApprove
        {
            get { return (bool)base.GetValue(cntAllowBtnApproveProperty); }
            set { SetValue(cntAllowBtnApproveProperty, value); }
        }

        public static DependencyProperty cntAllowBtnFinalizeProperty =
            DependencyProperty.Register("cntAllowBtnFinalize", typeof(bool), typeof(cnChildToolBar), new UIPropertyMetadata(false));
        public bool cntAllowBtnFinalize
        {
            get { return (bool)base.GetValue(cntAllowBtnFinalizeProperty); }
            set { SetValue(cntAllowBtnFinalizeProperty, value); }
        }

        public static DependencyProperty cntStdBtnFinalizeProperty =
            DependencyProperty.Register("cntStdBtnFinalize", typeof(string), typeof(cnChildToolBar), new UIPropertyMetadata("F"));
        public string cntStdBtnFinalize
        {
            get { return (string)base.GetValue(cntStdBtnFinalizeProperty); }
            set { SetValue(cntStdBtnFinalizeProperty, value); }
        }

        public static DependencyProperty cntAllowBtnWithHoldProperty =
            DependencyProperty.Register("cntAllowBtnWithHold", typeof(bool), typeof(cnChildToolBar), new UIPropertyMetadata(false));
        public bool cntAllowBtnWithHold
        {
            get { return (bool)base.GetValue(cntAllowBtnWithHoldProperty); }
            set { SetValue(cntAllowBtnWithHoldProperty, value); }
        }

        public static DependencyProperty cntAllowBtnSaveProperty =
            DependencyProperty.Register("cntAllowBtnSave", typeof(bool), typeof(cnChildToolBar), new UIPropertyMetadata(true));
        public bool cntAllowBtnSave
        {
            get { return (bool)base.GetValue(cntAllowBtnSaveProperty); }
            set { SetValue(cntAllowBtnSaveProperty, value); }
        }

        public static DependencyProperty cntToolTipBtnSpecProc01Property =
            DependencyProperty.Register("cntToolTipBtnSpecProc01", typeof(string), typeof(cnChildToolBar), new UIPropertyMetadata(""));
        public string cntToolTipBtnSpecProc01
        {
            get { return (string)base.GetValue(cntToolTipBtnSpecProc01Property); }
            set { SetValue(cntToolTipBtnSpecProc01Property, value); }
        }

        public static DependencyProperty cntToolTipBtnSpecProc02Property =
            DependencyProperty.Register("cntToolTipBtnSpecProc02", typeof(string), typeof(cnChildToolBar), new UIPropertyMetadata(""));
        public string cntToolTipBtnSpecProc02
        {
            get { return (string)base.GetValue(cntToolTipBtnSpecProc02Property); }
            set { SetValue(cntToolTipBtnSpecProc02Property, value); }
        }

        public static DependencyProperty cntToolTipBtnSpecProc03Property =
            DependencyProperty.Register("cntToolTipBtnSpecProc03", typeof(string), typeof(cnChildToolBar), new UIPropertyMetadata(""));
        public string cntToolTipBtnSpecProc03
        {
            get { return (string)base.GetValue(cntToolTipBtnSpecProc03Property); }
            set { SetValue(cntToolTipBtnSpecProc03Property, value); }
        }

        public static DependencyProperty cntPrimaryKeyProperty =
            DependencyProperty.Register("cntPrimaryKey", typeof(string), typeof(cnChildToolBar), new UIPropertyMetadata(""));
        public string cntPrimaryKey
        {
            get { return (string)base.GetValue(cntPrimaryKeyProperty); }
            set { SetValue(cntPrimaryKeyProperty, value); }
        }

        public static DependencyProperty cntQueryOrderProperty =
            DependencyProperty.Register("cntQueryOrder", typeof(string), typeof(cnChildToolBar), new UIPropertyMetadata(""));
        public string cntQueryOrder
        {
            get { return (string)base.GetValue(cntQueryOrderProperty); }
            set { SetValue(cntQueryOrderProperty, value); }
        }

        public static DependencyProperty cntEmptyConditionProperty =
            DependencyProperty.Register("cntEmptyCondition", typeof(string), typeof(cnChildToolBar), new UIPropertyMetadata(""));
        public string cntEmptyCondition
        {
            get { return (string)base.GetValue(cntEmptyConditionProperty); }
            set { SetValue(cntEmptyConditionProperty, value); }
        }
        public static DependencyProperty cntBaseConditionProperty =
            DependencyProperty.Register("cntBaseCondition", typeof(string), typeof(cnChildToolBar), new UIPropertyMetadata(""));
        public string cntBaseCondition
        {
            get { return (string)base.GetValue(cntBaseConditionProperty); }
            set { SetValue(cntBaseConditionProperty, value); }
        }
        #endregion

        public cnChildToolBar()
        {
            Loaded += OnLoaded;
            BGW.DoWork += new System.ComponentModel.DoWorkEventHandler(RunProcess_DoWork);
            BGW.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(RunProcess_RunWorkerCompleted);
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (bcApplication.HelpDat.ToLower() == "true")
            {
                SetBtnHelpDat();
            }
            if (TemplateID != 0)
            {
                Brl256.brTemplates oBr = new Brl256.brTemplates();
                _oCtrCollection = oBr.GetTemplateDetails(TemplateID);
            }
            SetControls();
            SetDataGrid();
            DockPanel dpParent = Wpf256.ControlsHelper.FindParent<DockPanel>(this);
            if (dpParent != null)
            {
                Wpf256.bcChildWindow ucParent = Wpf256.ControlsHelper.FindParent<Wpf256.bcChildWindow>(dpParent);
                if (ucParent != null)
                {
                    ucParent.DataContext = _oEntContext;
                }
            }
            GetParameters();
        }
        #endregion

        #region RunProcess_DoWork
        public virtual void RunProcess_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e) { }
        #endregion

        #region RunProcess_RunWorkerCompleted
        public virtual void RunProcess_RunWorkerCompleted(object sender, System.ComponentModel.RunWorkerCompletedEventArgs e) { }
        #endregion

        #region Events
        public virtual void GetEntity(Edl256.cmBaseINPC oEntity) { }
        public void SetEdition(bool InEdition)
        {
            Edl256.cmBaseINPC obj = (Edl256.cmBaseINPC)_oEntContext;
            obj.InEdition = true;
        }
        public virtual void SetCtrEnabled(Forms.Action FormAction, bool ctrlsEnabled) { }
        public virtual void CustomCtrEnabled(Forms.Action FormAction, bool ctrlsEnabled) { }
        public virtual void InitCtrls() { }
        public virtual void TabFocus() { }
        public virtual void AfterAddItem() { }
        // se ejecuta una sola vez en los eventos new, duplicate o search
        public virtual void AfterUpdItem() { }
        public virtual void GetParameters() { }
        // se ejecuta en los eventos new, duplicate o itemshow, por lo cual
        // se aplica a cada registro, se utilizara solo si es necesario
        public virtual void SetParameters() { }
        public virtual void SetSearch() { }
        public virtual void SetQuery() { }
        public virtual Boolean ItemNew() { return false; }
        public virtual Boolean ItemDuplicate() { return false; }
        public virtual Boolean ItemSearch() { return false; }
        public virtual Boolean ItemActive(int Index) { return false; }
        public virtual Boolean ItemDeactive(int Index, string StdID) { return false; }
        public virtual Boolean ItemDelete(int Index) { return false; }
        public virtual Boolean ItemEnable(int Index) { return false; }
        public virtual Boolean ItemDisable(int Index) { return false; }
        public virtual Boolean ItemFinalize(int Index, string StdID) { return false; }
        public virtual Boolean ItemUnFinalize(int Index) { return false; }
        public virtual Boolean ItemWithHold(int Index, string StdID) { return false; }
        public virtual Boolean ItemUnWithHold(int Index) { return false; }
        public virtual int ItemQuery() { return 0; }
        public virtual void QueryClose() { }
        public virtual void ItemReport() { }
        public virtual void SetPrinter() { }
        public virtual void GetEmail() { }
        public virtual void SetEmail() { }
        public virtual void SendEmail(bool Interactive) { }
        public virtual void ItemPrint(bool Preview, string OtherDocs = null) { }
        public virtual Boolean ItemShow(int Index, bool Copy = true) { return false; }
        public virtual void ItemDetailClear() { }
        public virtual void ItemDetailNew() { }
        public virtual void ItemDetailShow() { }
        public virtual void ItemDetailView(string View) { }
        public virtual void ItemDetailHide() { }
        public virtual Boolean ItemCancel(int Index) { return false; }
        public virtual Boolean ItemUndo(int Index) { return false; }
        public virtual Boolean ItemSave(int Index) { return false; }

        public virtual void SpecProc01() { }
        public virtual void SpecProc02() { }
        public virtual void SpecProc03() { }
        public virtual string ValidFormSave() { return ""; }
        public virtual string ValidDelete() { return ""; }
        public virtual string ValidFinalize() { return ""; }
        public virtual string ValidWithHold() { return ""; }
        public virtual string ValidEdit() { return ""; }
        public virtual string ValidDuplicate() { return ""; }
        public virtual void QueryFormRefresh(int Index) { }
        public virtual void SetView(Forms.Action FormAction) { }
        public virtual void BgDoWork() { }
        #endregion

        #region SetControls
        private void SetControls()
        {
            if (_oCtrCollection.Count > 0)
            {
                Grid grd = (Grid)this.FindName("grdChildForm");
                if (grd != null)
                {
                    grd.Children.Clear();
                    int GridRow = -1;
                    var SortedList = _oCtrCollection.OrderBy(x => x.PageNo).ThenBy(x => x.OrdNum).ToList();
                    foreach (var item in SortedList)
                    {
                        if (item.CntAddRow)
                        {
                            grd.RowDefinitions.Add(new RowDefinition());
                            GridRow++;
                        }
                        string AssemblyName = "Wpf256";
                        if (!string.IsNullOrEmpty(item.AssemblyName))
                            AssemblyName = item.AssemblyName;
                        Type type = Type.GetType(AssemblyName + "." + item.ClassName + "," + AssemblyName);
                        if (type != null)
                        {
                            Wpf256.CustomControls.ccLblBase ctrl = (Wpf256.CustomControls.ccLblBase)Activator.CreateInstance(type, true);
                            if (ctrl != null)
                            {
                                ctrl.SetValue(Grid.RowProperty, GridRow);
                                ctrl.Name = item.Field;
                                ctrl.Key = item.Label + ":";
                                ctrl.Style = FindResource(item.StyleName) as Style;

                                ctrl.cntVerticalOrientation = item.CntVerticalOrientation;
                                ctrl.cntIsRequired = item.CntIsRequired;
                                ctrl.cntIsGridQuery = item.CntIsGridQuery;
                                ctrl.cntTipNote = item.CntTipNote;
                                ctrl.cntIsReadOnly = item.CntIsReadOnly;

                                if (item.LblWidth == 0)
                                    ctrl.lblWidth = 100.0;
                                else ctrl.lblWidth = item.LblWidth;
                                if (string.IsNullOrEmpty(item.LblAlignment))
                                    ctrl.lblTextAlignment = TextAlignment.Justify;
                                else ctrl.lblTextAlignment = ControlsHelper.GetCtrlTextAlignment(item.LblAlignment.ToString());
                                ctrl.lblFontSize = ControlsHelper.GetCtrlFontSizeDefault(item.LblFontSize);
                                ctrl.lblFontStyle = ControlsHelper.GetCtrlFontStyle(item.LblFontStyle.ToString());
                                if (string.IsNullOrEmpty(item.LblForeGround))
                                    ctrl.lblForeground = Brushes.Black;
                                else ctrl.lblForeground = ControlsHelper.GetCtrlBrushes(item.LblForeGround.ToString());
                                if (string.IsNullOrEmpty(item.LblBackGround))
                                    ctrl.lblBackground = Brushes.Transparent;
                                else ctrl.lblBackground = ControlsHelper.GetCtrlBrushes(item.LblBackGround.ToString());

                                ctrl.valWidth = item.ValWidth;
                                ctrl.valBinding = item.ValBinding;
                                ctrl.valFontSize = ControlsHelper.GetCtrlFontSizeDefault(item.ValFontSize);

                                ctrl.txtTextAlignment = ControlsHelper.GetCtrlTextAlignment(item.TxtAlignment.ToString());
                                ctrl.txtCharacterCasing = ControlsHelper.GetCtrlCharacterCasing(item.TxtCharacterCasing.ToString());
                                ctrl.txtDataType = ControlsHelper.GetCtrlTextDataType(item.TxtDataType.ToString());
                                ctrl.txtMaxLength = item.TxtMaxLength;
                                ctrl.txtStringFormatEnabled = item.TxtStringFormatEnabled;
                                ctrl.txtStringFormatDisabled = item.TxtStringFormatDisabled;
                                ctrl.txtMask = item.TxtMask;
                                ctrl.txtValidationRule = item.TxtValidationRule;
                                ctrl.IsEnabled = false;
                                grd.Children.Add(ctrl);
                            }
                        }
                    }
                    this.Height = double.NaN;
                }
            }
        }
        #endregion

        #region SetDataGrid
        private void SetDataGrid()
        {
            _oGrdCollection.Clear();
            Grid grd = (Grid)FindName("grdChildForm");
            if (grd != null)
            {
                foreach (CustomControls.ccLblBase ctr in ControlsHelper.FindLogicalChildren<CustomControls.ccLblBase>(grd))
                {
                    if (ctr.cntIsGridQuery)
                    {
                        string xx = ctr.Name;
                        bool AddColumn = true;
                        ecDataGridColumn obj = new ecDataGridColumn();
                        string classname = ctr.GetType().ToString();
                        if (classname.ToLower().Contains("cccbo"))
                        {
                            string cboEntityName = "";
                            if (ctr is CustomControls.ccLblComboMul)
                            {
                                CustomControls.ccLblComboMul cbo = (CustomControls.ccLblComboMul)ctr;
                                if (!String.IsNullOrEmpty(cbo.ValQuery))
                                {
                                    cboEntityName = cbo.cboEntityName;
                                    ComboMulQuery(cbo.ValQuery.Substring(0, 1), cbo);
                                    ComboMulQuery(cbo.ValQuery.Substring(1, 1), cbo);
                                    ComboMulQuery(cbo.ValQuery.Substring(2, 1), cbo);
                                    ComboMulQuery(cbo.ValQuery.Substring(3, 1), cbo);
                                    AddColumn = false;
                                }
                            }
                            else
                            {
                                if (ctr is CustomControls.ccLblComboBox)
                                {
                                    CustomControls.ccLblComboBox cbo = (CustomControls.ccLblComboBox)ctr;
                                    cboEntityName = cbo.cboEntityName;
                                }
                            }
                            obj.name = !String.IsNullOrEmpty(cboEntityName) ? cboEntityName : ctr.Name.Replace("ID", "Name");
                        }
                        else obj.name = ctr.Name;
                        if (AddColumn)
                        {
                            obj.name = obj.name.Substring(1, 1) == "_" ? obj.name.Substring(2, obj.name.Length - 2) : obj.name;
                            obj.header = obj.name == "Active" || obj.name == "StdId" ? ctr.Key.Substring(0, 1).ToUpper() :
                                ctr.cntKeyQuery != "" ? ctr.cntKeyQuery.ToUpper() : ctr.Key.Substring(0, ctr.Key.Length - 1).ToUpper();
                            obj.classname = classname;
                            obj.stringformat = ctr.txtStringFormatDisabled;
                            obj.width = ctr.valQueryWidth != 0 ? ctr.valQueryWidth : ctr.valWidth;
                            obj.alignment = ctr.txtTextAlignment;
                            obj.ordnum = obj.name == "Active" || obj.name == "StdId" ? 99 : ctr.cntTabOrder;
                            _oGrdCollection.Add(obj);
                        }
                    }
                }
            }
        }

        private void ComboMulQuery(string valQuery, CustomControls.ccLblComboMul cbo)
        {
            string colName = "";
            string colHeader = "";
            double colWidth = 0;
            int colOrder = cbo.cntTabOrder;
            double cntValWidth = cbo.valQueryWidth == 0 ? cbo.valWidth : cbo.valQueryWidth;
            string classname = cbo.GetType().ToString();
            string entityname = !String.IsNullOrEmpty(cbo.cboEntityName) ? cbo.cboEntityName : cbo.Name.Replace("ID", "Name");
            switch (valQuery)
            {
                case "0":
                    colHeader = cbo.col0Header;
                    colWidth = entityname.ToLower() == cbo.value0Path.ToLower() ? cntValWidth : cbo.valWidth;
                    colName = cbo.value0Path;
                    break;
                case "1":
                    colHeader = cbo.col1Header;
                    colWidth = entityname.ToLower() == cbo.value1Path.ToLower() ? cntValWidth : cbo.val1Width;
                    colName = cbo.value1Path;
                    break;
                case "2":
                    colHeader = cbo.col2Header;
                    colWidth = entityname.ToLower() == cbo.value2Path.ToLower() ? cntValWidth : cbo.val2Width;
                    colName = cbo.value2Path;
                    break;
                case "3":
                    colHeader = cbo.col3Header;
                    colWidth = entityname.ToLower() == cbo.value3Path.ToLower() ? cntValWidth : cbo.val3Width;
                    colName = cbo.value3Path;
                    break;
            }
            if (colName != "")
            {
                ecDataGridColumn obj = new ecDataGridColumn();
                obj.name = colName;
                obj.name = obj.name.Substring(1, 1) == "_" ? obj.name.Substring(2, obj.name.Length - 2) : obj.name;
                obj.header = colHeader.ToUpper();
                obj.width = colWidth;
                obj.ordnum = colOrder;
                obj.classname = classname;
                _oGrdCollection.Add(obj);
            }
        }
        #endregion

        #region FilesShow
        public void FilesShow(int ItemIndex)
        {

            int PrimaryKey = 0;
            if (ItemIndex >= 0)
            {
                Edl256.cmBaseINPC obj = (Edl256.cmBaseINPC)_oEntContext;
                PropertyInfo PrimaryKeyProperty = Edl256.InpcHelper.GetCustomAttributePropertyInfo(obj, "PrimaryKey");
                if (PrimaryKeyProperty != null)
                {
                    if (PrimaryKeyProperty.PropertyType.Name.ToString() == "Int32")
                    {
                        PrimaryKey = Edl256.InpcHelper.GetValuePropertyInt(obj, PrimaryKeyProperty.Name.ToString());
                    }
                }
            }
            bcMainWindow Win = Window.GetWindow(this) as bcMainWindow;
            if (Win != null)
            {
                var Men = (ucMenuTop)Win.FindName("ucMainMenu");
                if (Men != null)
                {
                    var Con = (Wpf256.MdiContainer)Men.FindName("cntMain");
                    if (Con != null)
                    {
                        IsFileLoaded = false;
                        for (int i = 0; i < Con.Children.Count; i++)
                        {
                            Wpf256.MdiChild mdiChild = Con.Children[i];
                            if (mdiChild is MdiFiles & mdiChild.FormID == "Files" + this.FormID)
                            {
                                mdiChild.Focus();
                                IsFileLoaded = true;
                                foreach (UserControl usr in ControlsHelper.FindVisualChildren<UserControl>(mdiChild))
                                {
                                    if (usr is ucFilesForm)
                                    {
                                        ucFilesForm uff = (ucFilesForm)usr;
                                        uff.ParentID = PrimaryKey;
                                        break;
                                    }
                                }
                            }
                        }
                        if (!IsFileLoaded)
                        {
                            IsFileLoaded = true;
                            double LeftMargin = 0;
                            double TopMargin = 0;
                            for (int i = 0; i < Con.Children.Count; i++)
                            {
                                Wpf256.MdiChild mdiChild = Con.Children[i];
                                if (mdiChild is MdiForm)
                                {
                                    if (mdiChild.FormID == this.FormID)
                                    {
                                        LeftMargin = mdiChild.Position.X + mdiChild.ActualWidth;
                                        TopMargin = mdiChild.Position.Y;
                                        mdiChild.MdiFormVisible = true;
                                        break;
                                    }
                                }
                            }
                            _MdiFormVisible = true;
                            Wpf256.bcChildWindow ucChildWindow = Wpf256.ControlsHelper.FindParentChildWindow(this);
                            ucFilesForm oFilesWin = new ucFilesForm();
                            oFilesWin._oPermission = ucChildWindow._oPermission;
                            oFilesWin.oFileTypes = ucChildWindow._oFileTypes;
                            Edl256.cmAttachmentFile oAttachmentFile = (Edl256.cmAttachmentFile)oFilesWin.oAttachmentFile;
                            oAttachmentFile.Files = ucChildWindow._oFiles;
                            oAttachmentFile.MenuID = this.MenuID;
                            oFilesWin.ParentID = PrimaryKey;
                            oFilesWin.ParentFormID = this.FormID;
                            Con.Children.Add(new Wpf256.MdiFiles
                            {
                                ParentFormID = this.FormID,
                                FormID = "Files" + this.FormID,
                                Margin = new Thickness(LeftMargin, TopMargin, 0, 0),
                                Title = "Archivos Adjuntos",
                                Content = oFilesWin,
                                Width = oFilesWin.Width,
                                Height = oFilesWin.Height,
                                Resizable = false,
                                MaximizeBox = false,
                            });
                        }
                    }
                }
            }
        }
        #endregion

        #region ContactShow
        public void ContactShow(int ItemIndex)
        {
            string DocTypKey = "";
            int EntityKey = 0;
            if (ItemIndex >= 0)
            {
                Edl256.cmBaseINPC obj = (Edl256.cmBaseINPC)_oEntContext;
                PropertyInfo EntityKeyProperty = Edl256.InpcHelper.GetCustomAttributePropertyInfo(obj, "EntityKey");
                if (EntityKeyProperty != null)
                {
                    if (EntityKeyProperty.PropertyType.Name.ToString() == "Int32")
                    {
                        EntityKey = Edl256.InpcHelper.GetValuePropertyInt(obj, EntityKeyProperty.Name.ToString());
                    }
                }
                DocTypKey = Edl256.InpcHelper.GetValueProperty(obj, "DocTyp");
            }
            bcMainWindow Win = Window.GetWindow(this) as bcMainWindow;
            if (Win != null)
            {
                var Men = (ucMenuTop)Win.FindName("ucMainMenu");
                if (Men != null)
                {
                    var Con = (Wpf256.MdiContainer)Men.FindName("cntMain");
                    if (Con != null)
                    {
                        IsContactLoaded = false;
                        for (int i = 0; i < Con.Children.Count; i++)
                        {
                            Wpf256.MdiChild mdiChild = Con.Children[i];
                            if (mdiChild is MdiFiles & mdiChild.FormID == "Contacts" + this.FormID)
                            {
                                mdiChild.Focus();
                                IsContactLoaded = true;
                                foreach (UserControl usr in ControlsHelper.FindVisualChildren<UserControl>(mdiChild))
                                {
                                    if (usr is ucContactsForm)
                                    {
                                        ucContactsForm uff = (ucContactsForm)usr;
                                        uff.oContacts = oContacts;
                                        break;
                                    }
                                }
                            }
                        }
                        if (!IsContactLoaded)
                        {
                            IsContactLoaded = true;
                            double LeftMargin = 0;
                            double TopMargin = 0;
                            for (int i = 0; i < Con.Children.Count; i++)
                            {
                                Wpf256.MdiChild mdiChild = Con.Children[i];
                                if (mdiChild is MdiForm)
                                {
                                    if (mdiChild.FormID == this.FormID)
                                    {
                                        LeftMargin = mdiChild.Position.X + mdiChild.ActualWidth;
                                        TopMargin = mdiChild.Position.Y;
                                        mdiChild.MdiFormVisible = true;
                                        break;
                                    }
                                }
                            }
                            _MdiFormVisible = true;
                            Wpf256.bcChildWindow ucChildWindow = Wpf256.ControlsHelper.FindParentChildWindow(this);
                            ucContactsForm oContactsWin = new ucContactsForm();
                            oContactsWin.oContacts = oContacts;
                            Con.Children.Add(new Wpf256.MdiFiles
                            {
                                ParentFormID = this.FormID,
                                FormID = "Contacts" + this.FormID,
                                Margin = new Thickness(LeftMargin, TopMargin, 0, 0),
                                Title = "Contactos",
                                Content = oContactsWin,
                                Width = oContactsWin.Width,
                                Height = oContactsWin.Height,
                                Resizable = false,
                                MaximizeBox = false,
                            });
                        }
                    }
                }
            }
        }
        #endregion

        #region SetBtnHelpDat
        private void SetBtnHelpDat()
        {
            bcMainWindow Win = Window.GetWindow(this) as bcMainWindow;
            if (Win != null)
            {
                var Men = (ucMenuTop)Win.FindName("ucMainMenu");
                if (Men != null)
                {
                    var Con = (Wpf256.MdiContainer)Men.FindName("cntMain");
                    if (Con != null)
                    {
                        for (int i = 0; i < Con.Children.Count; i++)
                        {
                            Wpf256.MdiChild mdiChild = Con.Children[i];
                            if (mdiChild is MdiForm)
                            {
                                if (mdiChild.FormID == FormID)
                                {
                                    foreach (Button btn in ControlsHelper.FindVisualChildren<Button>(mdiChild))
                                    {
                                        if (btn.Name == "HelpDatButton" & bcApplication.HelpDat.ToLower() == "true" &
                                            (HelpDatExist || (bool)bcApplication._oUserLog.DocAdmin))
                                        {
                                            if (!HelpDatExist) btn.Style = (Style)FindResource("btnHelpDatGrayStyle");
                                            else btn.Style = (Style)FindResource("btnHelpDatStyle");
                                            btn.Visibility = Visibility.Visible;
                                        }
                                    }
                                    this.ColDocLinks.RemoveAll(x => x.DataID != 0 & x.DataID != this.DataID);
                                    this.ColDocLinks.AddRange(ColDatLinks);
                                }
                            }
                        }
                    }
                }
            }
        }
        #endregion

        #region IsPrimaryKeyChanged
        public void IsPrimaryKeyChanged(int DataID)
        {
            HelpDatExist = false;
            this.DataID = DataID;
            ColDatLinks.Clear();
            if (DataID != 0)
            {
                int UserLevelID = bcApplication._oPermissions.Where(x => x.MenuID == MenuID).Select(x => x.UserLevelID).First();
                Brl256.brDocLinks oBrl = new Brl256.brDocLinks();
                try
                {
                    if (bcApplication.HelpDat.ToLower() == "true")
                    {
                        string LinkID = FormID.Substring(0, FormID.IndexOf("-"));
                        ColDatLinks = oBrl.GetData(LinkID, DataID,
                            bcApplication._oUserLog.UserGroupID,
                            bcApplication._oUserLog.UserProfileID,
                            UserLevelID,
                            bcApplication._UserLog);
                        foreach (Edl256.cmDocLink item in ColDatLinks)
                        {
                            item.FormID = FormID;
                            switch (item.DocGroupID)
                            {
                                case 4:
                                    if (!string.IsNullOrEmpty(item.UrlIniLink))
                                        HelpDatExist = true;
                                    break;
                            }
                        }
                    }
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
                }
                finally
                {
                    oBrl = null;
                }
            }
            SetBtnHelpDat();
            if(HelpDatVisible)
            {
                foreach (Edl256.cmDocLink item in ColDocLinks.Where(x=>x.DocTypeID==5))
                {
                    WinForm(item);
                    //WebForm(item);
                }
                RemoveTabDat();
            }
        }
        #endregion
    }
}
