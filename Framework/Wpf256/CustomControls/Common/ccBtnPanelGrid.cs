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
    public class ccBtnPanelGrid : ccBase
    {
        public bool HasUpperCase = true;
        public UserControl UcFly;

        #region Properties
        public static DependencyProperty cntPanelTypeProperty =
            DependencyProperty.Register("cntPanelType", typeof(string), typeof(ccBtnPanelGrid), new PropertyMetadata("T"));
        public string cntPanelType
        {
            get { return (string)base.GetValue(cntPanelTypeProperty); }
            set { SetValue(cntPanelTypeProperty, value); }
        }
        public static DependencyProperty cntLblTitle1Property =
            DependencyProperty.Register("cntLblTitle1", typeof(string), typeof(ccBtnPanelGrid));
        public string cntLblTitle1
        {
            get { return (string)base.GetValue(cntLblTitle1Property); }
            set { SetValue(cntLblTitle1Property, value); }
        }
        public static DependencyProperty cntLblTitle2Property =
            DependencyProperty.Register("cntLblTitle2", typeof(string), typeof(ccBtnPanelGrid));
        public string cntLblTitle2
        {
            get { return (string)base.GetValue(cntLblTitle2Property); }
            set { SetValue(cntLblTitle2Property, value); }
        }
        public static DependencyProperty cntWidthProperty =
            DependencyProperty.Register("cntWidth", typeof(double), typeof(ccBtnPanelGrid), new PropertyMetadata(100.0));
        public double cntWidth
        {
            get { return (double)base.GetValue(cntWidthProperty); }
            set { SetValue(cntWidthProperty, value); }
        }
        #endregion

        #region RoutedEvents
        public static readonly RoutedEvent BtnClickEvent = EventManager.RegisterRoutedEvent("BtnClick", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccBtnPanelGrid));
        public event RoutedEventHandler BtnClick
        {
            add { AddHandler(BtnClickEvent, value); }
            remove { RemoveHandler(BtnClickEvent, value); }
        }
        #endregion

        public ccBtnPanelGrid()
        {
            IsEnabledChanged += OnIsEnabledChanged;
        }

        private void OnIsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (!IsEnabled & !HasUpperCase)
                Click();
        }

        public override void OnApplyTemplate()
        {
            Grid grd = this.Template.FindName("grd", this) as Grid;
            grd.Background = Brushes.Gray;
            bcButton btn = this.Template.FindName("btn", this) as bcButton;
            btn.ToolTip = cntLblTitle2;
            btn.Click += btnClick;
            bcTextBlock lbl = this.Template.FindName("lbl", this) as bcTextBlock;
            lbl.Text = cntLblTitle1;
            lbl.Width = cntWidth;
        }

        #region btnClick
        private void btnClick(object sender, RoutedEventArgs e)
        {
            Click();
        }
        private void Click()
        {
            var ucPanel = (UserControl)FindName("ucPanel");
            if (ucPanel != null)
            {
                var uc = (ucFlyout)ucPanel.FindName("ucFlyout");
                if (uc != null)
                {
                    UcFly = uc;
                    string result = uc.ShowHide(cntPanelType);
                    HasUpperCase = !result.ToLower().Equals(result);
                    Grid grd = this.Template.FindName("grd", this) as Grid;
                    grd.Background = HasUpperCase ? Brushes.Gray : Brushes.Red;
                    bcTextBlock lbl = this.Template.FindName("lbl", this) as bcTextBlock;
                    lbl.Text = HasUpperCase ? cntLblTitle1 : cntLblTitle2;
                    bcButton btn = this.Template.FindName("btn", this) as bcButton;
                    btn.ToolTip = HasUpperCase ? cntLblTitle2 : cntLblTitle1;
                    btn.Tag = HasUpperCase ? "black" : "white";
                    RaiseEvent(new RoutedEventArgs(BtnClickEvent));
                }
            }
        }
        #endregion
    }
}