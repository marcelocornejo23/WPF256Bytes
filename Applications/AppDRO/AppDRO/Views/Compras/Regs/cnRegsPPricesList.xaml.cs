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
    public partial class cnRegsPPricesList : Wpf256.cnRegs
    {
        private int ScreenIndex = Wpf256.bcApplication.ScreenResolutionIndex;
        private double ScreenWidth = Wpf256.bcApplication.ScreenResolutions[Wpf256.bcApplication.ScreenResolutionIndex].WinWidth;
        private bool ChgResolution = false;
        private double dtgParentWidth = 0;
        private double pgbWidth = 0;
        private double Col1Width = 270;
        private double Col2Width = 125;
        private double Col3Width = 186;
        EdlDRO.Compras.cmRegPricesList objReg;
        public cnRegsPPricesList()
        {
            _oEntContext = new EdlDRO.Compras.cmRegPricesList();
            EdlDRO.Compras.cmRegPricesList def = new EdlDRO.Compras.cmRegPricesList();
            Edl256.InpcHelper.ResetProperties(def);
            def.PListID = 1;
            _oDefContext = def;
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlDRO.Compras.cmRegPricesList)_oEntContext;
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
            SetResolution();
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
                //btnSearch.IsEnabled = true;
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
            if (objReg.LaboratoryID != 0 || objReg.DrugID != 0 || objReg.PTypeID != 0 ||
                objReg.HTypeID != 0 || objReg.GroupID != 0)
            {
                BrlDRO.Compras.brRegPricesList oBrl = new BrlDRO.Compras.brRegPricesList();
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
                        //btnSearch.IsEnabled = false;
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
            else
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("DEBE INGRESAR ALGUN PARAMETRO DE BUSQUEDA");
            }
        }
        #endregion

        #region Resolucion
        public override void SetResolution()
        {
            int ActScrIndex = Wpf256.bcApplication.ScreenResolutionIndex;
            double ActWidth = dtgParentWidth;
            double AdjWidth = 40;
            double MaxWidth = 36;
            double DtgWidth = dtgParent.Width;
            for (int i = 0; i < dtgParent.Columns.Count; i++)
            {
                if (dtgParent.Columns[i].Visibility == Visibility.Visible)
                    MaxWidth += dtgParent.Columns[i].ActualWidth;
            }
            if (ScreenWidth != Wpf256.bcApplication.ScreenResolutions[Wpf256.bcApplication.ScreenResolutionIndex].WinWidth & MaxWidth < ScreenWidth)
            {
                DtgWidth = ActWidth;
                Wpf256.bcApplication.ScreenResolutionIndex = ScreenIndex;
            }
            if (MaxWidth > ScreenWidth - AdjWidth)
            {
                if (ChgResolution)
                {
                    int index = 0;
                    for (int i = 0; i < Wpf256.bcApplication.ScreenResolutions.Count; i++)
                    {
                        if (Wpf256.bcApplication.ScreenResolutions[i].WinWidth >= MaxWidth + AdjWidth)
                        {
                            index = i;
                        }
                    }
                    Wpf256.bcApplication.ScreenResolutionIndex = index;
                }
                double ScrWidth = Wpf256.bcApplication.ScreenResolutions[Wpf256.bcApplication.ScreenResolutionIndex].WinWidth - AdjWidth;
                DtgWidth = MaxWidth < ScrWidth ? MaxWidth : ScrWidth;
            }
            else
            {
                if (MaxWidth > DtgWidth) DtgWidth = MaxWidth;
                else
                {
                    if (MaxWidth <= DtgWidth)
                        DtgWidth = MaxWidth > dtgParentWidth ? MaxWidth : dtgParentWidth;
                }
            }
            if (dtgParent.Width > MaxWidth)
            {
                double ColAdjWidth = Math.Round((dtgParent.Width - MaxWidth) / 3, 0);
                dtgParent.Columns[1].Width = Col1Width + ColAdjWidth;
                dtgParent.Columns[2].Width = Col2Width + ColAdjWidth;
                dtgParent.Columns[3].Width = Col3Width + dtgParentWidth - MaxWidth - ColAdjWidth - ColAdjWidth;
            }
            if (ActScrIndex != Wpf256.bcApplication.ScreenResolutionIndex)
            {
                Wpf256.bcMainWindow Win = Window.GetWindow(this) as Wpf256.bcMainWindow;
                Wpf256.ScreenHelper.SetWindowResolution(Win);
            }
            dtgParent.Width = DtgWidth;
            double pgbwidth = DtgWidth <= dtgParentWidth ? pgbWidth : pgbWidth + DtgWidth - dtgParentWidth;
            pgbSetWidth(pgbwidth);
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
                BrlDRO.Compras.brRegPricesList oBrl = new BrlDRO.Compras.brRegPricesList();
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
    }
}
