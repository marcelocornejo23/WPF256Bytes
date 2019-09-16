using System;
using System.Collections.Generic;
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
    public partial class cnRegsSalesManagers : Wpf256.cnRegs
    {
        public cnRegsSalesManagers()
        {
            _oEntContext = new EdlDRO.rgSalesManager();
            Loaded += OnLoaded;
            InitializeComponent();
            EdlDRO.rgSalesManager obj = (EdlDRO.rgSalesManager)_oEntContext;
            dtgParent.ItemsSource = obj.Users;
            dtgParent._Action = Wpf256.Forms.Action.Insert;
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
                EdlDRO.rgSalesManager obj = (EdlDRO.rgSalesManager)_oEntContext;
                BrlDRO.brRegsSalesManagers oBiz = new BrlDRO.brRegsSalesManagers();
                oBiz.GetData(obj.Users, Wpf256.bcApplication._UserLog);
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(true, true);
                }
                dtgParent.GetCell(0, 1).Focus();
                dtgParent.BeginEdit();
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
                EdlDRO.rgSalesManager obj = (EdlDRO.rgSalesManager)_oEntContext;
                pgbBegin(10);
                BrlDRO.brRegsSalesManagers oBiz = new BrlDRO.brRegsSalesManagers();
                int Flag = oBiz.UpdData(obj.Users, Wpf256.bcApplication._UserLog);
                pgbEnd();
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            return RetVal;
        }
        #endregion

        #region  dtgParent_RowDelete
        private void dtgParent_DataGridRowDelete(object sender, RoutedEventArgs e)
        {
            EdlDRO.rgSalesManager obj = (EdlDRO.rgSalesManager)_oEntContext;
            obj.Users.RemoveAt(dtgParent.SelectedIndex);
        }
        #endregion

        #region dtgParent_DataGridCellValue
        private void dtgParent_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dtgParent.SelectedIndex > -1)
                {
                    EdlDRO.dgSalesManager obj = (EdlDRO.dgSalesManager)dtgParent.Items[dtgParent.SelectedIndex];
                    if (obj.UserID != 0 & obj.Active == null)
                    {
                        obj.Active = true;
                    }
                }
            }
            catch { }
        }
        #endregion
    }
}
