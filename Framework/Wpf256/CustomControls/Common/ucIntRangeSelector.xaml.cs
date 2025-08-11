using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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

        #region NumIni_ValueChanged
        private void NumIni_ValueChanged(object sender, RoutedEventArgs e)
        {
            objCal.NumIni = objDat.NumIni;
            var contexto = txt.DataContext;
            string fieldname = txt.Name;
            if (contexto != null)
            {
                var tipo = contexto.GetType(); 
                var propiedad = tipo.GetProperty(fieldname, BindingFlags.Public | BindingFlags.Instance);
                if (propiedad != null && propiedad.CanWrite)
                {
                    propiedad.SetValue(contexto, objCal.NumIni);
                }
            }
        }
        #endregion

        #region NumEnd_ValueChanged
        private void NumEnd_ValueChanged(object sender, RoutedEventArgs e)
        {
            objCal.NumEnd = objDat.NumEnd;
        }
        #endregion

        #region NumEnd_LostFocus
        private void NumEnd_LostFocus(object sender, RoutedEventArgs e)
        {
            if (objDat.NumEnd < objDat.NumIni)
            {
                CustomControls.TaskDialog.ShowWarning("EL VALOR FINAL, DEBE SER MAYOR AL VALOR INICIAL");
                objDat.NumEnd = objDat.NumIni;
                objCal.NumEnd = objDat.NumEnd;
            }
        }
        #endregion
    }
}
