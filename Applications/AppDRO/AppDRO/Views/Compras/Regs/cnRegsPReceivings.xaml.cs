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
    public partial class cnRegsPReceivings : Wpf256.cnRegs
    {
        EdlDRO.Compras.cmRegReceiving objReg;
        public cnRegsPReceivings()
        {
            _oEntContext = new EdlDRO.Compras.cmRegReceiving();
            EdlDRO.Compras.cmRegReceiving def = new EdlDRO.Compras.cmRegReceiving();
            Edl256.InpcHelper.ResetProperties(def);
            def.InvTypeID = 1;
            _oDefContext = def;
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlDRO.Compras.cmRegReceiving)_oEntContext;
            dtgProducts.ItemsSource = objReg.Products;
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
                btnSearch.IsEnabled = true;
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(false, false);
                }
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
            BrlDRO.Compras.brRegReceivings oBrl = new BrlDRO.Compras.brRegReceivings();
            try
            {
                pgbBegin(4);
                pgbUpdate(3);
                oBrl.GetRegReceivings(objReg, Wpf256.bcApplication._UserLog);
                if (objReg.Products.Count == 0)
                {
                    Wpf256.CustomControls.TaskDialog.Show("NO EXISTEN INGRESOS PENDIENTES DE CONTROL");
                }
                else
                {
                    btnSearch.IsEnabled = false;
                    Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                    if (chw != null)
                    {
                        Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                        ucr.btnEnabled(true, true);
                    }
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
            finally
            {
                pgbEnd();
            }
        }
        #endregion

        #region CheckBox_Events
        private void CheckBoxRetained_Events(object sender, RoutedEventArgs e)
        {
            int i = dtgProducts.SelectedIndex;
            if (i > -1)
            {
                if (objReg.Products[i].Retained)
                    objReg.Products[i].Controlled = false;
            }
        }
        private void CheckBoxControlled_Events(object sender, RoutedEventArgs e)
        {
            int i = dtgProducts.SelectedIndex;
            if (i > -1)
            {
                if (objReg.Products[i].Controlled)
                    objReg.Products[i].Retained = false;
            }
        }
        #endregion

        #region ValidBeginProcess
        public override string ValidBeginProcess()
        {
            string RetVal = "";
            if (objReg.SubQtyIng == 0 & objReg.SubQtyRet == 0)
                RetVal = "NO HA CONTROLADO O RETENIDO NINGUN INGRESO";
            return RetVal;
        }
        #endregion

        #region Process
        public override string Process()
        {
            int RetVal = 0;
            try
            {
                InitAfterProcess = true;
                pgbBegin(10);
                BrlDRO.Compras.brRegReceivings oBrl = new BrlDRO.Compras.brRegReceivings();
                RetVal = oBrl.UpdRegReceivings(objReg, Wpf256.bcApplication._UserLog);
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

        private void dtgProducts_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            int a = 1;
        }

        private void dtgProducts_MouseDown(object sender, MouseButtonEventArgs e)
        {
            int a = 1;
        }
    }
}

