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
            DependencyProperty.Register("cntViewEdit", typeof(string), typeof(ucDocViews), new UIPropertyMetadata(""));
        public string cntViewEdit
        {
            get { return (string)base.GetValue(cntViewEditProperty); }
            set { SetValue(cntViewEditProperty, value); }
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
                string stkName = "stkViewI";
                StackPanel stk = (StackPanel)ucParent.FindName(stkName);
                if (stk != null) stk.Visibility = Action == Forms.Action.Insert || Action == Forms.Action.Init || cntViewEdit == stkName ? Visibility.Visible : Visibility.Hidden;
                stkName = "stkViewR";
                stk = (StackPanel)ucParent.FindName(stkName);
                if (stk != null) stk.Visibility = Action == Forms.Action.Insert || Action == Forms.Action.Init || cntViewEdit == stkName ? Visibility.Visible : Visibility.Hidden;
                stkName = "stkViewP";
                stk = (StackPanel)ucParent.FindName(stkName);
                if (stk != null) stk.Visibility = Action == Forms.Action.Insert || Action == Forms.Action.Init || cntViewEdit == stkName ? Visibility.Visible : Visibility.Hidden;
                stkName = "stkViewL";
                stk = (StackPanel)ucParent.FindName(stkName);
                if (stk != null) stk.Visibility = Action == Forms.Action.Insert || Action == Forms.Action.Init || cntViewEdit == stkName ? Visibility.Visible : Visibility.Hidden;
                stkName = "stkViewS";
                stk = (StackPanel)ucParent.FindName(stkName);
                if (stk != null) stk.Visibility = Action == Forms.Action.Insert || Action == Forms.Action.Init || cntViewEdit == stkName ? Visibility.Visible : Visibility.Hidden;
            }
            // en vez de .Search debe ser .Query como hice en ucDocViewsLPrice o ucDocViewsTender
            btnViewP.Visibility = Action == Forms.Action.Search || Action == Forms.Action.Insert || Action == Forms.Action.Update || Action == Forms.Action.Init ? Visibility.Hidden : Visibility.Visible;
            btnViewL.Visibility = Action == Forms.Action.Search || Action == Forms.Action.Insert || Action == Forms.Action.Update || Action == Forms.Action.Init ? Visibility.Hidden : Visibility.Visible;
            btnViewS.Visibility = Action == Forms.Action.Search || Action == Forms.Action.Insert || Action == Forms.Action.Update || Action == Forms.Action.Init ? Visibility.Hidden : Visibility.Visible;
            btnViewR.Visibility = Action == Forms.Action.Search || Action == Forms.Action.Insert || Action == Forms.Action.Update || Action == Forms.Action.Init || !cntViewReg ? Visibility.Hidden : Visibility.Visible;
        }
        private void SetStkVisibility(string stkView)
        {
            cnChildToolBar ucParent = ControlsHelper.FindParentcnChildToolBar(this);
            if (ucParent != null)
            {
                string stkName = "stkViewI";
                StackPanel stk = (StackPanel)ucParent.FindName(stkName);
                if (stk != null) stk.Visibility = stkView == stkName ? Visibility.Visible : Visibility.Hidden;
                stkName = "stkViewR";
                stk = (StackPanel)ucParent.FindName(stkName);
                if (stk != null) stk.Visibility = stkView == stkName ? Visibility.Visible : Visibility.Hidden;
                stkName = "stkViewP";
                stk = (StackPanel)ucParent.FindName(stkName);
                if (stk != null) stk.Visibility = stkView == stkName ? Visibility.Visible : Visibility.Hidden;
                stkName = "stkViewL";
                stk = (StackPanel)ucParent.FindName(stkName);
                if (stk != null) stk.Visibility = stkView == stkName ? Visibility.Visible : Visibility.Hidden;
                stkName = "stkViewS";
                stk = (StackPanel)ucParent.FindName(stkName);
                if (stk != null) stk.Visibility = stkView == stkName ? Visibility.Visible : Visibility.Hidden;
            }
        }
        #endregion

        #region btnProdViewP
        private void btnProdViewP_Click(object sender, RoutedEventArgs e)
        {
            SetStkVisibility("stkViewP");
        }
        #endregion

        #region btnProdViewL
        private void btnProdViewL_Click(object sender, RoutedEventArgs e)
        {
            SetStkVisibility("stkViewL");
        }
        #endregion

        #region btnProdViewR
        private void btnProdViewR_Click(object sender, RoutedEventArgs e)
        {
            SetStkVisibility("stkViewR");
        }
        #endregion

        #region btnProdViewS
        private void btnProdViewS_Click(object sender, RoutedEventArgs e)
        {
            SetStkVisibility("stkViewS");
            cnChildToolBar ucParent = ControlsHelper.FindParentcnChildToolBar(this);
            if (ucParent != null)
            {
                ucParent.ItemDetailView("S");
            }
        }
        #endregion
    }
}
