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
    public partial class ucDocViewsPPrice : Wpf256.ucBasViews
    {
        #region Properties
        public static DependencyProperty cntViewEditProperty =
            DependencyProperty.Register("cntViewEdit", typeof(int), typeof(ucDocViewsPPrice), new UIPropertyMetadata(0));
        public int cntViewEdit
        {
            get { return (int)base.GetValue(cntViewEditProperty); }
            set { SetValue(cntViewEditProperty, value); }
        }
        #endregion
        public ucDocViewsPPrice()
        {
            InitializeComponent();
        }

        #region SetView
        public override void SetView(Wpf256.Forms.Action Action)
        {
            Wpf256.cnChildToolBar ucParent = Wpf256.ControlsHelper.FindParentcnChildToolBar(this);
            if (ucParent != null)
            {
                StackPanel sp = (StackPanel)ucParent.FindName("stkViewL");
                if (sp != null) sp.Visibility = Action == Wpf256.Forms.Action.Insert || Action == Wpf256.Forms.Action.Init || cntViewEdit == 0 ? Visibility.Visible : Visibility.Collapsed;
                sp = (StackPanel)ucParent.FindName("stkViewP");
                if (sp != null) sp.Visibility = Action == Wpf256.Forms.Action.Insert || Action == Wpf256.Forms.Action.Init || cntViewEdit != 1 ? Visibility.Collapsed : Visibility.Visible;


                DataGrid dg = (DataGrid)ucParent.FindName("dtgViewL");
                if (dg != null) dg.Visibility = Action == Wpf256.Forms.Action.Insert || Action == Wpf256.Forms.Action.Init || cntViewEdit == 0 ? Visibility.Visible : Visibility.Collapsed;
                dg = (DataGrid)ucParent.FindName("dtgViewP");
                if (dg != null) dg.Visibility = Action == Wpf256.Forms.Action.Insert || Action == Wpf256.Forms.Action.Init || cntViewEdit != 1 ? Visibility.Collapsed : Visibility.Visible;
            }
            btnViewL.Visibility = Action == Wpf256.Forms.Action.Query || Action == Wpf256.Forms.Action.Insert || Action == Wpf256.Forms.Action.Update ? Visibility.Visible : Visibility.Hidden;
            btnViewP.Visibility = Action == Wpf256.Forms.Action.Query || Action == Wpf256.Forms.Action.Insert || Action == Wpf256.Forms.Action.Update ? Visibility.Visible : Visibility.Hidden;
        }
        #endregion

        #region btnProdViewL
        private void btnProdViewL_Click(object sender, RoutedEventArgs e)
        {
            Wpf256.cnChildToolBar ucParent = Wpf256.ControlsHelper.FindParentcnChildToolBar(this);
            if (ucParent != null)
            {
                StackPanel sp = (StackPanel)ucParent.FindName("stkViewP");
                if (sp != null) sp.Visibility = Visibility.Collapsed;
                DataGrid dg = (DataGrid)ucParent.FindName("dtgViewP");
                if (dg != null) dg.Visibility = Visibility.Collapsed;

                sp = (StackPanel)ucParent.FindName("stkViewL");
                if (sp != null) sp.Visibility = Visibility.Visible;
                dg = (DataGrid)ucParent.FindName("dtgViewL");
                if (dg != null) dg.Visibility = Visibility.Visible;
            }
        }
        #endregion

        #region btnProdViewP
        private void btnProdViewP_Click(object sender, RoutedEventArgs e)
        {
            Wpf256.cnChildToolBar ucParent = Wpf256.ControlsHelper.FindParentcnChildToolBar(this);
            if (ucParent != null)
            {
                StackPanel sp = (StackPanel)ucParent.FindName("stkViewP");
                if (sp != null) sp.Visibility = Visibility.Visible;
                DataGrid dg = (DataGrid)ucParent.FindName("dtgViewP");
                if (dg != null) dg.Visibility = Visibility.Visible;

                sp = (StackPanel)ucParent.FindName("stkViewL");
                if (sp != null) sp.Visibility = Visibility.Collapsed;
                dg = (DataGrid)ucParent.FindName("dtgViewL");
                if (dg != null) dg.Visibility = Visibility.Collapsed;
            }
        }
        #endregion
    }
}
