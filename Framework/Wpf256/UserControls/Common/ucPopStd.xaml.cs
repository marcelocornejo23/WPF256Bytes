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
    public partial class ucPopStd : ucPopup
    {
       public ucPopStd()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            btn.Content = popupStackPanel == null ? "═╬═" : "═══";
            if (CntMain != "")
            {
                Type cnt = Type.GetType(CntMain);
                if (stm.Children.Count == 0 & cnt != null & cnt!=null)
                {
                    UserControl uc = (UserControl)Activator.CreateInstance(cnt);
                    if (uc != null) stm.Children.Add(uc);
                }
                Type cn2 = Type.GetType(CntMain2);
                if (stt.Children.Count == 0 & cnt != null & cn2!=null)
                {
                    UserControl uc = (UserControl)Activator.CreateInstance(cn2);
                    if (uc != null) stt.Children.Add(uc);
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
                        if (uc != null) stc.Children.Add(uc);
                    }
                }
            }
            SetCtrEnabled(Forms.Action.Init, false);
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
                        // tuve que agregar esto sino cuando expandia se posicionaba a la izquierda de la pantalla
                        // en lugar de estar sobre el mismo control, tambien se solucionaba si PlacementMode.RelativePoint en lugar de Relative
                        // pero solo me arreglaba los controles que estaban a la izquierda del formulario, no lo de estados o efectivo

                        //falla en mi pc
                        if (pop.Placement != PlacementMode.Top & Environment.UserDomainName.ToUpper() != "WS02")
                            pop.HorizontalOffset = this.ActualWidth;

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
                            ucPopStd uc = new ucPopStd();
                            uc.Tag = Schange;
                            uc.BarTitle = BarTitle;
                            uc.CntMain = CntMain;
                            uc.CntMain2 = CntMain2;
                            uc.CntChild = CntChild;
                            uc.IsEntity = IsEntity;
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
