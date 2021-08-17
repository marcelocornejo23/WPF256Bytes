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
    public partial class cnRegsPPricesList : Wpf256.cnRegs
    {
        public cnRegsPPricesList()
        {
            _oEntContext = new EdlDRO.Compras.cmRegPricesList();
            EdlDRO.Compras.cmRegPricesList def = new EdlDRO.Compras.cmRegPricesList();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            Loaded += OnLoaded;
            InitializeComponent();
            EdlDRO.Compras.cmRegPricesList obj = (EdlDRO.Compras.cmRegPricesList)_oEntContext;
            dtgParent.ItemsSource = obj.Products;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            dtgParent._Action = Wpf256.Forms.Action.Insert;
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
                PTypeID.IsEnabled = true;
                btnSearch.IsEnabled = false;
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
            EdlDRO.Compras.cmRegPricesList obj = (EdlDRO.Compras.cmRegPricesList)_oEntContext;
            if (obj.LaboratoryID != 0)
            {
                BrlDRO.Compras.brRegPricesList oBrl = new BrlDRO.Compras.brRegPricesList();
                try
                {
                    oBrl.GetProducts(obj.Products, obj.LaboratoryID, obj.PTypeID,
                        Wpf256.bcApplication._UserLog);
                    if (obj.Products.Count == 0)
                        Wpf256.CustomControls.TaskDialog.Show("REGISTRO DE PRECIOS BASES", "NO EXISTEN PRODUCTOS");
                    else
                    {
                        LaboratoryID.IsEnabled = false;
                        PTypeID.IsEnabled = false;
                        btnSearch.IsEnabled = false;
                        dtgParent.IsEnabled = true;
                        dtgParent.SelectedIndex = 0;
                        DataGridCell FirstCell = Wpf256.DataGridHelper.GetCell(dtgParent, 0, 0);
                        if (FirstCell != null) FirstCell.Focus();
                    }
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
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
                EdlDRO.Compras.cmRegPricesList obj = (EdlDRO.Compras.cmRegPricesList)_oEntContext;
                pgbUpdate(5);
                BrlDRO.Compras.brRegPricesList oBrl = new BrlDRO.Compras.brRegPricesList();
                RetVal = oBrl.UpdProducts(obj, Wpf256.bcApplication._UserLog);
                pgbEnd();
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            return RetVal;
        }
        #endregion

        #region LaboratoryID_RaiseValueChanged
        private void LaboratoryID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.cmRegPricesList obj = (EdlDRO.Compras.cmRegPricesList)_oEntContext;
            bool IsEnabled = obj.LaboratoryID == 0 ? false : true;
            Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
            if (chw != null)
            {
                Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                ucr.btnEnabled(IsEnabled, IsEnabled);
            }
            btnSearch.IsEnabled = IsEnabled;
        }
        #endregion
    }
}
