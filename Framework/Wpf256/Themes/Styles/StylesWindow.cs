using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using System.Reflection;
using System.Resources;

namespace Wpf256
{
    public partial class WindowCustomBorderStyle : ResourceDictionary
    {
        public WindowCustomBorderStyle()
        {
            InitializeComponent();
        }

        #region ControlButtons
        private void KeysWindow(object sender, RoutedEventArgs e)
        {
            var window = (Wpf256.bcMainWindow)((FrameworkElement)sender).TemplatedParent;
            window.DisplayKeysScreen();
        }
        private void LockWindow(object sender, RoutedEventArgs e)
        {
            var window = (Wpf256.bcMainWindow)((FrameworkElement)sender).TemplatedParent;
            window.DisplayLoginScreen();
        }

        private void CloseMainWindow(object sender, RoutedEventArgs e)
        {
            var window = (Window)((FrameworkElement)sender).TemplatedParent;
            if (window.Title != "Combinaciones de Teclas")
            {
                if (bcApplication._OpenForms > 0)
                {
                    string openforms = "Existe un Formulario Abierto";
                    if (bcApplication._OpenForms > 1)
                        openforms = "Existen " + bcApplication._OpenForms.ToString() + " Formularios Abiertos";
                    if (Wpf256.CustomControls.TaskDialog.ShowNoYes(openforms, "Esta Seguro que Desea Abandonar la Aplicacion") == MessageBoxResult.Yes)
                    {
                        WindowClose(sender);
                        window.Close();
                    }
                }
                else
                {
                    WindowClose(sender);
                    window.Close();
                }
            }
            else
            {
                WindowClose(sender);
                window.Close();
            }
        }

