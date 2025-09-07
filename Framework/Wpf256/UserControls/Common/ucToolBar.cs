using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Globalization;

namespace Wpf256
{
    public class ucToolBar : ToolBar
    {
        #region BgW_DoWork
        BackgroundWorker oBgW = new BackgroundWorker();
        private void BgW_DoWork(object sender, DoWorkEventArgs e)
        {
            this.Dispatcher.Invoke(() =>
            {
                cnChild.BgDoWork();
            });
        }
        #endregion

        bool _CtrlsEnabled = false;
        int _ItemCount = 0;
        public int _ItemIndex = 0;
        private int _ItemDetailHide = 1;
        private cnChildToolBar cnChild;

        public ucToolBar()
        {
            Loaded += OnLoaded;
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            UserControl ucParentToolBar = ControlsHelper.FindParentUserControl(this);
            if (ucParentToolBar != null)
            {
                UserControl ucParentChildWindow = ControlsHelper.FindParentUserControl(ucParentToolBar);
                if (ucParentChildWindow != null)
                {
                    var dpParent = (DockPanel)ucParentChildWindow.FindName("dkpContainer");
                    if (dpParent != null)
                    {
                        foreach (cnChildToolBar cnc in ControlsHelper.FindLogicalChildren<cnChildToolBar>(dpParent))
                        {
                            cnChild = cnc;
                            cnChild.FormAction = Wpf256.Forms.Action.Init;
                            break;
                        }
                    }
                }
            }
            oBgW.DoWork += new System.ComponentModel.DoWorkEventHandler(BgW_DoWork);
            oBgW.RunWorkerAsync();
            ToolBar toolBar = sender as ToolBar;
            var overflowGrid = toolBar.Template.FindName("OverflowGrid", toolBar) as FrameworkElement;
            if (overflowGrid != null)
            {
                overflowGrid.Visibility = Visibility.Collapsed;
            }
            var mainPanelBorder = toolBar.Template.FindName("MainPanelBorder", toolBar) as FrameworkElement;
            if (mainPanelBorder != null)
            {
                mainPanelBorder.Margin = new Thickness(0);
            }
            SetBtnVisible();
            SetBtnEnabled(Forms.Action.Init);
            SetCtrEnabled(Forms.Action.Init, false);
        }
        #endregion

