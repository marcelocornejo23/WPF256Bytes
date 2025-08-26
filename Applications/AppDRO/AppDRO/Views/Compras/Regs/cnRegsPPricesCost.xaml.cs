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
    public partial class cnRegsPPricesCost : Wpf256.cnRegs
    {
        private int ScreenIndex = Wpf256.bcApplication.ScreenResolutionIndex;
        private double ScreenWidth = Wpf256.bcApplication.ScreenResolutions[Wpf256.bcApplication.ScreenResolutionIndex].WinWidth;
        private double dtgParentWidth = 0;
        private double pgbWidth = 0;
        private bool UpdateCost;
        EdlDRO.Compras.cmRegPricesCost objReg;
        public cnRegsPPricesCost()
        {
            _oEntContext = new EdlDRO.Compras.cmRegPricesCost();
            EdlDRO.Compras.cmRegPricesCost def = new EdlDRO.Compras.cmRegPricesCost();
            Edl256.InpcHelper.ResetProperties(def);
            def.Active = 1;
            def.Enabled = 1;
            def.DiscDrog = (decimal)31.03;
            _oDefContext = def;
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlDRO.Compras.cmRegPricesCost)_oEntContext;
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
            Init();
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                LaboratoryID.IsEnabled = true;
                DrugID.IsEnabled = true;
                PTypeID.IsEnabled = true;
                HTypeID.IsEnabled = true;
                GroupID.IsEnabled = true;
                CostDesc.IsEnabled = true;
                Active.IsEnabled = true;    
                Enabled.IsEnabled = true;   
                UCostCli.IsEnabled = true;
                ClipStock.IsEnabled = true;
                RelErpCli.IsEnabled = true; 
                UpdUPrice.IsEnabled = true;
                UpdLPrice.IsEnabled = true;
                UpdBaseCost.IsEnabled = true;
                UpdReplCost.IsEnabled = true;
                UpdReplCosN.IsEnabled = true;
                InPriceList.IsEnabled = true;
                ProductID.IsEnabled = true;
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
            if (objReg.ProductID == 0 & objReg.LaboratoryID == 0 & objReg.DrugID == 0 & objReg.PTypeID == 0 & objReg.HTypeID == 0
                & objReg.GroupID==0 & objReg.CostDesc==0 & objReg.ClipStock==0 & objReg.UCostCli==0
                & objReg.InPriceList==0 & objReg.RelErpCli==0 & objReg.UpdReplCost==0 & objReg.UpdReplCosN==0)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("DEBE INGRESAR ALGUN PARAMETRO DE BUSQUEDA");
            }
            else
            {
                UpdateCost = false;
                BrlDRO.Compras.brRegPricesCost oBrl = new BrlDRO.Compras.brRegPricesCost();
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
                        ProductID.IsEnabled = false;
                        DrugID.IsEnabled = false;
                        PTypeID.IsEnabled = false;
                        HTypeID.IsEnabled = false;
                        GroupID.IsEnabled = false;
                        CostDesc.IsEnabled = false;
                        Active.IsEnabled = false;
                        Enabled.IsEnabled = false;
                        UCostCli.IsEnabled = false;
                        ClipStock.IsEnabled = false;
                        RelErpCli.IsEnabled = false;
                        UpdUPrice.IsEnabled = false;
                        UpdLPrice.IsEnabled = false;
                        UpdBaseCost.IsEnabled = false;
                        UpdReplCost.IsEnabled = false;
                        UpdReplCosN.IsEnabled = false;
                        InPriceList.IsEnabled = false;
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
                BrlDRO.Compras.brRegPricesCost oBrl = new BrlDRO.Compras.brRegPricesCost();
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

        #region dtgParent_DataGridCellValue
        private void dtgParent_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            if (dtgParent.SelectedItem != null)
            {
                EdlDRO.Compras.dgPricesCostProduct item = (EdlDRO.Compras.dgPricesCostProduct)dtgParent.SelectedItem;
                if (!item.Active)
                {
                    item.UpdateCost = false;
                }
                objReg.UpdateCost(item, App._UserLog);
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
                if (IndexCol == 12)
                {
                    UpdateCost = !UpdateCost;
                    foreach  (EdlDRO.Compras.dgPricesCostProduct item in objReg.Products)
                    {
                        item.UpdateCost = !item.Active ? false : UpdateCost;
                        objReg.UpdateCost(item, App._UserLog);
                    }
                }
                else
                {
                    foreach (EdlDRO.Compras.dgPricesCostProduct item in objReg.Products)
                    {
                        switch(IndexCol)
                        {
                            case 25:
                                item.Active = Enabled;
                                break;
                            case 26:
                                item.Enabled = Enabled;
                                break;
                            case 27:
                                item.UpdUPrice = Enabled;
                                break;
                            case 28:
                                item.UpdLPrice = Enabled;
                                break;
                            case 29:
                                item.UpdBaseCost = Enabled;
                                break;
                            case 35:
                                item.Controlled = Enabled;
                                break;
                            case 36:
                                item.UpdReplCosN = Enabled;
                                break;
                        }
                    }
                }
            }
        }
        #endregion

        #region CheckIsCustom
        private void CheckBox_Events(object sender, RoutedEventArgs e)
        {
            if (dtgParent.SelectedItem != null)
            {
                EdlDRO.Compras.dgPricesCostProduct item = (EdlDRO.Compras.dgPricesCostProduct)dtgParent.SelectedItem;
                if (!item.Active)
                {
                    item.UpdateCost = false;
                }
                objReg.UpdateCost(item, App._UserLog);
            }
        }

        #endregion

        public override void Debug()
        {
        }
    }
}
