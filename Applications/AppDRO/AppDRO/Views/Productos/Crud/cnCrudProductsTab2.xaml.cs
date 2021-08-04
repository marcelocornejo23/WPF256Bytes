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
    public partial class cnCrudProductsTab2 : UserControl
    {
        private EdlDRO.cmCrudProduct objDat;
        public cnCrudProductsTab2()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Wpf256.cnChildForm cnChild = Wpf256.ControlsHelper.FindParentcnChildForm(this);
            if (cnChild != null)
            {
                objDat = (EdlDRO.cmCrudProduct)cnChild._oEntContext;
                dtgProductCosts.ItemsSource = objDat.Costs;
                dtgProductPrice.ItemsSource = objDat.Price;
            }
        }
        #endregion

        #region btnUpdPrice
        private void btnUpdPrice_Click(object sender, RoutedEventArgs e)
        {
            if (objDat.AlfaBetaID != 0)
            {
                BrlDRO.brCrudProducts oBrl = new BrlDRO.brCrudProducts();
                try
                {
                    oBrl.GetProductPrice(objDat.Price, objDat.AlfaBetaID, Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion
    }
}
