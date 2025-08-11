using EdlDRO.Ventas;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace AppDRO
{
    public partial class cnRegsSPricesDerv : Wpf256.cnRegs
    {
        private int ScreenIndex = Wpf256.bcApplication.ScreenResolutionIndex;
        private double ScreenWidth = Wpf256.bcApplication.ScreenResolutions[Wpf256.bcApplication.ScreenResolutionIndex].WinWidth;
        private double dtgParentWidth = 0;
        private double pgbWidth = 0;
        EdlDRO.Ventas.cmRegPricesDerv objReg;
        EdlDRO.Ventas.dgProductPricesDerv objPrev = new EdlDRO.Ventas.dgProductPricesDerv();
        EdlDRO.Ventas.dgProductPricesDerv objCurr = new EdlDRO.Ventas.dgProductPricesDerv();
        public cnRegsSPricesDerv()
        {
            _oEntContext = new EdlDRO.Ventas.cmRegPricesDerv();
            EdlDRO.Ventas.cmRegPricesDerv def = new EdlDRO.Ventas.cmRegPricesDerv();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            def.SetUtiCost = true;
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlDRO.Ventas.cmRegPricesDerv)_oEntContext;
            dtgParent.ItemsSource = objReg.Products;
            dtgParent.NotReSize = true;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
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
                objReg.PerUtiAdj = 0;
                objReg.PerHosAdj = 0;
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
                BrlDRO.Ventas.brRegPricesDerv oBrl = new BrlDRO.Ventas.brRegPricesDerv();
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
                        btnTroq.IsEnabled = true;
                        btnHosp.IsEnabled = true;
                        btnTodo.IsEnabled = true;
                        dtgParent.IsEnabled = true;
                        dtgParent.SelectedIndex = 0;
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
                foreach (EdlDRO.Ventas.dgProductPricesDerv item in objReg.Products.Where(x => x.HTypeID == 1 & x.L2Disc1 >= 0))
                {
                    item.L3PerUti = item.L2PerUti;
                    item.L3Disc1 = item.L2Disc1;
                    item.L3Price = item.L2Price;
                    item.L3UtiPrice = item.L2UtiPrice;
                }
            }
        }
        #endregion

        #region btnHosp
        private void btnHosp_Click(object sender, RoutedEventArgs e)
        {
            if (Wpf256.CustomControls.TaskDialog.ShowNoYes("PRODUCTOS HOSPITALARIOS", "DESEA APLICAR LOS DESCUENTOS SUGERIDOS") == MessageBoxResult.Yes)
            {

                foreach (EdlDRO.Ventas.dgProductPricesDerv item in objReg.Products.Where(x => x.HTypeID > 1 & x.HTypeID < 6 & x.L2Disc1 >= 0))
                {
                    item.L3PerUti = item.L2PerUti;
                    item.L3Disc1 = item.L2Disc1;
                    item.L3Price = item.L2Price;
                    item.L3UtiPrice = item.L2UtiPrice;
                }
            }
        }
        #endregion

        #region btnTodo
        private void btnTodo_Click(object sender, RoutedEventArgs e)
        {
            if (Wpf256.CustomControls.TaskDialog.ShowNoYes("TODOS LOS PRODUCTOS", "DESEA APLICAR LOS DESCUENTOS SUGERIDOS") == MessageBoxResult.Yes)
            {
                foreach (EdlDRO.Ventas.dgProductPricesDerv item in objReg.Products.Where(x => x.HTypeID == 1 & x.L2Disc1 >= 0))
                {
                    item.L3PerUti = item.L2PerUti;
                    item.L3Disc1 = item.L2Disc1;
                    item.L3Price = item.L2Price;
                    item.L3UtiPrice = item.L2UtiPrice;
                }
                foreach (EdlDRO.Ventas.dgProductPricesDerv item in objReg.Products.Where(x => x.HTypeID > 1 & x.HTypeID < 6 & x.L2Disc1 >= 0))
                {
                    item.L3PerUti = item.L2PerUti;
                    item.L3Disc1 = item.L2Disc1;
                    item.L3Price = item.L2Price;
                    item.L3UtiPrice = item.L2UtiPrice;
                }
            }
        }
        #endregion

        #region ValidBeginProcess
        public override string ValidBeginProcess()
        {
            string RetVal = "";
            bool FlagNeg = false;
            foreach (EdlDRO.Ventas.dgProductPricesDerv item in objReg.Products)
            {
                if (item.L3UtiPrice < 0)
                {
                    FlagNeg = true;
                    break;
                }
            }
            if (FlagNeg)
            {
                RetVal = "*EXISTEN PRODUCTOS CON UTILIDAD NEGATIVA";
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
                BrlDRO.Ventas.brRegPricesDerv oBrl = new BrlDRO.Ventas.brRegPricesDerv();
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
            objCurr = (EdlDRO.Ventas.dgProductPricesDerv)dtgParent.Items[dtgParent.SelectedIndex];
            DataGridCell cell = Wpf256.DataGridHelper.GetSelectedCell(dtgParent);
            if (cell != null)
            {
                #region PListID1
                if (objReg.PListID > 0)
                {
                    if (objPrev.L1PAdjPrec != objCurr.L1PAdjPrec)
                    {
                        objCurr.L1UPrice = objCurr.L1Cost + Math.Round(objCurr.L1Cost * objCurr.L1PAdjPrec / 100, 2);
                        objCurr.L1Price = objCurr.L1UPrice - Math.Round(objCurr.L1UPrice * objCurr.L1Disc1 / 100, objCurr.Decimals) -
                            Math.Round((objCurr.L1UPrice - Math.Round(objCurr.L1UPrice * objCurr.L1Disc1 / 100, 2)) * objCurr.L1Disc2 / 100, objCurr.Decimals);
                        objCurr.L1PriceUni = Math.Round(objCurr.L1Price / objCurr.Units, objCurr.Decimals);
                        objCurr.L1UtiPrice = objCurr.L1Cost > 0 ? (objCurr.L1Price * 100 / objCurr.L1Cost) - 100 : 0;
                    }
                    else
                    {
                        if (objPrev.L3Disc1 != objCurr.L3Disc1 || objPrev.L3Disc2 != objCurr.L3Disc2)
                        {
                            objCurr.L3Price = objCurr.L3UPrice - Math.Round(objCurr.L3UPrice * objCurr.L3Disc1 / 100, objCurr.Decimals) -
                                Math.Round((objCurr.L3UPrice - Math.Round(objCurr.L3UPrice * objCurr.L3Disc1 / 100, 2)) * objCurr.L3Disc2 / 100, objCurr.Decimals);
                            objCurr.L3PriceUni = Math.Round(objCurr.L3Price / objCurr.Units, objCurr.Decimals);
                            objCurr.L3UtiPrice = objCurr.L3Cost > 0 ? (objCurr.L3Price * 100 / objCurr.L3Cost) - 100 : 0;
                        }
                        else
                        {
                            if (objPrev.L3Price != objCurr.L3Price)
                            {
                                objCurr.L3Disc1 = 100 - (100 * objCurr.L3Price / objCurr.L3UPrice);
                                objCurr.L3Disc2 = 0;
                                objCurr.L3PriceUni = Math.Round(objCurr.L3Price / objCurr.Units, objCurr.Decimals);
                                objCurr.L3UtiPrice = objCurr.L3Cost > 0 ? (objCurr.L3Price * 100 / objCurr.L3Cost) - 100 : 0;
                            }
                            else
                            {
                                if (objPrev.L3PriceUni != objCurr.L3PriceUni)
                                {
                                    objCurr.L3Price = Math.Round(objCurr.L3PriceUni * objCurr.Units, objCurr.Decimals);
                                    objCurr.L3UtiPrice = objCurr.L3Cost > 0 ? (objCurr.L3Price * 100 / objCurr.L3Cost) - 100 : 0;
                                    objCurr.L3Disc1 = 100 - (100 * objCurr.L3Price / objCurr.L3UPrice);
                                    objCurr.L3Disc2 = 0;
                                }
                                else
                                {
                                    if (objPrev.L3UtiPrice != objCurr.L3UtiPrice)
                                    {
                                        objCurr.L3Price = objCurr.L3Cost + Math.Round(objCurr.L3Cost * objCurr.L3UtiPrice / 100, objCurr.Decimals);
                                        objCurr.L3Disc1 = 100 - (100 * objCurr.L3Price / objCurr.L3UPrice);
                                        objCurr.L3Disc2 = 0;
                                        objCurr.L3PriceUni = Math.Round(objCurr.L3Price / objCurr.Units, objCurr.Decimals);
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
            Edl256.InpcHelper.CopyObject((EdlDRO.Ventas.dgProductPricesDerv)dtgParent.Items[dtgParent.SelectedIndex], objPrev);
        }
        #endregion

        #region dtgParent_SelectionChanged
        private void dtgParent_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //if (dtgParent.SelectedIndex > -1)
            //{
            //    EdlDRO.Ventas.dgProductPricesDerv obj = (EdlDRO.Ventas.dgProductPricesDerv)dtgParent.Items[dtgParent.SelectedIndex];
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
