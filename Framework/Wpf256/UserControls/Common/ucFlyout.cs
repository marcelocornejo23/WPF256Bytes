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
using System.Windows.Media.Animation;

namespace Wpf256
{
    public class ucFlyout : UserControl
    {
        public bool _ShowPanel = false;

        #region Properties
        public static DependencyProperty panTypeProperty =
            DependencyProperty.Register("panType", typeof(string), typeof(ucFlyout), new PropertyMetadata("L"));
        public string panType
        {
            get { return (string)base.GetValue(panTypeProperty); }
            set { SetValue(panTypeProperty, value); }
        }
        public static DependencyProperty panDurationSecsProperty =
            DependencyProperty.Register("panDurationSecs", typeof(double), typeof(ucFlyout), new PropertyMetadata(0.5));
        public double panDurationSecs
        {
            get { return (double)base.GetValue(panDurationSecsProperty); }
            set { SetValue(panDurationSecsProperty, value); }
        }
        public static DependencyProperty borBorderBrushProperty =
                DependencyProperty.Register("borBorderBrush", typeof(Brush), typeof(ucFlyout),
                new UIPropertyMetadata(Brushes.Black));
        public Brush borBorderBrush
        {
            get { return (Brush)GetValue(borBorderBrushProperty); }
            set { SetValue(borBorderBrushProperty, value); }
        }
        public static DependencyProperty panHeightAdjustProperty =
            DependencyProperty.Register("panHeightAdjust", typeof(double), typeof(ucFlyout), new PropertyMetadata(0.0));
        public double panHeightAdjust
        {
            get { return (double)base.GetValue(panHeightAdjustProperty); }
            set { SetValue(panHeightAdjustProperty, value); }
        }
        #endregion

