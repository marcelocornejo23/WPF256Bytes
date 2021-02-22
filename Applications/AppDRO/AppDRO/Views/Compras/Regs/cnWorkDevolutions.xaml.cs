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
            EdlDRO.Compras.cmRegPDevolution obj = (EdlDRO.Compras.cmRegPDevolution)this.DataContext;
            obj.CheckIsCustom();
        }
        private void CheckBox_Events(object sender, RoutedEventArgs e)
        {
            CheckIsCustom();
        }
        private void CheckIsCustom()
        {
            int i = dtgOrders.SelectedIndex;
            if (i > -1)
            {
                EdlDRO.Compras.cmRegPDevolution obj = (EdlDRO.Compras.cmRegPDevolution)this.DataContext;
                obj.dgOrders[i].Proc = !obj.dgOrders[i].Proc;
                EdlERP.dgEntityGroupUserAcc item = (EdlERP.dgEntityGroupUserAcc)obj.Profile.Where(x => x.GroupName == obj.Groups[i].GroupName & x.GroupID == obj.Groups[i].GroupID).First();
                if (obj.Groups[i].UnLocked != item.UnLocked ||
                    obj.Groups[i].Locked != item.Locked)
                    obj.Groups[i].IsCustom = true;
                else
                    obj.Groups[i].IsCustom = false;
                obj.CheckIsCustom();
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
