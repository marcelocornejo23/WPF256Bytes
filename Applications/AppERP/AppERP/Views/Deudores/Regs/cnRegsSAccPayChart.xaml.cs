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
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace AppERP
{
    public partial class cnRegsSAccPayChart : Wpf256.cnPopup
    {
        public cnRegsSAccPayChart()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Wpf256.ucPopup ucp = Wpf256.ControlsHelper.FindParentucPopup(this);
            if (ucp != null)
            {
                //EdlERP.Deudores.cmAccountControl obj = (EdlERP.Deudores.cmAccountControl)ucp.DataContext;
                //if (obj != null)
                //{
                //    this.DataContext = obj;
                //    dtgImputaciones.ItemsSource = obj.ImputacionMensual;
                //}
            }
        }
        #endregion
    }
}
