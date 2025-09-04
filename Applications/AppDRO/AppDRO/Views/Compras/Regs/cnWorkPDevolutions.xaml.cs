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
    public partial class cnWorkPDevolutions : UserControl
    {
        public cnWorkPDevolutions()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.cmRegDevolution obj = (EdlDRO.Compras.cmRegDevolution)this.DataContext;
            dtgWorkOrders.ItemsSource = obj.Devolutions;
            dtgOrders.ItemsSource = obj.Orders;
            Wpf256.ucPopup ucp = Wpf256.ControlsHelper.FindParentucPopup(this);
            if (ucp != null)
            {
                cnRegsPDevolutions cnReg = (cnRegsPDevolutions)ucp.ucParent;
                if (cnReg != null)
                {
                    btnCancel.IsEnabled = cnReg.btnSearch.IsEnabled ? false : !cnReg.dtgProducts.IsReadOnly;
                    btnProcess.IsEnabled = cnReg.btnSearch.IsEnabled ? false : !cnReg.dtgProducts.IsReadOnly;
                }
            }
            if (obj.Orders.Count == 1)
            {
                obj.Orders[0].Proc = true;
                obj.SetOrders();
            }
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
                    EdlDRO.Compras.cmRegDevolution obj = (EdlDRO.Compras.cmRegDevolution)this.DataContext;
                    obj.OrdProc = !obj.OrdProc;
                    obj.Orders.ToList().ForEach(x => x.Proc = obj.OrdProc);
                    obj.SetOrders();
                }
            }
        }
        #endregion

        #region dtgOrders_CheckBox
        private void dtgOrders_CheckBox(object sender, RoutedEventArgs e)
        {
            if (dtgOrders.SelectedIndex != -1)
            {
                EdlDRO.Compras.cmRegDevolution obj = (EdlDRO.Compras.cmRegDevolution)this.DataContext;
                obj.SetOrders();
            }
        }
        #endregion

        #region btnCancel
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Wpf256.ucPopup ucp = Wpf256.ControlsHelper.FindParentucPopup(this);
            if (ucp != null)
            {
                cnRegsPDevolutions cnReg = (cnRegsPDevolutions)ucp.ucParent;
                if (cnReg != null)
                {
                    Edl256.InpcHelper.ResetProperties(cnReg._oEntContext);
                    cnReg.Init();
                    ucp.Close();
                }
            }
        }
        #endregion

        #region btnProcess
        private void btnProcess_Click(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.cmRegDevolution obj = (EdlDRO.Compras.cmRegDevolution)this.DataContext;
            if (obj.Devolutions.Count == 0)
            {
                Wpf256.CustomControls.TaskDialog.Show("NO HA SELECCIONADO NINGUNA ORDEN");
                Wpf256.ucPopup ucp = Wpf256.ControlsHelper.FindParentucPopup(this);
                if (ucp != null)
                {
                    cnRegsPDevolutions cnReg = (cnRegsPDevolutions)ucp.ucParent;
                    if (cnReg != null)
                    {
                        cnReg.WorkOrdersExpand();
                    }
                }
            }
            else
            {
                Wpf256.ucPopup ucp = Wpf256.ControlsHelper.FindParentucPopup(this);
                if (ucp != null)
                {
                    cnRegsPDevolutions cnReg = (cnRegsPDevolutions)ucp.ucParent;
                    if (cnReg != null)
                    {
                        cnReg.pgbBegin(4);
                        cnReg.pgbUpdate(3);
                        cnReg.BeginWorkOrder();
                        cnReg.pgbEnd();
                        ucp.Close();
                    }
                }
            }
        }
        #endregion
    }
}
