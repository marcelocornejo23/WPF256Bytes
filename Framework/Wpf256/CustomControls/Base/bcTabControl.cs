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

namespace Wpf256.CustomControls
{
    public class bcTabItem : TabItem
    {
        public static DependencyProperty cntReadOnlyProperty =
            DependencyProperty.Register("cntReadOnly", typeof(bool), typeof(bcTabItem), new UIPropertyMetadata(false));
        public bool cntReadOnly
        {
            get { return (bool)base.GetValue(cntReadOnlyProperty); }
            set { SetValue(cntReadOnlyProperty, value); }
        }
        public bcTabItem()
        {
            GotFocus += OnGotFocus;
        }

        #region OnGotFocus
        private void OnGotFocus(object sender, RoutedEventArgs e)
        {
            foreach (CustomControls.ccLblTextBlock lbl in ControlsHelper.FindVisualChildren<CustomControls.ccLblTextBlock>(this))
            {
                lbl.lblForeground = Brushes.White;
            }
            cnChildToolBar cnCrud = ControlsHelper.FindParentcnChildToolBar(this);
            if (cnCrud != null)
            {
                cnCrud.TabName = this.Name;
                cnCrud.TabFocus();

                #region SetLblForeground necesita que el control este visible para funcionar por eso hay que recorrer los controles en cada TabControl
                foreach (Wpf256.CustomControls.ccLblBase ctrl in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccLblBase>(cnCrud))
                {
                    ctrl.SetLblForeground(ctrl.lblForeground);
                    string tooltip = null;
                    string ctrlname = ctrl.Name.ToLower();
                    if (ctrl.IsEnabled)
                    {
                        tooltip = "";
                        if ((cnCrud._FormAction == Wpf256.Forms.Action.Insert || cnCrud._FormAction == Wpf256.Forms.Action.Update))
                        {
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
                    }
                    ctrl.ToolTip = tooltip;
                }
                #endregion

                bcChildWindow ucCrud = ControlsHelper.FindParentChildWindow(cnCrud);
                if (ucCrud != null)
                {
                    UserControl MdiContainer = ControlsHelper.FindParentUserControl(ucCrud);
                    if (MdiContainer != null)
                    {
                        foreach (ccSliderForm Sli in ControlsHelper.FindVisualChildren<ccSliderForm>(MdiContainer))
                        {
                            if (Sli.FormID == cnCrud.FormID)
                            {
                                string GrdReSize = "grdChildForm" + this.Name.Replace("Tab", "");
                                Sli.ValueChanged(GrdReSize);
                                break;
                            }
                        }
                    }
                }
            }
        }
        #endregion
    }
}
