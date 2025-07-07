using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Wpf256.CustomControls
{
    public class bcMenuItem : MenuItem
    {
        public int MenuID;
        public int TemplateID;
        public string IconName;
        public string PadName;
        public bool IsOpen;
        public string Parameter;

        public static DependencyProperty IconStyleProperty =
            DependencyProperty.Register("IconStyle", typeof(System.Windows.Media.Geometry), typeof(bcMenuItem));
        public System.Windows.Media.Geometry IconStyle
        {
            get { return (System.Windows.Media.Geometry)base.GetValue(IconStyleProperty); }
            set { SetValue(IconStyleProperty, value); }
        }
    }

    public class bcMenuBtn : Button
    {
        public static DependencyProperty IconStyleProperty =
            DependencyProperty.Register("IconStyle", typeof(System.Windows.Media.Geometry), typeof(bcMenuBtn));
        public System.Windows.Media.Geometry IconStyle
        {
            get { return (System.Windows.Media.Geometry)base.GetValue(IconStyleProperty); }
            set { SetValue(IconStyleProperty, value); }
        }

        public bcMenuBtn()
        {
            Click += OnClick;
        }

        #region btnDuplicate
        private void OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                UserControl uxParentContainer = ControlsHelper.FindParentUserControl(this);
                var Con = (Wpf256.MdiContainer)uxParentContainer.FindName("cntMain");
                if (Con != null)
                {
                    int index = 0, maxZindex = Panel.GetZIndex(Con.Children[0]);
                    for (int i = 0; i < Con.Children.Count; i++)
                    {
                        int zindex = Panel.GetZIndex(Con.Children[i]);
                        if (zindex > maxZindex)
                        {
                            maxZindex = zindex;
                            index = i;
                        }
                    }
                    var mdi = (Wpf256.MdiForm)Con.Children[index];
                    if (mdi != null)
                    {
                        string FormID = mdi.FormID;
                        string CtrlName = FormID.Substring(0, FormID.IndexOf('-'));
                        string IconName = mdi.IconName;
                        Wpf256.MdiChild mdiChild = Con.Children[index];
                        if (mdiChild is MdiForm)
                        {
                            string HelpKeywordIndex = mdiChild.HelpKeywordIndex;
                            string PadMenu = HelpKeywordIndex.Substring(0, HelpKeywordIndex.IndexOf("_") - 1);
                            foreach (bcChildWindow chw in ControlsHelper.FindVisualChildren<bcChildWindow>(mdiChild))
                            {
                                int MenuID = chw.MenuID;
                                string MenuHeader = chw.Title;
                                Grid grd = (Grid)chw.FindName("grdChildWindow");
                                if (grd != null)
                                {
                                    foreach (FrameworkElement chf in ControlsHelper.FindVisualChildren<FrameworkElement>(grd))
                                    {
                                        if (chf is cnChildForm)
                                        {
                                            cnChildForm cn = (cnChildForm)chf;
                                            ucMenuTop.MenuEvent(Con, CtrlName, PadMenu,
                                                MenuHeader, cn.MenuID, cn.TemplateID,
                                                IconName, cn.MenuParameter);
                                            break;
                                        }
                                    }
                                }
                                break;
                            }
                        }
                    }
                }
            }
            catch { }
        }
        #endregion
    }
}
