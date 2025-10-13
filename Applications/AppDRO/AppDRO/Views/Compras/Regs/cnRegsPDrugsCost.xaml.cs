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
    public partial class cnRegsPDrugsCost : Wpf256.cnRegs
    {
        private int ScreenIndex = Wpf256.bcApplication.ScreenResolutionIndex;
        private double ScreenWidth = Wpf256.bcApplication.ScreenResolutions[Wpf256.bcApplication.ScreenResolutionIndex].WinWidth;
        private double dtgParentWidth = 0;
        private double pgbWidth = 0;
        private bool UpdateCost;
        EdlDRO.Compras.cmRegDrugsCost objReg;
        public cnRegsPDrugsCost()
        {
            _oEntContext = new EdlDRO.Compras.cmRegDrugsCost();
            EdlDRO.Compras.cmRegDrugsCost def = new EdlDRO.Compras.cmRegDrugsCost();
            Edl256.InpcHelper.ResetProperties(def);
            def.Active = 1;
            def.Enabled = 1;
            _oDefContext = def;
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlDRO.Compras.cmRegDrugsCost)_oEntContext;
            dtgPliego.ItemsSource = objReg.Pliego;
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
                DrugID.IsEnabled = true;
                LaboratoryID.IsEnabled = true;
                GroupID.IsEnabled = true;
                HTypeID.IsEnabled = true;
                Active.IsEnabled = true;
                Enabled.IsEnabled = true;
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
            if (objReg.DrugID == 0 & objReg.MUnitID == 0 & objReg.DosageID == 0 & 
                objReg.LaboratoryID == 0 & objReg.HTypeID == 0 & objReg.GroupID == 0)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("DEBE INGRESAR ALGUN PARAMETRO DE BUSQUEDA");
            }
            else
            {
                UpdateCost = false;
                BrlDRO.Compras.brRegDrugsCost oBrl = new BrlDRO.Compras.brRegDrugsCost();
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
                        DrugID.IsEnabled = false;
                        LaboratoryID.IsEnabled = false;
                        GroupID.IsEnabled = false;
                        HTypeID.IsEnabled = false;
                        Active.IsEnabled = false;
                        Enabled.IsEnabled = false;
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
                BrlDRO.Compras.brRegDrugsCost oBrl = new BrlDRO.Compras.brRegDrugsCost();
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
                foreach (EdlDRO.Compras.dgDrugsCostProduct item in objReg.Products)
                {
                    switch (IndexCol)
                    {
                        case 10:
                            item.Marketed = Enabled;
                            break;
                        case 11:
                            item.QuoteReq = Enabled;
                            break;
                        case 12:
                            item.Active = Enabled;
                            break;
                        case 13:
                            item.Enabled = Enabled;
                            break;
                    }
                }
            }
        }
        #endregion

        #region dtgPliego_DataGridColumnEdit
        private void dtgPliego_DataGridColumnEdit(object sender, RoutedEventArgs e)
        {
            if (dtgPliego.SelectedIndex > -1)
            {
                DataGridRow row = Wpf256.DataGridHelper.GetRow(dtgPliego, dtgPliego.SelectedIndex);
                DataGridCell cell = Wpf256.DataGridHelper.GetCell(dtgPliego, row, 1);
                if (cell != null)
                {
                    cell.IsTabStop = dtgPliego.cboAlternativeSearch ? false : true;
                }
            }
        }
        #endregion

        #region CheckIsCustom
        private void CheckBox_Events(object sender, RoutedEventArgs e)
        {
            if (dtgParent.SelectedItem != null)
            {
                EdlDRO.Compras.dgDrugsCostProduct item = (EdlDRO.Compras.dgDrugsCostProduct)dtgParent.SelectedItem;
            }
        }

        #endregion

        public override void Debug()
        {
        }
    }
}
