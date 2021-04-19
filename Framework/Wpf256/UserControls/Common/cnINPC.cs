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

namespace Wpf256
{
    public class cnINPC : cnChildToolBar
    {
        #region SetCtrEnabled
        public override void SetCtrEnabled(Wpf256.Forms.Action FormAction, bool ctrlsEnabled)
        {
            try
            {
                _FormAction = FormAction;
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
                    ctrls++;
                    ctrEn++;
                    Wpf256.ControlsHelper.SetCtrEnabled(FormAction, ctrlsEnabled, ctrl, ctrEn);
                }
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
                string Condition = Brl256.brHelper.GetCondition(_oEntContext);
                if (String.IsNullOrWhiteSpace(Condition) & !String.IsNullOrEmpty(cntEmptyCondition))
                {
                    Condition = cntEmptyCondition;
                }
                if (!String.IsNullOrEmpty(cntBaseCondition))
                {
                    Condition += String.IsNullOrWhiteSpace(Condition) ? cntBaseCondition : " and " + cntBaseCondition;
                }
                if (String.IsNullOrWhiteSpace(Condition))
                    Wpf256.CustomControls.TaskDialog.Show("NO HA INGRESADO NINGUN PARAMETRO DE BUSQUEDA");
                else
                {
                    ItemCount = _oBrl.GetData(_oEntCollection, Condition, bcApplication._UserLog);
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
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException("SE PRODUJO UN ERROR AL REALIZAR LA BUSQUEDA", exCmd);
            }
            return ItemCount;
        }
        #endregion

