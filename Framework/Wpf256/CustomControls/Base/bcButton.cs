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
using SAPBusinessObjects.WPF.Viewer;
using System.Reflection;

namespace Wpf256.CustomControls
{
    public class ccBtnView : Button
    {
        #region Properties
        public static DependencyProperty IsSelectedViewProperty =
            DependencyProperty.Register("IsSelectedView", typeof(bool), typeof(ccBtnView));
        public bool IsSelectedView
        {
            get { return (bool)base.GetValue(IsSelectedViewProperty); }
            set { SetValue(IsSelectedViewProperty, value); }
        }
        public static DependencyProperty UserLevelIDProperty =
            DependencyProperty.Register("UserLevelID", typeof(int), typeof(ccBtnView));
        public int UserLevelID
        {
            get { return (int)base.GetValue(UserLevelIDProperty); }
            set { SetValue(UserLevelIDProperty, value); }
        }
        #endregion
    }


    /// <summary>
    /// Este boton se utiliza con iconos de figuras geometricas
    /// En StylesToolBar se definen winToolBarStyle y btnToolBarStyle
    /// </summary>
    public class bcBtnPath : Button
    {
        #region Properties
        public static DependencyProperty PathStyleProperty =
            DependencyProperty.Register("PathStyle", typeof(string), typeof(bcBtnPath));
        public string PathStyle
        {
            get { return (string)base.GetValue(PathStyleProperty); }
            set { SetValue(PathStyleProperty, value); }
        }

        public static DependencyProperty IconNameProperty =
            DependencyProperty.Register("IconName", typeof(string), typeof(bcBtnPath));
        public string IconName
        {
            get { return (string)base.GetValue(IconNameProperty); }
            set { SetValue(IconNameProperty, value); }
        }
        #endregion

        public bcBtnPath()
        {
            Loaded += OnLoaded;
        }

        #region Events
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            SetPath(IconName, PathStyle);
        }

        /// <summary>
        /// Agrega el icono al boton
        /// </summary>
        /// <param name="iconname">nombre del icono guardado en el archivo de recursos</param>
        /// <param name="pathstyle">estilo definido en StylesToolBar</param>
        public void SetPath(string iconname, string pathstyle)
        {
            if (iconname != null & pathstyle != null)
            {
                foreach (Grid grd in ControlsHelper.FindVisualChildren<Grid>(this))
                {
                    Path pat = new Path();
                    string str = Properties.Resources.ResourceManager.GetObject(iconname) as string;
                    pat.Data = System.Windows.Media.Geometry.Parse(str);
                    Style sty = Application.Current.Resources[pathstyle] as Style;
                    pat.Style = sty;
                    grd.Children.Add(pat);
                    break;
                }
            }
        }

