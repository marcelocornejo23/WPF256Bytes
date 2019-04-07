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

namespace AppERP
{
    public partial class cnDocsSPayDisc : Wpf256.cnPopup
    {
        public cnDocsSPayDisc()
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
                EdlERP.Deudores.cmDocPayments obj = (EdlERP.Deudores.cmDocPayments)ucp.DataContext;
                if (obj != null)
                {
                    this.DataContext = obj;
                    dtgDiscFinc.ItemsSource = obj.DiscFinc;
                }
            }
        }
        #endregion
    }
}
