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
    public class SliderNoDragUpdates : Slider
    {
        #region Dragging
        public bool IsDragging { get; protected set; }
        protected override void OnThumbDragCompleted(System.Windows.Controls.Primitives.DragCompletedEventArgs e)
        {
            IsDragging = false;
            base.OnThumbDragCompleted(e);

        }

        protected override void OnThumbDragStarted(System.Windows.Controls.Primitives.DragStartedEventArgs e)
        {
            IsDragging = true;
            base.OnThumbDragStarted(e);
        }

        protected override void OnValueChanged(double oldValue, double newValue)
        {
            if (!IsDragging)
            {
                base.OnValueChanged(oldValue, newValue);
            }
        }
        #endregion
    }

    public class ccSlider : Control
    {
        protected double _OriginalSize = 0;

        #region Properties
        public static DependencyProperty cntHeightProperty =
            DependencyProperty.Register("cntHeight", typeof(double), typeof(ccSlider),
            new UIPropertyMetadata(20.0));
        public double cntHeight
        {
            get { return (double)base.GetValue(cntHeightProperty); }
            set { SetValue(cntHeightProperty, value); }
        }
        public static DependencyProperty sliValueProperty =
            DependencyProperty.Register("sliValue", typeof(double), typeof(ccSlider),
            new UIPropertyMetadata(100.0));
        public double sliValue
        {
            get { return (double)base.GetValue(sliValueProperty); }
            set { SetValue(sliValueProperty, value); }
        }
        public static DependencyProperty sliWidthProperty =
            DependencyProperty.Register("sliWidth", typeof(double), typeof(ccSlider),
            new UIPropertyMetadata(75.0));
        public double sliWidth
        {
            get { return (double)base.GetValue(sliWidthProperty); }
            set { SetValue(sliWidthProperty, value); }
        }
        public static DependencyProperty sliMinimumProperty =
            DependencyProperty.Register("sliMinimum", typeof(double), typeof(ccSlider),
            new UIPropertyMetadata(0.0));
        public double sliMinimum
        {
            get { return (double)base.GetValue(sliMinimumProperty); }
            set { SetValue(sliMinimumProperty, value); }
        }
        public static DependencyProperty sliMaximumProperty =
            DependencyProperty.Register("sliMaximum", typeof(double), typeof(ccSlider),
            new UIPropertyMetadata(100.0));
        public double sliMaximum
        {
            get { return (double)base.GetValue(sliMaximumProperty); }
            set { SetValue(sliMaximumProperty, value); }
        }
        #endregion

        public ccSlider()
        {
            Loaded += OnLoaded;
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Slider sli = GetTemplateChild("sli") as Slider;
            if (sli != null)
            {
                sli.ValueChanged += new RoutedPropertyChangedEventHandler<double>(OnValueChanged);
            }
        }
        #endregion

        #region ValueChanged
        public virtual void OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) { }
        #endregion

        #region Template
        public override void OnApplyTemplate()
        {
            TextBlock tb1 = GetTemplateChild("tb1") as TextBlock;
            TextBlock tb2 = GetTemplateChild("tb2") as TextBlock;
            TextBlock tb3 = GetTemplateChild("tb3") as TextBlock;
            TextBox txt = GetTemplateChild("txt") as TextBox;
            Slider sli = GetTemplateChild("sli") as Slider;
            if (sli != null)
            {
                double cntWidth = sliWidth;
                if (tb1 != null)
                    cntWidth = cntWidth + tb1.Width;
                if (tb2 != null)
                    cntWidth = cntWidth + tb2.Width;
                if (tb3 != null)
                    cntWidth = cntWidth + tb3.Width;
                if (txt != null)
                    cntWidth = cntWidth + txt.Width;
                DockPanel dkp = GetTemplateChild("dkp") as DockPanel;
                if (dkp != null)
                    dkp.Width = cntWidth;
                sli.Width = sliWidth;
                sli.Minimum = sliMinimum;
                sli.Maximum = sliMaximum;
                sli.Value = sliValue;
            }
            base.OnApplyTemplate();
        }
        #endregion
    }

    public class ccSliderForm : ccSlider
    {
        public string FormID = "";
        public double Schange = 1;
        public double Sfactor = 1;

        public ccSliderForm()
        {
            Loaded += OnLoaded;
        }

        #region Loaded
        /// <summary>
        /// Se utiliza si deseo que un tipo de bcChilWindow 
        /// ucCrud, ucProc, uc Prom
        /// No tenga visible el control para redimensionar el tamaño
        /// por defecto Visible=true
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Visibility Visible = Visibility.Hidden;
            UserControl ucParentContainer = ControlsHelper.FindParentUserControl(this);
            var Con = (Wpf256.MdiContainer)ucParentContainer.FindName("cntMain");
            if (Con != null)
            {
                Slider sli = GetTemplateChild("sli") as Slider;
                if(sli!=null)
                    sli.Value = bcApplication._oUserLog.FormZoom;
                for (int i = 0; i < Con.Children.Count; i++)
                {
                    Wpf256.MdiChild mdiChild = Con.Children[i];
                    if (mdiChild is MdiForm)
                    {
                        if (mdiChild.FormID == FormID)
                        {
                            foreach (bcChildWindow chw in ControlsHelper.FindVisualChildren<bcChildWindow>(mdiChild))
                            {
                                if (chw.IsReSize) Visible = Visibility.Visible;
                                break;
                            }
                        }
                    }
                }
            }
            Visibility = Visible;
        }
        #endregion

        #region OnValueChanged
        public override void OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            ValueChanged("grdChildForm");
        }
        #endregion

        #region ValueChanged
        public void ValueChanged(string GrdReSize)
        {
            UserControl ucParentContainer = ControlsHelper.FindParentUserControl(this);
            var Con = (Wpf256.MdiContainer)ucParentContainer.FindName("cntMain");
            if (Con != null)
            {
                Slider sli = GetTemplateChild("sli") as Slider;
                Schange = sli.Value / 100;
                for (int i = 0; i < Con.Children.Count; i++)
                {
                    Wpf256.MdiChild mdiChild = Con.Children[i];
                    if (mdiChild is MdiForm)
                    {
                        if (mdiChild.FormID == FormID)
                        {
                            foreach (bcChildWindow chw in ControlsHelper.FindVisualChildren<bcChildWindow>(mdiChild))
                            {
                                chw.SChange = Schange;
                                Sfactor = GetSizeFactor(chw, Schange);
                                Grid grd = (Grid)chw.FindName("grdChildWindow");
                                if (grd != null)
                                {
                                    foreach (FrameworkElement chf in ControlsHelper.FindVisualChildren<FrameworkElement>(grd))
                                    {
                                        if (chf is cnChildForm || chf is cnDockForm)
                                        {
                                            Grid grf = (Grid)chf.FindName(GrdReSize);
                                            if (grf != null)
                                            {
                                                if (Sfactor != 1.0)
                                                {
                                                    ControlsHelper.ResizeContainer(grf, Sfactor);
                                                }
                                            }
                                            break;
                                        }
                                    }
                                }
                                break;
                            }
                            break;
                        }
                    }
                }
            }
        }
        #endregion

        #region GetSizeFactor
        private double GetSizeFactor(bcChildWindow chw, double sChange)
        {
            double sFactor = 0;
            Grid grd = (Grid)chw.FindName("grdChildWindow");
            if (grd != null)
            {
                string GrdReSize = "grdChildForm";
                foreach (FrameworkElement chf in ControlsHelper.FindVisualChildren<FrameworkElement>(grd))
                {
                    if (chf is cnChildForm || chf is cnDockForm)
                    {
                        string TabIndex = "";
                        TabControl tbc = (TabControl)chf.FindName("tabChildForm");
                        if (tbc != null)
                        {
                            TabIndex = tbc.SelectedIndex.ToString();
                        }
                        GrdReSize = GrdReSize + TabIndex;
                        Grid grf = (Grid)chf.FindName(GrdReSize);
                        if (grf != null)
                        {
                            //foreach (ccLblBase cc in ControlsHelper.FindLogicalChildren<ccBase>(grf))
                            foreach (ccLblBase cc in ControlsHelper.FindLogicalChildren<ccLblBase>(grf))
                            {
                                // agregue cc.key!=null porque sino en los comprobantes encontraba un cclbltexblock
                                // donde su originalheight=25 y actualheigh 80 por lo tanto distorsionaba el 
                                // calculo de sfactor y achicaba dejando muy pequeño al formulario
                                // el control que encontraba tenia key=null y de este modo lo saltero
                                if (cc.OriginalHeight != 0 & cc.ActualHeight != 0 & cc.Key!=null)
                                {
                                    double OriginalSize = cc.OriginalHeight;
                                    double ActualSize = cc.ActualHeight;
                                    double ChangeSize = OriginalSize * sChange;
                                    sFactor = ChangeSize / ActualSize;
                                    break;
                                }
                            }
                            if(sFactor==0)
                            {
                                foreach (FrameworkElement fe in ControlsHelper.FindVisualChildren<FrameworkElement>(grf))
                                {
                                    switch (fe.GetType().ToString())
                                    {
                                        case "Wpf256.CustomControls.ccDataGrid":
                                            CustomControls.ccDataGrid dtg = (CustomControls.ccDataGrid)fe;
                                            if (dtg.OriginalWidth != 0 & dtg.ActualWidth != 0)
                                            {
                                                double OriginalSize = dtg.OriginalWidth;
                                                double ActualSize = dtg.ActualWidth;
                                                double ChangeSize = OriginalSize * sChange;
                                                sFactor = ChangeSize / ActualSize;
                                            }
                                            break;
                                        case "Wpf256.CustomControls.ceDataGrid":
                                            CustomControls.ceDataGrid dte = (CustomControls.ceDataGrid)fe;
                                            if (dte.OriginalWidth != 0 & dte.ActualWidth != 0)
                                            {
                                                double OriginalSize = dte.OriginalWidth;
                                                double ActualSize = dte.ActualWidth;
                                                double ChangeSize = OriginalSize * sChange;
                                                sFactor = ChangeSize / ActualSize;
                                            }
                                            break;
                                        case "Wpf256.CustomControls.ccButton":
                                            CustomControls.ccButton btn = (CustomControls.ccButton)fe;
                                            if (btn.OriginalWidth != 0 & btn.ActualWidth != 0)
                                            {
                                                double OriginalSize = btn.OriginalWidth;
                                                double ActualSize = btn.ActualWidth;
                                                double ChangeSize = OriginalSize * sChange;
                                                sFactor = ChangeSize / ActualSize;
                                            }
                                            break;
                                    }
                                    if (sFactor != 0) break;
                                }
                            }
                        }
                        if (sFactor == 0) sFactor = sChange;
                        break;
                    }
                }
            }
            return sFactor;
        }
        #endregion
    }
}