        /// <summary>
        /// Remueve el icono del boton
        /// Se utiliza por ejemplo en tbState donde se muestra un icono para activar
        /// y otro icono para desactivar, por lo tanto se debe remover el icono 
        /// existente para agregar el nuevo icono
        /// Este comportamiento se puede ver en el metodo tbStateRefresh de la
        /// clase cnCrud
        /// </summary>
        public void RemovePath()
        {
            foreach (Grid grd in ControlsHelper.FindVisualChildren<Grid>(this))
            {
                bool flag = false;
                int index = -1;
                foreach (FrameworkElement fe in ControlsHelper.FindVisualChildren<FrameworkElement>(grd))
                {
                    index++;
                    if (fe is Path)
                    {
                        flag = true;
                        break;
                    }
                }
                if (flag)
                {
                    grd.Children.RemoveAt(index);
                }
            }
        }
        #endregion
    }

    /// <summary>
    /// Se utiliza el ccLblButton
    /// </summary>
    public class bcButton : Button
    {
        public double OriginalWidth = 0;
        public double OriginalFont = 0;

        public bcButton()
        {
            SizeChanged += OnSizeChanged;
        }

        #region SizeChanged
        private void OnSizeChanged(object sender, SizeChangedEventArgs e)
        {
            try
            {
                Control tmp = sender as Control;
                if (OriginalWidth == 0 & e.PreviousSize.Width != 0)
                {
                    OriginalWidth = e.PreviousSize.Width;
                    OriginalFont = tmp.FontSize;
                }
                if (OriginalWidth != 0)
                {
                    double xchange = e.NewSize.Width / OriginalWidth;
                    tmp.FontSize = OriginalFont * xchange;
                }
            }
            catch (Exception oEx)
            {
                CustomControls.TaskDialog.ShowException("RESIZE ERROR BCBUTTON", oEx);
            }
        }
        #endregion
    }

    public class ccButton : Button
    {
        public double OriginalWidth = 0;
        public double OriginalFont = 0;
        public double OriginalLeft = 0;

        public ccButton()
        {
            SizeChanged += OnSizeChanged;
        }

        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            OriginalWidth = Width;
            OriginalFont = FontSize;
            OriginalLeft = Margin.Left;
        }
        #endregion

        #region SizeChanged
        private void OnSizeChanged(object sender, SizeChangedEventArgs e)
        {
            try
            {
                Control tmp = sender as Control;
                if (OriginalWidth == 0 & e.PreviousSize.Width != 0)
                {
                    OriginalWidth = e.PreviousSize.Width;
                    OriginalFont = tmp.FontSize;
                }
                if (OriginalWidth != 0)
                {
                    double xchange = e.NewSize.Width / OriginalWidth;
                    tmp.FontSize = OriginalFont * xchange;
                }
            }
            catch (Exception oEx)
            {
                CustomControls.TaskDialog.ShowException("RESIZE ERROR CCTEXTBLOCK", oEx);
            }
        }
        #endregion
    }

    #region btnMenu
    public class bcBtnMenu : bcBtnPath
    {
        public int MenuID = 0;
        public string _Assembly = "";
        public string _ParentControl = "";
        public string _UserControl = "";
        public string _PadMenu = "";
        public bcBtnMenu()
        {
            Click += OnClick;
            Loaded += OnLoaded;
        }

        #region Events
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            base.SetPath(IconName, PathStyle);
        }

        private void OnClick(object sender, RoutedEventArgs e)
        {
            Wpf256.bcMainWindow Win = Window.GetWindow(this) as Wpf256.bcMainWindow;
            if (Win != null)
            {
                var Men = (Wpf256.ucMenuTop)Win.FindName("ucMainMenu");
                if (Men != null)
                {
                    var Con = (Wpf256.MdiContainer)Men.FindName("cntMain");
                    if (Con != null)
                    {
                        string MenuHeader = this.ToolTip.ToString();
                        Type type = Type.GetType("Wpf256." + _ParentControl + ",Wpf256");
                        Type ctrl = Type.GetType(_Assembly + "." + _UserControl + "," + _Assembly);
                        //string FormID = _ParentControl + _UserControl + (bcApplication._OpenForms + 1).ToString();
                        string FormID = _Assembly + "_" + _ParentControl + "_" + _UserControl + "-" + (bcApplication._OpenForms + 1).ToString();
                        Wpf256.bcChildWindow ucChildWindow = (Wpf256.bcChildWindow)Activator.CreateInstance(type, true);
                        ucChildWindow.FormID = FormID;
                        ucChildWindow.MenuID = MenuID;
                        ucChildWindow.Title = MenuHeader;
                        if (ctrl != null)
                        {
                            Wpf256.cnChildForm cnChild = (Wpf256.cnChildForm)Activator.CreateInstance(ctrl);
                            cnChild.MenuID = MenuID;
                            cnChild.FormID = FormID;
                            cnChild.TemplateID = 0;
                            cnChild.MenuParameter = "";
                            cnChild.UserLevelID = bcApplication._oUserLog.UserID == 1 ? 1 : 3;
                            DockPanel stp = (DockPanel)ucChildWindow.FindName("dkpContainer");
                            if (stp != null)
                            {
                                stp.Children.Add(cnChild);
                            }
                        }
                        Con.Children.Add(new Wpf256.MdiForm
                        {
                            FormID = FormID,
                            Title = MenuHeader,
                            Content = ucChildWindow,
                            Width = double.NaN,
                            Height = double.NaN,
                            Resizable = false,
                            MaximizeBox = false,
                            IconName = IconName,
                            HelpKeywordIndex = _PadMenu + "_" + MenuHeader,
                        });
                    }
                }
            }
        }
        #endregion
    }
    #endregion

    #region ccBtnDataGrid
    public class ccBtnDataGrid: Button
    {
        #region Properties
        public static DependencyProperty ColumnProperty =
            DependencyProperty.Register("Column", typeof(int), typeof(ccBtnDataGrid), new UIPropertyMetadata(-1));
        public int Column
        {
            get { return (int)base.GetValue(ColumnProperty); }
            set { SetValue(ColumnProperty, value); }
        }
        #endregion

        #region RoutedEvents
        public static readonly RoutedEvent RunClickEvent = EventManager.RegisterRoutedEvent("RunClick", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccBtnDataGrid));
        public event RoutedEventHandler RunClick
        {
            add { AddHandler(RunClickEvent, value); }
            remove { RemoveHandler(RunClickEvent, value); }
        }
        #endregion
        public ccBtnDataGrid()
        {
            GotFocus += OnGotFocus;
            Click += OnClick;
            LostFocus += OnLostFocus;
        }

        #region Events
        private void OnGotFocus(object sender, RoutedEventArgs e)
        {
            RaiseEvent(new RoutedEventArgs(RunClickEvent));
        }

        private void OnClick(object sender, RoutedEventArgs e)
        {
            RaiseEvent(new RoutedEventArgs(RunClickEvent));
        }
        private void OnLostFocus(object sender, RoutedEventArgs e)
        {
            if (Column != -1)
            {
                Wpf256.CustomControls.bcDataGrid dgParent = Wpf256.ControlsHelper.FindParentbcDataGrid(this);
                if (dgParent != null)
                {
                    if (dgParent.SelectedIndex > -1)
                    {
                        DataGridRow row = Wpf256.DataGridHelper.GetRow(dgParent, dgParent.SelectedIndex);
                        if (row != null)
                        {
                            DataGridCell cell = Wpf256.DataGridHelper.GetCell(dgParent, row, Column);
                            if (cell != null)
                            {
                                cell.Focus();
                            }
                        }
                    }
                }
            }
        }
        #endregion
    }
    #endregion
}
