using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data;
using System.Drawing;

namespace Wpf256
{
    public partial class ucMenuTop : UserControl
    {
        public ucMenuTop()
        {
            InitializeComponent();
            Loaded += OnLoaded;
            ucPanel.Height = bcApplication.MenuFlyHeight - 64;
            var Con = (Wpf256.MdiContainer)this.FindName("cntMain");
            if (Con != null)
            {
                Con.Children.CollectionChanged += (o, e) => Menu_RefreshWindows();
            }
            //IMAGE BACKGROUND
            try
            {
                ImageBrush myBrush = new ImageBrush();
                myBrush.ImageSource =
                    new BitmapImage(new Uri(BaseUriHelper.GetBaseUri(this), "C:\\256Bytes\\Framework\\Wpf256\\Resources\\Images\\ImageBank\\XXbinarycode1.png"));
                Background = myBrush;
            }
            catch (Exception)
            {
                SetResourceReference(Grid.BackgroundProperty, "WindowBackgroundBrush");
            }
            //IMAGE BACKGROUND
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            ucPanel.panHeight = bcApplication.MenuFlyHeight;
            ucPanel.panWidth = bcApplication.MenuFlyWidthL + bcApplication.MenuFlyWidthR;
            ucPanel.panHeightAdjust = 65;
        }
        #endregion

        #region Menu Events
        private void Menu_Click(object sender, RoutedEventArgs e)
        {
            var Con = (Wpf256.MdiContainer)this.FindName("cntMain");
            if (Con != null)
            {
                CustomControls.bcMenuItem Mnu = (CustomControls.bcMenuItem)e.OriginalSource;
                MenuEvent(Con, Mnu.Name.ToString(), Mnu.PadName.ToString(),
                    Mnu.ToolTip.ToString(), Mnu.MenuID, 
                    Mnu.TemplateID, Mnu.IconName.ToString(), Mnu.Parameter);
            }
        }

        public static void MenuEvent(Wpf256.MdiContainer Con, string MenuName, 
            string PadMenu, string MenuHeader, int MenuID, 
            int TemplateID, string IconName, string Parameter)
        {
            try
            {
                switch (MenuHeader)
                {
                    case "Exit":
                        Wpf256.CustomControls.TaskDialog.Show("Salgo de la Aplicacion");
                        break;
                    default:
                        int sep1 = MenuName.IndexOf("_");
                        int sep2 = MenuName.LastIndexOf("_");
                        string Assembly = MenuName.Substring(0, sep1);
                        string ParentControl = MenuName.Substring(sep1 + 1, sep2 - sep1 - 1);
                        string UserControl = MenuName.Substring(sep2 + 1);
                        bool MenuOK = false;
                        Type ctrl = null;
                        Type type = null;
                        if (ParentControl == "None")
                        {
                            type = Type.GetType(Assembly + "." + UserControl + "," + Assembly);
                            if (type != null)
                                MenuOK = true;
                        }
                        else
                        {
                            type = Type.GetType("Wpf256." + ParentControl + ",Wpf256");
                            ctrl = Type.GetType(Assembly + "." + UserControl + "," + Assembly);
                            if (type != null & ctrl != null)
                                MenuOK = true;
                        }
                        if (MenuOK)
                        {
                            //string FormID = ParentControl + UserControl + (bcApplication._OpenForms + 1).ToString();
                            string FormID = Assembly + "_" + ParentControl + "_" + UserControl + "-" + (bcApplication._OpenForms + 1).ToString();
                            Wpf256.bcChildWindow ucChildWindow = (Wpf256.bcChildWindow)Activator.CreateInstance(type, true);
                            ucChildWindow.FormID = FormID;
                            ucChildWindow.MenuID = MenuID;
                            ucChildWindow.Title = MenuHeader;
                            if (ctrl != null)
                            {
                                Wpf256.cnChildForm cnChild = (Wpf256.cnChildForm)Activator.CreateInstance(ctrl);
                                cnChild.MenuID = MenuID;
                                cnChild.FormID = FormID;
                                cnChild.TemplateID = TemplateID;
                                cnChild.MenuParameter = Parameter;
                                cnChild.UserLevelID = bcApplication._oPermissions.Where(x => x.MenuID == MenuID).Select(x => x.UserLevelID).First();
                                DockPanel stp = (DockPanel)ucChildWindow.FindName("dkpContainer");
                                if (stp != null)
                                {
                                    stp.Children.Add(cnChild);
                                }
                            }
                            Con.Children.Add(new Wpf256.MdiForm
                            {
                                FormID = FormID,
                                Title = MenuHeader.Replace("Reportes de ", ""),
                                Content = ucChildWindow,
                                Width = double.NaN,    //hace que la ventana tenga propiedad width AUTO
                                Height = double.NaN,   //hace que la ventana tenga propiedad height AUTO     
                                Resizable = false,
                                MaximizeBox = false,
                                IconName = IconName,
                                HelpKeywordIndex = PadMenu + "_" + MenuHeader,
                            });
                        }
                        else Wpf256.CustomControls.TaskDialog.ShowWarning("EL FORMULARIO " + MenuHeader.ToUpper() + " NO SE ENCUENTRA DISPONIBLE");
                        break;
                }
            }
            catch (Exception exCmd)
            {
                CustomControls.TaskDialog.ShowWarning("ERROR AL INTENTAR ABRIR EL FORMULARIO "+MenuHeader.ToUpper(), exCmd.Message);
            }
        }
        #endregion

