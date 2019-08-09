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

namespace AppERP
{
    public partial class cnRegsSUserAccess : Wpf256.cnRegs
    {
        private ListCollectionView _collectionView;
        public cnRegsSUserAccess()
        {
            _oEntContext = new EdlERP.Deudores.rgUserAccess();
            Loaded += OnLoaded;
            InitializeComponent();
            EdlERP.Deudores.rgUserAccess obj = (EdlERP.Deudores.rgUserAccess)_oEntContext;
            dtgGroups.ItemsSource = obj.Groups;
            dtgParent.ItemsSource = obj.Entities;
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
                Wpf256.InpcHelper.ResetProperties(_oEntContext);
                UserID.IsEnabled = true;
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
            EdlERP.Deudores.rgUserAccess obj = (EdlERP.Deudores.rgUserAccess)_oEntContext;
            if (obj.UserID == 0)
            {
                Wpf256.CustomControls.TaskDialog.Show("DEBE SELECCIONAR UN USUARIO");
            }
            else
            {
                try
                {
                    BrlERP.Deudores.brRegsUserAccess oBiz = new BrlERP.Deudores.brRegsUserAccess();
                    oBiz.GetData(obj, Wpf256.bcApplication._UserLog);
                    _collectionView = new ListCollectionView(obj.Groups);
                    _collectionView.GroupDescriptions.Add(new PropertyGroupDescription("GroupName"));
                    dtgGroups.ItemsSource = _collectionView;
                    Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                    if (chw != null)
                    {
                        Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                        ucr.btnEnabled(true, true);
                    }
                    dtgGroups.GetCell(0, 1).Focus();
                    dtgGroups.BeginEdit();
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                    Init();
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
                EdlERP.Deudores.rgUserAccess obj = (EdlERP.Deudores.rgUserAccess)_oEntContext;
                pgbBegin(10);
                if (!obj.Detail[obj.Detail.Count - 1].IsValid)
                    obj.Detail.RemoveAt(obj.Detail.Count - 1);
                pgbUpdate(5);
                BrlERP.Deudores.brRegsUserAccess oBiz = new BrlERP.Deudores.brRegsUserAccess();
                oBiz.UpdData(obj, Wpf256.bcApplication._UserLog);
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
            EdlERP.Deudores.rgUserAccess obj = (EdlERP.Deudores.rgUserAccess)_oEntContext;
            obj.Entities.RemoveAt(dtgParent.SelectedIndex);
        }
        #endregion

        public override void Debug()
        {
            EdlERP.Deudores.rgUserAccess obj = (EdlERP.Deudores.rgUserAccess)_oEntContext;
        }
    }
}
