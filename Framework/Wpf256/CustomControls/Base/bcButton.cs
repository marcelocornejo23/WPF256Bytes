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
}
