using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
using System.Reflection;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportAppServer.ClientDoc;
using CrystalDecisions.Shared;
using System.Drawing.Drawing2D;

namespace Wpf256
{
    public class cnINPC : cnChildToolBar
    {
        public string CondLabel = "";
        #region SetCtrEnabled
        public override void SetCtrEnabled(Wpf256.Forms.Action FormAction, bool ctrlsEnabled)
        {
            try
            {
                this.FormAction = FormAction;
                InitCtrls();
                cntIsEditing = ((FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update));
                _oEntContext.IsFormEditing = cntIsEditing;
                foreach (Wpf256.CustomControls.bcDataGrid ctrl in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.bcDataGrid>(this))
                {
                    string grdName = ctrl.Name;
                    ctrl.SetCtrls(FormAction, ctrl.cntIsReadOnly ? ctrl.cntIsReadOnly : !ctrlsEnabled);
                    foreach (Wpf256.CustomControls.bcDataGrid dtg in ControlsHelper.FindVisualChildren<Wpf256.CustomControls.bcDataGrid>(ctrl))
                    {
                        //rowdetailstemplate que contienen datagrid dtgAppEmail cnCrudCustomers
                        dtg.SetCtrls(FormAction, ctrl.cntIsReadOnly ? ctrl.cntIsReadOnly : !ctrlsEnabled);
                    }
                }
                int ctrls = 0;
                int ctrEn = 0;
                string nombre = this.Name;
                foreach (Wpf256.CustomControls.ccLblBase ctrl in Wpf256.ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccLblBase>(this))
                {
                    string ctrName = ctrl.Name;
                    ctrls++;
                    ctrEn++;
                    Wpf256.ControlsHelper.SetCtrEnabled(FormAction, ctrlsEnabled, ctrl, ctrEn);
                }
                foreach (Wpf256.ccBtnToolBar ctrl in ControlsHelper.FindLogicalChildren<Wpf256.ccBtnToolBar>(this))
                {
                    ctrl.IsEnabled = ctrlsEnabled;
                }
                #region DatesIsTabStop
                foreach (Wpf256.CustomControls.ccLblDatePicker ctrl in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccLblDatePicker>(this))
                {
                    ctrl.IsTabStop = FormAction == Wpf256.Forms.Action.Search ? false : true;
                    //en las busquedas debe estar en falso para que no reciba el foco y no setee la fecha del dia
                }
                #endregion
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
            }
        }
        #endregion

