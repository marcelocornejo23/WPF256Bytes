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
    public partial class cnRegsSPricesList : Wpf256.cnRegs
    {
        private int ScreenIndex = Wpf256.bcApplication.ScreenResolutionIndex;
        private double ScreenWidth = Wpf256.bcApplication.ScreenResolutions[Wpf256.bcApplication.ScreenResolutionIndex].WinWidth;
        private bool ChgResolution = false;
        private bool SelPListID1 = false;
        private double dtgParentWidth = 0;
        private double pgbWidth = 0;
        private double Col1Width = 270;
        private double Col2Width = 125;
        private double Col3Width = 186;
        EdlDRO.Ventas.cmRegPricesList objReg;
        public cnRegsSPricesList()
        {
            _oEntContext = new EdlDRO.Ventas.cmRegPricesList();
            EdlDRO.Ventas.cmRegPricesList def = new EdlDRO.Ventas.cmRegPricesList();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            def.SetUtiCost = true;
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlDRO.Ventas.cmRegPricesList)_oEntContext;
            dtgParent.ItemsSource = objReg.Products;
            dtgParent.NotReSize = true;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            dtgParent._Action = Wpf256.Forms.Action.Insert;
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
                SetColums();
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
                objReg.PListID2 = 0;
                objReg.PListID3 = 0;
                objReg.PListID4 = 0;
                objReg.PListID5 = 0;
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
                BrlDRO.Ventas.brRegPricesList oBrl = new BrlDRO.Ventas.brRegPricesList();
                try
                {
                    oBrl.GetData(objReg, Wpf256.bcApplication._UserLog);
                    if (objReg.Products.Count == 0)
                        Wpf256.CustomControls.TaskDialog.Show("NO SE OBTUVIERON PRODUCTOS");
                    else
                    {
                        SetColums();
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
        private void SetColums()
        {
            Col1Width = 270;
            Col2Width = 125;
            Col3Width = 186;
            dtgParent.Columns[1].Width = Col1Width;
            dtgParent.Columns[2].Width = Col2Width;
            dtgParent.Columns[3].Width = Col3Width;
            int Col = 6;
            dtgParent.Columns[Col + 1].Visibility = objReg.SetUtiCost ? Visibility.Visible : Visibility.Collapsed;
            dtgParent.Columns[Col + 8].Visibility = objReg.PListID1 != 0 & objReg.SetPreUnit ? Visibility.Visible : Visibility.Collapsed;
            Col = 14;
            dtgParent.Columns[Col + 1].Visibility = objReg.PListID2 != 0 & !objReg.ValidPList & objReg.SetUtiCost ? Visibility.Visible : Visibility.Collapsed;
            dtgParent.Columns[Col + 2].Visibility = objReg.PListID2 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtgParent.Columns[Col + 3].Visibility = objReg.PListID2 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtgParent.Columns[Col + 4].Visibility = objReg.PListID2 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtgParent.Columns[Col + 5].Visibility = objReg.PListID2 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtgParent.Columns[Col + 6].Visibility = objReg.PListID2 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtgParent.Columns[Col + 7].Visibility = objReg.PListID2 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtgParent.Columns[Col + 8].Visibility = objReg.PListID2 != 0 & objReg.SetPreUnit ? Visibility.Visible : Visibility.Collapsed;
            Col += 8;
            dtgParent.Columns[Col + 1].Visibility = objReg.PListID3 != 0 & !objReg.ValidPList & objReg.SetUtiCost ? Visibility.Visible : Visibility.Collapsed;
            dtgParent.Columns[Col + 2].Visibility = objReg.PListID3 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtgParent.Columns[Col + 3].Visibility = objReg.PListID3 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtgParent.Columns[Col + 4].Visibility = objReg.PListID3 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtgParent.Columns[Col + 5].Visibility = objReg.PListID3 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtgParent.Columns[Col + 6].Visibility = objReg.PListID3 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtgParent.Columns[Col + 7].Visibility = objReg.PListID3 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtgParent.Columns[Col + 8].Visibility = objReg.PListID3 != 0 & objReg.SetPreUnit ? Visibility.Visible : Visibility.Collapsed;
            Col += 8;
            dtgParent.Columns[Col + 1].Visibility = objReg.PListID4 != 0 & !objReg.ValidPList & objReg.SetUtiCost ? Visibility.Visible : Visibility.Collapsed;
            dtgParent.Columns[Col + 2].Visibility = objReg.PListID4 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtgParent.Columns[Col + 3].Visibility = objReg.PListID4 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtgParent.Columns[Col + 4].Visibility = objReg.PListID4 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtgParent.Columns[Col + 5].Visibility = objReg.PListID4 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtgParent.Columns[Col + 6].Visibility = objReg.PListID4 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtgParent.Columns[Col + 7].Visibility = objReg.PListID4 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtgParent.Columns[Col + 8].Visibility = objReg.PListID4 != 0 & objReg.SetPreUnit ? Visibility.Visible : Visibility.Collapsed;
            Col += 8;
            dtgParent.Columns[Col + 1].Visibility = objReg.PListID5 != 0 & !objReg.ValidPList & objReg.SetUtiCost ? Visibility.Visible : Visibility.Collapsed;
            dtgParent.Columns[Col + 2].Visibility = objReg.PListID5 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtgParent.Columns[Col + 3].Visibility = objReg.PListID5 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtgParent.Columns[Col + 4].Visibility = objReg.PListID5 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtgParent.Columns[Col + 5].Visibility = objReg.PListID5 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtgParent.Columns[Col + 6].Visibility = objReg.PListID5 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtgParent.Columns[Col + 7].Visibility = objReg.PListID5 != 0 ? Visibility.Visible : Visibility.Collapsed;
            dtgParent.Columns[Col + 8].Visibility = objReg.PListID5 != 0 & objReg.SetPreUnit ? Visibility.Visible : Visibility.Collapsed;

            SetResolution();
        }
        #endregion

        #region Resolucion
        private void SetResolution()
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
            else
            {
                if (MaxWidth > ScreenWidth)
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
                //EdlDRO.Ventas.cmRegsPricesList obj = (EdlDRO.Ventas.cmRegsPricesList)_oEntContext;
                pgbUpdate(5);
                BrlDRO.Ventas.brRegPricesList oBrl = new BrlDRO.Ventas.brRegPricesList();
                //RetVal = oBrl.UpdProducts(obj, Wpf256.bcApplication._UserLog);
                pgbEnd();
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            return RetVal;
        }
        #endregion
        public override void Debug()
        {
        }
    }
}
