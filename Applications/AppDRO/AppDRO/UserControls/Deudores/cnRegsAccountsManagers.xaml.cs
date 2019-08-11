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
    public partial class cnRegsAccountsManagers : Wpf256.cnRegs
    {
        public cnRegsAccountsManagers()
        {
            _oEntContext = new EdlDRO.rgAccountsManager();
            Loaded += OnLoaded;
            InitializeComponent();
            EdlDRO.rgAccountsManager obj = (EdlDRO.rgAccountsManager)_oEntContext;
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
                EdlDRO.rgAccountsManager obj = (EdlDRO.rgAccountsManager)_oEntContext;
                BrlDRO.brRegsAccountsManagers oBiz = new BrlDRO.brRegsAccountsManagers();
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
                EdlDRO.rgAccountsManager obj = (EdlDRO.rgAccountsManager)_oEntContext;
                pgbBegin(10);
                BrlDRO.brRegsAccountsManagers oBiz = new BrlDRO.brRegsAccountsManagers();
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
            EdlDRO.rgAccountsManager obj = (EdlDRO.rgAccountsManager)_oEntContext;
            obj.Users.RemoveAt(dtgParent.SelectedIndex);
        }
        #endregion

        #region dtgParent_DataGridCellValue
        private void dtgParent_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            if (dtgParent.SelectedIndex > -1)
            {
                EdlDRO.dgAccountsManager obj = (EdlDRO.dgAccountsManager)dtgParent.Items[dtgParent.SelectedIndex];
                if (obj.UserID != 0 & obj.Active == null)
                {
                    obj.Active = true;
                }
            }
        }
        #endregion
    }
}
