using Edl256;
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
    public partial class cnRegsSPricesBase : Wpf256.cnRegs
    {
        private int ScreenIndex = Wpf256.bcApplication.ScreenResolutionIndex;
        private double ScreenWidth = Wpf256.bcApplication.ScreenResolutions[Wpf256.bcApplication.ScreenResolutionIndex].WinWidth;
        private double ScreenHeight = Wpf256.bcApplication.ScreenResolutions[Wpf256.bcApplication.ScreenResolutionIndex].WinHeight;
        private double dtgParentWidth = 0;
        private double pgbWidth = 0;
        private bool ApplyDtos = false;
        EdlDRO.Ventas.cmRegPricesBase objReg;
        EdlDRO.Ventas.dgProductPricesBase objPrev = new EdlDRO.Ventas.dgProductPricesBase();
        EdlDRO.Ventas.dgProductPricesBase objCurr = new EdlDRO.Ventas.dgProductPricesBase();
        public cnRegsSPricesBase()
        {
            _oEntContext = new EdlDRO.Ventas.cmRegPricesBase();
            EdlDRO.Ventas.cmRegPricesBase def = new EdlDRO.Ventas.cmRegPricesBase();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            def.SetUtiCost = true;
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlDRO.Ventas.cmRegPricesBase)_oEntContext;
            dtgParent.ItemsSource = objReg.Products;
            dtgParent.NotReSize = true;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            dtgParent._Action = Wpf256.Forms.Action.Insert;
            dtgParentWidth = dtgParent.Width;
            pgbWidth = pgbGetWidth();
            if(ScreenHeight<900)
            {
                btnSearch.Margin= new Thickness(1020-130, 5, 0, 10);
                btnTroq.Margin = new Thickness(1130 - 130, 5, 0, 10);
                btnHosp.Margin = new Thickness(1240 - 130, 5, 0, 10);
                btnTodo.Margin = new Thickness(1350 - 130, 5, 0, 10);
                dtgParent.Height = ScreenHeight-300;
            }
            Init();
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                ScreenIndex = Wpf256.bcApplication.ScreenResolutionIndex;
                ScreenWidth = Wpf256.bcApplication.ScreenResolutions[Wpf256.bcApplication.ScreenResolutionIndex].WinWidth;
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(false, false);
                }
                PListID.IsEnabled = true;
                LaboratoryID.IsEnabled = true;
                DrugID.IsEnabled = true;
                HTypeID.IsEnabled = true;
                GroupID.IsEnabled = true;
                btnSearch.IsEnabled = true;
                dtgParent.IsEnabled = false;
                btnTroq.IsEnabled = false;
                btnHosp.IsEnabled = false;
                btnTodo.IsEnabled = false;
                objReg.DesctoTro = 0;
                objReg.DesctoHos = 0;
                ApplyDtos = false;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region PListTypeID_RaiseValueChanged
        private void PListTypeID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            try
            {
                objReg.GPListID = 0;
                if (objReg.PListTypeID != 0)
                {
                    objReg.GPListID = PListTypeID.oEntity.GroupID;
                }
                else
                {
                    objReg.PListID = 0;
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion

        #region PListID_RaiseValueChanged
        private void PListID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            if (objReg.PListTypeID == 0)
            {
                objReg.PListTypeID = PListID.oEntity.PListTypeID;
            }
            objReg.DesctoTro = PListID.oEntity.DesctoTro;
            objReg.DesctoHos = PListID.oEntity.DesctoHos;
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            if (objReg.PListID == 0)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("NO HA SELECCIONADO LA PRIMER LISTA");
            }
            else
            {
                pgbBegin(10);


                pgbUpdate(5);
                BrlDRO.Ventas.brRegPricesBase oBrl = new BrlDRO.Ventas.brRegPricesBase();
                try
                {
                    oBrl.GetProducts(objReg, Wpf256.bcApplication._UserLog);
                    if (objReg.Products.Count == 0)
                        Wpf256.CustomControls.TaskDialog.Show("NO SE OBTUVIERON PRODUCTOS");
                    else
                    {
                        PListID.IsEnabled = false;
                        LaboratoryID.IsEnabled = false;
                        DrugID.IsEnabled = false;
                        HTypeID.IsEnabled = false;
                        GroupID.IsEnabled = false;
                        btnSearch.IsEnabled = false;
                        dtgParent.IsEnabled = true;
                        dtgParent.SelectedIndex = 0;
                        //btnTroq.IsEnabled = true;
                        //btnHosp.IsEnabled = true;
                        //btnTodo.IsEnabled = true;
                        btnTroq.IsEnabled = false;
                        btnHosp.IsEnabled = false;
                        btnTodo.IsEnabled = false;
                        DataGridCell FirstCell = Wpf256.DataGridHelper.GetCell(dtgParent, 0, 0);
                        if (FirstCell != null) FirstCell.Focus();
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
        }
        #endregion

        #region btnTroq
        private void btnTroq_Click(object sender, RoutedEventArgs e)
        {
            if (Wpf256.CustomControls.TaskDialog.ShowNoYes("PRODUCTOS ETICOS", "DESEA APLICAR LOS DESCUENTOS SUGERIDOS") == MessageBoxResult.Yes)
            {
                ApplyDtos = true;
                foreach (EdlDRO.Ventas.dgProductPricesBase item in objReg.Products.Where(x => x.HTypeID == 1))
                {
                    item.L1Disc1 = objReg.DesctoTro;
                    item.L1Disc2 = 0;
                    item.L1Price = item.L1UPrice - Math.Round(item.L1UPrice * item.L1Disc1 / 100, item.Decimals) -
                                              Math.Round((item.L1UPrice - Math.Round(item.L1UPrice * item.L1Disc1 / 100, 2)) * item.L1Disc2 / 100, item.Decimals);
                    item.L1PriceUni = Math.Round(item.L1Price / item.Units, item.Decimals);
                    item.L1UtiPrice = item.BaseCost > 0 ? (item.L1Price * 100 / item.BaseCost) - 100 : 0;
                    item.L1PerUti = item.HTypeID == 1 ? objReg.PerUtiSug : objReg.PerHosSug;
                }
            }
        }
        #endregion

        #region btnHosp
        private void btnHosp_Click(object sender, RoutedEventArgs e)
        {
            if (Wpf256.CustomControls.TaskDialog.ShowNoYes("PRODUCTOS HOSPITALARIOS", "DESEA APLICAR LOS DESCUENTOS SUGERIDOS") == MessageBoxResult.Yes)
            {
                ApplyDtos = true;
                foreach (EdlDRO.Ventas.dgProductPricesBase item in objReg.Products.Where(x => x.HTypeID > 1 & x.HTypeID < 6))
                {
                    item.L1Disc1 = objReg.DesctoHos;
                    item.L1Disc2 = 0;
                    item.L1Price = item.L1UPrice - Math.Round(item.L1UPrice * item.L1Disc1 / 100, item.Decimals) -
                                              Math.Round((item.L1UPrice - Math.Round(item.L1UPrice * item.L1Disc1 / 100, 2)) * item.L1Disc2 / 100, item.Decimals);
                    item.L1PriceUni = Math.Round(item.L1Price / item.Units, item.Decimals);
                    item.L1UtiPrice = item.BaseCost > 0 ? (item.L1Price * 100 / item.BaseCost) - 100 : 0;
                    item.L1PerUti = item.HTypeID == 1 ? objReg.PerUtiSug : objReg.PerHosSug;
                }
            }
        }
        #endregion

        #region btnTodo
        private void btnTodo_Click(object sender, RoutedEventArgs e)
        {
            if (Wpf256.CustomControls.TaskDialog.ShowNoYes("TODOS LOS PRODUCTOS", "DESEA APLICAR LOS DESCUENTOS SUGERIDOS") == MessageBoxResult.Yes)
            {
                ApplyDtos = true;
                foreach (EdlDRO.Ventas.dgProductPricesBase item in objReg.Products.Where(x => x.HTypeID == 1))
                {
                    item.L1Disc1 = objReg.DesctoTro;
                    item.L1Disc2 = 0;
                    item.L1Price = item.L1UPrice - Math.Round(item.L1UPrice * item.L1Disc1 / 100, item.Decimals) -
                                              Math.Round((item.L1UPrice - Math.Round(item.L1UPrice * item.L1Disc1 / 100, 2)) * item.L1Disc2 / 100, item.Decimals);
                    item.L1PriceUni = Math.Round(item.L1Price / item.Units, item.Decimals);
                    item.L1UtiPrice = item.BaseCost > 0 ? (item.L1Price * 100 / item.BaseCost) - 100 : 0;
                    item.L1PerUti = item.HTypeID == 1 ? objReg.PerUtiSug : objReg.PerHosSug;
                }
                foreach (EdlDRO.Ventas.dgProductPricesBase item in objReg.Products.Where(x => x.HTypeID > 1 & x.HTypeID < 6))
                {
                    item.L1Disc1 = objReg.DesctoHos;
                    item.L1Disc2 = 0;
                    item.L1Price = item.L1UPrice - Math.Round(item.L1UPrice * item.L1Disc1 / 100, item.Decimals) -
                                              Math.Round((item.L1UPrice - Math.Round(item.L1UPrice * item.L1Disc1 / 100, 2)) * item.L1Disc2 / 100, item.Decimals);
                    item.L1PriceUni = Math.Round(item.L1Price / item.Units, item.Decimals);
                    item.L1UtiPrice = item.BaseCost > 0 ? (item.L1Price * 100 / item.BaseCost) - 100 : 0;
                    item.L1PerUti = item.HTypeID == 1 ? objReg.PerUtiSug : objReg.PerHosSug;
                }
            }
        }
        #endregion

        #region ValidBeginProcess
        public override string ValidBeginProcess()
        {
            string RetVal = "";
            bool FlagNeg=false;
            foreach (EdlDRO.Ventas.dgProductPricesBase item in objReg.Products)
            {
                if(item.L1UtiPrice<0)
                {
                    FlagNeg = true;
                    break;
                }
            }
            if (FlagNeg)
            {
                RetVal = "EXISTEN PRODUCTOS CON UTILIDAD NEGATIVA";
            }
            else
            {
                if (ApplyDtos)
                {
                    RetVal = "*SE APLICARON DESCUENTOS GENERALES SOBRE LOS PRODUCTOS, DESEA PROCESAR";
                }
            }
            return RetVal;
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
                BrlDRO.Ventas.brRegPricesBase oBrl = new BrlDRO.Ventas.brRegPricesBase();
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
            objCurr = (EdlDRO.Ventas.dgProductPricesBase)dtgParent.Items[dtgParent.SelectedIndex];
            DataGridCell cell = Wpf256.DataGridHelper.GetSelectedCell(dtgParent);
            if (cell != null)
            {
                #region PListID1
                if (objReg.PListID > 0)
                {
                    if (objPrev.L1PAdjPrec != objCurr.L1PAdjPrec)
                    {
                        objCurr.L1UPrice = objCurr.BaseCost + Math.Round(objCurr.BaseCost * objCurr.L1PAdjPrec / 100, 2);
                        objCurr.L1Price = objCurr.L1UPrice - Math.Round(objCurr.L1UPrice * objCurr.L1Disc1 / 100, objCurr.Decimals) -
                            Math.Round((objCurr.L1UPrice - Math.Round(objCurr.L1UPrice * objCurr.L1Disc1 / 100, 2)) * objCurr.L1Disc2 / 100, objCurr.Decimals);
                        objCurr.L1PriceUni = Math.Round(objCurr.L1Price / objCurr.Units, objCurr.Decimals);
                        objCurr.L1UtiPrice = objCurr.BaseCost > 0 ? (objCurr.L1Price * 100 / objCurr.BaseCost) - 100 : 0;
                    }
                    else
                    {
                        if (objPrev.L1Disc1 != objCurr.L1Disc1 || objPrev.L1Disc2 != objCurr.L1Disc2)
                        {
                            objCurr.L1Price = objCurr.L1UPrice - Math.Round(objCurr.L1UPrice * objCurr.L1Disc1 / 100, objCurr.Decimals) -
                                Math.Round((objCurr.L1UPrice - Math.Round(objCurr.L1UPrice * objCurr.L1Disc1 / 100, 2)) * objCurr.L1Disc2 / 100, objCurr.Decimals);
                            objCurr.L1PriceUni = Math.Round(objCurr.L1Price / objCurr.Units, objCurr.Decimals);
                            objCurr.L1UtiPrice = objCurr.BaseCost > 0 ? (objCurr.L1Price * 100 / objCurr.BaseCost) - 100 : 0;
                        }
                        else
                        {
                            if (objPrev.L1Price != objCurr.L1Price)
                            {
                                objCurr.L1Disc1 = 100 - (100 * objCurr.L1Price / objCurr.L1UPrice);
                                objCurr.L1Disc2 = 0;
                                objCurr.L1PriceUni = Math.Round(objCurr.L1Price / objCurr.Units, objCurr.Decimals);
                                objCurr.L1UtiPrice = objCurr.BaseCost > 0 ? (objCurr.L1Price * 100 / objCurr.BaseCost) - 100 : 0;
                            }
                            else
                            {
                                if (objPrev.L1PriceUni != objCurr.L1PriceUni)
                                {
                                    objCurr.L1Price = Math.Round(objCurr.L1PriceUni * objCurr.Units, objCurr.Decimals);
                                    objCurr.L1UtiPrice = objCurr.BaseCost > 0 ? (objCurr.L1Price * 100 / objCurr.BaseCost) - 100 : 0;
                                    objCurr.L1Disc1 = 100 - (100 * objCurr.L1Price / objCurr.L1UPrice);
                                    objCurr.L1Disc2 = 0;
                                }
                                else
                                {
                                    if (objPrev.L1UtiPrice != objCurr.L1UtiPrice)
                                    {
                                        objCurr.L1Price = objCurr.BaseCost + Math.Round(objCurr.BaseCost * objCurr.L1UtiPrice / 100, objCurr.Decimals);
                                        objCurr.L1Disc1 = 100 - (100 * objCurr.L1Price / objCurr.L1UPrice);
                                        objCurr.L1Disc2 = 0;
                                        objCurr.L1PriceUni = Math.Round(objCurr.L1Price / objCurr.Units, objCurr.Decimals);
                                    }
                                }
                            }
                        }
                    }
                }
                #endregion
                objReg.SetSimilar(objCurr.ProductID, objCurr.Similar);
                Edl256.InpcHelper.CopyObject(objCurr, objPrev);
            }
        }
        #endregion

        #region dtgParent_DataGridBeginEdit
        private void dtgParent_DataGridBeginEdit(object sender, RoutedEventArgs e)
        {
            Edl256.InpcHelper.CopyObject((EdlDRO.Ventas.dgProductPricesBase)dtgParent.Items[dtgParent.SelectedIndex], objPrev);
        }
        #endregion

        #region dtgParent_SelectionChanged
        private void dtgParent_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //if (dtgParent.SelectedIndex > -1)
            //{
            //    EdlDRO.Ventas.dgProductPricesBase obj = (EdlDRO.Ventas.dgProductPricesBase)dtgParent.Items[dtgParent.SelectedIndex];
            //    dtgParent.Columns[07].IsReadOnly = obj.HTypeID < 2 ? true : false;
            //    dtgParent.Columns[15].IsReadOnly = obj.HTypeID < 2 ? true : false;
            //    dtgParent.Columns[23].IsReadOnly = obj.HTypeID < 2 ? true : false;
            //    dtgParent.Columns[31].IsReadOnly = obj.HTypeID < 2 ? true : false;
            //    dtgParent.Columns[39].IsReadOnly = obj.HTypeID < 2 ? true : false;
            //}
        }
        #endregion

        #region dtgParent_RowDetailsVisibilityChanged
        private void dtgParent_RowDetailsVisibilityChanged(object sender, DataGridRowDetailsEventArgs e)
        {
            try
            {
                Wpf256.CustomControls.ceDataGrid dgp = (Wpf256.CustomControls.ceDataGrid)sender;
                foreach (Wpf256.CustomControls.bcDataGrid dtg in Wpf256.ControlsHelper.FindVisualChildren<DataGrid>(e.DetailsElement))
                {
                    try
                    {
                        DataGridRow row = Wpf256.DataGridHelper.GetSelectedRow(dtgParent);
                        DataGridCell cell = Wpf256.DataGridHelper.GetCell(dtgParent, row, 0);
                        object value = Wpf256.DataGridHelper.GetBoundValue(row, cell);
                        int ProductID = Edl256.Helper.ConvertToInt32(value);
                        objReg.Producto.Clear();
                        objReg.Producto.AddRange(objReg.Products.Where(x => x.ProductID == ProductID));
                        dtg.ItemsSource = objReg.Producto;
                    }
                    catch { }
                }
            }
            catch { }
        }
        #endregion
        public override void Debug()
        {
        }
    }
}
