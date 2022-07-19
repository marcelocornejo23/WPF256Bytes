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

namespace AppDRO
{
    public partial class cnGridPProdIng : UserControl
    {
        public cnGridPProdIng()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                Wpf256.cnChildForm cnChild = Wpf256.ControlsHelper.FindParentcnChildForm(this);
                if (cnChild != null)
                {

                }
            }
            catch { }
        }
    }
}
