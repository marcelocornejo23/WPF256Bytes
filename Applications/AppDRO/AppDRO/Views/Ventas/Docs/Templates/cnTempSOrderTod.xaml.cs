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

namespace AppDRO
{
    public partial class cnTempSOrderTod : UserControl
    {
        public cnTempSOrderTod()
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
                EdlDRO.Ventas.cmDocSal objDoc = (EdlDRO.Ventas.cmDocSal)ucp.DataContext;
                if (objDoc != null)
                {
                    dtgInvAmount.ItemsSource = objDoc.InvAmount;
                    if (objDoc.InvAmount != null)
                    {
                        double HeaderHeight = 0;
                        var headersPresenter = Wpf256.ControlsHelper.FindVisualChild<DataGridColumnHeadersPresenter>(dtgInvAmount);
                        if (headersPresenter != null) HeaderHeight = headersPresenter.ActualHeight;
                        DataGridRow row = Wpf256.DataGridHelper.GetRow(dtgInvAmount, 0);
                        if (row != null) dtgInvAmount.Height = ((objDoc.InvAmount.Count-1) * row.ActualHeight) + (HeaderHeight*2);
                    }
                }
            }
        }
        #endregion
    }
}