        static ucFlyout()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ucFlyout), new FrameworkPropertyMetadata(typeof(ucFlyout)));
        }

        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            string whoami = this.Name;
            base.OnApplyTemplate();
            Loaded += OnLoaded;

        }
        #endregion

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            double panHeight = this.Height;
            double panWidth = this.Width;
            StackPanel stk = this.Template.FindName("stkPanel", this) as StackPanel;
            stk.Height = panHeight;
            stk.Width = panWidth;
            Border bor = this.Template.FindName("borPanel", this) as Border;
            if (bor != null)
            {
                bor.Height = panHeight - panHeightAdjust;
                bor.Width = panWidth;
                bor.BorderBrush = borBorderBrush;
            }
            switch (panType)
            {
                case "L":
                    this.Margin = new Thickness(panWidth * -1, 0, 0, 0);
                    stk.Margin = new Thickness(panWidth * -1, 0, 0, 0);
                    //lo saco por si tengo el mismo problema que con los
                    //que se desplazan de derecha a izquierda
                    //stk.Orientation = Orientation.Horizontal;
                    //
                    stk.HorizontalAlignment = HorizontalAlignment.Left;
                    stk.VerticalAlignment = VerticalAlignment.Top;
                    break;
                case "T":
                    this.Margin = new Thickness(0, panHeight * -1, 0, 0);
                    stk.Margin = new Thickness(0, panHeight * -1, 0, 0);
                    stk.Orientation = Orientation.Vertical;
                    stk.HorizontalAlignment = HorizontalAlignment.Left;
                    stk.VerticalAlignment = VerticalAlignment.Top;
                    break;
                case "R":
                    this.Margin = new Thickness(0, 0, panWidth * -1, 0);
                    stk.Margin = new Thickness(0, 0, panWidth * -1, 0);
                    //si lo dejo desplaza hacia abajo el control
                    //stk.Orientation = Orientation.Horizontal;
                    //
                    stk.HorizontalAlignment = HorizontalAlignment.Right;
                    stk.VerticalAlignment = VerticalAlignment.Top;
                    break;
                case "B":
                    this.Margin = new Thickness(0, 0, 0, panHeight * -1);
                    stk.Margin = new Thickness(0, 0, 0, panHeight * -1);
                    stk.Orientation = Orientation.Vertical;
                    stk.HorizontalAlignment = HorizontalAlignment.Left;
                    stk.VerticalAlignment = VerticalAlignment.Bottom;
                    break;
            }
        }
        #endregion

        #region ShowHide
        public string ShowHide(string Panel)
        {
            string ucName = this.Name;
            UserControl ucParent = ControlsHelper.FindParentUserControl(this);
            string ucParentName = ucParent.Name;
            foreach (ucFlyout uc in ControlsHelper.FindVisualChildren<ucFlyout>(ucParent))
            {
                #region revisar
                //solo debo retraer aquellos controles que tengan el mismo padre del
                //control con el que estoy desplazando
                //por eso controlo si tienen el mismo padre
                //pero ojo que ucChilParentName me devuelve el valor=''
                //no obtengo el verdadero nombre del control padre
                UserControl ucChildParent = ControlsHelper.FindParentUserControl(uc);
                string ucChildParentName = ucChildParent.Name;
                #endregion

                if (uc.Name != ucName & ucParentName == ucChildParentName)
                {
                    switch (uc.panType)
                    {
                        case "L":
                            uc.Margin = new Thickness(uc.Width * -1, 0, 0, 0);
                            break;
                        case "T":
                            uc.Margin = new Thickness(0, uc.Height * -1, 0, 0);
                            break;
                        case "R":
                            uc.Margin = new Thickness(0, 0, uc.Width * -1, 0);
                            break;
                        case "B":
                            uc.Margin = new Thickness(0, 0, 0, uc.Height * -1);
                            break;
                    }
                }
            }
            string Caption = "";
            if (_ShowPanel)
                Caption = Panel.ToLower();
            else
                Caption = Panel.ToUpper();
            double panHeight = this.Height;
            double panWidth = this.Width;
            Thickness tkaFrom = new Thickness(0, 0, 0, 0);
            Thickness tkaTo = new Thickness(0, 0, 0, 0);
            TimeSpan tkaDuration = TimeSpan.FromSeconds(panDurationSecs);
            switch (Caption)
            {
                case "L":
                    tkaFrom = new Thickness(panWidth * -1, 0, 0, 0);
                    tkaTo = new Thickness(0, 0, 0, 0);
                    this.Margin = new Thickness(0, 0, 0, 0);
                    break;
                case "l":
                    tkaFrom = new Thickness(0, 0, 0, 0);
                    tkaTo = new Thickness(panWidth * -1, 0, 0, 0);
                    break;
                case "T":
                    tkaFrom = new Thickness(0, panHeight * -1, 0, 0);
                    tkaTo = new Thickness(0, 0, 0, 0);
                    this.Margin = new Thickness(0, 0, 0, 0);
                    break;
                case "t":
                    tkaFrom = new Thickness(0, 0, 0, 0);
                    tkaTo = new Thickness(0, panHeightAdjust == 0 ? panHeight : panHeight * -1, 0, 0);
                    break;
                case "R":
                    tkaFrom = new Thickness(0, 0, panWidth * -1, 0);
                    tkaTo = new Thickness(0, 0, 0, 0);
                    this.Margin = new Thickness(0, 0, 0, 0);
                    break;
                case "r":
                    tkaFrom = new Thickness(0, 0, 0, 0);
                    tkaTo = new Thickness(0, 0, panWidth * -1, 0);
                    break;
                case "B":
                    tkaFrom = new Thickness(0, 0, 0, panHeight * -1);
                    tkaTo = new Thickness(0, 0, 0, 0);
                    this.Margin = new Thickness(0, 0, 0, 0);
                    break;
                case "b":
                    tkaFrom = new Thickness(0, 0, 0, 0);
                    tkaTo = new Thickness(0, 0, 0, panHeight * -1);
                    break;
            }
            ThicknessAnimation tka = new ThicknessAnimation(tkaFrom, tkaTo, tkaDuration);
            StackPanel stk = this.Template.FindName("stkPanel", this) as StackPanel;
            stk.BeginAnimation(StackPanel.MarginProperty, tka);
            if (_ShowPanel)
            {
                Caption = Panel.ToUpper();
                _ShowPanel = false;
            }
            else
            {
                Caption = Panel.ToLower();
                _ShowPanel = true;
            }
            return Caption;
        }
        #endregion
    }

    public class dgFlyout : Grid
    { }
}
