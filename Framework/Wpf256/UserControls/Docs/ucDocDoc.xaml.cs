using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
    public partial class ucDocDoc : cnPopup
    {
        public ucDocDoc()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region SetCtrEnabled
        private void SetCtrEnabled(Wpf256.Forms.Action FormAction, bool ctrlsEnabled)
        {
            int ctrls = 0;
            int ctrEn = 0;
            string nombre = this.Name;
            foreach (Wpf256.CustomControls.ccLblBase ctrl in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccLblBase>(this))
            {
                ctrls++;
                ctrl.SetLblForeground(ctrl.lblForeground);
                string tooltip = null;
                string ctrlname = ctrl.Name.ToLower();
                bool ctrlEnabled = ctrlsEnabled;
                bool ChgEnabled = false;
                if (ctrlsEnabled)
                {
                    tooltip = "";
                    if ((FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update))
                    {
                        ctrlEnabled = !ctrl.cntIsReadOnly;
                        if (ctrl.cntIsRequired)
                        {
                            ctrl.SetLblForeground(Brushes.Red);
                            tooltip = "Este Campo es Obligatorio";
                        }
                    }
                    if (!String.IsNullOrEmpty(ctrl.cntTipNote))
                    {
                        if (tooltip.Length > 0)
                            tooltip = tooltip + Environment.NewLine;
                        tooltip = tooltip + ctrl.cntTipNote;
                    }
                    if (ctrl is Wpf256.CustomControls.ccLblTextBox || ctrl is Wpf256.CustomControls.ccLblMaskedTextBox || ctrl is Wpf256.CustomControls.ccLblMaskTextBox)
                    {
                        int txtMaxLength = ((Wpf256.CustomControls.ccLblBase)ctrl).txtMaxLength;
                        if (txtMaxLength > 0)
                        {
                            string datatype = ((Wpf256.CustomControls.ccLblBase)ctrl).txtDataType.ToString();
                            if (datatype.ToLower() == "character") datatype = "Carácteres";
                            else datatype = "Dígitos";
                            if (tooltip.Length > 0)
                                tooltip = tooltip + Environment.NewLine;
                            tooltip = tooltip + "Longitud Maxima: " + txtMaxLength.ToString() + " " + datatype;
                        }
                        switch (((Wpf256.CustomControls.ccLblBase)ctrl).txtCharacterCasing)
                        {
                            case CharacterCasing.Lower:
                                if (tooltip.Length > 0)
                                    tooltip = tooltip + Environment.NewLine;
                                tooltip = tooltip + "El texto ingresado sera formateado a Minusculas";
                                break;
                            case CharacterCasing.Upper:
                                if (tooltip.Length > 0)
                                    tooltip = tooltip + Environment.NewLine;
                                tooltip = tooltip + "El texto ingresado sera formateado a Mayusculas";
                                break;
                        }
                        ctrl.ChgEnabled = false;
                        ctrl.IsEnabled = ctrlEnabled;
                        //if (ctrl.CtrEnabled & !ctrl.ChgEnabled)
                        //{
                        //DisNum en SOrders no tomaba el cambio en IsEnabled y no cambiaba txtStringFormat
                        Wpf256.CustomControls.ccLblTextBox var = (Wpf256.CustomControls.ccLblTextBox)ctrl;
                        if (var != null)
                        {
                            var.IsEnabledChg();
                        }
                        //}
                        ChgEnabled = true;
                    }
                    if (tooltip.Length == 0)
                        tooltip = null;
                }
                if (ctrl is Wpf256.CustomControls.ccLblComboBox)
                {
                    foreach (Wpf256.CustomControls.bcComboBox cbo in ControlsHelper.FindVisualChildren<Wpf256.CustomControls.bcComboBox>(ctrl))
                    {
                        cbo.TargetUpdateFlag = false;
                    }
                }
                if (!ChgEnabled)
                    ctrl.IsEnabled = ctrlEnabled;
                ctrl.ToolTip = string.IsNullOrEmpty(tooltip) ? null : tooltip;
                if (ctrlEnabled)
                    ctrEn++;
                if (ctrlEnabled == true & ctrEn == 1)
                    ctrl.Focus();
            }
        }
        #endregion

        #region Buttons
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            bool Enabled = false;
            Wpf256.ucPopup ucp = Wpf256.ControlsHelper.FindParentucPopup(this);
            if (ucp != null)
            {
                Wpf256.cnChildForm cnChild = Wpf256.ControlsHelper.FindParentcnChildForm(ucp.ucParent);
                if (cnChild != null)
                {
                    if (cnChild.FormAction == Wpf256.Forms.Action.Insert || cnChild.FormAction == Wpf256.Forms.Action.Update)
                    {
                        Enabled = true;
                    }
                }
            }
            btnEdit.IsEnabled = Enabled;
            btnCancel.IsEnabled = false;
            btnSave.IsEnabled = false;
            SetCtrEnabled(Wpf256.Forms.Action.Init, false);
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            string RetVal = "";
            foreach (ucDocTem uc in ControlsHelper.FindLogicalChildren<ucDocTem>(this))
            {
                RetVal = uc.ValidEdit();
                if (!string.IsNullOrEmpty(RetVal))
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(RetVal);
                }
                else
                {
                    btnEdit.IsEnabled = false;
                    btnCancel.IsEnabled = true;
                    btnSave.IsEnabled = true;
                    SetCtrEnabled(Wpf256.Forms.Action.Update, true);
                }
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            btnEdit.IsEnabled = true;
            btnCancel.IsEnabled = false;
            btnSave.IsEnabled = false;
            SetCtrEnabled(Wpf256.Forms.Action.Init, false);
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            foreach (ucDocTem uc in ControlsHelper.FindLogicalChildren<ucDocTem>(this))
            {
                if (uc.ValidSave())
                {
                    uc.Save();
                    btnEdit.IsEnabled = true;
                    btnCancel.IsEnabled = false;
                    btnSave.IsEnabled = false;
                    SetCtrEnabled(Wpf256.Forms.Action.Init, false);
                }
            }
        }
        #endregion
    }
}
