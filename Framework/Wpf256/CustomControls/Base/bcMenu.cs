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
    public class bcMenuItem : MenuItem
    {
        public int MenuID;
        public int TemplateID;
        public string TemplateUserControl;
        public string IconName;
        public string PadName;
        public bool IsOpen;
        public string Parameter;

        public static DependencyProperty IconStyleProperty =
            DependencyProperty.Register("IconStyle", typeof(System.Windows.Media.Geometry), typeof(bcMenuItem));
        public System.Windows.Media.Geometry IconStyle
        {
            get { return (System.Windows.Media.Geometry)base.GetValue(IconStyleProperty); }
            set { SetValue(IconStyleProperty, value); }
        }
    }

    public class bcMenuBtn : Button
    {
        public static DependencyProperty IconStyleProperty =
            DependencyProperty.Register("IconStyle", typeof(System.Windows.Media.Geometry), typeof(bcMenuBtn));
        public System.Windows.Media.Geometry IconStyle
        {
            get { return (System.Windows.Media.Geometry)base.GetValue(IconStyleProperty); }
            set { SetValue(IconStyleProperty, value); }
        }
    }
}
