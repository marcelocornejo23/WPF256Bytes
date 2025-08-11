using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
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
using Wpf256;

namespace AppDRO
{
    public partial class cnRegsSPricesComp : Wpf256.cnRegs
    {
        private int ScreenIndex = Wpf256.bcApplication.ScreenResolutionIndex;
        private double ScreenWidth = Wpf256.bcApplication.ScreenResolutions[Wpf256.bcApplication.ScreenResolutionIndex].WinWidth;
        private bool ChgResolution = false;
        private bool SelPListID1 = false;
        private double dtgParentWidth = 0;
        private double pgbWidth = 0;
        private double Col1Width = 270;
        private double Col2Width = 125;
        private double Col3Width = 150;
        EdlDRO.Ventas.cmRegPricesComp objReg;
        EdlDRO.Ventas.dgProductPricesComp objPrev = new EdlDRO.Ventas.dgProductPricesComp();
        EdlDRO.Ventas.dgProductPricesComp objCurr = new EdlDRO.Ventas.dgProductPricesComp();
        public cnRegsSPricesComp()
        {
            _oEntContext = new EdlDRO.Ventas.cmRegPricesComp();
            EdlDRO.Ventas.cmRegPricesComp def = new EdlDRO.Ventas.cmRegPricesComp();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            def.SetUtiCost = true;
            def.PListID1 = 1;
            def.PListID2 = 11;
            def.PListID3 = 2;
            def.PListID4 = 12;
            def.PListID5 = 3;
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlDRO.Ventas.cmRegPricesComp)_oEntContext;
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
                PListTypeID.IsEnabled = true;
                GPListID.IsEnabled = true;
                PListID1.IsEnabled = true;
                PListID2.IsEnabled = true;
                PListID3.IsEnabled = true;
                PListID4.IsEnabled = true;
                PListID5.IsEnabled = true;
                LaboratoryID.IsEnabled = true;
                DrugID.IsEnabled = true;
                PListTypeID.IsEnabled = true;
                HTypeID.IsEnabled = true;
                GroupID.IsEnabled = true;
                btnSearch.IsEnabled = true;
                dtgParent.IsEnabled = false;
                SelPListID1 = false;
                SetColums(dtgParent);
                SetResolution();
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
                if (!SelPListID1) objReg.PListID1 = 0;
                SelPListID1 = false;
                objReg.GPListID = 0;
                if (objReg.PListTypeID != 0)
                {
                    objReg.GPListID = PListTypeID.oEntity.GroupID;
                    if (objReg.SetBasList)
                    {
                        BrlDRO.brSPricesList oBrl = new BrlDRO.brSPricesList();
                        List<EdlDRO.enSPriceList> oEntities = new List<EdlDRO.enSPriceList>();
                        oEntities = oBrl.GetList(objReg.PListTypeID, Wpf256.bcApplication._UserLog);
                        int index = 0;
                        foreach (EdlDRO.enSPriceList item in oEntities.OrderBy(x => x.DaysDue))
                        {
                            index++;
                            switch (index)
                            {
                                case 1:
                                    objReg.PListID1 = item.PListID;
                                    break;
                                case 2:
                                    objReg.PListID2 = item.PListID;
                                    break;
                                case 3:
                                    objReg.PListID3 = item.PListID;
                                    break;
                                case 4:
                                    objReg.PListID4 = item.PListID;
                                    break;
                                case 5:
                                    objReg.PListID5 = item.PListID;
                                    break;
                            }
                        }
                    }
                }
                else
                {
                    objReg.PListID1 = 0;
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion

        #region PListID1_RaiseValueChanged
        private void PListID1_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            SelPListID1 = true;
            if (objReg.PListTypeID == 0)
            {
                objReg.PListTypeID = PListID1.oEntity.PListTypeID;
            }
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            if (objReg.PListID1 == 0)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("NO HA SELECCIONADO LA PRIMER LISTA");
            }
            else
            {
                pgbBegin(10);


                pgbUpdate(5);
                BrlDRO.Ventas.brRegPricesComp oBrl = new BrlDRO.Ventas.brRegPricesComp();
                try
                {
                    oBrl.GetProducts(objReg, Wpf256.bcApplication._UserLog);
                    if (objReg.Products.Count == 0)
                        Wpf256.CustomControls.TaskDialog.Show("NO SE OBTUVIERON PRODUCTOS");
                    else
                    {
                        SetColums(dtgParent);
                        SetResolution();
                        PListTypeID.IsEnabled = false;
                        GPListID.IsEnabled = false;
                        PListID1.IsEnabled = false;
                        PListID2.IsEnabled = false;
                        PListID3.IsEnabled = false;
                        PListID4.IsEnabled = false;
                        PListID5.IsEnabled = false;
                        LaboratoryID.IsEnabled = false;
                        DrugID.IsEnabled = false;
                        PListTypeID.IsEnabled = false;
                        HTypeID.IsEnabled = false;
                        GroupID.IsEnabled = false;
                        btnSearch.IsEnabled = false;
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

        #region SetColumns
        private void SetColums(DataGrid dtg)
        {
            Col1Width = 270;
            Col2Width = 125;
            Col3Width = 150;
            int Col = 6;
            if (dtg.Name == "dtgParent")
            {
                dtg.Columns[1].Width = Col1Width;
                dtg.Columns[2].Width = Col2Width;
                dtg.Columns[3].Width = Col3Width;
            }
            dtg.Columns[Col + 1].Visibility = objReg.SetUtiCost ? Visibility.Visible : Visibility.Collapsed;
            dtg.Columns[Col + 7].Visibility = objReg.PListID1 != 0 & objReg.SetPreUnit ? Visibility.Visible : Visibility.Collapsed;
            Col = 14;
            string toto = dtg.Columns[Col + 1].Header.ToString();
            dtg.Columns[Col + 1].Visibility = objReg.PListID2 != 0 & !objReg.ValidPList & objReg.SetUtiCost ? Visibility.Visible : Visibility.Collapsed;
            dtg.Columns[Col + 2].Visibility = Visibility.Collapsed;
            dtg.Columns[Col + 3].Visibility = Visibility.Collapsed;
            dtg.Columns[Col + 4].Visibility = objReg.PListID2 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtg.Columns[Col + 5].Visibility = objReg.PListID2 != 0 ? Visibility.Collapsed : Visibility.Collapsed;
            dtg.Columns[Col + 6].Visibility = objReg.PListID2 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtg.Columns[Col + 7].Visibility = objReg.PListID2 != 0 & objReg.SetPreUnit ? Visibility.Visible : Visibility.Collapsed;
            dtg.Columns[Col + 8].Visibility = objReg.PListID2 != 0 ? Visibility.Visible : Visibility.Collapsed;
            Col += 8;
            dtg.Columns[Col + 1].Visibility = objReg.PListID3 != 0 & !objReg.ValidPList & objReg.SetUtiCost ? Visibility.Visible : Visibility.Collapsed;
            dtg.Columns[Col + 2].Visibility = Visibility.Collapsed;
            dtg.Columns[Col + 3].Visibility = Visibility.Collapsed;
            dtg.Columns[Col + 4].Visibility = objReg.PListID3 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtg.Columns[Col + 5].Visibility = objReg.PListID3 != 0 ? Visibility.Collapsed : Visibility.Collapsed;
            dtg.Columns[Col + 6].Visibility = objReg.PListID3 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtg.Columns[Col + 7].Visibility = objReg.PListID3 != 0 & objReg.SetPreUnit ? Visibility.Visible : Visibility.Collapsed;
            dtg.Columns[Col + 8].Visibility = objReg.PListID3 != 0 ? Visibility.Visible : Visibility.Collapsed;
            Col += 8;
            dtg.Columns[Col + 1].Visibility = objReg.PListID4 != 0 & !objReg.ValidPList & objReg.SetUtiCost ? Visibility.Visible : Visibility.Collapsed;
            dtg.Columns[Col + 2].Visibility = Visibility.Collapsed;
            dtg.Columns[Col + 3].Visibility = Visibility.Collapsed;
            dtg.Columns[Col + 4].Visibility = objReg.PListID4 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtg.Columns[Col + 5].Visibility = objReg.PListID4 != 0 ? Visibility.Collapsed : Visibility.Collapsed;
            dtg.Columns[Col + 6].Visibility = objReg.PListID4 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtg.Columns[Col + 7].Visibility = objReg.PListID4 != 0 & objReg.SetPreUnit ? Visibility.Visible : Visibility.Collapsed;
            dtg.Columns[Col + 8].Visibility = objReg.PListID4 != 0 ? Visibility.Visible : Visibility.Collapsed;
            Col += 8;
            dtg.Columns[Col + 1].Visibility = objReg.PListID5 != 0 & !objReg.ValidPList & objReg.SetUtiCost ? Visibility.Visible : Visibility.Collapsed;
            dtg.Columns[Col + 2].Visibility = Visibility.Collapsed;
            dtg.Columns[Col + 3].Visibility = Visibility.Collapsed;
            dtg.Columns[Col + 4].Visibility = objReg.PListID5 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtg.Columns[Col + 5].Visibility = objReg.PListID5 != 0 ? Visibility.Collapsed : Visibility.Collapsed;
            dtg.Columns[Col + 6].Visibility = objReg.PListID5 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtg.Columns[Col + 7].Visibility = objReg.PListID5 != 0 & objReg.SetPreUnit ? Visibility.Visible : Visibility.Collapsed;
            dtg.Columns[Col + 8].Visibility = objReg.PListID5 != 0 ? Visibility.Visible : Visibility.Collapsed;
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
            //for (int i = 0; i < dtgParent.Columns.Count; i++)
            //{
            //    if (dtgParent.Columns[i].Visibility == Visibility.Visible)
            //        MaxWidth += dtgParent.Columns[i].ActualWidth;
            //}
            //if (ScreenWidth != Wpf256.bcApplication.ScreenResolutions[Wpf256.bcApplication.ScreenResolutionIndex].WinWidth & MaxWidth < ScreenWidth)
            //{
            //    DtgWidth = ActWidth;
            //    Wpf256.bcApplication.ScreenResolutionIndex = ScreenIndex;
            //}
            //else
            //{
            //    if (MaxWidth > ScreenWidth)
            //    {
            //        if (ChgResolution)
            //        {
            //            int index = 0;
            //            for (int i = 0; i < Wpf256.bcApplication.ScreenResolutions.Count; i++)
            //            {
            //                if (Wpf256.bcApplication.ScreenResolutions[i].WinWidth >= MaxWidth + AdjWidth)
            //                {
            //                    index = i;
            //                }
            //            }
            //            Wpf256.bcApplication.ScreenResolutionIndex = index;
            //        }
            //        double ScrWidth = Wpf256.bcApplication.ScreenResolutions[Wpf256.bcApplication.ScreenResolutionIndex].WinWidth - AdjWidth;
            //        DtgWidth = MaxWidth < ScrWidth ? MaxWidth : ScrWidth;
            //    }
            //    else
            //    {
            //        if (MaxWidth > DtgWidth) DtgWidth = MaxWidth;
            //        else
            //        {
            //            if (MaxWidth <= DtgWidth)
            //                DtgWidth = MaxWidth > dtgParentWidth ? MaxWidth : dtgParentWidth;
            //        }
            //    }
            //}
            //if (dtgParent.Width > MaxWidth)
            //{
            //    double ColAdjWidth = Math.Round((dtgParent.Width - MaxWidth) / 3, 0);
            //    dtgParent.Columns[1].Width = Col1Width + ColAdjWidth;
            //    dtgParent.Columns[2].Width = Col2Width + ColAdjWidth;
            //    dtgParent.Columns[3].Width = Col3Width + dtgParentWidth - MaxWidth - ColAdjWidth - ColAdjWidth;
            //}
            //if (ActScrIndex != Wpf256.bcApplication.ScreenResolutionIndex)
            //{
            //    Wpf256.bcMainWindow Win = Window.GetWindow(this) as Wpf256.bcMainWindow;
            //    Wpf256.ScreenHelper.SetWindowResolution(Win);
            //}
            dtgParent.Width = DtgWidth;
            double pgbwidth = DtgWidth <= dtgParentWidth ? pgbWidth : pgbWidth + DtgWidth - dtgParentWidth;
            pgbSetWidth(pgbwidth);
        }
        #endregion

        #region ValidBeginProcess
        public override string ValidBeginProcess()
        {
            string RetVal = "";
            bool FlagNeg = false;
            foreach (EdlDRO.Ventas.dgProductPricesComp item in objReg.Products)
            {
                if (item.L3UtiPrice < 0 || item.L4UtiPrice < 0 || item.L5UtiPrice < 0)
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
                BrlDRO.Ventas.brRegPricesComp oBrl = new BrlDRO.Ventas.brRegPricesComp();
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
            objCurr = (EdlDRO.Ventas.dgProductPricesComp)dtgParent.Items[dtgParent.SelectedIndex];
            DataGridCell cell = Wpf256.DataGridHelper.GetSelectedCell(dtgParent);
            if (cell != null)
            {
                #region PListID1
                if (objReg.PListID1 > 0)
                {
                    if (objPrev.L1PAdjPrec != objCurr.L1PAdjPrec)
                    {
                        objCurr.L1UPrice = objCurr.L1Cost + Math.Round(objCurr.L1Cost * objCurr.L1PAdjPrec / 100, 2);
                        objCurr.L1Price = objCurr.L1UPrice - Math.Round(objCurr.L1UPrice * objCurr.L1Disc1 / 100, objCurr.Decimals) -
                            Math.Round((objCurr.L1UPrice - Math.Round(objCurr.L1UPrice * objCurr.L1Disc1 / 100, 2)) * objCurr.L1Disc2 / 100, objCurr.Decimals);
                        objCurr.L1PriceUni = Math.Round(objCurr.L1Price / objCurr.Units, objCurr.Decimals);
                        objCurr.L1UtiPrice = objCurr.L1Cost > 0 ? (objCurr.L1Price * 100 / objCurr.L1Cost) - 100 : 0;
                        if (objReg.ValidPList)
                        {
                            if (objReg.PListID2 > 0)
                            {
                                objCurr.L2PAdjPrec = objCurr.L1PAdjPrec;
                                objCurr.L2UPrice = objCurr.L1UPrice;
                                objCurr.L2Price = objCurr.L2UPrice - Math.Round(objCurr.L2UPrice * objCurr.L2Disc1 / 100, objCurr.Decimals) -
                                    Math.Round((objCurr.L2UPrice - Math.Round(objCurr.L2UPrice * objCurr.L2Disc1 / 100, 2)) * objCurr.L2Disc2 / 100, objCurr.Decimals);
                                objCurr.L2PriceUni = Math.Round(objCurr.L2Price / objCurr.Units, objCurr.Decimals);
                                objCurr.L2UtiPrice = objCurr.L2Cost > 0 ? (objCurr.L2Price * 100 / objCurr.L2Cost) - 100 : 0;
                            }
                            if (objReg.PListID3 > 0)
                            {
                                objCurr.L3PAdjPrec = objCurr.L1PAdjPrec;
                                objCurr.L3UPrice = objCurr.L1UPrice;
                                objCurr.L3Price = objCurr.L3UPrice - Math.Round(objCurr.L3UPrice * objCurr.L3Disc1 / 100, objCurr.Decimals) -
                                    Math.Round((objCurr.L3UPrice - Math.Round(objCurr.L3UPrice * objCurr.L3Disc1 / 100, 2)) * objCurr.L3Disc2 / 100, objCurr.Decimals);
                                objCurr.L3PriceUni = Math.Round(objCurr.L3Price / objCurr.Units, objCurr.Decimals);
                                objCurr.L3UtiPrice = objCurr.L3Cost > 0 ? (objCurr.L3Price * 100 / objCurr.L3Cost) - 100 : 0;
                            }
                            if (objReg.PListID4 > 0)
                            {
                                objCurr.L4PAdjPrec = objCurr.L1PAdjPrec;
                                objCurr.L4UPrice = objCurr.L1UPrice;
                                objCurr.L4Price = objCurr.L4UPrice - Math.Round(objCurr.L4UPrice * objCurr.L4Disc1 / 100, objCurr.Decimals) -
                                    Math.Round((objCurr.L4UPrice - Math.Round(objCurr.L4UPrice * objCurr.L4Disc1 / 100, 2)) * objCurr.L4Disc2 / 100, objCurr.Decimals);
                                objCurr.L4PriceUni = Math.Round(objCurr.L4Price / objCurr.Units, objCurr.Decimals);
                                objCurr.L4UtiPrice = objCurr.L4Cost > 0 ? (objCurr.L4Price * 100 / objCurr.L4Cost) - 100 : 0;
                            }
                            if (objReg.PListID5 > 0)
                            {
                                objCurr.L5PAdjPrec = objCurr.L1PAdjPrec;
                                objCurr.L5UPrice = objCurr.L1UPrice;
                                objCurr.L5Price = objCurr.L5UPrice - Math.Round(objCurr.L5UPrice * objCurr.L5Disc1 / 100, objCurr.Decimals) -
                                    Math.Round((objCurr.L5UPrice - Math.Round(objCurr.L5UPrice * objCurr.L5Disc1 / 100, 2)) * objCurr.L5Disc2 / 100, objCurr.Decimals);
                                objCurr.L5PriceUni = Math.Round(objCurr.L5Price / objCurr.Units, objCurr.Decimals);
                                objCurr.L5UtiPrice = objCurr.L5Cost > 0 ? (objCurr.L5Price * 100 / objCurr.L5Cost) - 100 : 0;
                            }
                        }
                    }
                    else
                    {
                        if (objPrev.L1Disc1 != objCurr.L1Disc1 || objPrev.L1Disc2 != objCurr.L1Disc2)
                        {
                            objCurr.L1Price = objCurr.L1UPrice - Math.Round(objCurr.L1UPrice * objCurr.L1Disc1 / 100, objCurr.Decimals) -
                                Math.Round((objCurr.L1UPrice - Math.Round(objCurr.L1UPrice * objCurr.L1Disc1 / 100, 2)) * objCurr.L1Disc2 / 100, objCurr.Decimals);
                            objCurr.L1PriceUni = Math.Round(objCurr.L1Price / objCurr.Units, objCurr.Decimals);
                            objCurr.L1UtiPrice = objCurr.L1Cost > 0 ? (objCurr.L1Price * 100 / objCurr.L1Cost) - 100 : 0;
                        }
                        else
                        {
                            if (objPrev.L1Price != objCurr.L1Price)
                            {
                                objCurr.L1Disc1 = 100 - (100 * objCurr.L1Price / objCurr.L1UPrice);
                                objCurr.L1Disc2 = 0;
                                objCurr.L1PriceUni = Math.Round(objCurr.L1Price / objCurr.Units, objCurr.Decimals);
                                objCurr.L1UtiPrice = objCurr.L1Cost > 0 ? (objCurr.L1Price * 100 / objCurr.L1Cost) - 100 : 0;
                            }
                            else
                            {
                                if (objPrev.L1PriceUni != objCurr.L1PriceUni)
                                {
                                    objCurr.L1Price = Math.Round(objCurr.L1PriceUni * objCurr.Units, objCurr.Decimals);
                                    objCurr.L1UtiPrice = objCurr.L1Cost > 0 ? (objCurr.L1Price * 100 / objCurr.L1Cost) - 100 : 0;
                                    objCurr.L1Disc1 = 100 - (100 * objCurr.L1Price / objCurr.L1UPrice);
                                    objCurr.L1Disc2 = 0;
                                }
                                else
                                {
                                    if (objPrev.L1UtiPrice != objCurr.L1UtiPrice)
                                    {
                                        objCurr.L1Price = objCurr.L1Cost + Math.Round(objCurr.L1Cost * objCurr.L1UtiPrice / 100, objCurr.Decimals);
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
                #region PListID2
                if (objReg.PListID2 > 0)
                {
                    if (objPrev.L2PAdjPrec != objCurr.L2PAdjPrec)
                    {
                        objCurr.L2UPrice = objCurr.L2Cost + Math.Round(objCurr.L2Cost * objCurr.L2PAdjPrec / 100, 2);
                        objCurr.L2Price = objCurr.L2UPrice - Math.Round(objCurr.L2UPrice * objCurr.L2Disc1 / 100, objCurr.Decimals) -
                            Math.Round((objCurr.L2UPrice - Math.Round(objCurr.L2UPrice * objCurr.L2Disc1 / 100, 2)) * objCurr.L2Disc2 / 100, objCurr.Decimals);
                        objCurr.L2PriceUni = Math.Round(objCurr.L2Price / objCurr.Units, objCurr.Decimals);
                        objCurr.L2UtiPrice = objCurr.L2Cost > 0 ? (objCurr.L2Price * 100 / objCurr.L2Cost) - 100 : 0;
                    }
                    else
                    {
                        if (objPrev.L2Disc1 != objCurr.L2Disc1 || objPrev.L2Disc2 != objCurr.L2Disc2)
                        {
                            objCurr.L2Price = objCurr.L2UPrice - Math.Round(objCurr.L2UPrice * objCurr.L2Disc1 / 100, objCurr.Decimals) -
                                Math.Round((objCurr.L2UPrice - Math.Round(objCurr.L2UPrice * objCurr.L2Disc1 / 100, 2)) * objCurr.L2Disc2 / 100, objCurr.Decimals);
                            objCurr.L2PriceUni = Math.Round(objCurr.L2Price / objCurr.Units, objCurr.Decimals);
                            objCurr.L2UtiPrice = objCurr.L2Cost > 0 ? (objCurr.L2Price * 100 / objCurr.L2Cost) - 100 : 0;
                        }
                        else
                        {
                            if (objPrev.L2Price != objCurr.L2Price)
                            {
                                objCurr.L2Disc1 = 100 - (100 * objCurr.L2Price / objCurr.L2UPrice);
                                objCurr.L2Disc2 = 0;
                                objCurr.L2PriceUni = Math.Round(objCurr.L2Price / objCurr.Units, objCurr.Decimals);
                                objCurr.L2UtiPrice = objCurr.L2Cost > 0 ? (objCurr.L2Price * 100 / objCurr.L2Cost) - 100 : 0;
                            }
                            else
                            {
                                if (objPrev.L2PriceUni != objCurr.L2PriceUni)
                                {
                                    objCurr.L2Price = Math.Round(objCurr.L2PriceUni * objCurr.Units, objCurr.Decimals);
                                    objCurr.L2UtiPrice = objCurr.L2Cost > 0 ? (objCurr.L2Price * 100 / objCurr.L2Cost) - 100 : 0;
                                    objCurr.L2Disc1 = 100 - (100 * objCurr.L2Price / objCurr.L2UPrice);
                                    objCurr.L2Disc2 = 0;
                                }
                                else
                                {
                                    if (objPrev.L2UtiPrice != objCurr.L2UtiPrice)
                                    {
                                        objCurr.L2Price = objCurr.L2Cost + Math.Round(objCurr.L2Cost * objCurr.L2UtiPrice / 100, objCurr.Decimals);
                                        objCurr.L2Disc1 = 100 - (100 * objCurr.L2Price / objCurr.L2UPrice);
                                        objCurr.L2Disc2 = 0;
                                        objCurr.L2PriceUni = Math.Round(objCurr.L2Price / objCurr.Units, objCurr.Decimals);
                                    }
                                }
                            }
                        }
                    }
                }
                #endregion
                #region PListID3
                if (objReg.PListID3 > 0)
                {
                    if (objPrev.L3PAdjPrec != objCurr.L3PAdjPrec)
                    {
                        objCurr.L3UPrice = objCurr.L3Cost + Math.Round(objCurr.L3Cost * objCurr.L3PAdjPrec / 100, 2);
                        objCurr.L3Price = objCurr.L3UPrice - Math.Round(objCurr.L3UPrice * objCurr.L3Disc1 / 100, objCurr.Decimals) -
                            Math.Round((objCurr.L3UPrice - Math.Round(objCurr.L3UPrice * objCurr.L3Disc1 / 100, 2)) * objCurr.L3Disc2 / 100, objCurr.Decimals);
                        objCurr.L3PriceUni = Math.Round(objCurr.L3Price / objCurr.Units, objCurr.Decimals);
                        objCurr.L3UtiPrice = objCurr.L3Cost > 0 ? (objCurr.L3Price * 100 / objCurr.L3Cost) - 100 : 0;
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
                #region PListID4
                if (objReg.PListID4 > 0)
                {
                    if (objPrev.L4PAdjPrec != objCurr.L4PAdjPrec)
                    {
                        objCurr.L4UPrice = objCurr.L4Cost + Math.Round(objCurr.L4Cost * objCurr.L4PAdjPrec / 100, 2);
                        objCurr.L4Price = objCurr.L4UPrice - Math.Round(objCurr.L4UPrice * objCurr.L4Disc1 / 100, objCurr.Decimals) -
                            Math.Round((objCurr.L4UPrice - Math.Round(objCurr.L4UPrice * objCurr.L4Disc1 / 100, 2)) * objCurr.L4Disc2 / 100, objCurr.Decimals);
                        objCurr.L4PriceUni = Math.Round(objCurr.L4Price / objCurr.Units, objCurr.Decimals);
                        objCurr.L4UtiPrice = objCurr.L4Cost > 0 ? (objCurr.L4Price * 100 / objCurr.L4Cost) - 100 : 0;
                    }
                    else
                    {
                        if (objPrev.L4Disc1 != objCurr.L4Disc1 || objPrev.L4Disc2 != objCurr.L4Disc2)
                        {
                            objCurr.L4Price = objCurr.L4UPrice - Math.Round(objCurr.L4UPrice * objCurr.L4Disc1 / 100, objCurr.Decimals) -
                                Math.Round((objCurr.L4UPrice - Math.Round(objCurr.L4UPrice * objCurr.L4Disc1 / 100, 2)) * objCurr.L4Disc2 / 100, objCurr.Decimals);
                            objCurr.L4PriceUni = Math.Round(objCurr.L4Price / objCurr.Units, objCurr.Decimals);
                            objCurr.L4UtiPrice = objCurr.L4Cost > 0 ? (objCurr.L4Price * 100 / objCurr.L4Cost) - 100 : 0;
                        }
                        else
                        {
                            if (objPrev.L4Price != objCurr.L4Price)
                            {
                                objCurr.L4Disc1 = 100 - (100 * objCurr.L4Price / objCurr.L4UPrice);
                                objCurr.L4Disc2 = 0;
                                objCurr.L4PriceUni = Math.Round(objCurr.L4Price / objCurr.Units, objCurr.Decimals);
                                objCurr.L4UtiPrice = objCurr.L4Cost > 0 ? (objCurr.L4Price * 100 / objCurr.L4Cost) - 100 : 0;
                            }
                            else
                            {
                                if (objPrev.L4PriceUni != objCurr.L4PriceUni)
                                {
                                    objCurr.L4Price = Math.Round(objCurr.L4PriceUni * objCurr.Units, objCurr.Decimals);
                                    objCurr.L4UtiPrice = objCurr.L4Cost > 0 ? (objCurr.L4Price * 100 / objCurr.L4Cost) - 100 : 0;
                                    objCurr.L4Disc1 = 100 - (100 * objCurr.L4Price / objCurr.L4UPrice);
                                    objCurr.L4Disc2 = 0;
                                }
                                else
                                {
                                    if (objPrev.L4UtiPrice != objCurr.L4UtiPrice)
                                    {
                                        objCurr.L4Price = objCurr.L4Cost + Math.Round(objCurr.L4Cost * objCurr.L4UtiPrice / 100, objCurr.Decimals);
                                        objCurr.L4Disc1 = 100 - (100 * objCurr.L4Price / objCurr.L4UPrice);
                                        objCurr.L4Disc2 = 0;
                                        objCurr.L4PriceUni = Math.Round(objCurr.L4Price / objCurr.Units, objCurr.Decimals);
                                    }
                                }
                            }
                        }
                    }
                }
                #endregion
                #region PListID5
                if (objReg.PListID5 > 0)
                {
                    if (objPrev.L5PAdjPrec != objCurr.L5PAdjPrec)
                    {
                        objCurr.L5UPrice = objCurr.L5Cost + Math.Round(objCurr.L5Cost * objCurr.L5PAdjPrec / 100, 2);
                        objCurr.L5Price = objCurr.L5UPrice - Math.Round(objCurr.L5UPrice * objCurr.L5Disc1 / 100, objCurr.Decimals) -
                            Math.Round((objCurr.L5UPrice - Math.Round(objCurr.L5UPrice * objCurr.L5Disc1 / 100, 2)) * objCurr.L5Disc2 / 100, objCurr.Decimals);
                        objCurr.L5PriceUni = Math.Round(objCurr.L5Price / objCurr.Units, objCurr.Decimals);
                        objCurr.L5UtiPrice = objCurr.L5Cost > 0 ? (objCurr.L5Price * 100 / objCurr.L5Cost) - 100 : 0;
                    }
                    else
                    {
                        if (objPrev.L5Disc1 != objCurr.L5Disc1 || objPrev.L5Disc2 != objCurr.L5Disc2)
                        {
                            objCurr.L5Price = objCurr.L5UPrice - Math.Round(objCurr.L5UPrice * objCurr.L5Disc1 / 100, objCurr.Decimals) -
                                Math.Round((objCurr.L5UPrice - Math.Round(objCurr.L5UPrice * objCurr.L5Disc1 / 100, 2)) * objCurr.L5Disc2 / 100, objCurr.Decimals);
                            objCurr.L5PriceUni = Math.Round(objCurr.L5Price / objCurr.Units, objCurr.Decimals);
                            objCurr.L5UtiPrice = objCurr.L5Cost > 0 ? (objCurr.L5Price * 100 / objCurr.L5Cost) - 100 : 0;
                        }
                        else
                        {
                            if (objPrev.L5Price != objCurr.L5Price)
                            {
                                objCurr.L5Disc1 = 100 - (100 * objCurr.L5Price / objCurr.L5UPrice);
                                objCurr.L5Disc2 = 0;
                                objCurr.L5PriceUni = Math.Round(objCurr.L5Price / objCurr.Units, objCurr.Decimals);
                                objCurr.L5UtiPrice = objCurr.L5Cost > 0 ? (objCurr.L5Price * 100 / objCurr.L5Cost) - 100 : 0;
                            }
                            else
                            {
                                if (objPrev.L5PriceUni != objCurr.L5PriceUni)
                                {
                                    objCurr.L5Price = Math.Round(objCurr.L5PriceUni * objCurr.Units, objCurr.Decimals);
                                    objCurr.L5UtiPrice = objCurr.L5Cost > 0 ? (objCurr.L5Price * 100 / objCurr.L5Cost) - 100 : 0;
                                    objCurr.L5Disc1 = 100 - (100 * objCurr.L5Price / objCurr.L5UPrice);
                                    objCurr.L5Disc2 = 0;
                                }
                                else
                                {
                                    if (objPrev.L5UtiPrice != objCurr.L5UtiPrice)
                                    {
                                        objCurr.L5Price = objCurr.L5Cost + Math.Round(objCurr.L5Cost * objCurr.L5UtiPrice / 100, objCurr.Decimals);
                                        objCurr.L5Disc1 = 100 - (100 * objCurr.L5Price / objCurr.L5UPrice);
                                        objCurr.L5Disc2 = 0;
                                        objCurr.L5PriceUni = Math.Round(objCurr.L5Price / objCurr.Units, objCurr.Decimals);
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
            Edl256.InpcHelper.CopyObject((EdlDRO.Ventas.dgProductPricesComp)dtgParent.Items[dtgParent.SelectedIndex], objPrev);
        }
        #endregion

        #region dtgParent_SelectionChanged
        private void dtgParent_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dtgParent.SelectedIndex > -1)
            {
                EdlDRO.Ventas.dgProductPricesComp obj = (EdlDRO.Ventas.dgProductPricesComp)dtgParent.Items[dtgParent.SelectedIndex];
                dtgParent.Columns[07].IsReadOnly = obj.HTypeID < 2 ? true : false;
                dtgParent.Columns[15].IsReadOnly = obj.HTypeID < 2 ? true : false;
                dtgParent.Columns[23].IsReadOnly = obj.HTypeID < 2 ? true : false;
                dtgParent.Columns[31].IsReadOnly = obj.HTypeID < 2 ? true : false;
                dtgParent.Columns[39].IsReadOnly = obj.HTypeID < 2 ? true : false;
            }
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
                        DataGridRow row =Wpf256.DataGridHelper.GetSelectedRow(dtgParent);
                        DataGridCell cell = Wpf256.DataGridHelper.GetCell(dtgParent, row, 0);
                        object value = Wpf256.DataGridHelper.GetBoundValue(row, cell);
                        int ProductID = Edl256.Helper.ConvertToInt32(value);
                        objReg.Producto.Clear();
                        objReg.Producto.AddRange(objReg.Products.Where(x => x.ProductID == ProductID));
                        dtg.ItemsSource = objReg.Producto;
                        SetColums(dtg);
                        double ColWidth = (double)0;
                        ColWidth += Convert.ToDouble(dtgParent.Columns[1].Width.ToString());
                        ColWidth += Convert.ToDouble(dtgParent.Columns[2].Width.ToString());
                        ColWidth += Convert.ToDouble(dtgParent.Columns[3].Width.ToString());
                        ColWidth += Convert.ToDouble(dtgParent.Columns[4].Width.ToString());
                        ColWidth += Convert.ToDouble(dtgParent.Columns[5].Width.ToString());
                        dtg.Columns[1].Width = ColWidth;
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
