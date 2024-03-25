using System;
using System.Collections.Generic;
using System.Drawing.Text;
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
    public partial class cnRegsPPricesList : Wpf256.cnRegs
    {
        private int ScreenIndex = Wpf256.bcApplication.ScreenResolutionIndex;
        private double ScreenWidth = Wpf256.bcApplication.ScreenResolutions[Wpf256.bcApplication.ScreenResolutionIndex].WinWidth;
        private double dtgParentWidth = 0;
        private double pgbWidth = 0;
        List<EdlDRO.Compras.cmPLabPricesList> oCollection = new List<EdlDRO.Compras.cmPLabPricesList>();
        EdlDRO.Compras.cmRegPricesList objReg;
        private List<EdlDRO.Compras.dgPricesListProduct> oColProds = new List<EdlDRO.Compras.dgPricesListProduct>();
        private bool ApplyDtos = false;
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
                //Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                //if (chw != null)
                //{
                //    chw._oPermission.IsEnabledI = false;
                //    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                //    ucr.SetButtons();
                //    ucr.btnEnabled(false, false);
                //}
                LaboratoryID.IsEnabled = true;
                btnApply.IsEnabled = false;
                btnSearch.IsEnabled = true;
                dtgParent.IsEnabled = false;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region btnApply
        private void btnApply_Click(object sender, RoutedEventArgs e)
        {
            if (Wpf256.CustomControls.TaskDialog.ShowNoYes("DESEA APLICAR LOS DESCUENTOS") == MessageBoxResult.Yes)
            {
                foreach (EdlDRO.Compras.dgPricesListProduct item in objReg.Products)
                {
                    if (!ApplyDtos)
                    {
                        item.Discount1 = objReg.Disc1;
                        item.Discount2 = objReg.Disc2;
                        item.Discount3 = objReg.Disc3;
                    }
                    else
                    {
                        foreach (EdlDRO.Compras.dgPricesListProduct itep in oColProds.Where(x => x.Index == item.Index).ToList())
                        {
                            item.Discount1 = itep.Discount1;
                            item.Discount2 = itep.Discount2;
                            item.Discount3 = itep.Discount3;
                        }
                    }
                }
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
                    btnApply.IsEnabled = true;
                    btnSearch.IsEnabled = false;
                    dtgParent.IsEnabled = true;
                    if (objReg.Products.Count > 0)
                    {
                        oColProds.Clear();
                        oColProds.AddRange(objReg.Products);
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
                //oBrl.GetProducts(objReg, Wpf256.bcApplication._UserLog);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        public override void Debug()
        {
        }
    }
}
