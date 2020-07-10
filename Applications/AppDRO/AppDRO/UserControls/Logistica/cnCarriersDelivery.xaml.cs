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
    public partial class cnCarriersDelivery : Wpf256.ucDocExp
    {
        public cnCarriersDelivery()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (this.DataContext != null)
            {
                try
                {
                    EdlDRO.cmCarrierDelivery obj = (EdlDRO.cmCarrierDelivery)this.DataContext;
                    dtgDetail.ItemsSource = obj.Carriers;
                }
                catch { }
            }
        }
        #endregion

        #region Set
        public override void Set(bool Expand, string Param1, string Param2)
        {
            base.Set(Expand, Param1, Param2);
            dtgDetail.Height = Expand ? Convert.ToInt32(Param2) : Convert.ToInt32(Param1);
            dtgDetail.AllowDrop = true;
        }
        #endregion

        #region dtgDetail_MouseDoubleClick
        private void dtgDetail_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            try
            {
                Wpf256.CustomControls.bcDataGrid dtg = (Wpf256.CustomControls.bcDataGrid)sender;
                EdlDRO.dgDeliveryCarrier obj = (EdlDRO.dgDeliveryCarrier)dtg.CurrentItem;
                if (Wpf256.CustomControls.TaskDialog.ShowNoYes(obj.Active ? "DESEA DESACTIVAR ESTE REGISTRO" : "DESEA ACTIVAR ESTE REGISTRO") == MessageBoxResult.Yes)
                    obj.Active = !obj.Active;
            }
            catch { }
        }
        #endregion
    }
}