        #region Build
        public bool Build(string UserName)
        {
            bool Success = false;
            Brl256.brMenu oBrl = new Brl256.brMenu();
            List<Edl256.edMenu> oEntities = oBrl.GetMenuTop(UserName);
            var SortedList = oEntities.OrderBy(x => x.OrdNum).ToList();
            try
            {
                #region MenuTop
                var MenTop = (Menu)this.FindName("MenuTop");
                if (MenTop != null)
                {
                    MenTop.Items.Clear();
                    foreach (Edl256.edMenu oEntity in SortedList)
                    {
                        string MenuItemName = oEntity.AssemblyName.Replace('.', '-');
                        MenuItemName = MenuItemName + '_' + oEntity.ParentControl;
                        MenuItemName = MenuItemName + '_' + oEntity.UserControl;
                        string MenuItemHeader = oEntity.Header;
                        MenuItemHeader = MenuItemHeader.Trim();
                        bool MenuItemIsEnabled = (bool)oEntity.IsEnabled;
                        CustomControls.bcMenuItem mi = new CustomControls.bcMenuItem();
                        mi.Width = 30;
                        mi.Name = MenuItemName.Replace('-', '_'); 
                        mi.ToolTip = MenuItemHeader;
                        mi.IsEnabled = MenuItemIsEnabled;
                        mi.Parameter = oEntity.Parameter;

                        // controla si el menu esta disponible, debe existir el usercontrol
                        if (mi.IsEnabled & oEntity.AssemblyName != "")
                            mi.IsEnabled = ControlsHelper.IsMenuEnabled(MenuItemName);
                        //

                        mi.IconName = "iconDefault";
                        if (oEntity.Icon.Trim() != "") mi.IconName = "icon" + oEntity.Icon.Trim();
                        mi.MenuID = oEntity.MenuID;
                        mi.TemplateID = oEntity.TemplateID;
                        mi.PadName = oEntity.PadName.Trim();
                        mi.IsOpen = oEntity.IsOpen;
                        string str = Properties.Resources.ResourceManager.GetObject(mi.IconName) as string;
                        mi.IconStyle = System.Windows.Media.Geometry.Parse(str);
                        Style sty = Application.Current.Resources["iconMenuItemStyle"] as Style;
                        if (sty != null) mi.Style = sty;


                        //string iconStyle = "menuDefaultStyle";
                        //if (oEntity.Icon.Trim() != "") iconStyle = "menu" + oEntity.Icon.Trim() + "Style";
                        //Style sty = Application.Current.Resources[iconStyle] as Style;
                        //if (sty != null) mi.Style = sty;
                        //mi.MenuID = oEntity.MenuID;
                        //mi.TemplateID = oEntity.TemplateID;
                        //mi.IconStyle = iconStyle;

                        //UTILIZANDO ICONOS IMAGENES GUARDADOS COMO RECURSOS//
                        //if (oEntity.Icon.Trim() == "xxx")
                        //{
                        //    System.Windows.Controls.Image icon = new System.Windows.Controls.Image();
                        //    Bitmap img = Properties.Resources.ResourceManager.GetObject(oEntity.Icon.Trim()) as Bitmap;
                        //    icon.Source = ImageHelper.BitmapToImageSource(img);
                        //    if (icon != null)
                        //        mi.Icon = icon;
                        //}
                        //else
                        //{
                        //    System.Windows.Controls.Image icon = new System.Windows.Controls.Image();
                        //    icon.Source = ImageHelper.BitmapToImageSource(Wpf256.Properties.Resources.Default);
                        //    if (icon != null)
                        //        mi.Icon = icon;
                        //}

                        mi.Click += new RoutedEventHandler(Menu_Click);
                        MenTop.Items.Add(mi);
                        Success = true;
                    }
                    Menu_RefreshWindows();
                }
                #endregion
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            finally
            {
                oBrl = null;
            }
            return Success;
        }
        #endregion

        #region RefreshWindows
        void Menu_RefreshWindows()
        {
            var Con = (Wpf256.MdiContainer)this.FindName("cntMain");
            if (Con != null)
            {
                var pan = (UserControl)this.FindName("ucPanel");
                if (pan != null)
                {
                    var fly = (Wpf256.ucFlyout)pan.FindName("ucFlyout");
                    if (fly != null)
                    {
                        Grid grd = fly.Template.FindName("grdPanel", fly) as Grid;
                        if (grd != null)
                        {
                            foreach (Menu WindowsMenu in ControlsHelper.FindVisualChildren<Menu>(grd))
                            {
                                if (WindowsMenu.Name == "MenuWin")
                                {
                                    int Windows = 0;
                                    WindowsMenu.Items.Clear();
                                    MenuItem mi;
                                    for (int i = 0; i < Con.Children.Count; i++)
                                    {
                                        Wpf256.MdiChild child = Con.Children[i];
                                        if (child.Title != "Seleccione un Registro")
                                        {
                                            mi = new MenuItem { Header = child.Title };
                                            mi.Click += (o, e) => child.Focus();
                                            WindowsMenu.Items.Add(mi);
                                            Windows = Windows + 1;
                                        }
                                    }
                                    break;
                                }
                            }
                        }
                    }
                }
            }
        }
        #endregion
    }

