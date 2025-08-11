using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Wpf256.CustomControls
{
    public partial class ucIntRangeSelector : UserControl
    {
        public ccLblTextBox txt;
        public Edl256.cmIntRange objCal;
        public Edl256.cmIntRange objDat;
        public ucIntRangeSelector()
        {
            DataContext = new Edl256.cmIntRange();
            InitializeComponent();
            objDat = (Edl256.cmIntRange)DataContext;
        }

        #region IntIni_ValueChanged
        private void IntIni_ValueChanged(object sender, RoutedEventArgs e)
        {
            objCal.IntIni = objDat.IntIni;
            
        }
        #endregion

        #region IntEnd_ValueChanged
        private void IntEnd_ValueChanged(object sender, RoutedEventArgs e)
        {
            objCal.IntEnd = objDat.IntEnd;
        }
        #endregion

        #region IntEnd_LostFocus
        private void IntEnd_LostFocus(object sender, RoutedEventArgs e)
        {
            if (objDat.IntEnd < objDat.IntIni)
            {
                CustomControls.TaskDialog.ShowWarning("EL VALOR FINAL, DEBE SER MAYOR AL VALOR INICIAL");
                objDat.IntEnd = objDat.IntIni;
                objCal.IntEnd = objDat.IntEnd;
            }
        }
        #endregion
    }
}
