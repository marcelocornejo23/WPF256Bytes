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
    public partial class cnRegsProductsHosp : Wpf256.cnRegs
    {
        EdlDRO.cmRegProductsHosp objReg;
        public cnRegsProductsHosp()
        {
            _oEntContext = new EdlDRO.cmRegProductsHosp();
            EdlDRO.cmRegProductsHosp def = new EdlDRO.cmRegProductsHosp();
            Edl256.InpcHelper.ResetProperties(def);
            def.Pendientes = true;
            def.FilterLab = true;
            def.FilterDro = true;
            def.InfDate = DateTime.ParseExact("20100101", "yyyyMMdd", null);
            _oDefContext = def;
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlDRO.cmRegProductsHosp)_oEntContext;
            dtgParent.ItemsSource = objReg.Products;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            dtgParent._Action = Wpf256.Forms.Action.Insert;
            dtgParent.IsReadOnly = false;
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
                LaboratoryID.IsEnabled = true;
                DrugID.IsEnabled = true;
                btnSearch.IsEnabled = true;
                dtgParent.IsEnabled = false;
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
            pgbBegin(10);
            BrlDRO.brRegProductsHosp oBrl = new BrlDRO.brRegProductsHosp();
            try
            {
                pgbUpdate(5);
                oBrl.GetProductsCli(objReg, Wpf256.bcApplication._UserLog);
                if (objReg.Products.Count == 0)
                    Wpf256.CustomControls.TaskDialog.ShowWarning("NO EXISTEN PRODUCTOS");
                else
                {
                    LaboratoryID.IsEnabled = false;
                    DrugID.IsEnabled = false;
                    btnSearch.IsEnabled = false;
                    dtgParent.IsEnabled = true;
                    dtgParent.SelectedIndex = 0;
                    Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                    if (chw != null)
                    {
                        Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                        ucr.btnEnabled(true, true);
                    }
                    DataGridCell FirstCell = Wpf256.DataGridHelper.GetCell(dtgParent, 0, 0);
                    if (FirstCell != null) FirstCell.Focus();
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

        #region dtgParent_DataGridCellValue
        private void dtgParent_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            if (dtgParent.SelectedIndex > -1)
            {
                EdlDRO.dgProductHosp obj = (EdlDRO.dgProductHosp)dtgParent.Items[dtgParent.SelectedIndex];
                if (obj.ProductID == 0)
                {
                    obj.Units = 0;
                    obj.HTypeID = 0;
                    obj.QtyDisp = 0;
                    obj.IngDate = DateTime.ParseExact("20010101", "yyyyMMdd", null);
                    obj.IngID = 0;
                    obj.Remito = "";
                    obj.Factura = "";
                }
                if (obj.Units == 0) obj.UnitsFox = 0;
                if (obj.ProdFoxID > 0 & obj.Units > 0 & obj.UnitsFox < obj.Units)
                    obj.UnitsFox = obj.Units;
                if (obj.ProdCliID > 0 & obj.UnitsCli < 0)
                    obj.UnitsCli = 0;
            }
            objReg.UpdTotal();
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
                BrlDRO.brRegProductsHosp oBrl = new BrlDRO.brRegProductsHosp();
                RetVal = oBrl.UpdProductsHos(objReg.Products, Wpf256.bcApplication._UserLog);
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