    public class ccBtnMenu : Button
    {
        public ccBtnMenu()
        {
            Click += OnBtnMenuClick;
        }

        #region Events
        private void OnBtnMenuClick(object sender, RoutedEventArgs e)
        {
            ToClick();
        }

        public void ToClick()
        {
            bcMainWindow Win = Window.GetWindow(this) as bcMainWindow;
            if (Win != null)
            {
                var Men = (ucMenuTop)Win.FindName("ucMainMenu");
                if (Men != null)
                {
                    var ucPanel = (UserControl)Men.FindName("ucPanel");
                    if (ucPanel != null)
                    {
                        ucPanel.Height = bcApplication.PanelFlyHeight - 64;
                        var uc = (ucFlyout)ucPanel.FindName("ucFlyout");
                        if (uc != null)
                        {
                            //uc.Height = bcApplication.MenuFlyHeight;
                            string result = uc.ShowHide("T");
                        }
                    }
                }
            }
        }
        #endregion
    }

    public class ccBtnWindowCascade : CustomControls.bcBtnPath
    {
        public ccBtnWindowCascade()
        {
            Click += OnClick;
            Loaded += OnLoaded;
        }

        #region Events
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            base.SetPath(IconName, PathStyle);
        }

        private void OnClick(object sender, RoutedEventArgs e)
        {
            Wpf256.bcMainWindow Win = Window.GetWindow(this) as Wpf256.bcMainWindow;
            if (Win != null)
            {
                var Men = (Wpf256.ucMenuTop)Win.FindName("ucMainMenu");
                if (Men != null)
                {
                    var Con = (Wpf256.MdiContainer)Men.FindName("cntMain");
                    if (Con != null)
                    {
                        Con.MdiLayout = Wpf256.MdiLayout.Cascade;
                    }
                }
            }
        }
        #endregion
    }

    public class ccBtnWindowHorizontal : CustomControls.bcBtnPath
    {
        public ccBtnWindowHorizontal()
        {
            Click += OnClick;
            Loaded += OnLoaded;
        }

        #region Events
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            base.SetPath(IconName, PathStyle);
        }

        private void OnClick(object sender, RoutedEventArgs e)
        {
            Wpf256.bcMainWindow Win = Window.GetWindow(this) as Wpf256.bcMainWindow;
            if (Win != null)
            {
                var Men = (Wpf256.ucMenuTop)Win.FindName("ucMainMenu");
                if (Men != null)
                {
                    var Con = (Wpf256.MdiContainer)Men.FindName("cntMain");
                    if (Con != null)
                    {
                        Con.MdiLayout = Wpf256.MdiLayout.TileHorizontal;
                    }
                }
            }
        }
        #endregion
    }

    public class ccBtnWindowVertical : CustomControls.bcBtnPath
    {
        public ccBtnWindowVertical()
        {
            Click += OnClick;
            Loaded += OnLoaded;
        }

        #region Events
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            base.SetPath(IconName, PathStyle);
        }

        private void OnClick(object sender, RoutedEventArgs e)
        {
            Wpf256.bcMainWindow Win = Window.GetWindow(this) as Wpf256.bcMainWindow;
            if (Win != null)
            {
                var Men = (Wpf256.ucMenuTop)Win.FindName("ucMainMenu");
                if (Men != null)
                {
                    var Con = (Wpf256.MdiContainer)Men.FindName("cntMain");
                    if (Con != null)
                    {
                        Con.MdiLayout = Wpf256.MdiLayout.TileVertical;
                    }
                }
            }
        }
        #endregion
    }

    public class ccBtnWindowCloseAll : CustomControls.bcBtnPath
    {
        public ccBtnWindowCloseAll()
        {
            Click += OnClick;
            Loaded += OnLoaded;
        }

        #region Events
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            base.SetPath(IconName, PathStyle);
        }

        private void OnClick(object sender, RoutedEventArgs e)
        {
            Wpf256.bcMainWindow Win = Window.GetWindow(this) as Wpf256.bcMainWindow;
            if (Win != null)
            {
                var Men = (Wpf256.ucMenuTop)Win.FindName("ucMainMenu");
                if (Men != null)
                {
                    var Con = (Wpf256.MdiContainer)Men.FindName("cntMain");
                    if (Con != null)
                    {
                        Con.Children.Clear();
                    }
                }
            }
        }
        #endregion
    }

}
