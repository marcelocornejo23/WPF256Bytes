using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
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
    public partial class cnRegsPPricesProd : Wpf256.cnRegs
    {
        private int ScreenIndex = Wpf256.bcApplication.ScreenResolutionIndex;
        private double ScreenWidth = Wpf256.bcApplication.ScreenResolutions[Wpf256.bcApplication.ScreenResolutionIndex].WinWidth;
        private bool ChgResolution = false;
        private double dtgParentWidth = 0;
        private double pgbWidth = 0;
        private double Col1Width = 270;
        private double Col2Width = 125;
        private double Col3Width = 186;
        EdlDRO.Compras.cmRegPricesProd objReg;
        public cnRegsPPricesProd()
        {
            _oEntContext = new EdlDRO.Compras.cmRegPricesProd();
            EdlDRO.Compras.cmRegPricesProd def = new EdlDRO.Compras.cmRegPricesProd();
            Edl256.InpcHelper.ResetProperties(def);
            def.Active = 1;
            def.Enabled = 1;
            _oDefContext = def;
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlDRO.Compras.cmRegPricesProd)_oEntContext;
            dtgParent.ItemsSource = objReg.Products;
            dtgParent.NotReSize = true;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            ScreenIndex = Wpf256.bcApplication.ScreenResolutionIndex;
            ScreenWidth = Wpf256.bcApplication.ScreenResolutions[Wpf256.bcApplication.ScreenResolutionIndex].WinWidth;
            dtgParent.FormAction = Wpf256.Forms.Action.Insert;
            dtgParentWidth = dtgParent.Width;
            pgbWidth = pgbGetWidth();
            //SetResolution();
            Init();
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                //Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                //if (chw != null)
                //{
                //    chw._oPermission.IsEnabledI = false;
                //    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                //    ucr.SetButtons();
                //    ucr.btnEnabled(false, false);
                //}
                LaboratoryID.IsEnabled = true;
                DrugID.IsEnabled = true;
                PTypeID.IsEnabled = true;
                HTypeID.IsEnabled = true;
                GroupID.IsEnabled = true;
                btnSearch.IsEnabled = true;
                dtgParent.IsEnabled = false;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            BrlDRO.Compras.brRegPricesProd oBrl = new BrlDRO.Compras.brRegPricesProd();
            try
            {
                oBrl.GetProducts(objReg, Wpf256.bcApplication._UserLog);
                if (objReg.Products.Count == 0)
                    Wpf256.CustomControls.TaskDialog.ShowWarning("REGISTRO DE PRECIOS BASES", "NO EXISTEN PRODUCTOS");
                else
                {
                    Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                    if (chw != null)
                    {
                        Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                        ucr.btnEnabled(true, true);
                    }
                    LaboratoryID.IsEnabled = false;
                    PTypeID.IsEnabled = false;
                    btnSearch.IsEnabled = false;
                    dtgParent.IsEnabled = true;
                    dtgParent.SelectedIndex = 0;
                    DataGridCell FirstCell = Wpf256.DataGridHelper.GetCell(dtgParent, 0, 0);
                    if (FirstCell != null) FirstCell.Focus();
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region dtgParent_MouseClick
        private void dtgParent_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            dtgParent_MouseClick(e, false);
        }

        private void dtgParent_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            dtgParent_MouseClick(e, true);
        }

        private void dtgParent_MouseClick(MouseButtonEventArgs e, bool Enabled)
        {
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) & !(dep is DataGridCell) & !(dep is DataGridColumnHeader))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep == null)
                return;
            if (dep is DataGridColumnHeader)
            {
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                int IndexCol = columnHeader.DisplayIndex;
                foreach (EdlDRO.Compras.dgPricesProdProduct item in objReg.Products)
                {
                    switch (IndexCol)
                    {
                        case 20:
                            item.Discontinued = Enabled;
                            break;
                        case 21:
                            item.TempLack = Enabled;
                            break;
                        case 22:
                            item.AllowChg = Enabled;
                            break;
                        case 23:
                            item.AllowDev = Enabled;
                            break;
                        case 24:
                            item.Marketed = Enabled;
                            break;
                        case 25:
                            item.QuoteReq = Enabled;
                            break;
                        case 26:
                            item.InPriceList = Enabled;
                            break;
                        case 30:
                            item.Active = Enabled;
                            break;
                        case 31:
                            item.Enabled = Enabled;
                            break;
                    }
                }
            }
        }
        #endregion

        #region Process
        public override string Process()
        {
            string RetVal = "";
            try
            {
                pgbBegin(10);
                pgbUpdate(5);
                BrlDRO.Compras.brRegPricesProd oBrl = new BrlDRO.Compras.brRegPricesProd();
                RetVal = oBrl.UpdProducts(objReg, Wpf256.bcApplication._UserLog);
                pgbEnd();
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            return RetVal;
        }
        #endregion

        public override void Debug()
        {
        }
    }
}
