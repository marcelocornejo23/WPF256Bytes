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
using Wpf256;

namespace AppDRO
{
    public partial class cnTempSTenderDatCopy : UserControl
    {
        public cnTempSTenderDatCopy()
        {
            InitializeComponent();
        }

        private void ParametersValueChanged(object sender, RoutedEventArgs e)
        {
            cnINPC ucParent = Wpf256.ControlsHelper.FindParentcnINPC(this);
            if (ucParent != null)
            {
                cnDocsSTenders ucp = (cnDocsSTenders)ucParent;
                //ucp.SetdViewP();
                ucp.SetdViewD();
            }
        }
    }
}