        #region SetBtnVisible
        private void SetBtnVisible()
        {
            Visibility btnVisibilityQuery = Visibility.Visible;
            Visibility btnVisibilityNew = Visibility.Visible;
            Visibility btnVisibilityEdit = Visibility.Visible;
            Visibility btnVisibilityDuplicate = Visibility.Visible;
            Visibility btnVisibilityReport = Visibility.Visible;
            Visibility btnVisibilityEmail = Visibility.Visible;
            Visibility btnVisibilityAudit = Visibility.Visible;
            Visibility btnVisibilityAttachment = Visibility.Visible;
            Visibility btnVisibilitySave = Visibility.Visible;
            Visibility btnVisibilityUndo = Visibility.Visible;
            Visibility btnVisibilityCancel = Visibility.Visible;
            Visibility btnVisibilityState = Visibility.Visible;
            Visibility btnVisibilityDelete = Visibility.Visible;
            Visibility btnVisibilityApprove = Visibility.Visible;
            Visibility btnVisibilityFinalize = Visibility.Visible;
            Visibility btnVisibilityWithHold = Visibility.Visible;
            Visibility btnVisibilityQueryAll = Visibility.Visible;
            Visibility sepVisibilitySave = Visibility.Visible;
            Visibility sepVisibilityState = Visibility.Visible;
            Visibility btnVisibilitySpecProc01 = Visibility.Collapsed;
            Visibility btnVisibilitySpecProc02 = Visibility.Collapsed;
            Visibility btnVisibilitySpecProc03 = Visibility.Collapsed;
            string btnSpecProc01ToolTip = "";
            string btnSpecProc02ToolTip = "";
            string btnSpecProc03ToolTip = "";
            UserControl ucParentToolBar = ControlsHelper.FindParentUserControl(this);
            if (ucParentToolBar != null)
            {
                bcChildWindow ucParentChildWindow = ControlsHelper.FindParentChildWindow(ucParentToolBar);
                if (ucParentChildWindow != null)
                {

                    if ((!cnChild.cntAllowBtnNew & !cnChild.cntAllowBtnEdit) || (!cnChild.cntAllowBtnSave) ||
                        (ucParentChildWindow._oPermission.IsEnabledI == false & ucParentChildWindow._oPermission.IsEnabledU == false))
                        btnVisibilitySave = Visibility.Collapsed;
                    if ((!cnChild.cntAllowBtnNew & !cnChild.cntAllowBtnEdit) || (!cnChild.cntAllowBtnSave))
                        sepVisibilitySave = Visibility.Collapsed;
                    if (!cnChild.cntAllowBtnDelete & !cnChild.cntAllowBtnState)
                        sepVisibilityState = Visibility.Collapsed;
                    if (ucParentChildWindow._oPermission.IsEnabledS == false)
                        btnVisibilityState = Visibility.Collapsed;
                    if (ucParentChildWindow._oPermission.IsEnabledS == false)
                        btnVisibilityFinalize = Visibility.Collapsed;
                    if (ucParentChildWindow._oPermission.IsEnabledD == false)
                        btnVisibilityDelete = Visibility.Collapsed;
                    if (cnChild != null)
                    {
                        if (cnChild.cntAllowBtnQuery == false)
                            btnVisibilityQuery = Visibility.Collapsed;
                        if (cnChild.cntAllowBtnNew == false || ucParentChildWindow._oPermission.IsEnabledI == false)
                            btnVisibilityNew = Visibility.Collapsed;
                        if (cnChild.cntAllowBtnEdit == false || ucParentChildWindow._oPermission.IsEnabledU == false)
                            btnVisibilityEdit = Visibility.Collapsed;
                        if (cnChild.cntAllowBtnState == false || ucParentChildWindow._oPermission.IsEnabledS == false)
                            btnVisibilityState = Visibility.Collapsed;
                        if (cnChild.cntAllowBtnFinalize == false || ucParentChildWindow._oPermission.IsEnabledS == false)
                            btnVisibilityFinalize = Visibility.Collapsed;
                        if (cnChild.cntAllowBtnWithHold == false || ucParentChildWindow._oPermission.IsEnabledS == false)
                            btnVisibilityWithHold = Visibility.Collapsed;
                        if (cnChild.cntAllowBtnDelete == false || ucParentChildWindow._oPermission.IsEnabledD == false)
                            btnVisibilityDelete = Visibility.Collapsed;
                        if (cnChild.cntAllowBtnDuplicate == false || ucParentChildWindow._oPermission.IsEnabledI == false)
                            btnVisibilityDuplicate = Visibility.Collapsed;
                        if (cnChild.cntAllowBtnReport == false || ucParentChildWindow._oPermission.IsEnabledR == false)
                        {
                            btnVisibilityReport = Visibility.Collapsed;
                            btnVisibilityEmail = Visibility.Collapsed;
                        }
                        if (cnChild.cntAllowBtnAudit == false)
                            btnVisibilityAudit = Visibility.Collapsed;
                        if (ucParentChildWindow._oPermission.Attachments == false)
                            btnVisibilityAttachment = Visibility.Collapsed;
                        if (cnChild.cntAllowBtnApprove == false)
                            btnVisibilityApprove = Visibility.Collapsed;
                        if (String.IsNullOrEmpty(cnChild.cntEmptyCondition))
                            btnVisibilityQueryAll = Visibility.Collapsed;
                        if (!String.IsNullOrEmpty(cnChild.cntToolTipBtnSpecProc01))
                        {
                            btnVisibilitySpecProc01 = Visibility.Visible;
                            btnSpecProc01ToolTip = cnChild.cntToolTipBtnSpecProc01;
                        }
                        if (!String.IsNullOrEmpty(cnChild.cntToolTipBtnSpecProc02))
                        {
                            btnVisibilitySpecProc02 = Visibility.Visible;
                            btnSpecProc02ToolTip = cnChild.cntToolTipBtnSpecProc02;
                        }
                        if (!String.IsNullOrEmpty(cnChild.cntToolTipBtnSpecProc03))
                        {
                            btnVisibilitySpecProc03 = Visibility.Visible;
                            btnSpecProc03ToolTip = cnChild.cntToolTipBtnSpecProc03;
                        }
                    }
                }
            }
            if (btnVisibilitySave == Visibility.Collapsed & btnVisibilitySpecProc01 == Visibility.Collapsed)
            {
                btnVisibilityUndo = Visibility.Collapsed;
                btnVisibilityCancel = Visibility.Collapsed;
            }
            foreach (Separator tbSep in ControlsHelper.FindVisualChildren<Separator>(this))
            {
                switch (tbSep.Name)
                {
                    case "spSave":
                        tbSep.Visibility = sepVisibilitySave;
                        break;
                    case "spState":
                        tbSep.Visibility = sepVisibilityState;
                        break;
                    case "SepProc02":
                        tbSep.Visibility = btnVisibilitySpecProc02;
                        break;
                    case "SepProc03":
                        tbSep.Visibility = btnVisibilitySpecProc03;
                        break;
                }
            }
            foreach (ccBtnToolBar tbBtn in ControlsHelper.FindVisualChildren<ccBtnToolBar>(this))
            {
                switch (tbBtn.Name)
                {
                    case "tbFirst":
                        tbBtn.Visibility = btnVisibilityQuery;
                        break;
                    case "tbPrior":
                        tbBtn.Visibility = btnVisibilityQuery;
                        break;
                    case "tbNext":
                        tbBtn.Visibility = btnVisibilityQuery;
                        break;
                    case "tbLast":
                        tbBtn.Visibility = btnVisibilityQuery;
                        break;
                    case "tbSearch":
                        tbBtn.Visibility = btnVisibilityQuery;
                        break;
                    case "tbQuery":
                        tbBtn.Visibility = btnVisibilityQuery;
                        break;
                    case "tbNew":
                        tbBtn.Visibility = btnVisibilityNew;
                        break;
                    case "tbEdit":
                        tbBtn.Visibility = btnVisibilityEdit;
                        break;
                    case "tbSave":
                        tbBtn.Visibility = btnVisibilitySave;
                        break;
                    case "tbDuplicate":
                        tbBtn.Visibility = btnVisibilityDuplicate;
                        break;
                    case "tbApprove":
                        tbBtn.Visibility = btnVisibilityApprove;
                        break;
                    case "tbFinalize":
                        tbBtn.Visibility = btnVisibilityFinalize;
                        break;
                    case "tbWithHold":
                        tbBtn.Visibility = btnVisibilityWithHold;
                        break;
                    case "tbUndo":
                        tbBtn.Visibility = btnVisibilityUndo;
                        break;
                    case "tbCancel":
                        tbBtn.Visibility = btnVisibilityCancel;
                        break;
                    case "tbState":
                        tbBtn.Visibility = btnVisibilityState;
                        break;
                    case "tbEnable":
                        tbBtn.Visibility = btnVisibilityState;
                        break;
                    case "tbDelete":
                        tbBtn.Visibility = btnVisibilityDelete;
                        break;
                    case "tbReport":
                    case "tbRepDoc":
                        tbBtn.Visibility = cnChild.cntPrinterInForm ? Visibility.Collapsed : btnVisibilityReport;
                        break;
                    case "tbRepDocOther":
                        if (cnChild._IsPrintOtherDocs)
                            tbBtn.Visibility = btnVisibilityReport;
                        else
                            tbBtn.Visibility = Visibility.Collapsed;
                        break;
                    case "tbPrinter":
                        tbBtn.Visibility = btnVisibilityReport;
                        Visibility prnVisibility = cnChild.cntPrinterInForm ? Visibility.Collapsed : btnVisibilityReport;
                        foreach (CustomControls.ccCboPrinterTrays cbo in ControlsHelper.FindVisualChildren<CustomControls.ccCboPrinterTrays>(this))
                        {
                            if (cbo.Name == "PrnTrayName") cbo.Visibility = prnVisibility;
                        }
                        foreach (CustomControls.ccCboPrinterCops cbo in ControlsHelper.FindVisualChildren<CustomControls.ccCboPrinterCops>(this))
                        {
                            if (cbo.Name == "PrnDocCopie") cbo.Visibility = prnVisibility;
                        }
                        foreach (Separator sep in ControlsHelper.FindVisualChildren<Separator>(this))
                        {
                            if (sep.Name == "SepPrn") sep.Visibility = btnVisibilityReport;
                            if (sep.Name == "SepAttachment") sep.Visibility = prnVisibility;
                        }
                        break;
                    case "tbContact":
                    case "tbEmail":
                        tbBtn.Visibility = btnVisibilityEmail;
                        break;
                    case "tbAudit":
                        tbBtn.Visibility = btnVisibilityAudit;
                        break;
                    case "tbAttachment":
                        tbBtn.Visibility = btnVisibilityAttachment;
                        break;
                    case "tbQueryAll":
                        tbBtn.Visibility = btnVisibilityQueryAll;
                        break;
                    case "tbSpecProc01":
                        tbBtn.Visibility = btnVisibilitySpecProc01;
                        tbBtn.ToolTip = btnSpecProc01ToolTip;
                        break;
                    case "tbSpecProc02":
                        tbBtn.Visibility = btnVisibilitySpecProc02;
                        tbBtn.ToolTip = btnSpecProc02ToolTip;
                        break;
                    case "tbSpecProc03":
                        tbBtn.Visibility = btnVisibilitySpecProc03;
                        tbBtn.ToolTip = btnSpecProc03ToolTip;
                        break;
                    default:
                        tbBtn.Visibility = Visibility.Visible;
                        break;
                }
            }
        }
        #endregion

