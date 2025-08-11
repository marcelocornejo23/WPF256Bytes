using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Wpf256
{
    public class ucPopup : UserControl
    {
        #region Properties
        public static DependencyProperty IsEntityProperty =
            DependencyProperty.Register("IsEntity", typeof(bool), typeof(ucPopup), new UIPropertyMetadata(false));
        public bool IsEntity
        {
            get { return (bool)base.GetValue(IsEntityProperty); }
            set { SetValue(IsEntityProperty, value); }
        }
        public static DependencyProperty BarTitleProperty =
            DependencyProperty.Register("BarTitle", typeof(string), typeof(ucPopup), new UIPropertyMetadata(""));
        public string BarTitle
        {
            get { return (string)base.GetValue(BarTitleProperty); }
            set { SetValue(BarTitleProperty, value); }
        }
        public static DependencyProperty BarTitleForegroundProperty =
                DependencyProperty.Register("BarTitleForeground", typeof(Brush), typeof(ucPopup),
                new UIPropertyMetadata(Brushes.Black));
        public Brush BarTitleForeground
        {
            get { return (Brush)GetValue(BarTitleForegroundProperty); }
            set { SetValue(BarTitleForegroundProperty, value); }
        }
        public static DependencyProperty BarTitleBackgroundProperty =
                DependencyProperty.Register("BarTitleBackground", typeof(Brush), typeof(ucPopup),
                new UIPropertyMetadata(Brushes.WhiteSmoke));
        public Brush BarTitleBackground
        {
            get { return (Brush)GetValue(BarTitleBackgroundProperty); }
            set { SetValue(BarTitleBackgroundProperty, value); }
        }
        public static DependencyProperty CntMainProperty =
            DependencyProperty.Register("CntMain", typeof(string), typeof(ucPopup), new UIPropertyMetadata(""));
        public string CntMain
        {
            get { return (string)base.GetValue(CntMainProperty); }
            set { SetValue(CntMainProperty, value); }
        }
        public static DependencyProperty CntChildProperty =
            DependencyProperty.Register("CntChild", typeof(string), typeof(ucPopup), new UIPropertyMetadata(""));
        public string CntChild
        {
            get { return (string)base.GetValue(CntChildProperty); }
            set { SetValue(CntChildProperty, value); }
        }
        public static DependencyProperty ChildTopProperty =
            DependencyProperty.Register("ChildTop", typeof(bool), typeof(ucPopup), new UIPropertyMetadata(false));
        public bool ChildTop
        {
            get { return (bool)base.GetValue(ChildTopProperty); }
            set { SetValue(ChildTopProperty, value); }
        }
        public static DependencyProperty CntMain2Property =
            DependencyProperty.Register("CntMain2", typeof(string), typeof(ucPopup), new UIPropertyMetadata(""));
        public string CntMain2
        {
            get { return (string)base.GetValue(CntMain2Property); }
            set { SetValue(CntMain2Property, value); }
        }
        public static DependencyProperty Param1Property =
            DependencyProperty.Register("Param1", typeof(string), typeof(ucPopup), new UIPropertyMetadata(""));
        public string Param1
        {
            get { return (string)base.GetValue(Param1Property); }
            set { SetValue(Param1Property, value); }
        }
        public static DependencyProperty Param2Property =
            DependencyProperty.Register("Param2", typeof(string), typeof(ucPopup), new UIPropertyMetadata(""));
        public string Param2
        {
            get { return (string)base.GetValue(Param2Property); }
            set { SetValue(Param2Property, value); }
        }
        public static DependencyProperty BtnRightAlignmentProperty =
            DependencyProperty.Register("BtnRightAlignment", typeof(bool), typeof(ucPopup), new UIPropertyMetadata(true));
        public bool BtnRightAlignment
        {
            get { return (bool)base.GetValue(BtnRightAlignmentProperty); }
            set { SetValue(BtnRightAlignmentProperty, value); }
        }
        #endregion

        public StackPanel popupStackPanel = null;
        public Edl256.cmBaseINPC _oEntContext;
        public UserControl ucParent;
        public virtual void Expand() { }
        public virtual void Close() { }

        #region SetCtrEnabled
        public void SetCtrEnabled(Wpf256.Forms.Action FormAction, bool ctrlsEnabled)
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
                foreach (Wpf256.CustomControls.bcDataGrid grd in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.bcDataGrid>(this))
                {
                    string grdName = grd.Name;
                    grd.IsReadOnly = !ctrlsEnabled;
                    grd.FormAction = FormAction;
                    grd.IsReadOnlyChanged();
                    grd.SetValidationRules();
                }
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
    }
}