        #region QueryShow
        private void QueryShow(int ItemCount)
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
                                        mdiChild.QueryFormVisible = true;
                                        break;
                                    }
                                }
                            }
                            _QueryFormVisible = true;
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
            if (_QueryFormVisible)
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
            foreach (Wpf256.CustomControls.ceDataGrid ctrl in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ceDataGrid>(this))
            {
                //if ((ctrl.cntIsRequired || ctrl.cntValidate) & ctrl.Visibility == Visibility.Visible)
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
                                if (row != null && Validation.GetHasError(row))
                                {
                                    ValidError = ctrl.UniqueErrorMsg;
                                    break;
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
                            MsgEGrid = MsgEGrid + BaseHelper.ToTitleCase(ValidError) + Environment.NewLine;
                        }
                    }
                }
            }
            if (MsgEGrid != "")
            {
                MsgEmpty = MsgEGrid + Environment.NewLine;
            }
            foreach (Wpf256.CustomControls.ccLblBase ctrl in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccLblBase>(this))
            {
                string nombre = ctrl.Name;
                if (ctrl is Wpf256.CustomControls.ccLblBase)
                {
                    if (ctrl.valValidationError.Length != 0)
                    {
                        MsgError = MsgError + ctrl.Key + " " + ctrl.valValidationError + Environment.NewLine;
                        MsgEmpty = MsgEmpty + ctrl.Key.Replace(":", ", ");
                    }
                    if (ctrl.cntIsRequired)
                    {
                        if (Edl256.InpcHelper.ValidEmptyProperty(_oEntContext, ctrl.Name.ToString()))
                        {
                            MsgEmpty = MsgEmpty + (String.IsNullOrEmpty(ctrl.Key) ? "" : ctrl.Key.Replace(":", ", "));
                        }
                    }
                }
            }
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
                        if (_IsCnDocs && oPar.PrintAfterInsert)
                        {
                            ItemPrint(oPar.PrintPreview);
                            if (_IsPrintOtherDocs & !oPar.PrintPreview & _IsExistPrintOtherDocs)
                                ItemPrint(oPar.PrintPreview, "SI");
                        }
                    }
                    else
                    {
                        int Result = _oBrl.UpdData(_oEntContext, bcApplication._UserLog);
                        // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                        Edl256.InpcHelper.CopyObject(_oEntContext, _oEntCollection[Index]);
                        AfterUpdItem();
                        if (_IsCnDocs && oPar.PrintAfterUpdate)
                        {
                            ItemPrint(oPar.PrintPreview);
                            if (_IsPrintOtherDocs & !oPar.PrintPreview & _IsExistPrintOtherDocs)
                                ItemPrint(oPar.PrintPreview, "SI");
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
            if (_QueryFormVisible)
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
        #endregion
    }
    public class cnCRUD : cnINPC
    {
        #region AfterAddItem
        public override void AfterAddItem()
        {
            Edl256.cmCRUD obj = (Edl256.cmCRUD)_oEntContext;
            PropertyInfo PrimaryKeyProperty = null;
            PrimaryKeyProperty = Edl256.InpcHelper.GetCustomAttributePropertyInfo(obj, "PrimaryKey");
            if (PrimaryKeyProperty != null)
            {
                if (PrimaryKeyProperty.PropertyType.Name.ToString() == "Int32")
                {
                    int PrimaryKey = Convert.ToInt32(_AddRetVal);
                    Edl256.InpcHelper.SetProperty(obj, PrimaryKeyProperty.Name.ToString(), PrimaryKey);
                    UpdFilesAttachments(PrimaryKey);
                }
            }
        }
        #endregion

        #region AfterUpdItem
        public override void AfterUpdItem()
        {
            Edl256.cmCRUD obj = (Edl256.cmCRUD)_oEntContext;
            PropertyInfo PrimaryKeyProperty = null;
            PrimaryKeyProperty = Edl256.InpcHelper.GetCustomAttributePropertyInfo(obj, "PrimaryKey");
            if (PrimaryKeyProperty != null)
            {
                if (PrimaryKeyProperty.PropertyType.Name.ToString() == "Int32")
                {
                    int PrimaryKey = Edl256.InpcHelper.GetValuePropertyInt(obj, PrimaryKeyProperty.Name.ToString());
                    UpdFilesAttachments(PrimaryKey);
                }
            }
        }
        #endregion
    }
    public class cnDocs : cnINPC
    {
        #region AfterAddItem
        public override void AfterAddItem()
        {
            Edl256.cmDocs obj = (Edl256.cmDocs)_oEntContext;
            if (_AddRetVal.GetType() == typeof(int))
            {
                obj.DocID = Convert.ToInt32(_AddRetVal);
            }
            else
            {
                if (_AddRetVal.Length >= 12)
                    obj.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
                if (_AddRetVal.Length >= 20)
                    obj.DocNum = Convert.ToInt32(_AddRetVal.Substring(12, 8));
            }
            UpdFilesAttachments(obj.DocID);
        }
        #endregion

        #region AfterUpdItem
        public override void AfterUpdItem()
        {
            Edl256.cmDocs obj = (Edl256.cmDocs)_oEntContext;
            UpdFilesAttachments(obj.DocID);
        }
        #endregion

        #region SetPrinter
        public override void SetPrinter()
        {
            _IsSetPrinter = true;
            Edl256.enDocParams par = (Edl256.enDocParams)_oParameters;
            Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
            if (chw != null & par != null)
            {
                foreach (Wpf256.ucTBDocs tb in Wpf256.ControlsHelper.FindVisualChildren<Wpf256.ucTBDocs>(chw))
                {
                    foreach (Wpf256.CustomControls.ccCboPrinterTrays ctrl in Wpf256.ControlsHelper.FindVisualChildren<Wpf256.CustomControls.ccCboPrinterTrays>(tb))
                    {
                        ctrl.cboParameter = par.PrintFormName;
                        ctrl.UpdList(par.PrintFormName, par.PDFPrinter ? "YES" : "NO");
                    }
                    foreach (Wpf256.CustomControls.ccCboPrinterCops ctrl in Wpf256.ControlsHelper.FindVisualChildren<Wpf256.CustomControls.ccCboPrinterCops>(tb))
                    {
                        ctrl.cboParameter = par.MaxCopies.ToString();
                        ctrl.UpdList(ctrl.cboParameter,
                            par.DefCopies.ToString(),
                            par.DifCopies.ToString(),
                            par.PosCopies.ToString());
                    }
                }
            }
        }
        #endregion

        #region SetEmail
        public override void SetEmail()
        {
            UserControl ucParentToolBar = ControlsHelper.FindParentUserControl(this);
            if (ucParentToolBar != null)
            {
                foreach (ccBtnToolBar tbBtn in ControlsHelper.FindVisualChildren<ccBtnToolBar>(ucParentToolBar))
                {
                    if (tbBtn.Name == "tbContact" || tbBtn.Name == "tbEmail")
                    {
                        Edl256.enDocParams par = (Edl256.enDocParams)_oParameters;
                        tbBtn.Visibility = par.SendEMail ? Visibility.Visible : Visibility.Collapsed;
                    }
                }
            }
        }
        #endregion

        #region ItemPrint
        public virtual void SetReport(cnDocs FormRep) { }
        public virtual void SetReportOther(cnDocs FormRep) { }
        public CrystalDecisions.CrystalReports.Engine.ReportClass oCR;
        public DataTable oDT;
        private int DocNum;
        public bool _ReportVisible = false;
        public Edl256.cmReps objRep = new Edl256.cmReps();
        public override void ItemPrint(bool Preview, string OtherDocs = null)
        {
            Edl256.cmDocs obj = (Edl256.cmDocs)_oEntContext;
            if (!Preview & string.IsNullOrEmpty(obj.PrnDocCopie))
            {
                // no se genera reporte si no es vista previa
                // y el numero de copias es igual a cero
            }
            else
            {
                try
                {
                    if (String.IsNullOrEmpty(OtherDocs))
                        SetReport(this);
                    else
                        SetReportOther(this);
                    if (oDT != null)
                    {
                        if (oDT.Rows.Count == 0)
                        {
                            CustomControls.TaskDialog.ShowWarning("NO EXISTEN DATOS PARA ESTE REPORTE");
                        }
                        else
                        {
                            if (oCR == null)
                            {
                                throw new Exception("NO SE PUDO GENERAR EL REPORTE");
                            }
                            if (Preview)
                            {
                                bcMainWindow Win = Window.GetWindow(this) as bcMainWindow;
                                //oCR.PrintOptions.NoPrinter = false;
                                //oCR.PrintOptions.PrinterName = obj.PrnTrayName;
                                #region Genera y Abre la Ventana Visor del Reporte
                                if (!_ReportVisible)
                                {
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
                                                        if (mdiChild.FormID == this.FormID)
                                                        {
                                                            mdiChild.QueryFormVisible = true;
                                                            break;
                                                        }
                                                    }
                                                }
                                                int ReportZoomFactor = 100;
                                                double ReportWinWidth = 0;
                                                double ReportWinHeight = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].RepViewHeight;
                                                if (objRep.VerticalOrientation == true)
                                                {
                                                    ReportWinWidth = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].RepViewVWidth;
                                                    ReportZoomFactor = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].RepViewVZoomFactor;
                                                }
                                                else
                                                {
                                                    ReportWinWidth = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].RepViewHWidth;
                                                    ReportZoomFactor = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].RepViewHZoomFactor;
                                                }
                                                _ReportVisible = true;
                                                ucReportForm oReportWin = new ucReportForm();
                                                oReportWin.Report = false;
                                                oReportWin.WinWidth = ReportWinWidth;
                                                oReportWin.WinHeight = ReportWinHeight;
                                                oReportWin.ZoomFactor = ReportZoomFactor;
                                                oReportWin.ParentFormID = this.FormID;
                                                Con.Children.Add(new Wpf256.MdiReport
                                                {
                                                    Orientation = objRep.VerticalOrientation == true ? "VERTICAL" : "HORIZONTAL",
                                                    ParentFormID = this.FormID,
                                                    FormID = "Report" + this.FormID,
                                                    Title = "Reporte",
                                                    Content = oReportWin,
                                                    Width = oReportWin.Width,
                                                    Height = oReportWin.Height,
                                                    Resizable = false,
                                                    MaximizeBox = false,
                                                });
                                            }
                                        }
                                    }
                                }
                                #endregion
                                #region Carga el Reporte en la Ventana Visor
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
                                                if (mdiChild is MdiReport)
                                                {
                                                    foreach (ucReportForm rep in ControlsHelper.FindVisualChildren<ucReportForm>(mdiChild))
                                                    {
                                                        PreviewReport(rep);
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                                #endregion
                            }
                            else
                            {
                                #region Impresion Directa
                                if (String.IsNullOrEmpty(obj.PrnTrayName))
                                {
                                    CustomControls.TaskDialog.ShowWarning("DEBE SELECCIONAR LA IMPRESORA");
                                }
                                else
                                {
                                    oCR.PrintOptions.NoPrinter = false;
                                    oCR.PrintOptions.PrinterName = obj.PrnTrayName;
                                    oCR.PrintToPrinter(objRep.PrnCopies, false,
                                        objRep.PrnParcial ? objRep.PrnPageIni : 0,
                                        objRep.PrnParcial ? objRep.PrnPageEnd : 0);
                                }
                                #endregion
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    CustomControls.TaskDialog.ShowException(ex);
                }
            }
        }
        #endregion

        #region PreviewReport
        public void PreviewReport(ucReportForm rep)
        {
            try
            {
                if (oCR == null)
                {
                    throw new Exception("NO SE PUDO GENERAR EL REPORTE");
                }
                /// <summary>
                /// para el primer reporte hay que esperar que este disponible ucReportForm
                /// por eso se ejecuta desde su evento load, para los reportes siguientes
                /// siempre que no se haya cerrado la ventana, los mismos se cargan desde
                /// el boton procesar
                /// 
                /// si ya existe una pestaña para este comprobante la reutiliza sin agregar otra
                /// </summary>
                string TabHeader = Wpf256.BaseHelper.StrZero(DocNum, 8);
                int tbExist = 0;
                foreach (TabControl tc in ControlsHelper.FindLogicalChildren<TabControl>(rep))
                {
                    int i = 0;
                    foreach (TabItem ti in ControlsHelper.FindLogicalChildren<TabItem>(tc))
                    {
                        if (ti.Header.ToString() == TabHeader)
                        {
                            tbExist = i + 1;
                            break;
                        }
                    }
                }
                if (tbExist == 0)
                {
                    rep.TabReport();
                }
                try
                {
                    foreach (TabControl tc in ControlsHelper.FindLogicalChildren<TabControl>(rep))
                    {
                        int i = 0;
                        foreach (TabItem ti in ControlsHelper.FindLogicalChildren<TabItem>(tc))
                        {
                            i++;
                            if (i == tbExist || i == tc.Items.Count)
                            {
                                foreach (SAPBusinessObjects.WPF.Viewer.CrystalReportsViewer rv in ControlsHelper.FindLogicalChildren<SAPBusinessObjects.WPF.Viewer.CrystalReportsViewer>(ti))
                                {
                                    rv.ViewerCore.PreviewMouseDoubleClick += ViewerCore_PreviewMouseDoubleClick;
                                    rv.ViewerCore.MouseDoubleClick += ViewerCore_MouseDoubleClick;
                                    rv.ViewerCore.MouseLeftButtonDown += ViewerCore_MouseLeftButtonDown;
                                    ti.Header = TabHeader;
                                    rv.ViewerCore.Focus();
                                    rv.ViewerCore.EnableDrillDown = false;
                                    rv.ViewerCore.ReportSource = oCR;
                                    rv.ViewerCore.Focusable = true;
                                    rv.ViewerCore.Focus();
                                }
                            }
                        }
                    }
                }
                catch { }
            }
            catch (Exception exCmd)
            {
                CustomControls.TaskDialog.ShowException("REPORTE DE COMPROBANTE", exCmd);
            }
        }

        private void ViewerCore_PreviewMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            e.Handled = false;
        }

        private void ViewerCore_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            e.Handled = false;
        }

        private void ViewerCore_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            e.Handled = false;
        }
        #endregion

        #region BuildReport
        public void BuildReport(ReportClass rc, int DocNum, DataSet dsSource,
            string dsSort, string Copies, bool GroupCopy)
        {
            try
            {
                if (string.IsNullOrEmpty(Copies))
                {
                    Copies = "ORIGINAL";
                }
                int MaxCopies = 7;
                Copies = Edl256.Helper.GetDocCopiesString(Copies);
                oDT = dsSource.Tables[0];
                this.DocNum = DocNum;
                if (oDT.Rows.Count != 0)
                {
                    DataSet dsDat = new DataSet();
                    for (int i = 1; i <= MaxCopies; i++)
                    {
                        if (Copies.Contains(i.ToString()))
                        {
                            for (int j = 0; j < oDT.Rows.Count; j++)
                            {
                                oDT.Rows[j]["ComprobanteCopia"] = i;
                            }
                            DataSet dsCop = new DataSet();
                            dsCop.Tables.Add(oDT.Copy());
                            dsDat.Merge(dsCop);
                        }
                    }
                    dsSort = GroupCopy ? "ComprobanteCopia ASC," + dsSort : dsSort + ",ComprobanteCopia ASC";
                    dsDat.Tables[0].DefaultView.Sort = dsSort;
                    DataSet dsRep = new DataSet();
                    dsRep.Tables.Add(dsDat.Tables[0].DefaultView.ToTable());
                    for (int i = 1; i < dsSource.Tables.Count; i++)
                    {
                        dsRep.Tables.Add(dsSource.Tables[i].Copy());
                    }
                    oCR = rc;
                    oCR.SetDataSource(dsRep);
                }
            }
            catch (Exception exCmd)
            {
                CustomControls.TaskDialog.ShowException("REPORTE DE " + "COMPROBANTE", exCmd);
            }
        }
        #endregion

        #region ValidDelete
        public override string ValidDelete()
        {
            string RetVal = "";
            Edl256.cmDocs obj = (Edl256.cmDocs)_oEntContext;
            if (obj.Closed != null && (bool)obj.Closed) return "Pertenece a un Periodo Anterior que ha sido Cerrado";
            if (obj.StdID == "X" || obj.StdID == "F")
                return "El Comprobante no se encuentra Pendiente";
            RetVal = obj.ValidLocked();
            return RetVal;
        }
        #endregion

        #region ValidFinalize
        public override string ValidFinalize()
        {
            string RetVal = "";
            Edl256.cmDocs obj = (Edl256.cmDocs)_oEntContext;
            if (obj.StdID == "X" || obj.StdID == "A" || obj.StdID == "F")
                return "El Comprobante no se encuentra Pendiente";
            return RetVal;
        }
        #endregion

        #region ValidEdit
        public override string ValidEdit()
        {
            string RetVal = "";
            Edl256.cmDocs obj = (Edl256.cmDocs)_oEntContext;
            if (obj.Closed != null && (bool)obj.Closed) return "Pertenece a un Periodo Anterior que ha sido Cerrado";
            switch (obj.StdID)
            {
                case "A":
                    RetVal = "El Comprobante se encuentra Anulado";
                    break;
                case "X":
                    RetVal = "El Comprobante no se encuentra Pendiente";
                    break;
            }
            return RetVal;
        }
        #endregion
    }
}