        #region SetBtnEnabled
        private void SetBtnEnabled(Forms.Action FormAction)
        {
            foreach (ccBtnToolBar tbBtn in ControlsHelper.FindVisualChildren<ccBtnToolBar>(this))
            {
                bool btnEnabled = false;
                switch (tbBtn.Name)
                {
                    case "tbFirst":
                        if (_CtrlsEnabled == false & _ItemCount > 1 & _ItemIndex != 0)
                            btnEnabled = true;
                        break;
                    case "tbPrior":
                        if (_CtrlsEnabled == false & _ItemCount > 1 & _ItemIndex != 0)
                            btnEnabled = true;
                        break;
                    case "tbNext":
                        if (_CtrlsEnabled == false & _ItemCount > 1 & _ItemIndex + 1 < _ItemCount)
                            btnEnabled = true;
                        break;
                    case "tbLast":
                        if (_CtrlsEnabled == false & _ItemCount > 1 & _ItemIndex + 1 < _ItemCount)
                            btnEnabled = true;
                        break;
                    case "tbNew":
                        if (FormAction == Wpf256.Forms.Action.Init || FormAction == Wpf256.Forms.Action.Query)
                            btnEnabled = true;
                        break;
                    case "tbEdit":
                        if (_CtrlsEnabled == false & _ItemCount > 0)
                            btnEnabled = true;
                        break;
                    case "tbSave":
                        if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
                            btnEnabled = true;
                        break;
                    case "tbDuplicate":
                        if (FormAction != Wpf256.Forms.Action.Search & _ItemCount > 0)
                            btnEnabled = true;
                        break;
                    case "tbUndo":
                        if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update || FormAction == Wpf256.Forms.Action.Search)
                            btnEnabled = true;
                        break;
                    case "tbCancel":
                        if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update || FormAction == Wpf256.Forms.Action.Search)
                            btnEnabled = true;
                        break;
                    case "tbState":
                        if (_CtrlsEnabled == false & _ItemCount > 0)
                            btnEnabled = true;
                        break;
                    case "tbFinalize":
                        if (_CtrlsEnabled == false & _ItemCount > 0)
                            btnEnabled = true;
                        break;
                    case "tbWithHold":
                        if (_CtrlsEnabled == false & _ItemCount > 0)
                            btnEnabled = true;
                        break;
                    case "tbEnable":
                        if (_CtrlsEnabled == false & _ItemCount > 0)
                            btnEnabled = true;
                        break;
                    case "tbDelete":
                        if (_CtrlsEnabled == false & _ItemCount > 0)
                            btnEnabled = true;
                        break;
                    case "tbSearch":
                        if (FormAction == Wpf256.Forms.Action.Init || FormAction == Wpf256.Forms.Action.Query)
                            btnEnabled = true;
                        break;
                    case "tbQuery":
                        if (FormAction == Wpf256.Forms.Action.Search)
                            btnEnabled = true;
                        break;
                    case "tbQueryAll":
                        if (FormAction == Wpf256.Forms.Action.Init)
                            btnEnabled = true;
                        break;
                    case "tbRefresh":
                        if ((FormAction == Wpf256.Forms.Action.Init || FormAction == Wpf256.Forms.Action.Query) & _ItemCount > 0)
                            btnEnabled = true;
                        break;
                    case "tbReport":
                        if (FormAction == Wpf256.Forms.Action.Init || FormAction == Wpf256.Forms.Action.Query)
                            btnEnabled = true;
                        break;
                    case "tbRepDoc":
                    case "tbRepDocOther":
                        if ((FormAction == Wpf256.Forms.Action.Init || FormAction == Wpf256.Forms.Action.Query) & _ItemCount > 0)
                            btnEnabled = true;
                        break;
                    case "tbPrinter":
                        Edl256.enDocParams oPar = (Edl256.enDocParams)cnChild._oParameters;
                        bool PrinterAfterUpdate = false;
                        if (oPar != null) PrinterAfterUpdate = oPar.PrintAfterUpdate;
                        bool enabled = ((FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Init
                            || FormAction == Wpf256.Forms.Action.Query
                            || (FormAction == Wpf256.Forms.Action.Update & PrinterAfterUpdate)) & _ItemCount > 0);
                        btnEnabled = FormAction == Wpf256.Forms.Action.Insert ? false : enabled;
                        if (!cnChild.cntPrinterInForm)
                        {
                            foreach (CustomControls.ccCboPrinterTrays cbo in ControlsHelper.FindVisualChildren<CustomControls.ccCboPrinterTrays>(this))
                            {
                                if (cbo.Name == "PrnTrayName")
                                {
                                    cbo.IsEnabled = enabled;
                                    CustomControls.bcComboMul val = cbo.Template.FindName("cbo", cbo) as CustomControls.bcComboMul;
                                    val.SelectedIndex = enabled ? cbo.Index : -1;
                                }
                            }
                            foreach (CustomControls.ccCboPrinterCops cbo in ControlsHelper.FindVisualChildren<CustomControls.ccCboPrinterCops>(this))
                            {
                                if (cbo.Name == "PrnDocCopie")
                                {
                                    cbo.IsEnabled = enabled;
                                    CustomControls.bcComboBox val = cbo.Template.FindName("cbo", cbo) as CustomControls.bcComboBox;
                                    val.SelectedIndex = enabled ? cbo.Index : -1;
                                }
                            }
                        }
                        else
                        {
                            foreach (CustomControls.ccCboPrinterTrays cbo in ControlsHelper.FindVisualChildren<CustomControls.ccCboPrinterTrays>(cnChild))
                            {
                                if (cbo.Name == "PrnTrayName")
                                {
                                    cbo.IsEnabled = enabled;
                                    CustomControls.bcComboMul val = cbo.Template.FindName("cbo", cbo) as CustomControls.bcComboMul;
                                    val.SelectedIndex = enabled ? cbo.Index : -1;
                                }
                            }
                        }
                        break;
                    case "tbSpecProc01":
                        if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update || FormAction == Wpf256.Forms.Action.Query)
                            btnEnabled = true;
                        break;
                    case "tbSpecProc02":
                        if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update || FormAction == Wpf256.Forms.Action.Query)
                            btnEnabled = true;
                        break;
                    case "tbSpecProc03":
                        if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update || FormAction == Wpf256.Forms.Action.Query)
                            btnEnabled = true;
                        break;
                    case "tbContact":
                    case "tbEmail":
                        btnEnabled = ((FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Init
                            || FormAction == Wpf256.Forms.Action.Query) & _ItemCount > 0);
                        break;
                    case "tbPhoto":
                        if ((FormAction == Wpf256.Forms.Action.Init || FormAction == Wpf256.Forms.Action.Query) & _ItemCount > 0)
                            btnEnabled = true;
                        break;
                    case "tbAudit":
                        if ((FormAction == Wpf256.Forms.Action.Init || FormAction == Wpf256.Forms.Action.Query) & _ItemCount > 0)
                            btnEnabled = true;
                        break;
                    case "tbAttachment":
                        if ((FormAction == Wpf256.Forms.Action.Init || FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update || FormAction == Wpf256.Forms.Action.Query) & _ItemCount > 0)
                            btnEnabled = true;
                        break;
                    case "tbExit":
                        if (FormAction == Wpf256.Forms.Action.Init || FormAction == Wpf256.Forms.Action.Search || FormAction == Wpf256.Forms.Action.Query)
                            btnEnabled = true;
                        break;
                }
                tbBtn.IsEnabled = btnEnabled;
            }
        }
        #endregion

        #region SetCtrEnabled
        private void SetCtrEnabled(Forms.Action FormAction, bool ctrlsEnabled)
        {
            _CtrlsEnabled = ctrlsEnabled;
            if (cnChild != null)
            {
                cnChild.SetCtrEnabled(FormAction, ctrlsEnabled);
                cnChild.SetView(FormAction);
                foreach (ucDocViewsBase uc in ControlsHelper.FindVisualChildren<ucDocViewsBase>(cnChild))
                {
                    if (uc.IsVisible)
                        uc.SetView(FormAction);
                }
                cnChild.CustomCtrEnabled(FormAction, ctrlsEnabled);
            }
        }
        #endregion

        #region ToolBarEvents
        public void btnClick(string tbBtnName, string tbBtnTag)
        {
            bool Flag = false;
            string Msg = "";
            bool IsValid = true;
            if (cnChild != null)
            {
                switch (tbBtnName)
                {
                    case "tbQueryForm":
                        if (cnChild.FormAction != Wpf256.Forms.Action.Insert)
                        {
                            cnChild.FormAction = Wpf256.Forms.Action.Init;
                            Flag = cnChild.ItemShow(_ItemIndex);
                            SetBtnEnabled(cnChild.FormAction);
                        }
                        else
                        {
                            Flag = cnChild.ItemShow(_ItemIndex);
                        }
                        break;
                    case "tbFirst":
                        cnChild.FormAction = Wpf256.Forms.Action.Init;
                        _ItemIndex = 0;
                        Flag = cnChild.ItemShow(_ItemIndex);
                        SetBtnEnabled(cnChild.FormAction);
                        cnChild.QueryFormRefresh(_ItemIndex);
                        break;
                    case "tbPrior":
                        cnChild.FormAction = Wpf256.Forms.Action.Init;
                        _ItemIndex--;
                        Flag = cnChild.ItemShow(_ItemIndex);
                        SetBtnEnabled(cnChild.FormAction);
                        cnChild.QueryFormRefresh(_ItemIndex);
                        break;
                    case "tbNext":
                        cnChild.FormAction = Wpf256.Forms.Action.Init;
                        _ItemIndex++;
                        Flag = cnChild.ItemShow(_ItemIndex);
                        SetBtnEnabled(cnChild.FormAction);
                        cnChild.QueryFormRefresh(_ItemIndex);
                        break;
                    case "tbLast":
                        cnChild.FormAction = Wpf256.Forms.Action.Init;
                        _ItemIndex = _ItemCount - 1;
                        Flag = cnChild.ItemShow(_ItemIndex);
                        SetBtnEnabled(cnChild.FormAction);
                        cnChild.QueryFormRefresh(_ItemIndex);
                        break;
                    case "tbNew":
                        cnChild.QueryClose();
                        cnChild.FormAction = Wpf256.Forms.Action.Insert;
                        _ItemCount = 1;
                        _ItemIndex = 0;
                        _ItemDetailHide = -1;
                        Flag = cnChild.ItemNew();
                        cnChild.SetEdition(true);
                        SetCtrEnabled(cnChild.FormAction, true);
                        SetBtnEnabled(cnChild.FormAction);
                        break;
                    case "tbDuplicate":
                        if (_CtrlsEnabled == true)
                            Msg = "Desea Grabar el Registro Actual y Duplicarlo";
                        else
                        {
                            Msg = "Desea Duplicar este Registro";
                            if (!String.IsNullOrEmpty(tbBtnTag))
                                Msg = tbBtnTag;
                        }
                        if (Wpf256.CustomControls.TaskDialog.ShowNoYes(Msg) == MessageBoxResult.Yes)
                        {
                            Flag = true;
                            if (_CtrlsEnabled == true)
                                Flag = cnChild.ItemSave(_ItemIndex);
                            if (Flag)
                            {
                                cnChild.FormAction = Wpf256.Forms.Action.Insert;
                                _ItemCount++;
                                _ItemIndex = _ItemCount - 1;
                                Flag = cnChild.ItemDuplicate();
                                string ValidDuplicate = cnChild.ValidDuplicate();
                                if (!String.IsNullOrEmpty(ValidDuplicate))
                                    Wpf256.CustomControls.TaskDialog.ShowWarning("CONTROL DE VALIDACION", ValidDuplicate);
                                cnChild.SetEdition(true);
                                SetCtrEnabled(cnChild.FormAction, true);
                                SetBtnEnabled(cnChild.FormAction);
                            }
                        }
                        break;
                    case "tbEdit":
                        string ValidEdit = cnChild.ValidEdit();
                        if (ValidEdit != "")
                        {
                            if (ValidEdit.Substring(0, 1) == "*")
                            {
                                ValidEdit = ValidEdit.Substring(1, ValidEdit.Length - 1);
                                if (Wpf256.CustomControls.TaskDialog.ShowNoYes("DESEA EDITAR ESTE REGISTRO", ValidEdit) == MessageBoxResult.No)
                                {
                                    IsValid = false;
                                }
                            }
                            else
                            {
                                IsValid = false;
                                Wpf256.CustomControls.TaskDialog.ShowWarning("ESTE REGISTRO NO PUEDE EDITARSE", ValidEdit);
                            }
                        }
                        if (IsValid)
                        {
                            cnChild.FormAction = Wpf256.Forms.Action.Update;
                            cnChild.GetParameters();
                            cnChild.SetEdition(true);
                            SetCtrEnabled(cnChild.FormAction, true);
                            SetBtnEnabled(cnChild.FormAction);
                            if (_ItemIndex != _ItemDetailHide)
                            {
                                cnChild.ItemDetailHide();
                                _ItemDetailHide = _ItemIndex;
                            }
                            if (cnChild._UpdateTabDetail)
                            {
                                //actualiza las otras ventanas del formulario TabControls
                                cnChild.ItemDetailShow();
                            }
                        }
                        break;
                    case "tbDelete":
                        string ValidDel = cnChild.ValidDelete();
                        if (ValidDel != "")
                        {
                            if (ValidDel.Substring(0, 1) == "*")
                            {
                                ValidDel = ValidDel.Substring(1, ValidDel.Length - 1);
                                if (Wpf256.CustomControls.TaskDialog.ShowNoYes("DESEA ELIMINAR ESTE REGISTRO", ValidDel) == MessageBoxResult.No)
                                {
                                    IsValid = false;
                                }
                            }
                            else
                            {
                                IsValid = false;
                                Wpf256.CustomControls.TaskDialog.ShowWarning("ESTE REGISTRO NO PUEDE ELIMINARSE", ValidDel);
                            }
                        }
                        else
                        {
                            cnChild.FormAction = Wpf256.Forms.Action.Init;
                            if (Wpf256.CustomControls.TaskDialog.ShowNoYes("DESEA ELIMINAR ESET REGISTRO") == MessageBoxResult.No)
                            {
                                IsValid = false;
                            }
                        }
                        if (IsValid)
                        {
                            Flag = cnChild.ItemDelete(_ItemIndex);
                            if (Flag)
                            {
                                cnChild.QueryClose();
                                cnChild.FormAction = Wpf256.Forms.Action.Init;
                                _ItemCount = 0;
                                _ItemIndex = 0;
                                SetCtrEnabled(cnChild.FormAction, false);
                                SetBtnEnabled(cnChild.FormAction);
                            }
                        }
                        break;
                    case "tbEnable":
                        cnChild.FormAction = Wpf256.Forms.Action.Init;
                        switch (tbBtnTag)
                        {
                            case "Disabled":
                                Msg = "Desea Deshabilitar este Registro";
                                break;
                            case "Enabled":
                                Msg = "Desea Habilitar este Registro";
                                break;
                        }
                        if (Wpf256.CustomControls.TaskDialog.ShowNoYes(Msg) == MessageBoxResult.Yes)
                        {
                            switch (tbBtnTag)
                            {
                                case "Enabled":
                                    Flag = cnChild.ItemEnable(_ItemIndex);
                                    break;
                                case "Disabled":
                                    Flag = cnChild.ItemDisable(_ItemIndex);
                                    break;
                            }
                        }
                        SetBtnEnabled(cnChild.FormAction);
                        break;
                    case "tbState":
                        cnChild.FormAction = Wpf256.Forms.Action.Init;
                        switch (tbBtnTag)
                        {
                            case "Annul":
                                Msg = "Desea Anular este Registro";
                                break;
                            case "UnAnnul":
                                Msg = "Desea Revertir la Anulacion este Registro";
                                break;
                            case "Deactivate":
                                Msg = "Desea Desactivar este Registro";
                                break;
                            case "Activate":
                                Msg = "Desea Activar este Registro";
                                break;
                        }
                        string Valid = "";
                        if (tbBtnTag == "Annul")
                            Valid = cnChild.ValidDelete();
                        if (Valid != "")
                        {
                            Wpf256.CustomControls.TaskDialog.ShowWarning("ESTE REGISTRO NO PUEDE ANULARSE", Valid);
                        }
                        else
                        {
                            if (Wpf256.CustomControls.TaskDialog.ShowNoYes(Msg) == MessageBoxResult.Yes)
                            {
                                switch (tbBtnTag)
                                {
                                    case "Annul":
                                        Flag = cnChild.ItemDeactive(_ItemIndex, "A");
                                        break;
                                    case "UnAnnul":
                                        Flag = cnChild.ItemActive(_ItemIndex);
                                        break;
                                    case "Deactivate":
                                        Flag = cnChild.ItemDeactive(_ItemIndex, "");
                                        break;
                                    case "Activate":
                                        Flag = cnChild.ItemActive(_ItemIndex);
                                        break;
                                }
                            }
                            SetBtnEnabled(cnChild.FormAction);
                        }
                        break;
                    case "tbFinalize":
                        cnChild.FormAction = Wpf256.Forms.Action.Init;
                        switch (tbBtnTag)
                        {
                            case "Finalize":
                                Msg = "Desea Finalizar este Comprobante";
                                break;
                            case "UnFinalize":
                                Msg = "Desea Revertir la Finalizacion de este Comprobante";
                                break;
                        }
                        string ValidF = "";
                        if (tbBtnTag == "Finalize")
                            ValidF = cnChild.ValidFinalize();
                        if (ValidF != "")
                        {
                            Wpf256.CustomControls.TaskDialog.ShowWarning("ESTE REGISTRO NO PUEDE FINALIZARSE", ValidF);
                        }
                        else
                        {
                            if (Wpf256.CustomControls.TaskDialog.ShowNoYes(Msg) == MessageBoxResult.Yes)
                            {
                                switch (tbBtnTag)
                                {
                                    case "Finalize":
                                        Flag = cnChild.ItemFinalize(_ItemIndex, cnChild.cntStdBtnFinalize);
                                        break;
                                    case "UnFinalize":
                                        Flag = cnChild.ItemUnFinalize(_ItemIndex);
                                        break;
                                }
                            }
                            SetBtnEnabled(cnChild.FormAction);
                        }
                        break;
                    case "tbWithHold":
                        cnChild.FormAction = Wpf256.Forms.Action.Init;
                        switch (tbBtnTag)
                        {
                            case "WithHold":
                                Msg = "Desea Retener este Comprobante";
                                break;
                            case "UnWithHold":
                                Msg = "Desea Liberar este Comprobante";
                                break;
                        }
                        string ValidW = "";
                        if (tbBtnTag == "WithHold")
                            ValidF = cnChild.ValidWithHold();
                        if (ValidW != "")
                        {
                            Wpf256.CustomControls.TaskDialog.ShowWarning("ESTE REGISTRO NO PUEDE LIBERARSE", ValidW);
                        }
                        else
                        {
                            if (Wpf256.CustomControls.TaskDialog.ShowNoYes(Msg) == MessageBoxResult.Yes)
                            {
                                switch (tbBtnTag)
                                {
                                    case "WithHold":
                                        Flag = cnChild.ItemWithHold(_ItemIndex, "F");
                                        break;
                                    case "UnWithHold":
                                        Flag = cnChild.ItemUnWithHold(_ItemIndex);
                                        break;
                                }
                            }
                            SetBtnEnabled(cnChild.FormAction);
                        }
                        break;
                    case "tbSearch":
                        cnChild.QueryClose();
                        cnChild.FormAction = Wpf256.Forms.Action.Search;
                        _ItemCount = 1;
                        _ItemIndex = 0;
                        _ItemDetailHide = -1;
                        Flag = cnChild.ItemSearch();
                        SetCtrEnabled(cnChild.FormAction, true);
                        SetBtnEnabled(cnChild.FormAction);
                        cnChild.SetSearch();
                        break;
                    case "tbQuery":
                        cnChild.SetQuery();
                        cnChild.FormAction = Wpf256.Forms.Action.Query;
                        _ItemCount = cnChild.ItemQuery();
                        if (_ItemCount > 0)
                        {
                            _ItemIndex = 0;
                            SetBtnEnabled(cnChild.FormAction);
                            Flag = cnChild.ItemShow(_ItemIndex);
                        }
                        SetCtrEnabled(cnChild.FormAction, false);
                        SetBtnEnabled(cnChild.FormAction);
                        break;
                    case "tbQueryAll":
                        cnChild.ItemSearch();
                        cnChild.FormAction = Wpf256.Forms.Action.Query;
                        _ItemCount = cnChild.ItemQuery();
                        if (_ItemCount > 0)
                        {
                            _ItemIndex = 0;
                            SetBtnEnabled(cnChild.FormAction);
                            Flag = cnChild.ItemShow(_ItemIndex);
                        }
                        SetCtrEnabled(cnChild.FormAction, false);
                        SetBtnEnabled(cnChild.FormAction);
                        break;
                    case "tbSpecProc01":
                        cnChild.SpecProc01();
                        break;
                    case "tbSpecProc02":
                        cnChild.SpecProc02();
                        break;
                    case "tbSpecProc03":
                        cnChild.SpecProc03();
                        break;
                    case "tbSave":
                        Flag = cnChild.ItemSave(_ItemIndex);
                        if (Flag)
                        {
                            //// limpia la pantalla despues de grabar un registro nuevo
                            //// es necesario en docs pero no en crud
                            //if (cnChild._IsCnDocs & cnChild.FormAction == Wpf256.Forms.Action.Insert)
                            //{
                            //    _ItemCount = 0;
                            //    cnChild.ItemSearch();
                            //}
                            cnChild.FormAction = Wpf256.Forms.Action.Init;
                            SetCtrEnabled(cnChild.FormAction, false);
                            SetBtnEnabled(cnChild.FormAction);
                        }
                        break;
                    case "tbReport":
                        cnChild.QueryClose();
                        cnChild.FormAction = Wpf256.Forms.Action.Report;
                        if (_ItemIndex != _ItemDetailHide)
                        {
                            cnChild.ItemDetailHide();
                            _ItemDetailHide = _ItemIndex;
                        }
                        break;
                    case "tbRepDoc":
                        cnChild.FormAction = Wpf256.Forms.Action.Report;
                        cnChild.ItemPrint(true);
                        break;
                    case "tbRepDocOther":
                        cnChild.FormAction = Wpf256.Forms.Action.Report;
                        if (cnChild._IsExistPrintOtherDocs)
                            cnChild.ItemPrint(true, "SI");
                        break;
                    case "tbPrinter":
                        cnChild.FormAction = Wpf256.Forms.Action.Report;
                        cnChild.ItemPrint(false);
                        if (cnChild._IsPrintOtherDocs & cnChild._IsExistPrintOtherDocs)
                            cnChild.ItemPrint(false, "SI");
                        break;
                    case "tbCancel":
                        cnChild.FormAction = Wpf256.Forms.Action.Init;
                        if (cnChild._IsCnDocs) _ItemCount = 0;
                        cnChild.FormAction = cnChild.ItemCancel(_ItemIndex) ?
                            Wpf256.Forms.Action.Query : Wpf256.Forms.Action.Init;
                        SetCtrEnabled(cnChild.FormAction, false);
                        SetBtnEnabled(cnChild.FormAction);
                        break;
                    case "tbAttachment":
                        cnChild.FilesShow(_ItemIndex);
                        break;
                    case "tbContact":
                        cnChild.ContactShow(_ItemIndex);
                        break;
                    case "tbEmail":
                        cnChild.SendEmail(_ItemIndex);
                        break;
                    case "tbUndo":
                        cnChild.FormAction = Wpf256.Forms.Action.Init;
                        cnChild.ItemUndo(_ItemIndex);
                        break;
                }
            }
        }
        #endregion
    }

    public class ccBtnToolBar : CustomControls.bcBtnPath
    {
        #region Properties
        public static DependencyProperty IconStyleProperty =
            DependencyProperty.Register("IconStyle", typeof(System.Windows.Media.Geometry), typeof(ccBtnToolBar));
        public System.Windows.Media.Geometry IconStyle
        {
            get { return (System.Windows.Media.Geometry)base.GetValue(IconStyleProperty); }
            set { SetValue(IconStyleProperty, value); }
        }
        #endregion

        public ccBtnToolBar()
        {
            Click += OnClick;
            Loaded += OnLoaded;
        }

        #region Events
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            base.SetPath(IconName, PathStyle);
        }
        private void OnClick(object sender, RoutedEventArgs e)
        {
            var tbBase = (ucToolBar)this.FindName("tbBase");
            if (tbBase != null)
                tbBase.btnClick(this.Name.ToString(), this.Tag.ToString());
        }
        #endregion

    }

    #region ChildToolBarCommand

    public class ChildToolBarCommand : ICommand
    {
        public void Execute(object parameter)
        {
            try
            {
                object[] param = (object[])parameter;
                bcChildWindow chw = (bcChildWindow)param[0];
                foreach (ucToolBar utb in ControlsHelper.FindVisualChildren<ucToolBar>(chw))
                {
                    foreach (ccBtnToolBar btn in ControlsHelper.FindVisualChildren<ccBtnToolBar>(utb))
                    {
                        if (btn.Name == param[1].ToString() & btn.IsEnabled)
                        {
                            utb.btnClick(btn.Name, btn.Tag.ToString());
                        }
                    }
                }
            }
            catch { }
        }

        public bool CanExecute(object parameter)
        {
            return true;
        }

        public event EventHandler CanExecuteChanged;
    }
    #endregion

    #region HelpToolBarCommand
    public class HelpToolBarCommand
    {
        private static void AddKeyBinding(bcChildWindow chw, string tbParameter, Key key, ModifierKeys mdfKey)
        {
            object[] param = new object[2];
            param[0] = chw;
            param[1] = tbParameter;
            KeyBinding kb = new KeyBinding()
            {
                Command = new ChildToolBarCommand(),
                CommandParameter = param,
                Key = key,
                Modifiers = mdfKey
            };
            chw.InputBindings.Add(kb);
        }
        /// <summary>
        /// SetKeyBindings es llamado desde el evento ucLoaded de bcChildWindows
        /// </summary>
        /// <param name="chw"></param>
        public static void SetKeyBindings(bcChildWindow chw)
        {
            AddKeyBinding(chw, "tbFirst", Key.Up, ModifierKeys.Control);
            AddKeyBinding(chw, "tbPrior", Key.Left, ModifierKeys.Control);
            AddKeyBinding(chw, "tbNext", Key.Right, ModifierKeys.Control);
            AddKeyBinding(chw, "tbLast", Key.Down, ModifierKeys.Control);
            AddKeyBinding(chw, "tbSearch", Key.PageUp, ModifierKeys.None);
            AddKeyBinding(chw, "tbQuery", Key.PageDown, ModifierKeys.None);
            AddKeyBinding(chw, "tbNew", Key.Home, ModifierKeys.Control);
            AddKeyBinding(chw, "tbEdit", Key.Insert, ModifierKeys.Control);
            AddKeyBinding(chw, "tbDelete", Key.Delete, ModifierKeys.Control);
            AddKeyBinding(chw, "tbSave", Key.End, ModifierKeys.Control);
            AddKeyBinding(chw, "tbDuplicate", Key.D, ModifierKeys.Control);
            AddKeyBinding(chw, "tbCancel", Key.Q, ModifierKeys.Control);
            AddKeyBinding(chw, "tbUndo", Key.Z, ModifierKeys.Control);
            AddKeyBinding(chw, "tbPhoto", Key.K, ModifierKeys.Control);
            AddKeyBinding(chw, "tbAudit", Key.T, ModifierKeys.Control);
            AddKeyBinding(chw, "tbAttachment", Key.A, ModifierKeys.Control);
            AddKeyBinding(chw, "tbReport", Key.R, ModifierKeys.Control);
            AddKeyBinding(chw, "tbEnable", Key.H, ModifierKeys.Control);
            AddKeyBinding(chw, "tbState", Key.S, ModifierKeys.Control);
            AddKeyBinding(chw, "tbPrint", Key.I, ModifierKeys.Control);
            AddKeyBinding(chw, "tbApprove", Key.P, ModifierKeys.Control);
            AddKeyBinding(chw, "tbFinalize", Key.F, ModifierKeys.Control);
            AddKeyBinding(chw, "tbRefresh", Key.F5, ModifierKeys.Control);
        }
    }
    #endregion
}