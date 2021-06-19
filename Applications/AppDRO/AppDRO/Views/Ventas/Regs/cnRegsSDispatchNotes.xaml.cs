using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Linq;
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
using Wpf256;

namespace AppDRO
{
    public partial class cnRegsSDispatchNotes : Wpf256.cnRegs
    {
        EdlDRO.Ventas.cmRegDispatchNote objReg;
        public cnRegsSDispatchNotes()
        {
            _oEntContext = new EdlDRO.Ventas.cmRegDispatchNote();
            EdlDRO.Ventas.cmRegDispatchNote def = new EdlDRO.Ventas.cmRegDispatchNote();
            Edl256.InpcHelper.ResetProperties(def);
            def.DateEnd = DateTime.Now;
            _oDefContext = def;
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlDRO.Ventas.cmRegDispatchNote)_oEntContext;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Init();
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                DateIni.IsEnabled = true;
                DateEnd.IsEnabled = true;
                InvTypeID.IsEnabled = true;
                CustomerID.IsEnabled = true;
                btnSearch.IsEnabled = true;
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(false, false);
                }
                dtgParent.ItemsSource = "";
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
            bool IsValid = false;

            DateIni.IsEnabled = false;
            DateEnd.IsEnabled = false;
            InvTypeID.IsEnabled = false;
            CustomerID.IsEnabled = false;
            btnSearch.IsEnabled = false;

            //if (objReg.ProductID == 0)
            //{
            //    Wpf256.CustomControls.TaskDialog.Show("DEBE ESPECIFICAR EL PRODUCTO");
            //}
            //else
            //{
            //    if (objReg.UnitPack < MinUnitPack)
            //    {
            //        Wpf256.CustomControls.TaskDialog.Show("LA CANTIDAD POR PACK DEBE SER MAYOR O IGUAL A " + MinUnitPack.ToString() + " UNIDADES");
            //    }
            //    else
            //    {
            //        IsValid = true;
            //    }
            //}
            //if (IsValid)
            //{
            //    if (String.IsNullOrEmpty(objReg.PrinterLab))
            //        PrinterLab.UpdList(PrinterLab.cboParameter);
            //    BrlDRO.brRegProdPacks oBrl = new BrlDRO.brRegProdPacks();
            //    try
            //    {
            //        btnBegin.IsEnabled = false;
            //        SerialID.IsEnabled = false;
            //        UnitPack.IsEnabled = false;
            //        Wpf256.CustomControls.TaskDialog.Show("SE GENERARAN PACKS CADA " + objReg.UnitPack.ToString() + " UNIDADES");
            //        BeginWorkOrder();
            //    }
            //    catch (Exception exCmd)
            //    {
            //        Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            //    }
            //}
        }
        #endregion

        #region BeginWorkOrder
        public void BeginWorkOrder()
        {
            Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
            if (chw != null)
            {
                Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                ucr.btnEnabled(true, true);
            }
            //dtgProducts.ItemsSource = objReg.Products;
        }
        #endregion

        #region dtgParent_MouseDoubleClick
        private void dtgParent_MouseDoubleClick(object sender, MouseButtonEventArgs e)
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
                if (columnHeader.Content.ToString() == "SEL")
                {
                    objReg.IsSelected = !objReg.IsSelected;
                }
            }
        }
        private void CheckBox_Events(object sender, RoutedEventArgs e)
        {

        }
        #endregion

        #region ValidBeginProcess
        public override string ValidBeginProcess()
        {
            string RetVal = "";
            //if (objReg.Products.Where(x => x.SerialPackID == 0 & x.SerialID != 0).ToList().Count == 0)
            //{
            //    RetVal = "NO EXISTEN SERIES PENDIENTES DE GRABACION";
            //}
            //else
            //{
            //    if (String.IsNullOrEmpty(RetVal))
            //    {
            //        if (objReg.Products.Where(x => x.SerialPackID == 0).Sum(x => x.Quantity) > 0)
            //            RetVal = "TODAVIA NO SE HA COMPLETADO EL PACK";
            //    }
            //}
            return RetVal;
        }
        #endregion

        #region Process
        public override string Process()
        {
            int RetVal = 0;
            try
            {
                InitAfterProcess = false;
                pgbBegin(10);
                BrlDRO.brRegProdPacks oBrl = new BrlDRO.brRegProdPacks();
                //RetVal = oBrl.UpdProdPacks(objReg, Wpf256.bcApplication._UserLog);
                pgbUpdate(5);
                pgbEnd();
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            return RetVal.ToString();
        }
        #endregion

        public override void Debug()
        {
        }
    }
}

