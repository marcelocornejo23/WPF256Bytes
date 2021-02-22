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
    public partial class cnWorkDevolutions : UserControl
    {
        public cnWorkDevolutions()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.cmRegPDevolution obj = (EdlDRO.Compras.cmRegPDevolution)this.DataContext;
            dtgWorkOrders.ItemsSource = obj.dgWorkOrders;
            dtgOrders.ItemsSource = obj.dgOrders;
        }
        #endregion

        #region dtgOrders_MouseDoubleClick
        private void dtgOrders_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) & !(dep is DataGridCell) & !(dep is DataGridColumnHeader))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep == null)
                return;
            if (dep is DataGridColumnHeader)
            {
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                if (columnHeader.Content.ToString() == "SEL")
                {
                    EdlDRO.Compras.cmRegPDevolution obj = (EdlDRO.Compras.cmRegPDevolution)this.DataContext;
                    obj.OrdProc = !obj.OrdProc;
                    obj.dgOrders.ToList().ForEach(x => x.Proc = obj.OrdProc);
                    obj.SetCollections();
                }
            }
        }
        private void CheckBox_Events(object sender, RoutedEventArgs e)
        {
            int i = dtgOrders.SelectedIndex;
            if (i > -1)
            {
                EdlDRO.Compras.cmRegPDevolution obj = (EdlDRO.Compras.cmRegPDevolution)this.DataContext;
                obj.SetCollections();
            }
        }
        #endregion

        #region UpdDate
        public void Update()
        {
            dtgWorkOrders.SelectedIndex = -1;
            EdlDRO.Compras.cmRegPDevolution obj = (EdlDRO.Compras.cmRegPDevolution)this.DataContext;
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
