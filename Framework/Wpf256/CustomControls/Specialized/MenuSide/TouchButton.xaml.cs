using System;
using System.Collections.Generic;
using System.ComponentModel;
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

namespace Wpf256.CustomControls
{
    public partial class TouchButton : UserControl
    {
        public int MenuID;
        public int TemplateID;
        public string TemplateUserControl;
        public string IconName;
        public string PadName;
        public string SubMenu;
        public string Parameter;

        public TouchButton()
        {
            InitializeComponent();
        }

        #region MenuClick
        private void MenuClick()
        {
            bcMainWindow Win = Window.GetWindow(this) as bcMainWindow;
            if (Win != null)
            {
                var Men = (ucMenuTop)Win.FindName("ucMainMenu");
                if (Men != null)
                {
                    var Con = (Wpf256.MdiContainer)Men.FindName("cntMain");
                    if (Con != null)
                    {
                        ucMenuTop.MenuEvent(Con, Name.ToString(), PadName.ToString(),
                            txt.Text.ToString(), MenuID, TemplateID, TemplateUserControl,
                            IconName.ToString(), Parameter.ToString());
                    }
                }
            }
        }

        private void PadClick()
        {
            TouchMenu ucParent = ControlsHelper.FindParentTouchMenu(this);
            ucParent.Build(PadName, SubMenu);
        }

        private void IconMnu_Click(object sender, RoutedEventArgs e)
        {
            if (MenuID!=0)
                MenuClick();
            else
                PadClick();
        }
        #endregion
    }
}