        private void WindowClose(object sender)
        {
            try
            {
                var window = (Window)((FrameworkElement)sender).TemplatedParent;
                Wpf256.bcMainWindow Win = (Wpf256.bcMainWindow)window;
                if (Win != null)
                {
                    var Men = (Wpf256.ucMenuTop)Win.FindName("ucMainMenu");
                    if (Men != null)
                    {
                        var Con = (Wpf256.MdiContainer)Men.FindName("cntMain");
                        if (Con != null)
                        {
                            for (int i = 0; i < Con.Children.Count; i++)
                            {
                                Wpf256.MdiChild mdi = Con.Children[i];
                                if (mdi is MdiForm)
                                {
                                    foreach (cnRegs cnp in ControlsHelper.FindVisualChildren<cnRegs>(mdi))
                                    {
                                        cnp.Cancel();
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch { }
        }
        private void CloseWindow(object sender, RoutedEventArgs e)
        {
            var window = (Window)((FrameworkElement)sender).TemplatedParent;
            window.Close();
        }

        private void MinimizeWindow(object sender, RoutedEventArgs e)
        {
            var window = (Window)((FrameworkElement)sender).TemplatedParent;
            window.WindowState = WindowState.Minimized;
        }

        private void MaximizeWindow(object sender, RoutedEventArgs e)
        {
            var window = (Window)((FrameworkElement)sender).TemplatedParent;

            // Check the current state of the window. If the window is currently maximized, return the
            // window to it's normal state when the maximize button is clicked, otherwise maximize the window.
            if (window.WindowState == WindowState.Maximized)
            {
                window.WindowState = WindowState.Normal;
            }
            else
            {
                window.Focus();
                window.WindowState = WindowState.Maximized;
            }
            var Men = (Wpf256.ucMenuTop)window.FindName("ucMainMenu");
            if (Men != null)
            {
                Men.Height = window.Height - 40;
                var Con = (Wpf256.MdiContainer)Men.FindName("cntMain");
                if (Con != null)
                    Con.Height = Men.Height - 30;
            }
        }
        #endregion

        #region WinBrowser
        private void CloseWinBrowser(object sender, RoutedEventArgs e)
        {
            var window = (Window)((FrameworkElement)sender).TemplatedParent;
            window.Close();
        }

        private void MinimizeWinBrowser(object sender, RoutedEventArgs e)
        {
            var window = (Window)((FrameworkElement)sender).TemplatedParent;
            window.WindowState = WindowState.Minimized;
        }

        private void MaximizeWinBrowser(object sender, RoutedEventArgs e)
        {
            var window = (Window)((FrameworkElement)sender).TemplatedParent;
            // Check the current state of the window. If the window is currently maximized, return the
            // window to it's normal state when the maximize button is clicked, otherwise maximize the window.
            if (window.WindowState == WindowState.Maximized)
            {
                window.WindowState = WindowState.Normal;
            }
            else
            {
                window.Focus();
                window.WindowState = WindowState.Maximized;
            }
        }
        #endregion

        #region EventWindow
        private void MoveWindow(object sender, MouseButtonEventArgs e)
        {
            var window = (Window)((FrameworkElement)sender).TemplatedParent;
            if (e.ClickCount == 2)
            {
                MaximizeWindow(sender, e);
            }
            else
            {
                window.DragMove();
            }
        }
        private void OnWindowSizeChanged(object sender, SizeChangedEventArgs e)
        {
            try
            {
                var window = (Window)((FrameworkElement)sender).TemplatedParent;
                // Update window's contraints like max height and width.
                UpdateWindowConstraints(window);

                // Get window sub parts
                Image icon = (Image)window.Template.FindName("IconApp", window);
                if (icon != null)
                {
                    string EntryAssembly = Assembly.GetEntryAssembly().GetName().Name;
                    string ExecutingAssembly = Assembly.GetExecutingAssembly().GetName().Name;
                    if (System.Configuration.ConfigurationManager.AppSettings["appicon"] == "")
                        icon.Source = BaseHelper.GetImageSourceFromResource(ExecutingAssembly, "/Resources/Icon256Bytes.png");
                    else
                        icon.Source = BaseHelper.GetImageSourceFromResource(EntryAssembly, "/Resources/" + System.Configuration.ConfigurationManager.AppSettings["appicon"]);
                }
                if (System.Configuration.ConfigurationManager.AppSettings["companyicon"] != "")
                {
                    Image iconComp = (Image)window.Template.FindName("IconCompany", window);
                    if (iconComp != null)
                    {
                        string EntryAssembly = Assembly.GetEntryAssembly().GetName().Name;
                        iconComp.Source = BaseHelper.GetImageSourceFromResource(EntryAssembly, "/Resources/" + System.Configuration.ConfigurationManager.AppSettings["companyicon"]);
                    }
                }
                Grid windowRoot = (Grid)window.Template.FindName("WindowRoot", window);
                Border windowFrame = (Border)window.Template.FindName("WindowFrame", window);
                Grid windowLayout = (Grid)window.Template.FindName("WindowLayout", window);

                Button btnMax = (Button)window.Template.FindName("btnMax", window);
                if (btnMax != null)
                {
                    if (window.WindowState == WindowState.Maximized)
                        btnMax.ToolTip = "Normalizar";
                    else btnMax.ToolTip = "Maximizar";
                }
            }
            catch { }
        }
        private void OnWindowLoaded(object sender, RoutedEventArgs e)
        {
            var window = (Window)((FrameworkElement)sender).TemplatedParent;
            if (window.Title == "Combinaciones de Teclas" || window.Title == "Login" || window.Title == "Acerca de ...")
            {
                if (window.Title == "Acerca de ...")
                {
                    Image icon = (Image)window.Template.FindName("IconApp", window);
                    icon.Visibility = Visibility.Hidden;
                    Image iconcomp = (Image)window.Template.FindName("IconCompany", window);
                    iconcomp.Visibility = Visibility.Hidden;
                }
                CustomControls.ccCboScreenResolutions cbo = (CustomControls.ccCboScreenResolutions)window.Template.FindName("cboScreenResolutions", window);
                if (cbo != null) cbo.Visibility = Visibility.Hidden;
                TextBlock txt = (TextBlock)window.Template.FindName("TitleWindow", window);
                txt.Margin = new Thickness(35, 5, 0, 0);
                Button btn = (Button)window.Template.FindName("btnLoc", window);
                if (btn != null) btn.Visibility = Visibility.Collapsed;
                btn = (Button)window.Template.FindName("btnMin", window);
                if (btn != null) btn.Visibility = Visibility.Collapsed;
                btn = (Button)window.Template.FindName("btnMax", window);
                if (btn != null) btn.Visibility = Visibility.Collapsed;
                btn = (Button)window.Template.FindName("btnKeys", window);
                if (btn != null) btn.Visibility = Visibility.Collapsed;
                btn = (Button)window.Template.FindName("btnClo", window);
                if (btn != null) btn.Visibility = window.Title == "Combinaciones de Teclas" ? Visibility.Visible : Visibility.Collapsed;
                string helpappbutton = System.Configuration.ConfigurationManager.AppSettings["HelpApp"].ToString().ToLower();
                btn = (Button)window.Template.FindName("btnHelpApp", window);
                if (btn != null)
                {
                    btn.Visibility = Visibility.Collapsed;
                }
            }
            // Update constraints.
            UpdateWindowConstraints(window);

            // Attach resizer
            //WindowResizer wr = new WindowResizer(window);
            //wr.addResizerRight((Rectangle)window.Template.FindName("rightSizeGrip", window));
            //wr.addResizerLeft((Rectangle)window.Template.FindName("leftSizeGrip", window));
            //wr.addResizerUp((Rectangle)window.Template.FindName("topSizeGrip", window));
            //wr.addResizerDown((Rectangle)window.Template.FindName("bottomSizeGrip", window));
            //wr.addResizerLeftUp((Rectangle)window.Template.FindName("topLeftSizeGrip", window));
            //wr.addResizerRightUp((Rectangle)window.Template.FindName("topRightSizeGrip", window));
            //wr.addResizerLeftDown((Rectangle)window.Template.FindName("bottomLeftSizeGrip", window));
            //wr.addResizerRightDown((Rectangle)window.Template.FindName("bottomRightSizeGrip", window));
        }
        private void OnBorderMouseMove(object sender, MouseEventArgs e)
        {
            var window = (Window)((FrameworkElement)sender).TemplatedParent;

            if (window != null)
            {
                if (e.LeftButton == MouseButtonState.Pressed && window.WindowState == WindowState.Maximized)
                {
                    Size maxSize = new Size(window.ActualWidth, window.ActualHeight);
                    Size resSize = window.RestoreBounds.Size;

                    double curX = e.GetPosition(window).X;
                    double curY = e.GetPosition(window).Y;

                    double newX = curX / maxSize.Width * resSize.Width;
                    double newY = curY;

                    window.WindowState = WindowState.Normal;

                    window.Left = curX - newX;
                    window.Top = curY - newY;
                    window.DragMove();
                }
            }
        }
        private void UpdateWindowConstraints(Window window)
        {
            if (window != null)
            {
                // Make sure we don't bump the max width and height of the desktop when maximized
                GridLength borderWidth = (GridLength)window.FindResource("BorderWidth");
                if (borderWidth != null)
                {
                    if (bcApplication.ScreenWorkAreaHeight == 0)
                    {
                        bcApplication.ScreenWorkAreaHeight = SystemParameters.WorkArea.Height;
                        bcApplication.ScreenWorkAreaWidth = SystemParameters.WorkArea.Width;
                    }
                    window.MaxHeight = bcApplication.ScreenWorkAreaHeight + borderWidth.Value * 2;
                    window.MaxWidth = bcApplication.ScreenWorkAreaWidth + borderWidth.Value * 2;
                }
            }
        }
        #endregion

        #region btnIcon
        private void btnIcon_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var window = (Wpf256.bcMainWindow)((FrameworkElement)sender).TemplatedParent;
                if (window.Title != "Login")
                {
                    About win = new About();
                    win.Owner = window;
                    win.ShowDialog();
                }
            }
            catch (Exception) { }
        }
        #endregion

        #region btnHelpApp
        private void btnHelpApp_Click(object sender, RoutedEventArgs e)
        {
            bcMainWindow Win = (Wpf256.bcMainWindow)((FrameworkElement)sender).TemplatedParent;
            if (Win != null)
            {
                foreach (Edl256.cmDocLink item in Win.ColDocLinks)
                {
                    if ((bool)bcApplication._oUserLog.DocAdmin || !String.IsNullOrEmpty(item.UrlAddress))
                    {
                        WinForm(item);
                    }
                }
            }
        }
        #endregion

        #region WinForm
        private WinBrowser navegador;
        private void WinForm(Edl256.cmDocLink WebDoc)
        {
            if (navegador == null || !navegador.IsLoaded)
            {
                navegador = new WinBrowser(null, WebDoc);
                navegador.Show();
            }
            PreviewWeb(navegador, WebDoc);
        }
        #endregion

        #region PreviewWeb
        private void PreviewWeb(WinBrowser win, Edl256.cmDocLink WebDoc)
        {
            try
            {
                win.TabWeb();
                foreach (TabControl tc in ControlsHelper.FindLogicalChildren<TabControl>(win))
                {
                    int i = 0;
                    foreach (Wpf256.CustomControls.bcTabWeb ti in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.bcTabWeb>(tc))
                    {
                        i++;
                        if (i == tc.Items.Count)
                        {
                            foreach (cnWebForm rv in ControlsHelper.FindLogicalChildren<cnWebForm>(ti))
                            {
                                rv.DataContext = WebDoc;
                                ti.Header = WebDoc.Header;
                                ti.WebDoc = WebDoc;
                                ti.Focusable = true;
                                ti.Focus();
                            }
                        }
                    }
                }
            }
            catch (Exception exCmd)
            {
                CustomControls.TaskDialog.ShowException("WEB " + WebDoc.Header, exCmd);
            }
        }
        #endregion
    }
}