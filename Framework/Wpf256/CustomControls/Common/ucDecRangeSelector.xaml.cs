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

namespace Wpf256.CustomControls
{
    public partial class ucDecRangeSelector : UserControl
    {
        public ccLblTextBox txt;
        public Edl256.cmDecRange objCal;
        public Edl256.cmDecRange objDat;
        public ucDecRangeSelector()
        {
            DataContext = new Edl256.cmDecRange();
            InitializeComponent();
            objDat = (Edl256.cmDecRange)DataContext;
        }

        #region DecIni_ValueChanged
        private void DecIni_ValueChanged(object sender, RoutedEventArgs e)
        {
            objCal.DecIni = objDat.DecIni;

        }
        #endregion

        #region DecEnd_ValueChanged
        private void DecEnd_ValueChanged(object sender, RoutedEventArgs e)
        {
            objCal.DecEnd = objDat.DecEnd;
        }
        #endregion

        #region DecEnd_LostFocus
        private void DecEnd_LostFocus(object sender, RoutedEventArgs e)
        {
            if (objDat.DecEnd < objDat.DecIni)
            {
                CustomControls.TaskDialog.ShowWarning("EL VALOR FINAL, DEBE SER MAYOR AL VALOR INICIAL");
                objDat.DecEnd = objDat.DecIni;
                objCal.DecEnd = objDat.DecEnd;
            }
        }
        #endregion
    }
}
