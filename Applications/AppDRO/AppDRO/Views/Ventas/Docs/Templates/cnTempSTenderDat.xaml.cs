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
    public partial class cnTempSTenderDat : UserControl
    {
        public cnTempSTenderDat()
        {
            InitializeComponent();
        }

        private void ParametersValueChanged(object sender, RoutedEventArgs e)
        {
            Wpf256.ucPopup ucp = Wpf256.ControlsHelper.FindParentucPopup(this);
            if (ucp != null)
            {
                UserControl usc = ucp.ucParent;
                cnDocsSTenders cnd = (cnDocsSTenders)usc;
                if (cnd != null)
                {
                    cnd.SetdViewP();
                    cnd.SetdViewD();
                }
            }
        }
    }
}
