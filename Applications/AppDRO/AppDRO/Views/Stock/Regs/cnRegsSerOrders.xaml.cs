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
    public partial class cnRegsSerOrders : Wpf256.cnRegs
    {
        EdlDRO.cmRegDestruction objReg;
        int _RemPto;
        int _RemCopies;
        int _RemCopDif;
        private bool SelItem = false;
        public cnRegsSerOrders()
        {
            _oEntContext = new EdlDRO.cmRegDestruction();
            EdlDRO.cmRegDestruction def = new EdlDRO.cmRegDestruction();
            Edl256.InpcHelper.ResetProperties(def);
            def.StockID = 1;
            def.NotDispatch = true;
            _oDefContext = def;
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlDRO.cmRegDestruction)_oEntContext;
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
            bool IsValid = true;
            if (!String.IsNullOrWhiteSpace(objReg.WorkNum))
            {
                if (objReg.WorkNum.Length != 13)
                {
                    Wpf256.CustomControls.TaskDialog.Show("EL NUMERO DE DEVOLUCION ES INCORRECTO");
                    objReg.WorkNum = "";
                    IsValid = false;
                }
            }
            if (IsValid)
            {
                BrlDRO.brRegDestructions oBrl = new BrlDRO.brRegDestructions();
                try
                {
                    pgbBegin(4);
                    pgbUpdate(3);
                    oBrl.GetWorkOrdersDes(objReg, objReg.WorkNum, objReg.StockID, Wpf256.bcApplication._UserLog);
                    if (objReg.DesOrders.Count == 0)
                    {
                        Wpf256.CustomControls.TaskDialog.Show("NO EXISTEN ENVIOS PENDIENTES DE DESTRUCCION");
                    }
                    else
                    {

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
            //dtgProducts.IsReadOnly = false;
            //dtgProducts.SelectedIndex = 0;
            //DataGridCell FirstCell = Wpf256.DataGridHelper.GetCell(dtgProducts, 0, 0);
            //if (FirstCell != null) FirstCell.Focus();
        }
        #endregion

        #region btnExit
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
            if (chw != null)
            {
                chw.Close();
            }
        }
        #endregion

        #region ValidBeginProcess
        public override string ValidBeginProcess()
        {
            string RetVal = "";
            //if (objReg.SubQtyFal != 0)
            //    RetVal = "TODAVIA FALTAN UNIDADES PARA COMPLETAR LA ORDEN DE TRABAJO";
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
                BrlDRO.brRegDestructions oBrl = new BrlDRO.brRegDestructions();
                RetVal = oBrl.UpdWorkOrdersDes(objReg, Wpf256.bcApplication._UserLog);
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

