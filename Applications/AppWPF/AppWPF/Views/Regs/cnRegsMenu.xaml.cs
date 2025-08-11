using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace AppWPF
{
    public partial class cnRegsMenu : Wpf256.cnRegs
    {
        // COLECTIONVIEW NO PERMITE AGREGAR REGISTRO, DA ERROR POR ESO NO AGRUPO POR PADNAME COMO EN PERMISOS
        // EN SOURCECONTROL 17/08/19 ESTABA APLICADO COLLECTIONVIEW
        public cnRegsMenu()
        {
            _oEntContext = new EdlWPF.rgMenu();
            Loaded += OnLoaded;
            InitializeComponent();
            EdlWPF.rgMenu obj = (EdlWPF.rgMenu)_oEntContext;
            dtgParent.ItemsSource = obj.Detail;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            dtgParent.FormAction = Wpf256.Forms.Action.Insert;
            Init();
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                PadID.IsEnabled = true;
                dtgParent.CanUserAddRows = false;
                btnBegin.IsEnabled = true;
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
                btnBegin.IsEnabled = false;
                dtgParent.CanUserAddRows = true;
                dtgParent.IsReadOnlyChanged();
                PadID.IsEnabled = false;
                EdlWPF.rgMenu obj = (EdlWPF.rgMenu)_oEntContext;
                obj.ResetList();
                BrlWPF.brRegsMenu oBiz = new BrlWPF.brRegsMenu();
                oBiz.GetData(obj.Detail, obj.PadID, Wpf256.bcApplication._UserLog);
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(true, true);
                }
                if (obj.Detail.Count > 0)
                {
                    dtgParent.SelectedIndex = 0;
                    DataGridCell FirstCell = Wpf256.DataGridHelper.GetCell(dtgParent, 0, 1);
                    if (FirstCell != null) FirstCell.Focus();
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
                EdlWPF.rgMenu obj = (EdlWPF.rgMenu)_oEntContext;
                pgbBegin(10);
                if (!obj.Detail[obj.Detail.Count - 1].IsValid)
                    obj.Detail.RemoveAt(obj.Detail.Count - 1);
                pgbUpdate(5);
                BrlWPF.brRegsMenu oBiz = new BrlWPF.brRegsMenu();
                int Flag = oBiz.UpdData(obj.Detail, Wpf256.bcApplication._UserLog);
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
            EdlWPF.rgMenu obj = (EdlWPF.rgMenu)_oEntContext;
        }
    }
}
