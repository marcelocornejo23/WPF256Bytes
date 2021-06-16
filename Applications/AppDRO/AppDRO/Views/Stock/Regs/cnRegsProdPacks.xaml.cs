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
    public partial class cnRegsProdPacks : Wpf256.cnRegs
    {
        EdlDRO.cmRegProdPack objReg;
        private int MinUnitPack = 3;
        public cnRegsProdPacks()
        {
            _oEntContext = new EdlDRO.cmRegProdPack();
            EdlDRO.cmRegProdPack def = new EdlDRO.cmRegProdPack();
            Edl256.InpcHelper.ResetProperties(def);
            def.GenPack = true;
            _oDefContext = def;
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlDRO.cmRegProdPack)_oEntContext;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            dtgProducts._Action = Wpf256.Forms.Action.Insert;
            Init();
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                SerialID.IsEnabled = true;
                btnBegin.IsEnabled = true;
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(false, false);
                }
                dtgProducts.ItemsSource = "";
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region ReInit
        public override void ReInit()
        {
            Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
            if (chw != null)
            {
                Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                ucr.btnEnabled(true, true);
            }
        }
        #endregion

        #region SerialID_HandlerValueChanged
        private void SerialID_HandlerValueChanged(object sender, RoutedEventArgs e)
        {
            objReg.ProductID = SerialID.oProdSerial.ProductID;
            objReg.ProductName = SerialID.oProdSerial.ProductName;
            objReg.Detail = SerialID.oProdSerial.Detail;
            objReg.BatchID = SerialID.oProdSerial.BatchID;
            objReg.Batch = SerialID.oProdSerial.BatchName;
            objReg.VtoDate = SerialID.oProdSerial.VtoDate;
            objReg.LaboratoryName = SerialID.oProdSerial.LaboratoryName;
            objReg.StockID = SerialID.oProdSerial.StockID;
            objReg.WarehID = SerialID.oProdSerial.WarehID;
            objReg.UnitPack = SerialID.oProdSerial.UnitPack;
            UnitPack.IsEnabled = objReg.ProductID == 0 ? false : true;
        }
        #endregion

        #region btnBegin
        private void btnBegin_Click(object sender, RoutedEventArgs e)
        {
            bool IsValid = false;
            if (objReg.ProductID == 0)
            {
                Wpf256.CustomControls.TaskDialog.Show("DEBE ESPECIFICAR EL PRODUCTO");
            }
            else
            {
                if (objReg.UnitPack < MinUnitPack)
                {
                    Wpf256.CustomControls.TaskDialog.Show("LA CANTIDAD POR PACK DEBE SER MAYOR O IGUAL A " + MinUnitPack.ToString() + " UNIDADES");
                }
                else
                {
                    IsValid = true;
                }
            }
            if (IsValid)
            {
                if (String.IsNullOrEmpty(objReg.PrinterLab))
                    PrinterLab.UpdList(PrinterLab.cboParameter);
                BrlDRO.brRegProdPacks oBrl = new BrlDRO.brRegProdPacks();
                try
                {
                    btnBegin.IsEnabled = false;
                    SerialID.IsEnabled = false;
                    UnitPack.IsEnabled = false;
                    Wpf256.CustomControls.TaskDialog.Show("SE GENERARAN PACKS CADA " + objReg.UnitPack.ToString() + " UNIDADES");
                    BeginWorkOrder();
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
            dtgProducts.ItemsSource = objReg.Products;
            dtgProducts.IsReadOnly = false;
            dtgProducts.SelectedIndex = 0;
            DataGridCell FirstCell = Wpf256.DataGridHelper.GetCell(dtgProducts, 0, 0);
            if (FirstCell != null) FirstCell.Focus();
        }
        #endregion

        #region dtgProducts_DataGridBeginEdit
        private void dtgProducts_DataGridBeginEdit(object sender, RoutedEventArgs e)
        {
            try
            {
                EdlDRO.dgSerProduct obj = (EdlDRO.dgSerProduct)dtgProducts.Items[dtgProducts.SelectedIndex];

            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion

        #region dtgProducts_DataGridCellValue
        private void dtgProducts_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            try
            {
                EdlDRO.dgSerProduct obj = (EdlDRO.dgSerProduct)dtgProducts.Items[dtgProducts.SelectedIndex];
                if (!String.IsNullOrEmpty(obj.LabelCode))
                {
                    string MsgValid = "";
                    int i = 0;
                    foreach (EdlDRO.dgSerProdSerial item in objReg.Products)
                    {
                        i++;
                        if (i != objReg.Products.Count & obj.TraceCode == item.TraceCode)
                        {
                            MsgValid = "ESTA SERIE YA ESTA REGISTRADA EN ESTA PANTALLA";
                            Wpf256.CustomControls.TaskDialog.ShowPassword(this, MsgValid);
                            break;
                        }
                    }
                    if (String.IsNullOrEmpty(MsgValid))
                    {
                        objReg.PackCount++;
                    }
                    obj.IsInvalid = String.IsNullOrEmpty(MsgValid) ? false : true;
                    obj.MsgInvalid = MsgValid;
                    obj.IsLocked = obj.IsValid;
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion

        #region dtgProducts_DataGridCellValid
        private void dtgProducts_DataGridCellValid(object sender, RoutedEventArgs e)
        {
            try
            {
                bool setpack = false;
                if (objReg.UnitPack == objReg.PackCount)
                {
                    ProcPack();
                    setpack = true;
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion

        #region ProcPack
        private void ProcPack()
        {
            try
            {
                objReg.SetPack = true;
                Process();
                PrintPack();
                objReg.SetPack = false;
                objReg.PackCount = 0;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion

        #region PrintPack
        private void PrintPack()
        {
            try
            {
                Wpf256.CustomControls.TaskDialog.Show("IMPRIMO LA ETIQUETA DEL PACK");
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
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
            if (objReg.Products.Where(x => x.PackID == 0 & x.SerialID != 0).ToList().Count == 0)
            {
                RetVal = "NO EXISTEN SERIES PENDIENTES DE GRABACION";
            }
            else
            {
                if (String.IsNullOrEmpty(RetVal))
                {
                    if (objReg.Products.Where(x => x.PackID == 0).Sum(x => x.Quantity) > 0)
                        RetVal = "TODAVIA NO SE HA COMPLETADO EL PACK";
                }
            }
            return RetVal;
        }
        #endregion

        #region Process
        public override string Process()
        {
            int RetVal = 0;
            try
            {
                //InitAfterProcess = objReg.SumQtyFal > 0 ? false : true;
                pgbBegin(10);
                BrlDRO.brRegProdPacks oBrl = new BrlDRO.brRegProdPacks();
                RetVal = oBrl.UpdProdPacks(objReg, Wpf256.bcApplication._UserLog);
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

