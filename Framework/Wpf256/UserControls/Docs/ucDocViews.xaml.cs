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

namespace Wpf256
{
    public partial class ucDocViews : ucBasViews
    {
        #region Properties
        public static DependencyProperty cntViewEditProperty =
            DependencyProperty.Register("cntViewEdit", typeof(int), typeof(ucDocViews), new UIPropertyMetadata(3));
        public int cntViewEdit
        {
            get { return (int)base.GetValue(cntViewEditProperty); }
            set { SetValue(cntViewEditProperty, value); }
        }
        public static DependencyProperty cntViewSNTProperty =
            DependencyProperty.Register("cntViewSNT", typeof(bool), typeof(ucDocViews), new UIPropertyMetadata(true));
        public bool cntViewSNT
        {
            get { return (bool)base.GetValue(cntViewSNTProperty); }
            set { SetValue(cntViewSNTProperty, value); }
        }
        public static DependencyProperty cntViewRegProperty =
            DependencyProperty.Register("cntViewReg", typeof(bool), typeof(ucDocViews), new UIPropertyMetadata(true));
        public bool cntViewReg
        {
            get { return (bool)base.GetValue(cntViewRegProperty); }
            set { SetValue(cntViewRegProperty, value); }
        }
        #endregion
        public ucDocViews()
        {
            InitializeComponent();
        }

        #region SetView
        public override void SetView(Forms.Action Action)
        {
            cnChildToolBar ucParent = ControlsHelper.FindParentcnChildToolBar(this);
            if (ucParent != null)
            {
                StackPanel sp0 = (StackPanel)ucParent.FindName("stkView0");
                if (sp0 != null) sp0.Visibility = Action == Forms.Action.Insert || Action == Forms.Action.Init || cntViewEdit == 0 ? Visibility.Visible : Visibility.Hidden;
                StackPanel sp1 = (StackPanel)ucParent.FindName("stkViewP");
                if (sp1 != null) sp1.Visibility = Action == Forms.Action.Insert || Action == Forms.Action.Init || cntViewEdit != 1 ? Visibility.Hidden : Visibility.Visible;
                StackPanel sp2 = (StackPanel)ucParent.FindName("stkViewL");
                if (sp2 != null) sp2.Visibility = Action == Forms.Action.Insert || Action == Forms.Action.Init || cntViewEdit != 2 ? Visibility.Hidden : Visibility.Visible;
                StackPanel sp3 = (StackPanel)ucParent.FindName("stkViewR");
                if (sp3 != null) sp3.Visibility = Action == Forms.Action.Insert || Action == Forms.Action.Init || cntViewEdit != 3 ? Visibility.Hidden : Visibility.Visible;
                DataGrid dg0 = (DataGrid)ucParent.FindName("dtgDetail");
                if (dg0 != null) dg0.Visibility = Action == Forms.Action.Insert || Action == Forms.Action.Init || cntViewEdit == 0 ? Visibility.Visible : Visibility.Hidden;
                DataGrid dg1 = (DataGrid)ucParent.FindName("dtgDViewP");
                if (dg1 != null) dg1.Visibility = Action == Forms.Action.Insert || Action == Forms.Action.Init || cntViewEdit != 1 ? Visibility.Hidden : Visibility.Visible;
                DataGrid dg2 = (DataGrid)ucParent.FindName("dtgDViewL");
                if (dg2 != null) dg2.Visibility = Action == Forms.Action.Insert || Action == Forms.Action.Init || cntViewEdit != 2 ? Visibility.Hidden : Visibility.Visible;
                DataGrid dg3 = (DataGrid)ucParent.FindName("dtgDViewR");
                if (dg3 != null) dg3.Visibility = Action == Forms.Action.Insert || Action == Forms.Action.Init || cntViewEdit != 3 ? Visibility.Hidden : Visibility.Visible;
                StackPanel sp4 = (StackPanel)ucParent.FindName("stkViewS");
                if (sp4 != null) sp4.Visibility = Visibility.Hidden;
                DataGrid dg4 = (DataGrid)ucParent.FindName("dtgDViewS");
                if (dg4 != null) dg4.Visibility = Visibility.Hidden;
            }
            // en vez de .Search debe ser .Query como hice en ucDocViewsLPrice o ucDocViewsTender
            btnViewP.Visibility = Action == Forms.Action.Search || Action == Forms.Action.Insert || Action == Forms.Action.Update || Action == Forms.Action.Init ? Visibility.Hidden : Visibility.Visible;
            btnViewL.Visibility = Action == Forms.Action.Search || Action == Forms.Action.Insert || Action == Forms.Action.Update || Action == Forms.Action.Init ? Visibility.Hidden : Visibility.Visible;
            btnViewS.Visibility = Action == Forms.Action.Search || Action == Forms.Action.Insert || Action == Forms.Action.Update || Action == Forms.Action.Init ? Visibility.Hidden : Visibility.Visible;
            btnViewR.Visibility = Action == Forms.Action.Search || Action == Forms.Action.Insert || Action == Forms.Action.Update || Action == Forms.Action.Init || !cntViewReg ? Visibility.Hidden : Visibility.Visible;
            btnViewS.ToolTip = cntViewSNT ? "Vista de Trazabilidad" : "Vista de Series";
            btnViewS.Content = cntViewSNT ? "T" : "S";
        }
        #endregion

