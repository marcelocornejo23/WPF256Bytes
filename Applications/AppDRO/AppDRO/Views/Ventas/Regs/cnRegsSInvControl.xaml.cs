using System;
using System.Collections.Generic;
using System.Diagnostics;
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
    public partial class cnRegsSInvControl : Wpf256.cnRegs
    {
        EdlDRO.Ventas.cmRegSInvControl objReg;
        public cnRegsSInvControl()
        {
            _oEntContext = new EdlDRO.Ventas.cmRegSInvControl();
            EdlDRO.Ventas.cmRegSInvControl def = new EdlDRO.Ventas.cmRegSInvControl();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            def.InvTypeID = 1;
            def.DateIni = DateTime.Now;
            def.DateEnd = DateTime.Now;
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlDRO.Ventas.cmRegSInvControl)_oEntContext;
            dtgParent.ItemsSource = objReg.Products;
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
                InvTypeID.IsEnabled = true;
                CustomerID.IsEnabled = true;
                ProductID.IsEnabled = true;
                DateIni.IsEnabled = true;
                DateEnd.IsEnabled = true;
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
            btnSearch.IsEnabled = false;
            BrlDRO.Ventas.brRegSInvControl oBrl = new BrlDRO.Ventas.brRegSInvControl();
            try
            {
                pgbBegin(4);
                pgbUpdate(2);
                oBrl.GetData(objReg, Wpf256.bcApplication._UserLog);
                pgbUpdate(3);
                if (objReg.Products.Count == 0)
                {
                    Wpf256.CustomControls.TaskDialog.Show("NO SE ENCONTRARON FACTURAS");
                    btnSearch.IsEnabled = true;
                }
                else
                {
                    InvTypeID.IsEnabled = false;
                    CustomerID.IsEnabled = false;
                    ProductID.IsEnabled = false;
                    DateIni.IsEnabled = false;
                    DateEnd.IsEnabled = false;
                    dtgParent.IsEnabled = true;
                    dtgParent.SelectedIndex = 0;
                    Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                    if (chw != null)
                    {
                        Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                        ucr.btnEnabled(true, true);
                    }
                }
                pgbEnd();
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                Init();
            }
            finally
            {
                pgbEnd();
            }
        }
        #endregion

        #region Process
        public override string Process()
        {
            int RetVal = 0;
            try
            {
                pgbBegin(10);
                pgbUpdate(5);
                BrlDRO.Ventas.brRegSInvControl oBrl = new BrlDRO.Ventas.brRegSInvControl();
                RetVal = oBrl.UpdData(objReg, Wpf256.bcApplication._UserLog);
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
