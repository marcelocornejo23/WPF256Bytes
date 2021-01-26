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
    public partial class cnDevsOrders : UserControl
    {
        public cnDevsOrders()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            EdlDRO.Ventas.cmRegWorkOrder obj = (EdlDRO.Ventas.cmRegWorkOrder)this.DataContext;
            dtgWorkOrders.ItemsSource = obj.dgWorkOrders;
            dtgOrders.ItemsSource = obj.dgOrders;
        }

        #region UpdDate
        public void Update()
        {
            dtgWorkOrders.SelectedIndex = -1;
            EdlDRO.Ventas.cmRegWorkOrder obj = (EdlDRO.Ventas.cmRegWorkOrder)this.DataContext;
            for (int i = 0; i < obj.dgWorkOrders.Count; i++)
            {
                if (obj.WorkID == obj.dgWorkOrders[i].WorkID)
                {
                    dtgWorkOrders.SelectedIndex = i;
                    break;
                }
            }
        }
        #endregion
    }
}
