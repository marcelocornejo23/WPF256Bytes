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
using System.Windows.Controls.Primitives;

namespace Wpf256.CustomControls
{
    public class bcPopupExpander : Popup
    {
        public Edl256.cmBaseINPC _oEntContext;
        public bcPopupExpander()
        {
            StaysOpen = false;
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Child = new StackPanel();
        }
        #endregion
    }

    public class ccPopupExpander : StackPanel
    {
        #region Properties
        public static DependencyProperty InitEnabledProperty =
            DependencyProperty.Register("InitEnabled", typeof(bool), typeof(ccPopupExpander), new UIPropertyMetadata(false));
        public bool InitEnabled
        {
            get { return (bool)base.GetValue(InitEnabledProperty); }
            set { SetValue(InitEnabledProperty, value); }
        }

        public static DependencyProperty IsEntityProperty =
            DependencyProperty.Register("IsEntity", typeof(bool), typeof(ccPopupExpander), new UIPropertyMetadata(false));
        public bool IsEntity
        {
            get { return (bool)base.GetValue(IsEntityProperty); }
            set { SetValue(IsEntityProperty, value); }
        }
        public static DependencyProperty PopTypeProperty =
            DependencyProperty.Register("PopType", typeof(int), typeof(ccPopupExpander), new UIPropertyMetadata(0));
        public int PopType
        {
            get { return (int)base.GetValue(PopTypeProperty); }
            set { SetValue(PopTypeProperty, value); }
        }
        public static DependencyProperty BarTitleProperty =
            DependencyProperty.Register("BarTitle", typeof(string), typeof(ccPopupExpander), new UIPropertyMetadata(""));
        public string BarTitle
        {
            get { return (string)base.GetValue(BarTitleProperty); }
            set { SetValue(BarTitleProperty, value); }
        }
        public static DependencyProperty BarTitleForegroundProperty =
                DependencyProperty.Register("BarTitleForeground", typeof(Brush), typeof(ccPopupExpander),
                new UIPropertyMetadata(Brushes.Black));
        public Brush BarTitleForeground
        {
            get { return (Brush)GetValue(BarTitleForegroundProperty); }
            set { SetValue(BarTitleForegroundProperty, value); }
        }
        public static DependencyProperty BarTitleBackgroundProperty =
                DependencyProperty.Register("BarTitleBackground", typeof(Brush), typeof(ccPopupExpander),
                new UIPropertyMetadata(Brushes.WhiteSmoke));
        public Brush BarTitleBackground
        {
            get { return (Brush)GetValue(BarTitleBackgroundProperty); }
            set { SetValue(BarTitleBackgroundProperty, value); }
        }
        public static DependencyProperty CntMainProperty =
            DependencyProperty.Register("CntMain", typeof(string), typeof(ccPopupExpander), new UIPropertyMetadata(""));
        public string CntMain
        {
            get { return (string)base.GetValue(CntMainProperty); }
            set { SetValue(CntMainProperty, value); }
        }
        public static DependencyProperty CntChildProperty =
            DependencyProperty.Register("CntChild", typeof(string), typeof(ccPopupExpander), new UIPropertyMetadata(""));
        public string CntChild
        {
            get { return (string)base.GetValue(CntChildProperty); }
            set { SetValue(CntChildProperty, value); }
        }
        public static DependencyProperty PopPlacementModeProperty =
            DependencyProperty.Register("PopPlacementMode", typeof(PlacementMode), typeof(ccPopupExpander), new UIPropertyMetadata(PlacementMode.Relative));
        public PlacementMode PopPlacementMode
        {
            get { return (PlacementMode)base.GetValue(PopPlacementModeProperty); }
            set { SetValue(PopPlacementModeProperty, value); }
        }
        public static DependencyProperty ChildTopProperty =
            DependencyProperty.Register("ChildTop", typeof(bool), typeof(ccPopupExpander), new UIPropertyMetadata(false));
        public bool ChildTop
        {
            get { return (bool)base.GetValue(ChildTopProperty); }
            set { SetValue(ChildTopProperty, value); }
        }
        public static DependencyProperty CntMain2Property =
            DependencyProperty.Register("CntMain2", typeof(string), typeof(ccPopupExpander), new UIPropertyMetadata(""));
        public string CntMain2
        {
            get { return (string)base.GetValue(CntMain2Property); }
            set { SetValue(CntMain2Property, value); }
        }
        public static DependencyProperty Param1Property =
            DependencyProperty.Register("Param1", typeof(string), typeof(ccPopupExpander), new UIPropertyMetadata(""));
        public string Param1
        {
            get { return (string)base.GetValue(Param1Property); }
            set { SetValue(Param1Property, value); }
        }
        public static DependencyProperty Param2Property =
            DependencyProperty.Register("Param2", typeof(string), typeof(ccPopupExpander), new UIPropertyMetadata(""));
        public string Param2
        {
            get { return (string)base.GetValue(Param2Property); }
            set { SetValue(Param2Property, value); }
        }
        public static DependencyProperty BtnRightAlignmentProperty =
            DependencyProperty.Register("BtnRightAlignment", typeof(bool), typeof(ccPopupExpander), new UIPropertyMetadata(true));
        public bool BtnRightAlignment
        {
            get { return (bool)base.GetValue(BtnRightAlignmentProperty); }
            set { SetValue(BtnRightAlignmentProperty, value); }
        }
        #endregion

        public StackPanel popupStackPanel = null;

        public ccPopupExpander()
        {
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Setup();
        }
        #endregion