        #region ItemEvents
        #region ItemNew
        public override bool ItemNew()
        {
            Boolean Flag = false;
            try
            {
                ClearFilesAttachments();
                ItemDetailClear();
                GetParameters();
                if (_IsCnDocs)
                {
                    SetEmail();
                    if (!_IsSetPrinter) SetPrinter();
                }
                bool windowRefresh = false;
                bool itemActive = true;
                if ((cntAllowBtnState || cntAllowState) & _ItemActive != itemActive)
                {
                    _ItemActive = itemActive;
                    windowRefresh = true;
                }
                bool itemEnable = true;
                if (cntAllowBtnDelete & _ItemEnable != itemEnable)
                {
                    _ItemEnable = itemEnable;
                    windowRefresh = true;
                }
                bool itemFinalize = false;
                if ((cntAllowBtnFinalize || cntAllowState) & _ItemFinalize != itemFinalize)
                {
                    _ItemFinalize = itemFinalize;
                    windowRefresh = true;
                }
                bool itemWithHold = false;
                if ((cntAllowBtnWithHold || cntAllowState) & _ItemWithHold != itemWithHold)
                {
                    _ItemWithHold = itemWithHold;
                    windowRefresh = true;
                }
                if (windowRefresh)
                    ChildWindowRefresh();
                _oEntCollection.Clear();
                if (_oNewContext != null)
                    Edl256.InpcHelper.CopyObject(_oNewContext, _oEntContext);
                else
                    Edl256.InpcHelper.ResetProperties(_oEntContext);
                SetParameters();
                Flag = true;
                ItemDetailNew();
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
            return Flag;
        }
        #endregion

        #region ItemDuplicate
        public override bool ItemDuplicate()
        {
            ClearFilesAttachments();
            Boolean Flag = false;
            try
            {
                Edl256.InpcHelper.NotDuplicateProperties(_oEntContext);
                Flag = true;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
            return Flag;
        }
        #endregion

        #region ItemSearch
        public override bool ItemSearch()
        {
            ClearFilesAttachments();
            ItemDetailClear();
            GetParameters();
            if (_IsCnDocs)
            {
                SetEmail();
                if (!_IsSetPrinter) SetPrinter();
            }
            else
            {
                if (cntAllowBtnReport & !_IsSetPrinter) SetPrinter();
            }
            bool windowRefresh = false;
            bool itemActive = true;
            if ((cntAllowBtnState || cntAllowState || cntAllowBtnFinalize) & _ItemActive != itemActive)
            {
                _ItemActive = itemActive;
                tbStateRefresh();
                windowRefresh = true;
            }
            bool itemEnable = true;
            if (cntAllowBtnDelete & _ItemEnable != itemEnable)
            {
                _ItemEnable = itemEnable;
                windowRefresh = true;
            }
            bool itemFinalize = false;
            if ((cntAllowBtnFinalize || cntAllowState) & _ItemFinalize != itemFinalize)
            {
                _ItemFinalize = itemFinalize;
                tbFinalizeRefresh();
                windowRefresh = true;
            }
            bool itemWithHold = false;
            if ((cntAllowBtnWithHold || cntAllowState) & _ItemWithHold != itemWithHold)
            {
                _ItemWithHold = itemWithHold;
                tbWithHoldRefresh();
                windowRefresh = true;
            }
            if (windowRefresh)
                ChildWindowRefresh();
            Boolean Flag = false;
            try
            {
                _oEntCollection.Clear();
                if (_oDefContext != null)
                    Edl256.InpcHelper.CopyObject(_oDefContext, _oEntContext);
                else
                    Edl256.InpcHelper.ResetProperties(_oEntContext);
                Flag = true;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
            return Flag;
        }
        #endregion

        #region ItemCancel
        public override bool ItemCancel(int Index)
        {
            IndexQ = Index;
            Boolean Flag = false;
            if (_IsCnDocs)
            {
                Edl256.InpcHelper.ResetProperties(_oEntContext);
            }
            else
            {
                if (Index + 1 <= _oEntCollection.Count)
                {
                    Flag = true;
                }
            }
            return Flag;
        }
        #endregion

        #region ItemUndo
        public override bool ItemUndo(int Index)
        {
            Boolean Flag = false;
            try
            {
                if (Index > _oEntCollection.Count - 1)
                    Edl256.InpcHelper.ResetProperties(_oEntContext);
                else
                    Edl256.InpcHelper.CopyObject(_oEntCollection[Index], _oEntContext);
                Flag = true;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
            return Flag;
        }
        #endregion

        #region ItemShow
        public override bool ItemShow(int Index, bool Copy)
        {
            IndexQ = Index;
            Boolean Flag = false;
            try
            {
                if (Index + 1 <= _oEntCollection.Count)
                {
                    if (Copy)
                    {
                        Edl256.InpcHelper.CopyObject(_oEntCollection[Index], _oEntContext);
                    }
                    bool windowRefresh = false;
                    // actualiza el boton tbState si cambio el valor de Active 
                    if (cntAllowBtnState || cntAllowState)
                    {
                        bool itemActive = Edl256.InpcHelper.GetValuePropertyBool(_oEntContext, "Active");
                        if (_ItemActive != itemActive)
                        {
                            _ItemActive = itemActive;
                            tbStateRefresh();
                            windowRefresh = true;
                        }
                    }
                    // actualiza el boton tbFinalize si cambio el valor de Finalize
                    if (cntAllowBtnFinalize || cntAllowState)
                    {
                        bool itemFinalize = Edl256.InpcHelper.GetValuePropertyBool(_oEntContext, "Finalize");
                        if (_ItemFinalize != itemFinalize)
                        {
                            _ItemFinalize = itemFinalize;
                            tbFinalizeRefresh();
                            windowRefresh = true;
                        }
                    }
                    // actualiza el boton tbWithHold si cambio el valor de Finalize
                    if (cntAllowBtnWithHold || cntAllowState)
                    {
                        bool itemWithHold = Edl256.InpcHelper.GetValuePropertyBool(_oEntContext, "WithHold");
                        if (_ItemWithHold != itemWithHold)
                        {
                            _ItemWithHold = itemWithHold;
                            tbWithHoldRefresh();
                            windowRefresh = true;
                        }
                    }
                    if (_IsCnDocs)
                    {
                        bool itemClosed = Edl256.InpcHelper.GetValuePropertyBool(_oEntContext, "Closed");
                        if (!_ItemEnable != itemClosed)
                        {
                            _ItemEnable = !itemClosed;
                            windowRefresh = true;
                        }
                    }
                    else
                    {
                        bool itemEnable = Edl256.InpcHelper.GetValuePropertyBool(_oEntContext, "Enabled");
                        if (_ItemEnable != itemEnable)
                        {
                            _ItemEnable = itemEnable;
                            tbEnableRefresh();
                            windowRefresh = true;
                        }
                    }
                    if (windowRefresh)
                        ChildWindowRefresh();
                    SetParameters();
                    ItemDetailClear();
                    ItemDetailShow();
                    Flag = true;
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
            return Flag;
        }
        #endregion
        #endregion

        #region BDEvents

        #region ItemQuery
        #region QueryItem
        public override int ItemQuery()
        {
            int ItemCount = 0;
            try
            {
                string ExcludeColums = "";
                string CondLabelRanges = "";
                string ConditionRanges = "";
                #region GetRangoDates
                foreach (Wpf256.CustomControls.ccLblDatePicker ctrl in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccLblDatePicker>(this))
                {
                    if (!String.IsNullOrEmpty(ctrl.RangeSelector) && ctrl.objDat != null)
                    {
                        if (ctrl.objDat != null && ctrl.objDat.DateIni != null && ((DateTime)ctrl.objDat.DateIni).ToString("dd/MM/yy") != "01/01/01")
                        {
                            ExcludeColums += ctrl.Name + ",";
                            if (ctrl.objDat.DateEnd == null || ((DateTime)ctrl.objDat.DateEnd).ToString("dd/MM/yy") == "01/01/01")
                            {
                                ctrl.objDat.DateEnd = ctrl.objDat.DateIni;
                            }
                            string ConditionDate = ctrl.Name + ">='" + ctrl.objDat.DateIni.ToString("yyyyMMdd") + "' and " +
                                        ctrl.Name + "<'" + ctrl.objDat.DateEnd.AddDays(1).ToString("yyyyMMdd") + "'";
                            string CondLabelDate = ctrl.Key + ">='" + ctrl.objDat.DateIni.ToString("yyyyMMdd") + "' and " +
                                        ctrl.Key + "<'" + ctrl.objDat.DateEnd.AddDays(1).ToString("yyyyMMdd") + "'";
                            ConditionRanges += String.IsNullOrWhiteSpace(ConditionRanges) ? ConditionDate : " and " + ConditionDate;
                            CondLabelRanges += String.IsNullOrWhiteSpace(CondLabelRanges) ? CondLabelDate : " and " + CondLabelDate;
                        }
                    }
                }
                #endregion
                #region GetRangoInteger/Decimal
                foreach (Wpf256.CustomControls.ccLblTextBox ctrl in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccLblTextBox>(this))
                {
                    if (!String.IsNullOrEmpty(ctrl.RangeSelector) && ctrl.objDat != null)
                    {
                        switch (ctrl.RangeSelector)
                        {
                            case "Integer":
                                Edl256.cmIntRange objInt = (Edl256.cmIntRange)ctrl.objDat;
                                if (objInt.NumIni != objInt.NumEnd & objInt.NumEnd > objInt.NumIni)
                                {
                                    ExcludeColums += ctrl.Name + ",";
                                    string ConditionInt = ctrl.Name + ">=" + objInt.NumIni.ToString().Trim() +
                                        " and " + ctrl.Name + "<=" + objInt.NumEnd.ToString().Trim();
                                    string CondLabelInt = ctrl.Key + ">=" + objInt.NumIni.ToString().Trim() +
                                        " and " + ctrl.Key + "<=" + objInt.NumEnd.ToString().Trim();
                                    ConditionRanges += String.IsNullOrWhiteSpace(ConditionRanges) ? ConditionInt : " and " + ConditionInt;
                                    CondLabelRanges += String.IsNullOrWhiteSpace(CondLabelRanges) ? CondLabelInt : " and " + CondLabelInt;
                                }
                                break;
                            case "Decimal":
                                Edl256.cmDecRange objDec = (Edl256.cmDecRange)ctrl.objDat; ;
                                if (objDec.NumIni != objDec.NumEnd & objDec.NumEnd > objDec.NumIni)
                                {
                                    ExcludeColums += ctrl.Name + ",";
                                    string ConditionDec = ctrl.Name + ">=" + objDec.NumIni.ToString().Trim().Replace(",", ".") +
                                        " and " + ctrl.Name + "<=" + objDec.NumEnd.ToString().Trim().Replace(",", ".");
                                    string CondLabelDec = ctrl.Key + ">=" + objDec.NumIni.ToString().Trim().Replace(",", ".") +
                                        " and " + ctrl.Key + "<=" + objDec.NumEnd.ToString().Trim().Replace(",", ".");
                                    ConditionRanges += String.IsNullOrWhiteSpace(ConditionRanges) ? ConditionDec : " and " + ConditionDec;
                                    CondLabelRanges += String.IsNullOrWhiteSpace(CondLabelRanges) ? CondLabelDec : " and " + CondLabelDec;
                                }
                                break;
                        }
                    }
                }
                #endregion
                #region GetData
                string Condition = Brl256.brHelper.GetCondition(_oEntContext, ExcludeColums);
                if (String.IsNullOrWhiteSpace(Condition) & !String.IsNullOrEmpty(cntEmptyCondition))
                {
                    Condition = cntEmptyCondition;
                }
                if (!String.IsNullOrEmpty(cntBaseCondition))
                {
                    Condition += String.IsNullOrWhiteSpace(Condition) ? cntBaseCondition : " and " + cntBaseCondition;
                }
                if (!String.IsNullOrEmpty(ConditionRanges))
                {
                    Condition += String.IsNullOrWhiteSpace(Condition) ? ConditionRanges : " and " + ConditionRanges;
                }
                if (String.IsNullOrWhiteSpace(Condition))
                    Wpf256.CustomControls.TaskDialog.Show("NO HA INGRESADO NINGUN PARAMETRO DE BUSQUEDA");
                else
                {
                    ItemCount = _oBrl.GetData(_oEntCollection, Condition, bcApplication._UserLog, UserLevelID == 0 ? 0 : cntMaxRecordsUI);
                    if (ItemCount == 0)
                        Wpf256.CustomControls.TaskDialog.Show("NO SE OBTUVO NINGUN REGISTRO QUE COINCIDA CON LOS PARAMETROS DE BUSQUEDA INGRESADOS");
                    else
                    {
                        if (ItemCount > 1)
                        {
                            _oEntCollection = Wpf256.InpcHelper.SortObj(_oEntCollection, cntQueryOrder);
                            QueryShow(ItemCount);
                        }
                    }
                }
                #endregion
                #region ClearRangoDates
                foreach (Wpf256.CustomControls.ccLblDatePicker ctrl in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccLblDatePicker>(this))
                {
                    if (!String.IsNullOrEmpty(ctrl.RangeSelector))
                    {
                        ctrl.objDat = new Edl256.cmDateRange();
                    }
                }
                #endregion
                #region ClearRangoInteger/Decimal
                foreach (Wpf256.CustomControls.ccLblTextBox ctrl in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccLblTextBox>(this))
                {
                    if (!String.IsNullOrEmpty(ctrl.RangeSelector) && ctrl.objDat != null)
                    {
                        switch (ctrl.RangeSelector)
                        {
                            case "Integer":
                                ctrl.objDat = new Edl256.cmIntRange();
                                break;
                            case "Decimal":
                                ctrl.objDat = new Edl256.cmDecRange();
                                break;
                        }
                    }
                }
                #endregion
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException("SE PRODUJO UN ERROR AL REALIZAR LA BUSQUEDA", exCmd);
            }
            return ItemCount;
        }
        #endregion

        #region QueryShow
        public void QueryShow(int ItemCount)
        {
            if (_oGrdCollection.Count > 0)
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
                            ucQueryForm oQueryWin = new ucQueryForm();
                            oQueryWin.ParentFormID = this.FormID;
                            oQueryWin.Build(_oGrdCollection, _oEntCollection, Con.ActualHeight);
                            if (LeftMargin + oQueryWin.Width > Win.Width)
                            {
                                LeftMargin = Win.Width - oQueryWin.Width - 10;
                            }
                            Con.Children.Add(new Wpf256.MdiQuery
                            {
                                ParentFormID = this.FormID,
                                FormID = "Query" + this.FormID,
                                Margin = new Thickness(LeftMargin, TopMargin, 0, 0),
                                Title = "Seleccione un Registro",
                                Content = oQueryWin,
                                Width = oQueryWin.Width,
                                Height = oQueryWin.Height,
                                Resizable = false,
                                MaximizeBox = false,
                            });
                        }
                    }
                }
            }
        }
        #endregion

        #region QueryClose
        public override void QueryClose()
        {
            if (_MdiFormVisible)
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
                                if (mdiChild is MdiQuery || mdiChild is MdiFiles)
                                {
                                    if (mdiChild.ParentFormID == this.FormID)
                                    {
                                        mdiChild.Close();
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        #endregion
        #endregion

        #region ValidSave
        public bool ValidSave()
        {
            string MsgError = "";
            string MsgEmpty = "";
            string MsgEGrid = "";
            #region ceDataGrid
            foreach (Wpf256.CustomControls.ceDataGrid ctrl in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ceDataGrid>(this))
            {
                if ((ctrl.cntIsRequired || ctrl.cntValidate) & ctrl.IsVisible == true)
                {
                    string ValidError = "";
                    bool IsEmpty = true;
                    List<Edl256.dgRow> obj = ctrl.ItemsSource.Cast<Edl256.dgRow>().ToList();
                    for (int i = 0; i < obj.Count; i++)
                    {
                        if (obj[i].UniqueID != "")
                        {
                            IsEmpty = false;
                            break;
                        }
                    }
                    if (IsEmpty)
                    {
                        if (MsgEGrid != "") MsgEGrid = MsgEGrid + Environment.NewLine;
                        if (ctrl.cntIsRequired)
                            MsgEGrid = MsgEGrid + ctrl.cntMsgRequired + " " + ctrl.cntDescription + Environment.NewLine;
                    }
                    else
                    {
                        for (int i = 0; i < obj.Count; i++)
                        {
                            if (!String.IsNullOrEmpty(obj[i].Error))
                            {
                                ValidError = obj[i].Error;
                                break;
                            }
                        }
                        if (String.IsNullOrEmpty(ValidError))
                        {
                            for (int i = 0; i < ctrl.Items.Count; i++)
                            {
                                DataGridRow row = DataGridHelper.GetRow(ctrl, i);
                                if (row == null)
                                {
                                    break;
                                }
                                else
                                {
                                    if (row != null && Validation.GetHasError(row))
                                    {
                                        ValidError = ctrl.UniqueErrorMsg;
                                        break;
                                    }
                                }
                            }
                        }
                        if (!String.IsNullOrEmpty(ValidError))
                        {
                            if (MsgEGrid != "") MsgEGrid = MsgEGrid + Environment.NewLine;
                            if (!String.IsNullOrEmpty(ctrl.cntDescription))
                            {
                                MsgEGrid = MsgEGrid + ctrl.cntDescription + Environment.NewLine;
                            }
                            //MsgEGrid = MsgEGrid + BaseHelper.ToTitleCase(ValidError) + Environment.NewLine;
                            MsgEGrid = MsgEGrid + ValidError + Environment.NewLine;
                        }
                    }
                }
            }
            if (MsgEGrid != "")
            {
                MsgEmpty = MsgEGrid + Environment.NewLine;
            }
            #endregion
            #region cnDocBas
            //foreach (Wpf256.cnDocBas ucDocBas in ControlsHelper.FindLogicalChildren<Wpf256.cnDocBas>(this))
            //{
            //    foreach (Wpf256.CustomControls.ccLblBase ctrl in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccLblBase>(ucDocBas))
            //    {
            //        string nombre = ctrl.Name;
            //        string key=ctrl.Key;
            //        if (!String.IsNullOrEmpty(ctrl.cntKeyRequired))
            //        {
            //            key = ctrl.cntKeyRequired + ":";
            //        }
            //        if (ctrl is Wpf256.CustomControls.ccLblBase & ctrl.IsVisible)
            //        {
            //            if (ctrl.valValidationError.Length != 0)
            //            {
            //                MsgError = MsgError + key + " " + ctrl.valValidationError + Environment.NewLine;
            //                MsgEmpty = MsgEmpty + key.Replace(":", ", ");
            //            }
            //            if (ctrl.cntIsRequired)
            //            {
            //                if (Edl256.InpcHelper.ValidEmptyProperty(ucDocBas._oEntContext, ctrl.Name.ToString()))
            //                {
            //                    MsgEmpty = MsgEmpty + (String.IsNullOrEmpty(key) ? "" : key.Replace(":", ", "));
            //                }
            //            }
            //        }
            //    }
            //}
            #endregion
            #region ccLblBase
            foreach (Wpf256.CustomControls.ccLblBase ctrl in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccLblBase>(this))
            {
                Edl256.cmBaseINPC oEntContext = _oEntContext;
                cnDocBas cnDocBas = ControlsHelper.FindParentcnDocBas(ctrl);
                if (cnDocBas != null) { oEntContext = cnDocBas._oEntContext; }
                string nombre = ctrl.Name;
                string key = ctrl.Key;
                if (!String.IsNullOrEmpty(ctrl.cntKeyRequired))
                {
                    key = ctrl.cntKeyRequired + ":";
                }
                if (ctrl is Wpf256.CustomControls.ccLblBase & ctrl.IsVisible)
                {
                    if (ctrl.valValidationError.Length != 0)
                    {
                        MsgError = MsgError + key + " " + ctrl.valValidationError + Environment.NewLine;
                        MsgEmpty = MsgEmpty + key.Replace(":", ", ");
                    }
                    if (ctrl.cntIsRequired)
                    {
                        if (Edl256.InpcHelper.ValidEmptyProperty(oEntContext, ctrl.Name.ToString()))
                        {
                            MsgEmpty = MsgEmpty + (String.IsNullOrEmpty(key) ? "" : key.Replace(":", ", "));
                        }
                    }
                }
            }
            #endregion
            string MsgForm = "";
            if (MsgEmpty.Length == 0)
            {
                MsgForm = ValidFormSave();
                if (MsgForm == "NODIALOG")
                {
                    return false;
                }
            }
            if (MsgEmpty.Length != 0 || MsgForm.Length != 0)
            {
                if (MsgEmpty.Length != 0)
                {
                    MsgEmpty = MsgEmpty.Substring(0, MsgEmpty.Length - 2);
                    if (MsgForm.Length != 0)
                        MsgEmpty = MsgEmpty + Environment.NewLine + Environment.NewLine + MsgForm;
                }
                if (MsgEmpty.Length == 0 || MsgForm.Length != 0)
                {
                    string MsgHeader = "ERROR DE VALIDACION";
                    int SpecialCharIndex = MsgForm.IndexOf("│");
                    if (SpecialCharIndex > 0)
                    {
                        MsgHeader = MsgForm.Substring(0, SpecialCharIndex);
                        MsgForm = MsgForm.Substring(SpecialCharIndex + 1, MsgForm.Length - SpecialCharIndex - 1);
                        Wpf256.CustomControls.TaskDialog.ShowPassword(this, MsgHeader, MsgForm);
                    }
                    else
                    {
                        Wpf256.CustomControls.TaskDialog.Show(MsgHeader, MsgForm, CustomControls.TaskDialogIcon.Error);
                    }
                }
                else
                {
                    if (MsgError.Length != 0)
                        Wpf256.CustomControls.TaskDialog.Show("DEBEN COMPLETARSE CORRECTAMENTE LOS SIGUIENTES DATOS", MsgEmpty, MsgError, CustomControls.TaskDialogIcon.Warning, CustomControls.TaskDialogIcon.Error);
                    else
                        Wpf256.CustomControls.TaskDialog.Show("DEBEN COMPLETARSE LOS SIGUIENTES DATOS", MsgEmpty);
                }
            }
            return string.IsNullOrEmpty(MsgEmpty + MsgError + MsgForm);
        }
        #endregion

        #region ItemSave
        public override bool ItemSave(int Index)
        {
            Boolean Flag = false;
            if (ValidSave())
            {
                try
                {
                    Edl256.enDocParams oPar = (Edl256.enDocParams)_oParameters;
                    if (Index > _oEntCollection.Count - 1)
                    {
                        _AddRetVal = _oBrl.AddData(_oEntContext, bcApplication._UserLog);
                        if (_AddRetVal != null)
                        {
                            AfterAddItem();
                        }
                        Type type = _oEntContext.GetType();
                        Edl256.cmBaseINPC obj = (Edl256.cmBaseINPC)Activator.CreateInstance(type);
                        Edl256.InpcHelper.CopyObject(_oEntContext, obj);
                        // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                        _oEntCollection.Add(obj);
                        if (oPar != null && _IsCnDocs && oPar.PrintAfterInsert)
                        {
                            ItemPrint(oPar.PrintPreview);
                            if (_IsPrintOtherDocs & !oPar.PrintPreview & _IsExistPrintOtherDocs)
                                ItemPrint(oPar.PrintPreview, "SI");
                        }
                        if (oPar != null && _IsCnDocs && oPar.EmailAfterInsert)
                        {
                            SendEmail(false);
                        }
                    }
                    else
                    {
                        int Result = _oBrl.UpdData(_oEntContext, bcApplication._UserLog);
                        // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                        Edl256.InpcHelper.CopyObject(_oEntContext, _oEntCollection[Index]);
                        AfterUpdItem();
                        if (oPar != null && _IsCnDocs && oPar.PrintAfterUpdate)
                        {
                            ItemPrint(oPar.PrintPreview);
                            if (_IsPrintOtherDocs & !oPar.PrintPreview & _IsExistPrintOtherDocs)
                                ItemPrint(oPar.PrintPreview, "SI");
                        }
                        if (oPar != null && _IsCnDocs && oPar.EmailAfterUpdate)
                        {
                            SendEmail(false);
                        }
                    }
                    Flag = true;
                }
                catch (Exception exCmd)
                {
                    CustomControls.TaskDialog.ShowException("SE PRODUJO UN ERROR EN EL PROCESO DE GRABACION", exCmd);
                }
            }
            return Flag;
        }
        #endregion

        #region ItemActive
        public override bool ItemActive(int Index)
        {
            Boolean Flag = false;
            try
            {
                int RetVal = 0;
                if (_IsCnDocs)
                {
                    RetVal = _oBrl.ActData(_oEntContext, "", bcApplication._UserLog);
                }
                else
                {
                    RetVal = _oBrl.ActData(_oEntContext, true, null, bcApplication._UserLog);
                }
                if (RetVal != -1)
                {
                    Edl256.InpcHelper.SetProperty(_oEntContext, "Active", true);
                    Edl256.InpcHelper.SetProperty(_oEntContext, "StdId", " ");
                    // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                    Edl256.InpcHelper.CopyObject(_oEntContext, _oEntCollection[Index]);
                    _ItemActive = true;
                    tbStateRefresh();
                    Flag = true;
                    ChildWindowRefresh();
                }
                Flag = true;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException("SE PRODUJO UN ERROR EN EL PROCESO DE ACTIVACION", exCmd);
            }
            return Flag;
        }
        #endregion

        #region ItemDeactive
        public override bool ItemDeactive(int Index, string StdID)
        {
            Boolean Flag = false;
            try
            {
                int RetVal = 0;
                if (_IsCnDocs)
                {
                    RetVal = _oBrl.ActData(_oEntContext, StdID, bcApplication._UserLog);
                }
                else
                {
                    RetVal = _oBrl.ActData(_oEntContext, false, null, bcApplication._UserLog);
                }
                if (RetVal != -1)
                {
                    Edl256.InpcHelper.SetProperty(_oEntContext, "Active", false);
                    Edl256.InpcHelper.SetProperty(_oEntContext, "StdId", "A");
                    // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                    Edl256.InpcHelper.CopyObject(_oEntContext, _oEntCollection[Index]);
                    _ItemActive = false;
                    tbStateRefresh();
                    Flag = true;
                    ChildWindowRefresh();
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException("SE PRODUJO UN ERROR EN EL PROCESO DE DESACTIVACION", exCmd);
            }
            return Flag;
        }
        #endregion

        #region tbActiveRefresh
        /// <summary>
        /// Actualiza el boton tbState de acuerdo a si el registro esta activo o no.
        /// Si el registro se activo, el boton se seteara para la futura accion de desactivar.
        /// Si el registro se desactivo, el boton se seteara para la futura accion de activa.
        /// Actualiza tooltip, imagen del icono y el parametro tag que determina la funcion.
        /// </summary>
        /// <param name="Active">estado actual del valor active del registro</param>
        private void tbStateRefresh()
        {
            string Tag = _IsCnDocs ? _ItemActive ? "Annul" : "UnAnnul" : _ItemActive ? "Deactivate" : "Activate";
            UserControl ucParentToolBar = ControlsHelper.FindParentUserControl(this);
            if (ucParentToolBar != null)
            {
                foreach (ccBtnToolBar tbBtn in ControlsHelper.FindVisualChildren<ccBtnToolBar>(ucParentToolBar))
                {
                    if (tbBtn.Name == "tbState")
                    {
                        tbBtn.Tag = Tag;
                        tbBtn.RemovePath();
                        tbBtn.RemovePath();
                        tbBtn.SetPath("icon" + Tag, tbBtn.PathStyle);
                        break;
                    }
                }
            }
        }
        #endregion

        #region ItemEnable
        public override bool ItemEnable(int Index)
        {
            Boolean Flag = false;
            try
            {
                if (_oBrl.ActData(_oEntContext, null, true, bcApplication._UserLog) != -1)
                {
                    Edl256.InpcHelper.SetProperty(_oEntContext, "Enabled", true);
                    // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                    Edl256.InpcHelper.CopyObject(_oEntContext, _oEntCollection[Index]);
                    _ItemEnable = true;
                    tbEnableRefresh();
                    Flag = true;
                    ChildWindowRefresh();
                }
                Flag = true;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException("SE PRODUJO UN ERROR EN EL PROCESO DE ACTIVACION", exCmd);
            }
            return Flag;
        }
        #endregion

        #region ItemDisable
        public override bool ItemDisable(int Index)
        {
            Boolean Flag = false;
            try
            {
                if (_oBrl.ActData(_oEntContext, false, false, bcApplication._UserLog) != -1)
                {
                    Edl256.InpcHelper.SetProperty(_oEntContext, "Active", false);
                    Edl256.InpcHelper.SetProperty(_oEntContext, "Enabled", false);
                    // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                    Edl256.InpcHelper.CopyObject(_oEntContext, _oEntCollection[Index]);
                    _ItemEnable = false;
                    _ItemActive = false;
                    tbStateRefresh();
                    tbEnableRefresh();
                    Flag = true;
                    ChildWindowRefresh();
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException("SE PRODUJO UN ERROR EN EL PROCESO DE DESACTIVACION", exCmd);
            }
            return Flag;
        }
        #endregion

        #region tbEnableRefresh
        /// <summary>
        /// Actualiza el boton tbEnable de acuerdo a si el registro esta habilitado o no.
        /// Si el registro esta habilitado, el boton se seteara para la futura accion de deshabilitar.
        /// Si el registro esta inhabilitado, el boton se seteara para la futura accion de habilitar.
        /// Actualiza tooltip, imagen del icono y el parametro tag que determina la funcion.
        /// </summary>
        /// <param name="Enabled">estado actual del valor active del registro</param>
        private void tbEnableRefresh()
        {
            string Tag = _ItemEnable ? "Disabled" : "Enabled";
            UserControl ucParentToolBar = ControlsHelper.FindParentUserControl(this);
            if (ucParentToolBar != null)
            {
                foreach (ccBtnToolBar tbBtn in ControlsHelper.FindVisualChildren<ccBtnToolBar>(ucParentToolBar))
                {
                    if (tbBtn.Name == "tbEnable")
                    {
                        tbBtn.Tag = Tag;
                        tbBtn.RemovePath();
                        tbBtn.RemovePath();
                        tbBtn.SetPath("icon" + Tag, tbBtn.PathStyle);
                        break;
                    }
                }
            }
        }
        #endregion

        #region ItemUnFinalize
        public override bool ItemUnFinalize(int Index)
        {
            Boolean Flag = false;
            try
            {
                int RetVal = _oBrl.ActData(_oEntContext, "", bcApplication._UserLog);
                if (RetVal != -1)
                {
                    Edl256.InpcHelper.SetProperty(_oEntContext, "Finalize", false);
                    Edl256.InpcHelper.SetProperty(_oEntContext, "StdId", " ");
                    // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                    Edl256.InpcHelper.CopyObject(_oEntContext, _oEntCollection[Index]);
                    _ItemFinalize = false;
                    tbFinalizeRefresh();
                    Flag = true;
                    ChildWindowRefresh();
                }
                Flag = true;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException("SE PRODUJO UN ERROR EN EL PROCESO DONDE SE REVERTIA LA FINALIZACION DEL COMPROBANTE", exCmd);
            }
            return Flag;
        }
        #endregion

        #region ItemFinalize
        public override bool ItemFinalize(int Index, string StdID)
        {
            Boolean Flag = false;
            try
            {
                int RetVal = _oBrl.ActData(_oEntContext, StdID, bcApplication._UserLog);
                if (RetVal != -1)
                {
                    Edl256.InpcHelper.SetProperty(_oEntContext, "Finalize", true);
                    Edl256.InpcHelper.SetProperty(_oEntContext, "StdId", "F");
                    // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                    Edl256.InpcHelper.CopyObject(_oEntContext, _oEntCollection[Index]);
                    _ItemFinalize = true;
                    tbFinalizeRefresh();
                    Flag = true;
                    ChildWindowRefresh();
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException("SE PRODUJO UN ERROR EN EL PROCESO DE FINALIZACION", exCmd);
            }
            return Flag;
        }
        #endregion

        #region ItemWithHold
        public override bool ItemWithHold(int Index, string StdID)
        {
            Boolean Flag = false;
            try
            {
                int RetVal = _oBrl.ActData(_oEntContext, StdID, bcApplication._UserLog);
                if (RetVal != -1)
                {
                    Edl256.InpcHelper.SetProperty(_oEntContext, "WithHold", true);
                    Edl256.InpcHelper.SetProperty(_oEntContext, "StdId", "R");
                    // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                    Edl256.InpcHelper.CopyObject(_oEntContext, _oEntCollection[Index]);
                    _ItemWithHold = true;
                    tbWithHoldRefresh();
                    Flag = true;
                    ChildWindowRefresh();
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException("SE PRODUJO UN ERROR EN EL PROCESO DE FINALIZACION", exCmd);
            }
            return Flag;
        }
        #endregion

        #region tbFinalizeRefresh
        /// <summary>
        /// Actualiza el boton tbFinalize de acuerdo a si el registro esta finalizado o no.
        /// Si el registro esta finalizado, el boton se seteara para la futura accion de desfinalizar.
        /// Si el registro no esta finalizado, el boton se seteara para la futura accion de finalizar.
        /// Actualiza tooltip, imagen del icono y el parametro tag que determina la funcion.
        /// </summary>
        /// <param name="Finalize">estado actual del valor active del registro</param>
        private void tbFinalizeRefresh()
        {
            string Tag = _ItemFinalize ? "UnFinalize" : "Finalize";
            UserControl ucParentToolBar = ControlsHelper.FindParentUserControl(this);
            if (ucParentToolBar != null)
            {
                foreach (ccBtnToolBar tbBtn in ControlsHelper.FindVisualChildren<ccBtnToolBar>(ucParentToolBar))
                {
                    if (tbBtn.Name == "tbFinalize")
                    {
                        tbBtn.Tag = Tag;
                        tbBtn.RemovePath();
                        tbBtn.RemovePath();
                        tbBtn.ToolTip = Tag == "UnFinalize" ? "Revertir Finalizacion [Ctrl+F]" : "Finalizar [Ctrl+F]";
                        tbBtn.SetPath("icon" + Tag, tbBtn.PathStyle);
                        break;
                    }
                }
            }
        }
        #endregion

        #region tbWithHoldRefresh
        /// <summary>
        /// Actualiza el boton tbFinalize de acuerdo a si el registro esta finalizado o no.
        /// Si el registro esta finalizado, el boton se seteara para la futura accion de desfinalizar.
        /// Si el registro no esta finalizado, el boton se seteara para la futura accion de finalizar.
        /// Actualiza tooltip, imagen del icono y el parametro tag que determina la funcion.
        /// </summary>
        /// <param name="WithHold">estado actual del valor active del registro</param>
        private void tbWithHoldRefresh()
        {
            string Tag = _ItemWithHold ? "UnWithHold" : "WithHold";
            UserControl ucParentToolBar = ControlsHelper.FindParentUserControl(this);
            if (ucParentToolBar != null)
            {
                foreach (ccBtnToolBar tbBtn in ControlsHelper.FindVisualChildren<ccBtnToolBar>(ucParentToolBar))
                {
                    if (tbBtn.Name == "tbWithHold")
                    {
                        tbBtn.Tag = Tag;
                        tbBtn.RemovePath();
                        tbBtn.RemovePath();
                        tbBtn.ToolTip = Tag == "UnWithHold" ? "Liberar Retencion [Ctrl+R]" : "Retener [Ctrl+R]";
                        tbBtn.SetPath("icon" + Tag, tbBtn.PathStyle);
                        break;
                    }
                }
            }
        }
        #endregion

        #region ItemDelete
        /// <summary>
        /// Este Metodo Borrara un Registro de la Tabla
        /// </summary>
        /// <param name="Index">Es el numero de item en la coleccion de registros</param>
        /// <returns></returns>
        public override bool ItemDelete(int Index)
        {
            Boolean Flag = false;
            try
            {
                if (_oBrl.DelData(_oEntContext, bcApplication._UserLog) != -1)
                {
                    _oEntCollection.RemoveAt(Index);
                    Edl256.InpcHelper.ResetProperties(_oEntContext);
                    _oEntCollection.Clear();
                    Flag = true;
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException("SE PRODUJO UN ERROR EN EL PROCESO DE ELIMINACION", exCmd);
            }
            return Flag;
        }
        #endregion

        #region ChildWindowRefresh
        /// <summary>
        /// Actualiza el valor de la propiedad cntItemActive en bcChilWindow
        /// Se utiliza para mostrar toda la ventana con color o whitesmoke
        /// de acuerdo a si el registro actual esta activo o no
        /// En StyleWindowChild se encuentra el estilo ChildWindowStyle
        /// con el trigger que actualiza el valor de background
        /// </summary>
        private void ChildWindowRefresh()
        {
            bcChildWindow ucChildWindow = ControlsHelper.FindParentChildWindow(this);
            if (ucChildWindow != null)
            {
                ucChildWindow.cntItemActive = cntEvalEnable ? _ItemActive : true;
                ucChildWindow.cntItemEnable = cntEvalEnable ? _ItemEnable : true;
                ucChildWindow.cntItemFinalize = cntEvalEnable ? _ItemFinalize : false;
                ucChildWindow.cntItemWithHold = cntEvalEnable ? _ItemWithHold : false;
            }
        }
        #endregion

        #endregion

        #region QueryFormRefresh
        /// <summary>
        /// Si se encuentra visible el formulario con registros obtenidos de una busqueda
        /// si se hace click en las flechas de la toolbar,las mismas deben ejecutar
        /// este metodo para tambien apuntar al mismo registro en la grilla
        /// </summary>
        /// <param name="Index"></param>
        public override void QueryFormRefresh(int Index)
        {
            if (_MdiFormVisible)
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
                                if (mdiChild is MdiQuery)
                                {
                                    if (mdiChild.ParentFormID == this.FormID)
                                    {
                                        foreach (CustomControls.bcDataGrid dtg in ControlsHelper.FindVisualChildren<CustomControls.bcDataGrid>(mdiChild))
                                        {
                                            dtg.SelectedIndex = Index;
                                            break;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

            }
        }
        #endregion

        #region FilesAttachments
        public void ClearFilesAttachments()
        {
            bcChildWindow ucChildWindow = ControlsHelper.FindParentChildWindow(this);
            if (ucChildWindow != null)
            {
                ucChildWindow._oFiles.Clear();
            }
        }
        public void UpdFilesAttachments(int ParentID)
        {
            bcChildWindow ucChildWindow = ControlsHelper.FindParentChildWindow(this);
            if (ucChildWindow != null)
            {
                ucChildWindow.UpdFilesAttachments(ParentID);
            }
        }
        public Edl256.FullObservableCollection<Edl256.dgFile> GetFilesAttachments(int ParentID)
        {
            Edl256.FullObservableCollection<Edl256.dgFile> oFiles = new Edl256.FullObservableCollection<Edl256.dgFile>();
            bcChildWindow ucChildWindow = ControlsHelper.FindParentChildWindow(this);
            if (ucChildWindow != null)
            {
                oFiles = ucChildWindow.GetFilesAttachments(ParentID);
            }
            return oFiles;
        }
        #endregion

        #region WinMdiOpen
        public bool WinMdiOpen = false;
        #endregion
    }
}

