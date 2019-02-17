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

namespace Wpf256
{
    public partial class ucPanelSet : UserControl
    {
        public ucPanelSet()
        {
            InitializeComponent();
            grdMain.Height = bcApplication.MenuFlyHeight;
            grdMain.Width = bcApplication.MenuFlyWidthL - 10;
            cboThemes.valWidth = bcApplication.MenuFlyWidthL - 30;
        }
    }
}