        #region Setup
        public void Setup()
        {
            Children.Clear();
            switch (PopType)
            {
                case 0:
                    ucPopEnt ucp0 = new ucPopEnt();
                    ucp0.IsEntity = IsEntity;
                    ucp0.BarTitle = BarTitle;
                    ucp0.BarTitleBackground = BarTitleBackground;
                    ucp0.BarTitleForeground = BarTitleForeground;
                    ucp0.CntMain = CntMain;
                    ucp0.CntChild = CntChild;
                    ucp0.ChildTop = ChildTop;
                    ucp0.Param1 = Param1;
                    ucp0.Param2 = Param2;
                    Children.Add(ucp0);
                    break;
                case 1:
                    ucPopTot ucp1 = new ucPopTot();
                    ucp1.CntMain = CntMain;
                    ucp1.CntChild = CntChild;
                    ucp1.ChildTop = ChildTop;
                    Children.Add(ucp1);
                    break;
                case 2:
                    ucPopTit ucp2 = new ucPopTit();
                    ucp2.BarTitle = BarTitle;
                    ucp2.CntChild = CntChild;
                    ucp2.ChildTop = ChildTop;
                    ucp2.BtnRightAlignment = BtnRightAlignment;
                    Children.Add(ucp2);
                    break;
                case 3:
                    ucPopStd ucp3 = new ucPopStd();
                    ucp3.IsEntity = IsEntity;
                    ucp3.BarTitle = BarTitle;
                    ucp3.CntMain = CntMain;
                    ucp3.CntMain2 = CntMain2;
                    ucp3.CntChild = CntChild;
                    ucp3.ChildTop = ChildTop;
                    Children.Add(ucp3);
                    break;
                case 4:
                    ucPopCus ucp4 = new ucPopCus();
                    ucp4.CntMain = CntMain;
                    ucp4.CntChild = CntChild;
                    ucp4.ChildTop = ChildTop;
                    ucp4.BtnRightAlignment = BtnRightAlignment;
                    Children.Add(ucp4);
                    break;
                case 5:
                    ucPopDoc ucp5 = new ucPopDoc();
                    ucp5.IsEntity = IsEntity;
                    ucp5.BarTitle = BarTitle;
                    ucp5.BarTitleBackground = BarTitleBackground;
                    ucp5.BarTitleForeground = BarTitleForeground;
                    ucp5.CntMain = CntMain;
                    ucp5.CntChild = CntChild;
                    ucp5.ChildTop = ChildTop;
                    ucp5.Param1 = Param1;
                    ucp5.Param2 = Param2;
                    Children.Add(ucp5);
                    break;
            }
            bcPopupExpander bcp = new bcPopupExpander();
            bcp.Placement = PopPlacementMode;
            if (PopPlacementMode == PlacementMode.Top)
            {
                bcp.PlacementTarget = this;
                bcp.Placement = PopPlacementMode;
                bcp.HorizontalOffset = 0;
                bcp.VerticalOffset = this.Height;
            }
            Children.Add(bcp);
        }
        #endregion

        #region SetCtrEnabled
        public void SetCtrEnabled(bool ctrlsEnabled)
        {
            try
            {
                foreach (Wpf256.CustomControls.ccLblBase ctrl in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccLblBase>(this))
                {
                    ctrl.IsEnabled = ctrlsEnabled;
                }
            }
            catch { }
        }
        #endregion

        #region UpdList
        public void UpdList(int EntityID)
        {
            try
            {
                foreach (Wpf256.CustomControls.ccLblComboMul ctrl in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccLblComboMul>(this))
                {
                    ctrl.UpdList(EntityID);
                }
            }
            catch { }
        }
        #endregion

        #region UpdTemp
        public void UpdTemp(string ParentFormID, int DocID)
        {
            try
            {
                bcMainWindow Win = Window.GetWindow(this) as bcMainWindow;
                if (Win != null)
                {
                    var Men = (ucMenuTop)Win.FindName("ucMainMenu");
                    if (Men != null)
                    {
                        var Con = (MdiContainer)Men.FindName("cntMain");
                        if (Con != null)
                        {
                            for (int i = 0; i < Con.Children.Count; i++)
                            {
                                Wpf256.MdiChild mdiChild = Con.Children[i];
                                if (mdiChild is MdiForm)
                                {
                                    if (mdiChild.FormID == ParentFormID)
                                    {
                                        foreach (FrameworkElement chw in ControlsHelper.FindVisualChildren<FrameworkElement>(mdiChild))
                                        {
                                            if (chw is bcChildWindow)
                                            {
                                                foreach (cnDocTemplate ctrl in Wpf256.ControlsHelper.FindLogicalChildren<cnDocTemplate>(chw))
                                                {
                                                    ctrl.UpdTemplate(DocID);
                                                    break;
                                                }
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
            catch { }
        }
        #endregion

        #region SetParam2
        public void SetParam2(int Param2)
        {
            int RowHeight = 20;
            try
            {
                foreach (ucPopEnt ctrl in ControlsHelper.FindLogicalChildren<ucPopEnt>(this))
                {
                    ctrl.Param2 = BaseHelper.ConvertToInt32(ctrl.Param2) > Param2 * RowHeight ? ctrl.Param2 : (Param2 * RowHeight).ToString();
                }
            }
            catch { }
        }
        #endregion

        #region Expand
        public void Expand()
        {
            foreach (ucPopup ctrl in ControlsHelper.FindLogicalChildren<ucPopup>(this))
            {
                ctrl.Expand();
                break;
            }
        }
        #endregion

        #region Close
        public void Close()
        {
            foreach (ucPopup ctrl in ControlsHelper.FindLogicalChildren<ucPopup>(this))
            {
                ctrl.Close();
                break;
            }
        }
        #endregion
    }
}


