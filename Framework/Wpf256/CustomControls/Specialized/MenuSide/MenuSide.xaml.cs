using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Wpf256.CustomControls
{
    public partial class MenuSide : UserControl
    {
        private bool _isShown;

        public MenuSide()
        {
            InitializeComponent();
            ClosingType = ClosingType.Auto;
        }

        #region Properties
        public static readonly DependencyProperty StateProperty = DependencyProperty.Register(
        "State",
        typeof(MenuState),
        typeof(MenuSide));

        public static readonly DependencyProperty MenuWidthProperty = DependencyProperty.Register(
        "MenuWidth",
        typeof(double),
        typeof(MenuSide));

        public static readonly DependencyProperty MenuProperty = DependencyProperty.Register(
        "Menu",
        typeof(ScrollViewer),
        typeof(MenuSide));

        public static readonly DependencyProperty ShadowBackgroundProperty = DependencyProperty.Register(
        "ShadowBackground",
        typeof(Brush),
        typeof(MenuSide));

        public static readonly DependencyProperty ButtonBackgroundProperty = DependencyProperty.Register(
        "ButtonBackground",
        typeof(Brush),
        typeof(MenuSide));

        public static readonly DependencyProperty ButtonHoverProperty = DependencyProperty.Register(
        "ButtonHover",
        typeof(Brush),
        typeof(MenuSide));

        public static readonly DependencyProperty ButtonForegroundProperty = DependencyProperty.Register(
        "ButtonForeground",
        typeof(UiTheme),
        typeof(MenuSide));

        public static DependencyProperty ButtonFontSizeProperty =
            DependencyProperty.Register("ButtonFontSize", typeof(double), typeof(ccLblBase),
            new FrameworkPropertyMetadata(14.0));
        public double ButtonFontSize
        {
            get { return (double)GetValue(ButtonFontSizeProperty); }
            set { SetValue(ButtonFontSizeProperty, value); }
        }

        public static DependencyProperty ButtonHeightProperty =
            DependencyProperty.Register("ButtonHeight", typeof(double), typeof(ccLblBase),
            new FrameworkPropertyMetadata(25.0));
        public double ButtonHeight
        {
            get { return (double)GetValue(ButtonHeightProperty); }
            set { SetValue(ButtonHeightProperty, value); }
        }

        public ClosingType ClosingType { get; set; }

        public UiTheme ButtonForeground
        {
            get { return (UiTheme)GetValue(ButtonForegroundProperty); }
            set
            {
                SetValue(ButtonForegroundProperty, value);
            }
        }

        public Brush ButtonBackground
        {
            get { return (Brush)GetValue(ButtonBackgroundProperty); }
            set
            {
                SetValue(ButtonBackgroundProperty, value);
                Resources["ButtonBackground"] = value;
            }
        }

        public Brush ButtonHover
        {
            get { return (Brush)GetValue(ButtonHoverProperty); }
            set
            {
                SetValue(ButtonHoverProperty, value);
                Resources["ButtonHover"] = value;
            }
        }

        public Brush ShadowBackground
        {
            get { return (Brush)GetValue(ShadowBackgroundProperty); }
            set
            {
                SetValue(ShadowBackgroundProperty, value);
                Resources["Shadow"] = value ?? new SolidColorBrush { Color = Colors.Black, Opacity = .2 };
            }
        }

        public ScrollViewer Menu
        {
            get { return (ScrollViewer)GetValue(MenuProperty); }
            set { SetValue(MenuProperty, value); }
        }

        public double MenuWidth
        {
            get { return (double)GetValue(MenuWidthProperty); }
            set
            {
                SetValue(MenuWidthProperty, value);
            }
        }

        public MenuState State
        {
            get { return (MenuState)GetValue(StateProperty); }
            set
            {
                SetValue(StateProperty, value);
                if (value == MenuState.Visible)
                {
                    Show();
                }
                else
                {
                    Hide();
                }
            }
        }
        #endregion

        #region Toggle
        public void Toggle()
        {
            if (_isShown)
            {
                Hide();
            }
            else
            {
                Show();
            }
        }
        #endregion

        #region Show
        public void Show()
        {
            var animation = new DoubleAnimation
            {
                From = -MenuWidth * .85,
                To = 0,
                Duration = TimeSpan.FromMilliseconds(100)
            };
            RenderTransform.BeginAnimation(TranslateTransform.XProperty, animation);
            _isShown = true;
            var p = Parent as Panel;
            (FindName("ShadowColumn") as ColumnDefinition).Width = new GridLength(10000);
        }
        #endregion

        #region Hide
        public void Hide()
        {
            var animation = new DoubleAnimation
            {
                To = -MenuWidth,
                Duration = TimeSpan.FromMilliseconds(100)
            };
            RenderTransform.BeginAnimation(TranslateTransform.XProperty, animation);
            _isShown = false;
            (FindName("ShadowColumn") as ColumnDefinition).Width = new GridLength(0);
        }
        #endregion

        public override void OnApplyTemplate()
        {
            Panel.SetZIndex(this, int.MaxValue);
            RenderTransform = new TranslateTransform(-MenuWidth, 0);
            (FindName("MenuColumn") as ColumnDefinition).Width = new GridLength(MenuWidth);
            State = State;
            ShadowBackground = ShadowBackground;
            ButtonBackground = ButtonBackground;
            ButtonHover = ButtonHover;
        }

        private void ShadowMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (ClosingType == ClosingType.Auto) Hide();
        }
    }
}