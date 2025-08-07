using System.Windows;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AppDRO
{
    public partial class ucDocViewsSProd : Wpf256.ucDocViewsBase
    {
        public ucDocViewsSProd()
        {
            InitializeComponent();
        }

        #region btnProdViewV
        private void btnProdViewN_Click(object sender, RoutedEventArgs e)
        {
            SetStkVisibility(Wpf256.Forms.Action.Query, "stkViewV");
        }
        #endregion

        #region btnProdViewR
        private void btnProdViewR_Click(object sender, RoutedEventArgs e)
        {
            SetStkVisibility(Wpf256.Forms.Action.Query, "stkViewR");
        }
        #endregion
    }
}
