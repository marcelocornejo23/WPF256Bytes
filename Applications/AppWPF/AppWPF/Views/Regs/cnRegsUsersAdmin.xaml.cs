using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using Wpf256.Forms;

namespace AppWPF
{
    public partial class cnRegsUsersAdmin : Wpf256.cnRegs
    {
        EdlWPF.rgUserGroupAdmin objReg;

        public cnRegsUsersAdmin()
        {
            _oEntContext = new EdlWPF.rgUserGroupAdmin();
            Loaded += OnLoaded;
            InitializeComponent();
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            DataContext = _oEntContext;
            objReg = (EdlWPF.rgUserGroupAdmin)_oEntContext;
            dtgParent.ItemsSource = objReg.UserGroupAdmins;
            Init();
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                Edl256.InpcHelper.ResetProperties(_oEntContext);
                btnBegin.IsEnabled = true;
                UserID.IsEnabled = true;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region btnBegin
        private void btnBegin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                BrlWPF.brRegsUserGroupAdmins oBiz = new BrlWPF.brRegsUserGroupAdmins();
                oBiz.GetData(objReg, Wpf256.bcApplication._UserLog);
                if (objReg.UserGroupAdmins.Count == 0)
                    Wpf256.CustomControls.TaskDialog.Show("NO SE OBTUVO NINGUN RESULTADO", "DEBE INGRESAR LOS PARAMETROS DE BUSQUEDA");
                else
                {
                    btnBegin.IsEnabled = false;
                    UserID.IsEnabled = false;
                    Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                    if (chw != null)
                    {
                        Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                        ucr.btnEnabled(true, true);
                    }
                    dtgParent.IsEnabled = true;
                    dtgParent.SelectedIndex = 0;
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                Init();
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
                BrlWPF.brRegsUserGroupAdmins oBiz = new BrlWPF.brRegsUserGroupAdmins();
                int Flag = oBiz.UpdData(objReg.UserGroupAdmins, Wpf256.bcApplication._UserLog);
                pgbEnd();
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            return RetVal;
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
                foreach (var item in objReg.UserGroupAdmins)
                {
                    item.Active = Enabled;
                }
            }
            else
            {
                if (dep is DataGridCell)
                {
                    DataGridCell cell = dep as DataGridCell;
                    int IndexRow = Wpf256.DataGridHelper.GetRowIndex(cell);
                    objReg.UserGroupAdmins[IndexRow].Active = Enabled;  

                }
            }
        }
        #endregion
        public override void Debug()
        {
            
        }
    }
}