        #region btnProdViewP
        private void btnProdViewP_Click(object sender, RoutedEventArgs e)
        {
            cnChildToolBar ucParent = ControlsHelper.FindParentcnChildToolBar(this);
            if (ucParent != null)
            {
                StackPanel sp0 = (StackPanel)ucParent.FindName("stkView0");
                if (sp0 != null) sp0.Visibility = Visibility.Hidden;
                DataGrid dg0 = (DataGrid)ucParent.FindName("dtgDetail");
                if (dg0 != null) dg0.Visibility = Visibility.Visible;
                StackPanel sp1 = (StackPanel)ucParent.FindName("stkViewP");
                if (sp1 != null) sp1.Visibility = Visibility.Visible;
                DataGrid dg1 = (DataGrid)ucParent.FindName("dtgDViewP");
                if (dg1 != null) dg1.Visibility = Visibility.Visible;
                StackPanel sp2 = (StackPanel)ucParent.FindName("stkViewL");
                if (sp2 != null) sp2.Visibility = Visibility.Hidden;
                DataGrid dg2 = (DataGrid)ucParent.FindName("dtgDViewL");
                if (dg2 != null) dg2.Visibility = Visibility.Hidden;
                StackPanel sp3 = (StackPanel)ucParent.FindName("stkViewR");
                if (sp3 != null) sp3.Visibility = Visibility.Hidden;
                DataGrid dg3 = (DataGrid)ucParent.FindName("dtgDViewR");
                if (dg3 != null) dg3.Visibility = Visibility.Hidden;
                StackPanel sp4 = (StackPanel)ucParent.FindName("stkViewS");
                if (sp4 != null) sp4.Visibility = Visibility.Hidden;
                DataGrid dg4 = (DataGrid)ucParent.FindName("dtgDViewS");
                if (dg4 != null) dg4.Visibility = Visibility.Hidden;
                btnViewS.ToolTip = cntViewSNT ? "Vista de Trazabilidad" : "Vista de Series";
                btnViewS.Content = cntViewSNT ? "T" : "S";
            }
        }
        #endregion

        #region btnProdViewL
        private void btnProdViewL_Click(object sender, RoutedEventArgs e)
        {
            cnChildToolBar ucParent = ControlsHelper.FindParentcnChildToolBar(this);
            if (ucParent != null)
            {
                StackPanel sp0 = (StackPanel)ucParent.FindName("stkView0");
                if (sp0 != null) sp0.Visibility = Visibility.Hidden;
                DataGrid dg0 = (DataGrid)ucParent.FindName("dtgDetail");
                if (dg0 != null) dg0.Visibility = Visibility.Visible;
                StackPanel sp1 = (StackPanel)ucParent.FindName("stkViewP");
                if (sp1 != null) sp1.Visibility = Visibility.Hidden;
                DataGrid dg1 = (DataGrid)ucParent.FindName("dtgDViewP");
                if (dg1 != null) dg1.Visibility = Visibility.Hidden;
                StackPanel sp2 = (StackPanel)ucParent.FindName("stkViewL");
                if (sp2 != null) sp2.Visibility = Visibility.Visible;
                DataGrid dg2 = (DataGrid)ucParent.FindName("dtgDViewL");
                if (dg2 != null) dg2.Visibility = Visibility.Visible;
                StackPanel sp3 = (StackPanel)ucParent.FindName("stkViewR");
                if (sp3 != null) sp3.Visibility = Visibility.Hidden;
                DataGrid dg3 = (DataGrid)ucParent.FindName("dtgDViewR");
                if (dg3 != null) dg3.Visibility = Visibility.Hidden;
                StackPanel sp4 = (StackPanel)ucParent.FindName("stkViewS");
                if (sp4 != null) sp4.Visibility = Visibility.Hidden;
                DataGrid dg4 = (DataGrid)ucParent.FindName("dtgDViewS");
                if (dg4 != null) dg4.Visibility = Visibility.Hidden;
                btnViewS.ToolTip = cntViewSNT ? "Vista de Trazabilidad" : "Vista de Series";
                btnViewS.Content = cntViewSNT ? "T" : "S";
            }
        }
        #endregion

