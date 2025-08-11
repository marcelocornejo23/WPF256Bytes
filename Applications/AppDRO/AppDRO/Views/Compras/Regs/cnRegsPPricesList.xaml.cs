using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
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
    public partial class cnRegsPPricesList : Wpf256.cnRegs
    {
        private int ScreenIndex = Wpf256.bcApplication.ScreenResolutionIndex;
        private double ScreenWidth = Wpf256.bcApplication.ScreenResolutions[Wpf256.bcApplication.ScreenResolutionIndex].WinWidth;
        private double dtgParentWidth = 0;
        private double pgbWidth = 0;
        List<EdlDRO.Compras.cmRLabPricesList> oCollection = new List<EdlDRO.Compras.cmRLabPricesList>();
        EdlDRO.Compras.cmRegPricesList objReg;
        private List<EdlDRO.Compras.dgPricesListProduct> oColProds = new List<EdlDRO.Compras.dgPricesListProduct>();
        private bool ApplyDtoLab = false;
        private bool ApplyDtoPro = false;
        private bool ApplyDt1Lab = false;
        private bool ApplyDt2Lab = false;
        private bool ApplyDt3Lab = false;
        private bool ApplyNoCtrl = false;   
        private bool UpdData;
        public cnRegsPPricesList()
        {
            _oEntContext = new EdlDRO.Compras.cmRegPricesList();
            EdlDRO.Compras.cmRegPricesList def = new EdlDRO.Compras.cmRegPricesList();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            def.StdID = " ";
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
                //Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                //if (chw != null)
                //{
                //    chw._oPermission.IsEnabledI = false;
                //    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                //    ucr.SetButtons();
                //    ucr.btnEnabled(false, false);
                //}
                LaboratoryID.IsEnabled = true;
                btnApplyLab.IsEnabled = false;
                btnApplyPro.IsEnabled = false;
                btnApplyDt1.IsEnabled = false;
                btnApplyDt2.IsEnabled = false;
                btnApplyDt3.IsEnabled = false;
                btnNControl.IsEnabled = false;
                btnSearch.IsEnabled = true;
                dtgParent.IsEnabled = false;
                ApplyDtoLab = false;
                ApplyDtoPro = false;
                ApplyDt1Lab = false;
                ApplyDt2Lab = false;
                ApplyDt3Lab = false;
                ApplyNoCtrl = false;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region btnApplyLab
        private void btnApplyLab_Click(object sender, RoutedEventArgs e)
        {
            if (Wpf256.CustomControls.TaskDialog.ShowNoYes("DESCUENTOS LABORATORIO", !ApplyDtoLab ? "DESEA APLICAR LOS DESCUENTOS" : "DESEA QUITAR LOS DESCUENTOS") == MessageBoxResult.Yes)
            {
                foreach (EdlDRO.Compras.dgPricesListProduct item in objReg.Products)
                {
                    item.LDisc1 = !ApplyDtoLab ? objReg.Disc1 : 0;
                    item.LDisc2 = !ApplyDtoLab ? objReg.Disc2 : 0;
                    item.LDisc3 = !ApplyDtoLab ? objReg.Disc3 : 0;
                }
                ApplyDtoLab = !ApplyDtoLab;
            }
        }
        #endregion

        #region btnApplyPro
        private void btnApplyPro_Click(object sender, RoutedEventArgs e)
        {
            if (Wpf256.CustomControls.TaskDialog.ShowNoYes("DESCUENTOS PRODUCTOS", !ApplyDtoPro ? "DESEA APLICAR LOS DESCUENTOS" : "DESEA QUITAR LOS DESCUENTOS") == MessageBoxResult.Yes)
            {
                foreach (EdlDRO.Compras.dgPricesListProduct item in objReg.Products)
                {
                    item.LDisc1 = !ApplyDtoPro ? item.PDisc1 : 0;
                    item.LDisc2 = !ApplyDtoPro ? item.PDisc2 : 0;
                    item.LDisc3 = !ApplyDtoPro ? item.PDisc3 : 0;
                }
                ApplyDtoPro = !ApplyDtoPro;
            }
        }
        #endregion

        #region btnApplyDt1
        private void btnApplyDt1_Click(object sender, RoutedEventArgs e)
        {
            if (Wpf256.CustomControls.TaskDialog.ShowNoYes("PRIMER DESCUENTO LABORATORIO", !ApplyDt1Lab ? "DESEA APLICAR EL DESCUENTO" : "DESEA QUITAR EL DESCUENTO") == MessageBoxResult.Yes)
            {
                foreach (EdlDRO.Compras.dgPricesListProduct item in objReg.Products)
                {
                    item.LDisc1 = !ApplyDt1Lab ? objReg.Disc1 : 0;
                }
                ApplyDt1Lab = !ApplyDt1Lab;
            }
        }
        #endregion

        #region btnApplyDt2
        private void btnApplyDt2_Click(object sender, RoutedEventArgs e)
        {
            if (Wpf256.CustomControls.TaskDialog.ShowNoYes("SEGUNDO DESCUENTO LABORATORIO", !ApplyDt2Lab ? "DESEA APLICAR EL DESCUENTO" : "DESEA QUITAR EL DESCUENTO") == MessageBoxResult.Yes)
            {
                foreach (EdlDRO.Compras.dgPricesListProduct item in objReg.Products)
                {
                    item.LDisc2 = !ApplyDt2Lab ? objReg.Disc2 : 0;
                }
                ApplyDt2Lab = !ApplyDt2Lab;
            }
        }
        #endregion

        #region btnApplyDt3
        private void btnApplyDt3_Click(object sender, RoutedEventArgs e)
        {
            if (Wpf256.CustomControls.TaskDialog.ShowNoYes("TERDER DESCUENTO LABORATORIO", !ApplyDt3Lab ? "DESEA APLICAR EL DESCUENTO" : "DESEA QUITAR EL DESCUENTO") == MessageBoxResult.Yes)
            {
                foreach (EdlDRO.Compras.dgPricesListProduct item in objReg.Products)
                {
                    item.LDisc3 = !ApplyDt3Lab ? objReg.Disc3 : 0;
                }
                ApplyDt3Lab = !ApplyDt3Lab;
            }
        }
        #endregion

        #region btnNControl
        private void btnNControl_Click(object sender, RoutedEventArgs e)
        {
            if (Wpf256.CustomControls.TaskDialog.ShowNoYes("CONTROL DE VARIACION DE COSTOS", !ApplyNoCtrl ? "DESEA QUITAR EL CONTROL" : "DESEA APLICAR EL CONTROL") == MessageBoxResult.Yes)
            {
                foreach (EdlDRO.Compras.dgPricesListProduct item in objReg.Products)
                {
                    item.NoControlar = !ApplyNoCtrl ? true : false;
                }
                ApplyNoCtrl = !ApplyNoCtrl;
            }
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            BrlDRO.Compras.brRegPricesList oBrl = new BrlDRO.Compras.brRegPricesList();
            try
            {
                int ItemCount = oBrl.GetPricesList(objReg, oCollection, Wpf256.bcApplication._UserLog);
                _oEntCollection.Clear();
                _oEntCollection.AddRange(oCollection);
                if (ItemCount == 0)
                {
                    if (String.IsNullOrEmpty(objReg.StdID))
                        Wpf256.CustomControls.TaskDialog.Show("NO SE ENCONTRO NINGUNA LISTA PENDIENTE DE CONTROL");
                    else
                        Wpf256.CustomControls.TaskDialog.Show("NO SE ENCONTRO NINGUNA LISTA");
                }
                else
                {
                    if (ItemCount > 1)
                    {
                        QueryShow(ItemCount);
                    }
                    else
                    {
                        QueryClose(0);
                    }
                    Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                    if (chw != null)
                    {
                        Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                        ucr.btnEnabled(true, true);
                    }
                    LaboratoryID.IsEnabled = false;
                    btnApplyLab.IsEnabled = true;
                    btnApplyPro.IsEnabled = true;
                    btnApplyDt1.IsEnabled = true;
                    btnApplyDt2.IsEnabled = true;
                    btnApplyDt3.IsEnabled = true;
                    btnNControl.IsEnabled = true;
                    btnSearch.IsEnabled = false;
                    dtgParent.IsEnabled = true;
                    if (objReg.Products.Count > 0)
                    {
                        oColProds.Clear();
                        foreach (EdlDRO.Compras.dgPricesListProduct item in objReg.Products)
                        {
                            EdlDRO.Compras.dgPricesListProduct oEntity = new EdlDRO.Compras.dgPricesListProduct();
                            oEntity.Index = item.Index;
                            oEntity.ProductID = item.ProductID;
                            oEntity.LDisc1 = item.LDisc1;
                            oEntity.LDisc2 = item.LDisc2;
                            oEntity.LDisc2 = item.LDisc3;
                            oColProds.Add(oEntity);
                        }
                        dtgParent.SelectedIndex = 0;
                        DataGridCell FirstCell = Wpf256.DataGridHelper.GetCell(dtgParent, 0, 0);
                        if (FirstCell != null) FirstCell.Focus();
                    }
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region ValidBeginProcess
        public override string ValidBeginProcess()
        {
            string RetVal = "";
            if (objReg.Products.Where(x => x.UpdData).Count() == 0)
            { RetVal = "NO SE SELECCIONO NINGUN PRODUCTO"; }
            if (string.IsNullOrEmpty(RetVal))
            {
                int NoUpdData = objReg.Products.Where(x => !x.UpdData).Count();
                if (NoUpdData > 0)
                    RetVal = "*" + (NoUpdData == 1 ? "HAY UN PRODUCTO QUE NO SE ACTUALIZARA" :
                        "NO SE ACTUALIZARAN " + NoUpdData.ToString().Trim() + " PRODUCTOS");
                if (string.IsNullOrEmpty(RetVal))
                {
                    if (objReg.Products.Where(x => x.UpdData & x.LDisc1 > 0).Count() == 0)
                    RetVal = "*NO SE APLICARON LOS DESCUENTOS";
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
                BrlDRO.Compras.brRegPricesList oBrl = new BrlDRO.Compras.brRegPricesList();
                RetVal = oBrl.UpdPricesList(objReg, Wpf256.bcApplication._UserLog);
                pgbEnd();
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            return RetVal;
        }
        #endregion

        #region QueryClose
        public override void QueryClose(int Item)
        {
            objReg.DocID = oCollection[Item].DocID;
            objReg.StdID = oCollection[Item].StdID;
            objReg.DocDate = oCollection[Item].DocDate;
            objReg.LaboratoryID = oCollection[Item].LaboratoryID;
            objReg.LaboratoryName = oCollection[Item].LaboratoryName;
            objReg.ListNum = oCollection[Item].ListNum;
            objReg.LListName = oCollection[Item].LListName;
            objReg.LListNote = oCollection[Item].LListNote;
            objReg.Disc1 = oCollection[Item].Disc1;
            objReg.Disc2 = oCollection[Item].Disc2;
            objReg.Disc3 = oCollection[Item].Disc3;
            LaboratoryID.UpdList(objReg.LaboratoryID);
            Edl256.InpcHelper.CopyObject(oCollection[Item], _oEntContext);
            BrlDRO.Compras.brRegPricesList oBrl = new BrlDRO.Compras.brRegPricesList();
            try
            {
                oBrl.GetPricesProd(objReg, Wpf256.bcApplication._UserLog);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region dtgParent_MouseClick
        private void dtgParent_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            dtgParent_MouseClick(e, false);
        }

        private void dtgParent_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            dtgParent_MouseClick(e, true);
        }

        private void dtgParent_MouseClick(MouseButtonEventArgs e, bool Enabled)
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
                int IndexCol = columnHeader.DisplayIndex;
                if (IndexCol == 20)
                {
                    UpdData = !UpdData;
                    foreach (EdlDRO.Compras.dgPricesListProduct item in objReg.Products)
                    {
                        item.UpdData = !item.UpdPPrice & !item.UpdReplCost ? false : UpdData;
                    }
                }
            }
        }
        #endregion

        #region CheckIsCustom
        private void CheckBox_Events(object sender, RoutedEventArgs e)
        {
            if (dtgParent.SelectedItem != null)
            {
                EdlDRO.Compras.dgPricesListProduct item = (EdlDRO.Compras.dgPricesListProduct)dtgParent.SelectedItem;
                //if (!item.UCostCli || (!item.UpdPPrice & !item.UpdReplCost))
                //{
                //    item.UpdData = false;
                //}
                if (!item.UpdPPrice & !item.UpdReplCost)
                {
                    item.UpdData = false;
                }
            }
        }

        #endregion
        public override void Debug()
        {
        }
    }
}
