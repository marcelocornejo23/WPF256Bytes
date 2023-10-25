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
    public partial class cnCrudProductsTab3 : UserControl
    {
        private EdlDRO.cmCrudProduct objFra;
        private EdlDRO.cmCrudProduct objDat;
        public cnCrudProductsTab3()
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
                dtgProductPClip.ItemsSource = objDat.PClip;
            }
        }
        #endregion

        #region Units_ValueChanged
        private void Units_ValueChanged(object sender, RoutedEventArgs e)
        {
            Wpf256.cnChildForm cnChild = Wpf256.ControlsHelper.FindParentcnChildForm(this);
            if (cnChild != null)
            {
                cnCrudProducts cnCrud = (cnCrudProducts)cnChild;
                objFra = cnCrud.objFra;
            }
            if (objFra != null && objFra.ProductID == objDat.ProdFraID)
            {
                objDat.AverageCost = Math.Round(objFra.AverageCost * objDat.Units / objFra.Units, 2);
                objDat.LastCost = Math.Round(objFra.LastCost * objDat.Units / objFra.Units, 2);
                objDat.ReplCost = Math.Round(objFra.ReplCost * objDat.Units / objFra.Units, 2);
                objDat.UPrice = Math.Round(objFra.UPrice * objDat.Units / objFra.Units, 2);
                objDat.PUtiCost = objFra.PUtiCost;
                objDat.PAdjPrec = objFra.PAdjPrec;
                objDat.UPriceDate = objFra.UPriceDate;
            }
        }
        #endregion
    }
}
