using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Wpf256
{
    public partial class ucPopTot : ucPopup
    {
        public ucPopTot()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            btn.Content = popupStackPanel == null ? "═╬═" : "═══";
            if ((popupStackPanel == null & CntMain != "") || (popupStackPanel != null & CntMain != "" & (CntChild == "" || (CntChild != "" & ChildTop))))
            {
                Type cnt = Type.GetType(CntMain);
                if (stm.Children.Count == 0 & cnt != null)
                {
                    UserControl uc = (UserControl)Activator.CreateInstance(cnt);
                    if (uc != null)
                    {
                        stm.Children.Add(uc);
                        SetCtrEnabled(Forms.Action.Init, false);
                    }
                }
            }
            if (popupStackPanel != null)
            {
                if (CntChild != "")
                {
                    Type cnt = Type.GetType(CntChild);
                    if (stc.Children.Count == 0 & cnt != null)
                    {
                        UserControl uc = (UserControl)Activator.CreateInstance(cnt);
                        if (uc != null)
                        {
                            if (ChildTop)
                                stt.Children.Add(uc);
                            else
                                stc.Children.Add(uc);
                        }
                    }
                }
            }
        }
        #endregion

        #region btn_Click
        private void btn_Click(object sender, RoutedEventArgs e)
        {
            if (popupStackPanel == null)
            {
                StackPanel stk = ControlsHelper.FindParentStackPanel(this);
                if (stk != null)
                {
                    foreach (CustomControls.bcPopupExpander pop in ControlsHelper.FindVisualChildren<CustomControls.bcPopupExpander>(stk))
                    {
                        foreach (StackPanel dkp in ControlsHelper.FindLogicalChildren<StackPanel>(pop))
                        {
                            string Schange = "";
                            #region GetSchange
                            cnChildForm cnChild = ControlsHelper.FindParentcnChildForm(this);
                            if (cnChild != null)
                            {
                                bcChildWindow ucChild = ControlsHelper.FindParentChildWindow(cnChild);
                                if (ucChild != null)
                                {
                                    UserControl MdiContainer = ControlsHelper.FindParentUserControl(ucChild);
                                    if (MdiContainer != null)
                                    {
                                        foreach (CustomControls.ccSliderForm Sli in ControlsHelper.FindVisualChildren<CustomControls.ccSliderForm>(MdiContainer))
                                        {
                                            if (Sli.FormID == cnChild.FormID)
                                            {
                                                Schange = Sli.Schange.ToString();
                                                break;
                                            }
                                        }
                                    }
                                }
                            }
                            #endregion
                            dkp.Children.Clear();
                            ucPopTot uc = new ucPopTot();
                            uc.Tag = Schange;
                            uc.CntMain = CntMain;
                            uc.CntChild = CntChild;
                            uc.ChildTop = ChildTop;
                            uc.popupStackPanel = stk;
                            if (pop._oEntContext != null)
                            {
                                uc.DataContext = pop._oEntContext;
                                uc._oEntContext = pop._oEntContext;
                            }
                            dkp.Children.Add(uc);
                            break;
                        }
                        pop.IsOpen = true;
                        break;
                    }
                }
            }
            else
            {
                foreach (CustomControls.bcPopupExpander pop in ControlsHelper.FindVisualChildren<CustomControls.bcPopupExpander>(popupStackPanel))
                {
                    // debe elimianr el usercontrol insertado sino el control resize lo toma como referencia 
                    foreach (StackPanel dkp in ControlsHelper.FindLogicalChildren<StackPanel>(pop))
                    {
                        dkp.Children.Clear();
                    }
                    // y falla cuando disminuye el tamaño de la ventana princial
                    pop.IsOpen = false;
                    break;
                }
            }
        }
        #endregion
    }
}