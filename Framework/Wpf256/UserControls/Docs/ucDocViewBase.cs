using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Wpf256
{
    public class ucDocViewsBase : UserControl
    {
        #region Properties
        public static DependencyProperty cntViewDefProperty =
            DependencyProperty.Register("cntViewDef", typeof(string), typeof(ucDocViewsBase), new UIPropertyMetadata(""));
        public string cntViewDef
        {
            get { return (string)base.GetValue(cntViewDefProperty); }
            set { SetValue(cntViewDefProperty, value); }
        }
        public static DependencyProperty cntViewNewProperty =
            DependencyProperty.Register("cntViewNew", typeof(string), typeof(ucDocViewsBase), new UIPropertyMetadata(""));
        public string cntViewNew
        {
            get { return (string)base.GetValue(cntViewNewProperty); }
            set { SetValue(cntViewNewProperty, value); }
        }
        public static DependencyProperty cntViewUpdProperty =
            DependencyProperty.Register("cntViewUpd", typeof(string), typeof(ucDocViewsBase), new UIPropertyMetadata(""));
        public string cntViewUpd
        {
            get { return (string)base.GetValue(cntViewUpdProperty); }
            set { SetValue(cntViewUpdProperty, value); }
        }
        #endregion

        #region SetView
        public virtual void SetView(Forms.Action Action)
        {
            if (String.IsNullOrEmpty(cntViewUpd))
                cntViewUpd = cntViewDef;
            if (String.IsNullOrEmpty(cntViewNew))
                cntViewNew = cntViewDef;
            switch (Action)
            {
                case Forms.Action.Init:
                case Forms.Action.Search:
                case Forms.Action.Insert:
                    SetStkVisibility(Action, cntViewNew);
                    break;
                case Forms.Action.Update:
                    SetStkVisibility(Action, cntViewUpd);
                    break;
                default:
                    SetStkVisibility(Action, cntViewDef);
                    break;
            }
        }
        public void SetStkVisibility(Forms.Action Action, string stkView)
        {
            cnChildToolBar ucParent = ControlsHelper.FindParentcnChildToolBar(this);
            if (ucParent != null)
            {
                foreach (bcStackPanel stk in ControlsHelper.FindLogicalChildren<bcStackPanel>(ucParent))
                {
                    SetStk(Action, stkView, stk.Name);
                }
            }
        }

        private void SetStk(Forms.Action Action, string stkView, string stkName)
        {
            string btnSelected = stkName.Replace("stk", "btn");
            cnChildToolBar ucParent = ControlsHelper.FindParentcnChildToolBar(this);
            if (ucParent != null)
            {
                StackPanel stk = (StackPanel)ucParent.FindName(stkName);
                if (stk != null)
                {
                    stk.Visibility = stkView == stkName ? Visibility.Visible : Visibility.Hidden;
                    foreach (CustomControls.ccBtnView btn in ControlsHelper.FindLogicalChildren<CustomControls.ccBtnView>(stk))
                    {
                        btn.Visibility = Action == Forms.Action.Query ? Visibility.Visible : Visibility.Hidden;
                        btn.IsSelectedView = btn.Name == btnSelected ? true : false;
                    }
                }
            }
        }
        #endregion
    }

    public class bcStackPanel : StackPanel
    {

    }
}
