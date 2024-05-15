using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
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

namespace AppDRO
{
    public partial class cnRegsPPricesCost : Wpf256.cnRegs
    {
        private int ScreenIndex = Wpf256.bcApplication.ScreenResolutionIndex;
        private double ScreenWidth = Wpf256.bcApplication.ScreenResolutions[Wpf256.bcApplication.ScreenResolutionIndex].WinWidth;
        private double dtgParentWidth = 0;
        private double pgbWidth = 0;
        EdlDRO.Compras.cmRegPricesCost objReg;
        public cnRegsPPricesCost()
        {
            _oEntContext = new EdlDRO.Compras.cmRegPricesCost();
            EdlDRO.Compras.cmRegPricesCost def = new EdlDRO.Compras.cmRegPricesCost();
            Edl256.InpcHelper.ResetProperties(def);
            def.Active = 1;
            def.Enabled = 1;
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
            dtgParent._Action = Wpf256.Forms.Action.Insert;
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
                CostDesc.IsEnabled = true;
                Active.IsEnabled = true;    
                Enabled.IsEnabled = true;   
                UCostCli.IsEnabled = true;  
                RelErpCli.IsEnabled = true; 
                UpdUPrice.IsEnabled = true;
                UpdLPrice.IsEnabled = true;
                UpdBaseCost.IsEnabled = true;
                UpdReplCost.IsEnabled = true;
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
                    DrugID.IsEnabled = false;
                    PTypeID.IsEnabled = false;
                    HTypeID.IsEnabled = false;
                    GroupID.IsEnabled = false;
                    CostDesc.IsEnabled = false;
                    Active.IsEnabled = false;
                    Enabled.IsEnabled = false;
                    UCostCli.IsEnabled = false;
                    RelErpCli.IsEnabled = false;
                    UpdUPrice.IsEnabled = false;
                    UpdLPrice.IsEnabled = false;
                    UpdBaseCost.IsEnabled = false;
                    UpdReplCost.IsEnabled = false;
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

        #region CheckIsCustom
        private void CheckBox_Events(object sender, RoutedEventArgs e)
        {
            CheckIsCustom();
        }
        private void dgCboUserLevels_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            CheckIsCustom();
        }
        private void dgCboTemplates_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            CheckIsCustom();
        }
        private void CheckIsCustom()
        {
            int i = dtgParent.SelectedIndex;
            if (i > -1)
            {

            }
        }
        #endregion
    }
}
