using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Wpf256.CustomControls
{
    public partial class MenuButton : UserControl
    {
        public int MenuID;
        public int TemplateID;
        public string TemplateUserControl;
        public string IconName;
        public string PadName;
        public string Parameter;

        private bool _areChildrenVisible;
        //private Brush _originalBackgound;

        public MenuButton()
        {
            InitializeComponent();
            Children = new List<MenuButton>();
            Theme = UiTheme.Dark;
            AnimationSpeed = TimeSpan.FromMilliseconds(150);
        }

        #region Properties
        public static readonly DependencyProperty HoverBackgroundProperty = DependencyProperty.Register(
        "HoverBackground",
        typeof(SolidColorBrush),
        typeof(MenuButton));

        public static readonly DependencyProperty ImageProperty = DependencyProperty.Register(
        "Image",
        typeof(ImageSource),
        typeof(MenuButton));

        public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        "Text",
        typeof(string),
        typeof(MenuButton));

        public static readonly DependencyProperty AnimationSpeedProperty = DependencyProperty.Register(
        "AnimationSpeed",
        typeof(TimeSpan),
        typeof(MenuButton));

        public static readonly DependencyProperty UiThemeProperty = DependencyProperty.Register(
        "UiTheme",
        typeof(UiTheme),
        typeof(MenuButton));

        public static readonly DependencyProperty ChildrenProperty = DependencyProperty.Register(
        "Children",
        typeof(List<MenuButton>),
        typeof(MenuButton));

        public MenuButton ParentButton { get; private set; }

        public TimeSpan AnimationSpeed
        {
            get { return (TimeSpan)GetValue(AnimationSpeedProperty); }
            set { SetValue(AnimationSpeedProperty, value); }
        }

        public string Text
        {
            get { return (string)GetValue(TextProperty); }
            set { SetValue(TextProperty, value); }
        }

        public SolidColorBrush HoverBackground
        {
            get { return (SolidColorBrush)GetValue(HoverBackgroundProperty); }
            set { SetValue(HoverBackgroundProperty, value); }
        }

        public ImageSource Image
        {
            get { return (ImageSource)GetValue(ImageProperty); }
            set { SetValue(ImageProperty, value); }
        }

        public UiTheme Theme
        {
            get { return (UiTheme)GetValue(UiThemeProperty); }
            set
            {
                SetValue(UiThemeProperty, value);
                var i = FindName("Chevron") as System.Windows.Controls.Image;
                switch (Theme)
                {
                    case UiTheme.Light:
                        i.Source = ImageHelper.BitmapToImageSource(Wpf256.Properties.Resources.Light24);
                        break;
                    case UiTheme.Dark:
                        i.Source = ImageHelper.BitmapToImageSource(Wpf256.Properties.Resources.Dark24);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }

                var tb = FindName("Txt") as TextBlock;
                tb.Foreground = Theme == UiTheme.Light
                    ? Brushes.WhiteSmoke
                    : new SolidColorBrush { Color = Color.FromRgb(30, 30, 30) };

            }
        }



        public List<MenuButton> Children
        {
            get { return (List<MenuButton>)GetValue(ChildrenProperty); }
            set
            {
                SetValue(ChildrenProperty, value);
                foreach (var child in Children)
                {
                    child.ParentButton = this;
                }
                DataContext = Children;
                var c = FindName("Chevron") as Image;
                c.Visibility = Children == null || Children.Count == 0 ? Visibility.Hidden : Visibility.Visible;
            }
        }
        #endregion

        #region Expand
        private void Expand(double units)
        {
            var c = FindName("Chld") as ItemsControl;
            var animation = new DoubleAnimation
            {
                From = c.ActualHeight,
                To = c.ActualHeight + units,
                Duration = AnimationSpeed
            };
            c.BeginAnimation(HeightProperty, animation);
        }
        #endregion

        #region Reduce
        private void Reduce(double units)
        {
            var c = FindName("Chld") as ItemsControl;
            var animation = new DoubleAnimation
            {
                From = c.ActualHeight,
                To = c.ActualHeight - units,
                Duration = AnimationSpeed
            };
            c.BeginAnimation(HeightProperty, animation);
        }
        #endregion

        #region Open
        private void Open()
        {
            var parent = FindName("ChevronRotate") as RotateTransform;
            var rotateAnimation = new DoubleAnimation
            {
                To = 90,
                Duration = AnimationSpeed
            };
            parent.BeginAnimation(RotateTransform.AngleProperty, rotateAnimation);
            Expand(Children.Count * ActualHeight + 5);
            _areChildrenVisible = true;
        }
        #endregion

        #region Close
        private void Close()
        {
            var parent = FindName("ChevronRotate") as RotateTransform;
            var rotateAnimation = new DoubleAnimation
            {
                To = 0,
                Duration = AnimationSpeed
            };
            parent.BeginAnimation(RotateTransform.AngleProperty, rotateAnimation);

            foreach (var child in Children) child.Close();
            if (!_areChildrenVisible) return;
            var c = FindName("Chld") as ItemsControl;
            var animation = new DoubleAnimation
            {
                From = c.ActualHeight,
                To = 0,
                Duration = AnimationSpeed
            };
            c.BeginAnimation(HeightProperty, animation);
            _areChildrenVisible = false;
        }
        #endregion

        #region MenuClick
        private void MenuClick()
        {
            bcMainWindow Win = Window.GetWindow(this) as bcMainWindow;
            if (Win != null)
            {
                var Men = (ucMenuTop)Win.FindName("ucMainMenu");
                if (Men != null)
                {
                    var Con = (Wpf256.MdiContainer)Men.FindName("cntMain");
                    if (Con != null)
                    {
                        ucMenuTop.MenuEvent(Con, this.Name.ToString(), this.PadName.ToString(),
                            this.Text.ToString(), this.MenuID, this.TemplateID, this.TemplateUserControl,
                            this.IconName.ToString(), this.Parameter);
                    }
                }
            }
        }


        private void IconMnu_Click(object sender, RoutedEventArgs e)
        {
            if (Children.Count == 0)
            {
                MenuClick();
            }
            else
            {
                if (_areChildrenVisible)
                {
                    var parent = ParentButton;
                    while (parent != null)
                    {
                        var c = FindName("Chld") as ItemsControl;
                        parent.Reduce(c.ActualHeight);
                        parent = parent.ParentButton;
                    }
                    Close();
                }
                else
                {
                    var parent = ParentButton;
                    while (parent != null)
                    {
                        parent.Expand(Children.Count * ActualHeight + 5);
                        parent = parent.ParentButton;
                    }
                    Open();
                }
            }
        }
        #endregion

        #region MouseEvent
        private void UserControl_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (Children.Count == 0)
            {
                MenuClick();
            }
            else
            {
                if (_areChildrenVisible)
                {
                    var parent = ParentButton;
                    while (parent != null)
                    {
                        var c = FindName("Chld") as ItemsControl;
                        parent.Reduce(c.ActualHeight);
                        parent = parent.ParentButton;
                    }
                    Close();
                }
                else
                {
                    var parent = ParentButton;
                    while (parent != null)
                    {
                        parent.Expand(Children.Count * ActualHeight + 5);
                        parent = parent.ParentButton;
                    }
                    Open();
                }
            }
        }

        private void MenuButtonBase_OnMouseEnter(object sender, MouseEventArgs e)
        {
            var g = FindName("Grid") as Grid;
            var animation = new ColorAnimation
            {
                To = HoverBackground.Color,
                Duration = AnimationSpeed
            };
            var sb = new Storyboard();
            sb.Children.Add(animation);
            Storyboard.SetTarget(animation, g);
            Storyboard.SetTargetProperty(animation, new PropertyPath("Background.Color"));
            sb.Begin();
        }

        private void MenuButtonBase_OnMouseLeave(object sender, MouseEventArgs e)
        {
            var g = FindName("Grid") as Grid;
            var animation = new ColorAnimation
            {
                To = (Background as SolidColorBrush).Color,
                Duration = AnimationSpeed
            };
            var sb = new Storyboard();
            sb.Children.Add(animation);
            Storyboard.SetTarget(animation, g);
            Storyboard.SetTargetProperty(animation, new PropertyPath("Background.Color"));
            sb.Begin();
        }
        #endregion

        #region ApplyTemplate
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            var tb = FindName("Txt") as TextBlock;
            tb.Text = Text;

            //UTILIZANDO IMAGENES DE ICONOS GUARDADAS EN RESOURCES
            //var i = FindName("Img") as Image;
            //i.Source = Image;

            var i = FindName("IconMnu") as Button;
            i.Height = Children == null || Children.Count == 0 ? 16 : 25;
            i.Width = Children == null || Children.Count == 0 ? 16 : 25;

            var ic = FindName("Chld") as ItemsControl;
            ic.DataContext = Children;
            ic.GetBindingExpression(ItemsControl.ItemsSourceProperty).UpdateTarget();
            foreach (var child in Children)
            {
                child.ParentButton = this;
            }

            var c = FindName("Chevron") as Image;
            c.Visibility = Children == null || Children.Count == 0 ? Visibility.Hidden : Visibility.Visible;

            var g = FindName("Grid") as Grid;
            g.Background = Background;
        }
        #endregion

        protected override void OnInitialized(EventArgs e)
        {
            //*InitializeComponent();
            base.OnInitialized(e);
        }
    }
}