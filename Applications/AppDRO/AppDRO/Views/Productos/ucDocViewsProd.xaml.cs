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
    public partial class ucDocViewsProd : Wpf256.ucDocViewsBase
    {
        public ucDocViewsProd()
        {
            InitializeComponent();
        }

        #region btnProdViewP
        private void btnProdViewP_Click(object sender, RoutedEventArgs e)
        {
            SetStkVisibility(Wpf256.Forms.Action.Query, "stkViewP");
        }
        #endregion

        #region btnProdViewL
        private void btnProdViewL_Click(object sender, RoutedEventArgs e)
        {
            SetStkVisibility(Wpf256.Forms.Action.Query, "stkViewL");
        }
        #endregion

        #region btnProdViewS
        private void btnProdViewS_Click(object sender, RoutedEventArgs e)
        {
            SetStkVisibility(Wpf256.Forms.Action.Query, "stkViewS");
            Wpf256.cnChildToolBar ucParent = Wpf256.ControlsHelper.FindParentcnChildToolBar(this);
            if (ucParent != null)
            {
                ucParent.ItemDetailView("S");
            }
        }
        #endregion
    }
}
