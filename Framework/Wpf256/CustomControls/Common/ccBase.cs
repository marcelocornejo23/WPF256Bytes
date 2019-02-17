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
    public class ccBase : Control
    {
        #region Base Properties
        public static DependencyProperty cntTabOrderProperty =
            DependencyProperty.Register("cntTabOrder", typeof(Int16), typeof(ccBase));
        public Int16 cntTabOrder
        {
            get { return (Int16)base.GetValue(cntTabOrderProperty); }
            set { SetValue(cntTabOrderProperty, value); }
        }
        public static DependencyProperty cntIsEnabledProperty =
             DependencyProperty.Register("cntIsEnabled", typeof(bool), typeof(ccBase),
             new UIPropertyMetadata(true));
        public bool cntIsEnabled
        {
            get { return (bool)base.GetValue(cntIsEnabledProperty); }
            set { SetValue(cntIsEnabledProperty, value); }
        }
        public static DependencyProperty cntMarginProperty =
             DependencyProperty.Register("cntMargin", typeof(Thickness), typeof(ccBase), 
             new UIPropertyMetadata(new Thickness(-1, -1, -1, -1)));
        public Thickness cntMargin
        {
            get { return (Thickness)base.GetValue(cntMarginProperty); }
            set { SetValue(cntMarginProperty, value); }
        }
        #endregion

        static ccBase()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ccBase), new FrameworkPropertyMetadata(typeof(ccBase)));
        }
    }
}
