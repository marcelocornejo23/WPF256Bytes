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
    public partial class ucPopEnt : ucPopup
    {
        public ucPopEnt()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            bool InitEnabled = false;
            Wpf256.CustomControls.ccPopupExpander pop = Wpf256.ControlsHelper.FindParentccPopupExpander(this);
            if (pop != null)
            {
                InitEnabled = pop.InitEnabled;
            }
            grd.Background = BarTitleBackground;
            txt.Text = BarTitle;
            txt.Background = BarTitleBackground;
            txt.Foreground = BarTitleForeground;
            btn.Content = popupStackPanel == null ? "═╬═" : "═══";
            if ((popupStackPanel == null & CntMain != "") || (popupStackPanel != null & CntMain != "" & (CntChild == "" || (CntChild != "" & ChildTop))))
            {
                Type cnt = Type.GetType(CntMain);
                if (stm.Children.Count == 0 & cnt != null)
                {
                    UserControl uc = (UserControl)Activator.CreateInstance(cnt);
                    if (uc != null)
                    {
                        if (uc is ucDocExp)
                        {
                            ucDocExp var = (ucDocExp)uc;
                            var.Set(btn.Content.ToString() == "═══" ? true : false, Param1, Param2);
                        }
                        stm.Children.Add(uc);
                        SetCtrEnabled(Forms.Action.Init, InitEnabled);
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
                        Forms.Action FormAction = Forms.Action.Init;
                        foreach (Wpf256.CustomControls.bcPopupExpander pp in Wpf256.ControlsHelper.FindVisualChildren<Wpf256.CustomControls.bcPopupExpander>(popupStackPanel))
                        {
                            Wpf256.cnChildForm ucParent = Wpf256.ControlsHelper.FindParentcnChildForm(pp);
                            FormAction = ucParent.FormAction;
                        }
                        UserControl uc = (UserControl)Activator.CreateInstance(cnt);
                        // en estos casos se usa un solo usercontrol para mostrar tanto
                        // si el control esta expandido o contraido, ej checktbook
                        // estos deben derivar de ucDocExp que tiene un metodo set
                        // donde se puede setear el diseño de los controles de 
                        // acuerdo a si se encuentra expandido o no
                        if (uc is ucDocExp)
                        {
                            ucDocExp var = (ucDocExp)uc;
                            var._Action = FormAction;
                            var.Set(btn.Content.ToString() == "═══" ? true : false, Param1, Param2);
                        }
                        if (uc != null)
                        {
                            if (!IsEntity)
                            {
                                if (ChildTop)
                                    stt.Children.Add(uc);
                                else
                                    stc.Children.Add(uc);
                                SetCtrEnabled(FormAction, FormAction == Forms.Action.Update || FormAction == Forms.Action.Insert ? true : false);
                            }
                            else
                            {
                                ucDocEntity ud = new ucDocEntity();
                                DockPanel stp = (DockPanel)ud.FindName("dkpContainer");
                                if (stp != null) stp.Children.Add(uc);
                                stc.Children.Add(ud);
                                SetCtrEnabled(Forms.Action.Init, false);
                            }
                        }
                    }
                }
            }
        }
        #endregion

        #region btn_Click
        private void btn_Click(object sender, RoutedEventArgs e)
        {
            Expand();
        }

        public override void Close()
        {
            if (popupStackPanel != null)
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
        public override void Expand()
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
                            ucParent = Wpf256.ControlsHelper.FindParentUserControl(this);
                            dkp.Children.Clear();
                            ucPopEnt uc = new ucPopEnt();
                            uc.ucParent = ucParent;
                            uc.Tag = Schange;
                            uc.BarTitle = BarTitle;
                            uc.CntMain = CntMain;
                            uc.CntChild = CntChild;
                            uc.IsEntity = IsEntity;
                            uc.ChildTop = ChildTop;
                            uc.Param1 = Param1;
                            uc.Param2 = Param2;
                            uc.popupStackPanel = stk;
                            if (pop._oEntContext != null)
                            {
                                uc.DataContext = pop._oEntContext;
                                uc._oEntContext = pop._oEntContext;
                            }
                            else
                            {
                                try
                                {
                                    uc.DataContext = this.DataContext;
                                    uc._oEntContext = (Edl256.cmBaseINPC)this.DataContext;
                                }
                                catch { }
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
