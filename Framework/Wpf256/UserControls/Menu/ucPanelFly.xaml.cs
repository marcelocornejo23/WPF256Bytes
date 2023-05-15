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
    public partial class ucPanelFly : UserControl
    {
        #region Properties
        public static DependencyProperty panTypeProperty =
            DependencyProperty.Register("panType", typeof(string), typeof(ucPanelFly), new PropertyMetadata("L"));
        public string panType
        {
            get { return (string)base.GetValue(panTypeProperty); }
            set { SetValue(panTypeProperty, value); }
        }
        public static DependencyProperty panUserControlProperty =
            DependencyProperty.Register("panUserControl", typeof(string), typeof(ucPanelFly), new PropertyMetadata(""));
        public string panUserControl
        {
            get { return (string)base.GetValue(panUserControlProperty); }
            set { SetValue(panUserControlProperty, value); }
        }
        public static DependencyProperty panDurationSecsProperty =
            DependencyProperty.Register("panDurationSecs", typeof(double), typeof(ucPanelFly), new PropertyMetadata(0.5));
        public double panDurationSecs
        {
            get { return (double)base.GetValue(panDurationSecsProperty); }
            set { SetValue(panDurationSecsProperty, value); }
        }
        public static DependencyProperty panBorderBrushProperty =
                DependencyProperty.Register("panBorderBrush", typeof(Brush), typeof(ucPanelFly),
                new UIPropertyMetadata(Brushes.Black));
        public Brush panBorderBrush
        {
            get { return (Brush)GetValue(panBorderBrushProperty); }
            set { SetValue(panBorderBrushProperty, value); }
        }

        public static DependencyProperty panHeightProperty =
            DependencyProperty.Register("panHeight", typeof(double), typeof(ucPanelFly), new PropertyMetadata(0.0));
        public double panHeight
        {
            get { return (double)base.GetValue(panHeightProperty); }
            set { SetValue(panHeightProperty, value); }
        }

        public static DependencyProperty panWidthProperty =
            DependencyProperty.Register("panWidth", typeof(double), typeof(ucPanelFly), new PropertyMetadata(0.0));
        public double panWidth
        {
            get { return (double)base.GetValue(panWidthProperty); }
            set { SetValue(panWidthProperty, value); }
        }

        public static DependencyProperty panHeightAdjustProperty =
            DependencyProperty.Register("panHeightAdjust", typeof(double), typeof(ucPanelFly), new PropertyMetadata(0.0));
        public double panHeightAdjust
        {
            get { return (double)base.GetValue(panHeightAdjustProperty); }
            set { SetValue(panHeightAdjustProperty, value); }
        }
        #endregion
        public ucPanelFly()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        public void OnLoaded(object sender, RoutedEventArgs e)
        {
            ucFlyout.Height = panHeight;
            ucFlyout.Width = panWidth;
            ucFlyout.panHeightAdjust = panHeightAdjust;
            ucFlyout.panType = panType;
            ucFlyout.panDurationSecs = panDurationSecs;
            ucFlyout.borBorderBrush = panBorderBrush;
            switch (panType)
            {
                case "T":
                    ucFlyout.VerticalAlignment = VerticalAlignment.Top;
                    ucFlyout.VerticalContentAlignment = VerticalAlignment.Top;
                    ucFlyout.HorizontalAlignment = HorizontalAlignment.Left;
                    break;
                case "L":
                    ucFlyout.VerticalAlignment = VerticalAlignment.Top;
                    ucFlyout.VerticalContentAlignment = VerticalAlignment.Top;
                    ucFlyout.HorizontalAlignment = HorizontalAlignment.Left;
                    break;
                case "R":
                    ucFlyout.VerticalAlignment = VerticalAlignment.Top;
                    ucFlyout.VerticalContentAlignment = VerticalAlignment.Top;
                    ucFlyout.HorizontalAlignment = HorizontalAlignment.Right;
                    break;
                case "B":
                    ucFlyout.VerticalAlignment = VerticalAlignment.Bottom;
                    ucFlyout.VerticalContentAlignment = VerticalAlignment.Bottom;
                    ucFlyout.HorizontalAlignment = HorizontalAlignment.Center;
                    break;
            }
            Grid grd = ucFlyout.Template.FindName("grdPanel", ucFlyout) as Grid;
            if (grd != null & panUserControl != "")
            {
                Type ctrl = Type.GetType(panUserControl);
                if (ctrl != null)
                {
                    UserControl uc = (UserControl)Activator.CreateInstance(ctrl);
                    if (uc != null)
                        grd.Children.Add(uc);
                }
            }
        }
        #endregion
    }
}
