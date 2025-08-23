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
using System.Threading;

namespace Wpf256.CustomControls
{
    #region bcProgressBar
    public class bcProgressBar : ProgressBar
    {
        public bcChildWindow chw;
        public double OriginalWidth = 0;
        public double OriginalFont = 0;
        public double OriginalLeft = 0;
        public Visibility hiddentype;

        public static DependencyProperty EndTypeProperty =
            DependencyProperty.Register("EndType", typeof(bool), typeof(bcProgressBar), new UIPropertyMetadata(true));
        public bool EndType
        {
            get { return (bool)GetValue(EndTypeProperty); }
            set { SetValue(EndTypeProperty, value); }
        }

        //Create a Delegate that matches the Signature of the ProgressBar's SetValue method
        private delegate void UpdateProgressBarDelegate(System.Windows.DependencyProperty dp, Object value);

        public void Begin(double Value)
        {
            chw = ControlsHelper.FindParentChildWindow(this);
            if (chw != null) 
            {
                foreach (Grid grd in ControlsHelper.FindLogicalChildren<Grid>(chw))
                {
                    if(grd.Name== "grdChildForm")
                    {
                        grd.IsEnabled = false;
                        break;
                    }
                }
            }
            //Configure the ProgressBar
            this.Visibility = Visibility.Visible;
            this.Minimum = 0;
            this.Maximum = Value; //short.MaxValue; 32767
            this.Value = 0;
            this.IsHitTestVisible = true; // Bloquea la interacción
        }

        public void End()
        {
            Visibility = hiddentype == Visibility.Collapsed ? Visibility.Collapsed : Visibility.Hidden;
            this.IsHitTestVisible = false; // Permite interacción norma
            if (chw != null)
            {
                if (chw._cts != null)
                    chw._cts.Dispose();
                foreach (Grid grd in ControlsHelper.FindLogicalChildren<Grid>(chw))
                {
                    if (grd.Name == "grdChildForm")
                    {
                        grd.IsEnabled = true;
                        break;
                    }
                }
            }
        }

        public void Update(double StepValue)
        {
            if (StepValue > Maximum)
            {
                if (EndType)
                    End();
            }
            else
            {
                //Create a new instance of our ProgressBar Delegate that points
                //  to the ProgressBar's SetValue method.
                UpdateProgressBarDelegate updatePbDelegate = new UpdateProgressBarDelegate(this.SetValue);

                //Tight Loop:  Loop until the ProgressBar.Value reaches the max
                double value = this.Value;
                do
                {
                    value += 1;

                    /*Update the Value of the ProgressBar:
                      1)  Pass the "updatePbDelegate" delegate that points to the ProgressBar1.SetValue method
                      2)  Set the DispatcherPriority to "Background"
                      3)  Pass an Object() Array containing the property to update (ProgressBar.ValueProperty) and the new value */
                    Dispatcher.Invoke(updatePbDelegate,
                        System.Windows.Threading.DispatcherPriority.Background,
                        new object[] { ProgressBar.ValueProperty, value });

                }
                while (this.Value != StepValue);
                if (this.Value >= this.Maximum & EndType)
                    End();
            }
        }
    }
    #endregion

    #region bgProgressBar
    public class bgProgressBar : ProgressBar
    {
        public double OriginalWidth = 0;
        public double OriginalFont = 0;

        public void Begin(double Value)
        {
            this.Visibility = Visibility.Visible;
            this.Minimum = 0;
            this.Maximum = Value; //short.MaxValue; 32767
            this.Value = 0;
        }

        public void End()
        {
            this.Visibility = Visibility.Collapsed;
        }

        public void Update(double StepValue)
        {
            this.Value = StepValue;
            if (this.Value >= this.Maximum)
                End();
        }
    }
    #endregion

    #region ccProgressBar
    public class ccProgressBar : bcProgressBar
    {
        #region Properties
        public static readonly DependencyProperty ShowCancelButtonProperty =
                DependencyProperty.Register(
                    nameof(ShowCancelButton),
                    typeof(bool),
                    typeof(ccProgressBar),
                    new PropertyMetadata(false));

        public bool ShowCancelButton
        {
            get => (bool)GetValue(ShowCancelButtonProperty);
            set => SetValue(ShowCancelButtonProperty, value);
        }

        public static DependencyProperty HiddenTypeProperty =
            DependencyProperty.Register("HiddenType", typeof(Visibility), typeof(ccProgressBar));
        public Visibility HiddenType
        {
            get { return (Visibility)GetValue(HiddenTypeProperty); }
            set { SetValue(HiddenTypeProperty, value); }
        }
        #endregion
        public ccProgressBar()
        {
            Loaded += OnLoaded;
            SizeChanged += OnSizeChanged;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Visibility = HiddenType;
            hiddentype = HiddenType;
            if (sender is ProgressBar pb &&
                    pb.Template.FindName("PART_CancelButton", pb) is Button cancelBtn)
            {
                cancelBtn.Click += (s, args) =>
                {
                    if (chw != null)
                        if (chw._cts != null && !chw._cts.IsCancellationRequested)
                            chw._cts.Cancel();
                };
            }
        }
        #endregion

        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            OriginalWidth = Width;
            OriginalFont = FontSize;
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
                    OriginalLeft = Margin.Left;
                }
                if (OriginalWidth != 0)
                {
                    double xchange = e.NewSize.Width / OriginalWidth;
                    tmp.FontSize = OriginalFont * xchange;
                }
            }
            catch (Exception oEx)
            {
                CustomControls.TaskDialog.ShowException("RESIZE ERROR BCPROGRESSBAR", oEx);
            }
        }
        #endregion
    }
    #endregion
}