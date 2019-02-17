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

namespace Wpf256.CustomControls
{
    public partial class TouchMenu : UserControl
    {
        public List<Edl256.edMenu> oEntities;
        private int ColumnMax = bcApplication.MenuTouchColumn;
        private string _PadName;
        private string _SubMenu;
        public TouchMenu()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region Build
        public void Build(string PadName, string SubMenu)
        {
            btnMenuBack.IsEnabled = PadName != "";
            _PadName = PadName;
            _SubMenu = SubMenu;
            grdButtons.RowDefinitions.Clear();
            grdButtons.RowDefinitions.Add(new RowDefinition());
            grdButtons.Children.Clear();
            var SortedList = new List<Edl256.edMenu>();
            if (PadName == "")
                SortedList = oEntities.Where(y => y.MenuID == 0 & y.Icon != "SubMenu").OrderBy(x => x.PadOrdNum).ThenBy(x => x.OrdNum).ToList();
            else
                SortedList = oEntities.Where(y => y.PadName == PadName & y.SubMenu == SubMenu & (y.MenuID != 0 || y.Icon == "SubMenu")).OrderBy(x => x.PadOrdNum).ThenBy(x => x.OrdNum).ToList();
            int ColumnNumber = -1;
            foreach (Edl256.edMenu oEntity in SortedList)
            {
                string MenuItemPadName = oEntity.PadName;
                MenuItemPadName = MenuItemPadName.Trim();
                string MenuItemName = oEntity.AssemblyName;
                MenuItemName = MenuItemName + '_' + oEntity.ParentControl.Trim();
                MenuItemName = MenuItemName + '_' + oEntity.UserControl.Trim();
                string MenuItemHeader = oEntity.MenuID == 0 ? oEntity.Header.ToUpper() : oEntity.Header;
                MenuItemHeader = MenuItemHeader.Trim();
                bool MenuItemIsEnabled = (bool)oEntity.IsEnabled;
                ColumnNumber++;
                if (ColumnNumber == ColumnMax)
                {
                    grdButtons.RowDefinitions.Add(new RowDefinition());
                    ColumnNumber = 0;
                }
                TouchButton thb = new TouchButton();
                string IconName = "iconDefault";
                if (oEntity.Icon.Trim() != "") IconName = "icon" + oEntity.Icon.Trim();
                var btn = thb.FindName("IconMnu") as CustomControls.bcMenuBtn;
                if (btn != null)
                {
                    if (oEntity.AssemblyName != "")
                        btn.IsEnabled = ControlsHelper.IsMenuEnabled(MenuItemName);
                    else
                    {
                        var PadMenuList = oEntities.Where(y => y.PadName == oEntity.PadName & y.MenuID != 0).ToList();
                        btn.IsEnabled = PadMenuList.Count > 0 ? true : false;
                    }
                    string str = Properties.Resources.ResourceManager.GetObject(IconName) as string;
                    btn.IconStyle = System.Windows.Media.Geometry.Parse(str);
                }
                thb.ToolTip = MenuItemHeader;
                var txt = thb.FindName("txt") as TextBlock;
                if (txt != null)
                {
                    txt.Text = MenuItemHeader;
                }
                thb.SetValue(Grid.ColumnProperty, ColumnNumber);
                thb.SetValue(Grid.RowProperty, grdButtons.RowDefinitions.Count - 1);
                thb.Name = MenuItemName;
                thb.MenuID = oEntity.MenuID;
                thb.TemplateID = oEntity.TemplateID;
                thb.Parameter = oEntity.Parameter;
                thb.IconName = IconName;
                thb.PadName = oEntity.PadName;
                thb.SubMenu = oEntity.Icon == "SubMenu" ? oEntity.Header : oEntity.SubMenu;
                grdButtons.Children.Add(thb);
            }
        }
        #endregion

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            for (int i = 0; i < bcApplication.MenuTouchColumn; i++)
            {
                grdButtons.ColumnDefinitions.Add(new ColumnDefinition());
            }
            Build("", "");
        }
        #endregion

        #region MenuBack
        private void btnMenuBack_Click(object sender, RoutedEventArgs e)
        {
            Build(_SubMenu != "" ? _PadName : "", "");
        }
        #endregion
    }
}
