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
    public partial class cnRegsAppDocs : Wpf256.cnRegs
    {
        private ListCollectionView _collectionView;
        public cnRegsAppDocs()
        {
            _oEntContext = new EdlERP.rgAppDocs();
            Loaded += OnLoaded;
            InitializeComponent();
            EdlERP.rgAppDocs obj = (EdlERP.rgAppDocs)_oEntContext;
            dtgParent.ItemsSource = obj.Detail;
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
                EdlERP.rgAppDocs obj = (EdlERP.rgAppDocs)_oEntContext;
                BrlERP.brRegsAppDocs oBiz = new BrlERP.brRegsAppDocs();
                oBiz.GetData(obj.Detail, Wpf256.bcApplication._UserLog);
                _collectionView = new ListCollectionView(obj.Detail);
                _collectionView.GroupDescriptions.Add(new PropertyGroupDescription("DocType"));
                dtgParent.ItemsSource = _collectionView;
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
                EdlERP.rgAppDocs obj = (EdlERP.rgAppDocs)_oEntContext;
                pgbBegin(10);
                if (!obj.Detail[obj.Detail.Count - 1].IsValid)
                    obj.Detail.RemoveAt(obj.Detail.Count - 1);
                pgbUpdate(5);
                BrlERP.brRegsAppDocs oBiz = new BrlERP.brRegsAppDocs();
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

        #region  dtgParent_RowDelete
        private void dtgParent_DataGridRowDelete(object sender, RoutedEventArgs e)
        {
            EdlERP.rgAppDocs obj = (EdlERP.rgAppDocs)_oEntContext;
            obj.Detail.RemoveAt(dtgParent.SelectedIndex);
        }
        #endregion
    }
}