        #region btnProdViewR
        private void btnProdViewR_Click(object sender, RoutedEventArgs e)
        {
            cnChildToolBar ucParent = ControlsHelper.FindParentcnChildToolBar(this);
            if (ucParent != null)
            {
                StackPanel sp0 = (StackPanel)ucParent.FindName("stkView0");
                if (sp0 != null) sp0.Visibility = Visibility.Visible;
                DataGrid dg0 = (DataGrid)ucParent.FindName("dtgDetail");
                if (dg0 != null) dg0.Visibility = Visibility.Visible;
                StackPanel sp1 = (StackPanel)ucParent.FindName("stkViewP");
                if (sp1 != null) sp1.Visibility = Visibility.Hidden;
                DataGrid dg1 = (DataGrid)ucParent.FindName("dtgDViewP");
                if (dg1 != null) dg1.Visibility = Visibility.Hidden;
                StackPanel sp2 = (StackPanel)ucParent.FindName("stkViewL");
                if (sp2 != null) sp2.Visibility = Visibility.Hidden;
                DataGrid dg2 = (DataGrid)ucParent.FindName("dtgDViewL");
                if (dg2 != null) dg2.Visibility = Visibility.Hidden;
                StackPanel sp3 = (StackPanel)ucParent.FindName("stkViewR");
                if (sp3 != null) sp3.Visibility = Visibility.Visible;
                DataGrid dg3 = (DataGrid)ucParent.FindName("dtgDViewR");
                if (dg3 != null) dg3.Visibility = Visibility.Visible;
                StackPanel sp4 = (StackPanel)ucParent.FindName("stkViewS");
                if (sp4 != null) sp4.Visibility = Visibility.Hidden;
                DataGrid dg4 = (DataGrid)ucParent.FindName("dtgDViewS");
                if (dg4 != null) dg4.Visibility = Visibility.Hidden;
                btnViewS.ToolTip = cntViewSNT ? "Vista de Trazabilidad" : "Vista de Series";
                btnViewS.Content = cntViewSNT ? "T" : "S";
            }
        }
        #endregion

        #region btnProdViewS
        private void btnProdViewS_Click(object sender, RoutedEventArgs e)
        {
            cnChildToolBar ucParent = ControlsHelper.FindParentcnChildToolBar(this);
            if (ucParent != null)
            {
                StackPanel sp0 = (StackPanel)ucParent.FindName("stkView0");
                if (sp0 != null) sp0.Visibility = Visibility.Hidden;
                DataGrid dg0 = (DataGrid)ucParent.FindName("dtgDetail");
                if (dg0 != null) dg0.Visibility = Visibility.Visible;
                StackPanel sp1 = (StackPanel)ucParent.FindName("stkViewP");
                if (sp1 != null) sp1.Visibility = Visibility.Hidden;
                DataGrid dg1 = (DataGrid)ucParent.FindName("dtgDViewP");
                if (dg1 != null) dg1.Visibility = Visibility.Hidden;
                StackPanel sp2 = (StackPanel)ucParent.FindName("stkViewL");
                if (sp2 != null) sp2.Visibility = Visibility.Hidden;
                DataGrid dg2 = (DataGrid)ucParent.FindName("dtgDViewL");
                if (dg2 != null) dg2.Visibility = Visibility.Hidden;
                StackPanel sp3 = (StackPanel)ucParent.FindName("stkViewR");
                if (sp3 != null) sp3.Visibility = Visibility.Hidden;
                DataGrid dg3 = (DataGrid)ucParent.FindName("dtgDViewR");
                if (dg3 != null) dg3.Visibility = Visibility.Hidden;
                StackPanel sp4 = (StackPanel)ucParent.FindName("stkViewS");
                if (sp4 != null) sp4.Visibility = Visibility.Visible;
                DataGrid dg4 = (DataGrid)ucParent.FindName("dtgDViewS");
                if (dg4 != null) dg4.Visibility = Visibility.Visible;
                btnViewS.ToolTip = cntViewSNT ? "Vista de Trazabilidad" : "Vista de Series";
                btnViewS.Content = cntViewSNT ? "T" : "S";
                ucParent.ItemDetailView("S");
            }
        }
        #endregion
    }
}
