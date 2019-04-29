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
using System.Data;
using System.Drawing;
using System.Management;

namespace Wpf256.CustomControls
{
    public class MenuStackPanel : StackPanel
    {
        public UiTheme ButtonForeground;
    }

    public partial class MenuStack : UserControl
    {
        private bool OpenMenu = false;
        private List<Edl256.edMenu> oEntities;

        System.ComponentModel.BackgroundWorker MenuBuild = new System.ComponentModel.BackgroundWorker();
        /// <summary>
        /// EVENTOS EN BACKGROUND
        /// CORREIGIR PARA QUE EL EVENTO LOAD NO DEMORE LA APARICION DE MENUTOP
        /// </summary>
        public MenuStack()
        {
            Loaded += OnLoaded;
            InitializeComponent();
            MenuBuild.DoWork += new System.ComponentModel.DoWorkEventHandler(MenuBuild_DoWork);
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {

            Brl256.brMenu oBrl = new Brl256.brMenu();
            oEntities = oBrl.GetMenuFly(bcApplication._UserLog);
            if (oEntities.Count > 0) OpenMenu = oEntities[0].OpenMenu;
            MenuSide men = FindMenuSide(this);
            if (men != null)
            {
                var grd = (Grid)this.FindName("grdMenu");
                if (grd != null)
                {
                    if (!bcApplication.MenuTouchStyle)
                    {
                        CustomControls.MenuStackPanel spMenu = new MenuStackPanel();
                        spMenu.Orientation = Orientation.Vertical;
                        spMenu.FlowDirection = FlowDirection.RightToLeft;
                        spMenu.ButtonForeground = men.ButtonForeground;
                        MenuBuild.RunWorkerAsync(spMenu);
                        spMenu.Visibility = Visibility.Visible;
                        grd.Children.Add(spMenu);
                    }
                    else
                    {
                        CustomControls.TouchMenu ucMenu = new TouchMenu();
                        ucMenu.oEntities = oEntities;
                        grd.Children.Add(ucMenu);
                    }
                }
            }

            #region Permissions
            Wpf256.bcApplication._oPermissions.Clear();
            foreach (Edl256.edMenu oEntity in oEntities)
            {
                Edl256.edPermission oPermission = new Edl256.edPermission();
                oPermission.MenuID = oEntity.MenuID;
                oPermission.UserLevelID = oEntity.UserLevelID;
                oPermission.TemplateID = oEntity.TemplateID;
                oPermission.IsEnabledQ = oEntity.IsEnabled;
                oPermission.IsEnabledR = oEntity.IsEnabledR;
                oPermission.IsEnabledI = oEntity.IsEnabledI;
                oPermission.IsEnabledU = oEntity.IsEnabledU;
                oPermission.IsEnabledD = oEntity.IsEnabledD;
                oPermission.IsEnabledS = oEntity.IsEnabledS;
                oPermission.Attachments = oEntity.Attachments;
                Wpf256.bcApplication._oPermissions.Add(oPermission);
            }
            #endregion

            #region MenuTopClick
            bcApplication._Cascade = true;
            bcMainWindow Win = Window.GetWindow(this) as bcMainWindow;
            if (Win != null & !bcApplication.IsLoadMenu)
            {
                bcApplication.IsLoadMenu = true;
                var Men = (ucMenuTop)Win.FindName("ucMainMenu");
                if (Men != null)
                {
                    var Con = (Wpf256.MdiContainer)Men.FindName("cntMain");
                    if (Con != null)
                    {
                        var MenTop = (Menu)Con.FindName("MenuTop");
                        if (MenTop != null)
                        {
                            for (int i = MenTop.Items.Count - 1; i >= 0; i--)
                            {
                                CustomControls.bcMenuItem Mnu = (CustomControls.bcMenuItem)MenTop.Items[i];
                                if (Mnu.IsOpen)
                                {
                                    ucMenuTop.MenuEvent(Con, Mnu.Name.ToString(), Mnu.PadName.ToString(),
                                        Mnu.ToolTip.ToString(), Mnu.MenuID, Mnu.TemplateID, Mnu.
                                        IconName.ToString(), Mnu.Parameter);
                                }
                            }
                        }
                        Con.ResetPosition();
                    }
                    if (OpenMenu)
                    {
                        Men.btnMenuFly.ToClick();
                    }
                }
            }
            bcApplication._Cascade = false;
            #endregion

            #region KeyBindings
            try
            {
                Wpf256.bcApplication._oKeyBindings.Clear();
                List<Edl256.enKeyBinding> oKeyBindings = oBrl.GetKeyBindings(bcApplication._UserLog);
                Wpf256.bcApplication._oKeyBindings.AddRange(oKeyBindings.Where(x => x.WriteText != "").ToList());
            }
            catch { }
            #endregion

            #region FileTypesMenu
            try
            {
                Wpf256.bcApplication._oFileTypesMe.Clear();
                List<Edl256.edFileTypeMe> oFileTypesMe = oBrl.GetFileTypesMenu(bcApplication._UserLog);
                Wpf256.bcApplication._oFileTypesMe.AddRange(oFileTypesMe);
            }
            catch { }
            #endregion

            #region ReportViewer
            try
            {
                CrystalDecisions.CrystalReports.Engine.ReportClass cr = new CrystalDecisions.CrystalReports.Engine.ReportClass();
                cr.SetDataSource(new DataSet());
                SAPBusinessObjects.WPF.Viewer.CrystalReportsViewer rv = new SAPBusinessObjects.WPF.Viewer.CrystalReportsViewer();
                rv.ViewerCore.ReportSource = cr;
                rv = null;
                cr = null;
            }
            catch { }
            #endregion

            #region PDFPrinter
            string printerName = "PDFCreator";
            string query = string.Format("SELECT * from Win32_Printer WHERE Name LIKE '%{0}'", printerName);
            using (ManagementObjectSearcher searcher = new ManagementObjectSearcher(query))
            using (ManagementObjectCollection coll = searcher.Get())
            {
                foreach (ManagementObject printer in coll)
                {
                    bcApplication._PDFPrinterInstalled = printerName;
                    break;
                }
            }
            #endregion
        }

        #region MenuUsers_DoWork
        //private void MenuUsers_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        //{
        //    var Win = (bcMainWindow)e.Argument;
        //    bcApplication._Cascade = true;
        //    this.Dispatcher.Invoke(() =>
        //    {
        //        var Men = (ucMenuTop)Win.FindName("ucMainMenu");
        //        if (Men != null)
        //        {
        //            var Con = (Wpf256.MdiContainer)Men.FindName("cntMain");
        //            if (Con != null)
        //            {
        //                var MenTop = (Menu)Con.FindName("MenuTop");
        //                if (MenTop != null)
        //                {
        //                    for (int i = MenTop.Items.Count - 1; i >= 0; i--)
        //                    {
        //                        CustomControls.bcMenuItem Mnu = (CustomControls.bcMenuItem)MenTop.Items[i];
        //                        if (Mnu.IsOpen)
        //                        {
        //                            ucMenuTop.MenuEvent(Con, Mnu.Name.ToString(), Mnu.PadName.ToString(),
        //                                Mnu.ToolTip.ToString(), Mnu.MenuID, Mnu.TemplateID,
        //                                Mnu.IconName.ToString(), Mnu.Parameter);
        //                        }
        //                    }
        //                }
        //                Con.ResetPosition();
        //            }
        //        }
        //    });
        //    bcApplication._Cascade = false;
        //}
        #endregion

        #region MenuBuild_DoWork
        private void MenuBuild_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            var stk = (MenuStackPanel)e.Argument;
            var SortedList = oEntities.Where(y => y.Icon != "SubMenu").OrderBy(x => x.PadOrdNum).ThenBy(x => x.OrdNum).ToList();
            this.Dispatcher.Invoke(() =>
            {
                stk.Children.Clear();
                foreach (Edl256.edMenu oEntity in SortedList)
                {
                    string MenuItemPadName = oEntity.PadName;
                    MenuItemPadName = MenuItemPadName.Trim();
                    string MenuItemName = oEntity.AssemblyName;
                    MenuItemName = MenuItemName + '_' + oEntity.ParentControl.Trim();
                    MenuItemName = MenuItemName + '_' + oEntity.UserControl.Trim();
                    string MenuItemHeader = oEntity.Header;
                    MenuItemHeader = MenuItemHeader.Trim();
                    bool MenuItemIsEnabled = (bool)oEntity.IsEnabled;
                    MenuButton mi = new MenuButton();
                    mi.Name = MenuItemName;
                    mi.Text = MenuItemHeader;
                    mi.Theme = stk.ButtonForeground;
                    mi.IsEnabled = MenuItemIsEnabled;
                    mi.IsTabStop = false;
                    mi.IconName = "iconDefault";
                    if (oEntity.Icon.Trim() != "") mi.IconName = "icon" + oEntity.Icon.Trim();
                    mi.MenuID = oEntity.MenuID;
                    mi.TemplateID = oEntity.TemplateID;
                    mi.Parameter = oEntity.Parameter;
                    mi.PadName = oEntity.PadName;
                    var btn = mi.FindName("IconMnu") as CustomControls.bcMenuBtn;
                    if (btn != null)
                    {
                        // controla si el menu esta disponible, debe existir el usercontrol
                        if (btn.IsEnabled & oEntity.AssemblyName != "")
                            btn.IsEnabled = ControlsHelper.IsMenuEnabled(MenuItemName);
                        //
                        string str = Properties.Resources.ResourceManager.GetObject(mi.IconName) as string;
                        btn.IconStyle = System.Windows.Media.Geometry.Parse(str);
                    }
                    if (oEntity.AssemblyName == "")
                        stk.Children.Add(mi);
                    else
                    {
                        foreach (MenuButton MenuPad in stk.Children)
                        {
                            string MenuPadHeader = MenuPad.Text.ToString();
                            if (MenuPadHeader == MenuItemPadName)
                            {
                                MenuPad.Children.Add(mi);
                                break;
                            }
                        }
                    }
                }
            });

            //#region ReportViewer
            //try
            //{
            //    CrystalDecisions.CrystalReports.Engine.ReportClass cr = new CrystalDecisions.CrystalReports.Engine.ReportClass();
            //    cr.SetDataSource(new DataSet());
            //    SAPBusinessObjects.WPF.Viewer.CrystalReportsViewer rv = new SAPBusinessObjects.WPF.Viewer.CrystalReportsViewer();
            //    rv.ViewerCore.ReportSource = cr;
            //    rv = null;
            //    cr = null;
            //}
            //catch { }
            //#endregion

            //#region PDFPrinter
            //string printerName = "PDFCreator";
            //string query = string.Format("SELECT * from Win32_Printer WHERE Name LIKE '%{0}'", printerName);
            //using (ManagementObjectSearcher searcher = new ManagementObjectSearcher(query))
            //using (ManagementObjectCollection coll = searcher.Get())
            //{
            //    foreach (ManagementObject printer in coll)
            //    {
            //        bcApplication._PDFPrinterInstalled = printerName;
            //        break;
            //    }
            //}
            //#endregion
        }
        #endregion

        public static MenuSide FindMenuSide(DependencyObject child)
        {
            DependencyObject parent = VisualTreeHelper.GetParent(child);
            if (parent == null) return null;
            MenuSide parentUserControl = parent as MenuSide;
            if (parentUserControl != null)
                return parentUserControl;
            else
                return FindMenuSide(parent);
        }
    }
}