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
        public List<EdlWPF.dgMenu> _oEntCollection = new List<EdlWPF.dgMenu>();
        private ListCollectionView _collectionView;
        public cnRegsMenu()
        {
            _oEntContext = new EdlWPF.rgMenu();
            Loaded += OnLoaded;
            InitializeComponent();
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            dtgParent._Action = Wpf256.Forms.Action.Insert;
            DataContext = _oEntContext;
            Init();
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                Wpf256.InpcHelper.ResetProperties(_oEntContext);
                PadID.IsEnabled = true;
                dtgParent.CanUserAddRows = false;
                btnBegin.IsEnabled = true;
                dtgParent.IsEnabled = false;
                dtgParent.ItemsSource = "";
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
                PadID.IsEnabled = false;
                EdlWPF.rgMenu obj = (EdlWPF.rgMenu)_oEntContext;
                obj.ResetList();
                BrlWPF.brRegsMenu oBiz = new BrlWPF.brRegsMenu();
                oBiz.GetData(obj.Detail, obj.PadID, Wpf256.bcApplication._UserLog);

                dtgParent.ItemsSource = "";
                _oEntCollection.Clear();
                _oEntCollection.AddRange(obj.Detail);
                _collectionView = new ListCollectionView(_oEntCollection);
                _collectionView.GroupDescriptions.Add(new PropertyGroupDescription("PadName"));
                dtgParent.ItemsSource = _collectionView;
                //dtgParent.CanUserAddRows = true;

                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(true, true);
                }
                if (obj.Detail.Count > 0)
                {
                    dtgParent.IsEnabled = true;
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
                //if (!obj.Detail[obj.Detail.Count - 1].IsValid)
                //    obj.Detail.RemoveAt(obj.Detail.Count - 1);
                //pgbUpdate(5);
                BrlWPF.brRegsMenu oBiz = new BrlWPF.brRegsMenu();
                //int Flag = oBiz.UpdData(obj.Detail, Wpf256.bcApplication._UserLog);
                int Flag = oBiz.UpdData(_oEntCollection, Wpf256.bcApplication._UserLog);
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

        private void dtgParent_MouseClick(MouseButtonEventArgs e, bool Down)
        {
            EdlWPF.rgMenu obj = (EdlWPF.rgMenu)_oEntContext;
            if (dtgParent.CurrentCell.Column != null)
            {
                if (dtgParent.CurrentCell.Column.DisplayIndex == 7)
                {
                    if (dtgParent.SelectedIndex < 0)
                        return;
                    int PadID = obj.Detail[dtgParent.SelectedIndex].PadID;
                    int index = dtgParent.SelectedIndex;
                    DataGridRow row = Wpf256.DataGridHelper.GetSelectedRow(dtgParent);
                    DataGridCell cell = Wpf256.DataGridHelper.GetCell(dtgParent, index, 9);
                    object value = Wpf256.DataGridHelper.GetBoundValue(row, cell);
                    int order = Wpf256.BaseHelper.ConvertToInt32(value.ToString());
                    var elementWithMax =
                        obj.Detail
                        .Where(x => x.PadID == PadID)
                        .OrderByDescending(x => x.OrdNum)
                        .FirstOrDefault();
                    EdlWPF.dgMenu oEntity = (EdlWPF.dgMenu)elementWithMax;
                    int ordermax = oEntity.OrdNum;
                    dtgParent.ItemsSource = "";
                    if (Down)
                    {
                        if (order < ordermax)
                        {
                            obj.Detail.Where(w => w.PadID == PadID & w.OrdNum == order).ToList().ForEach(i => i.OrdNum = 999);
                            obj.Detail.Where(w => w.PadID == PadID & w.OrdNum == order + 1).ToList().ForEach(i => i.OrdNum = order);
                            obj.Detail.Where(w => w.PadID == PadID & w.OrdNum == 999).ToList().ForEach(i => i.OrdNum = order + 1);
                            index++;
                        }
                    }
                    else
                    {
                        if (order > 1)
                        {
                            obj.Detail.Where(w => w.PadID == PadID & w.OrdNum == order).ToList().ForEach(i => i.OrdNum = 999);
                            obj.Detail.Where(w => w.PadID == PadID & w.OrdNum == order - 1).ToList().ForEach(i => i.OrdNum = order);
                            obj.Detail.Where(w => w.PadID == PadID & w.OrdNum == 999).ToList().ForEach(i => i.OrdNum = order - 1);
                            index--;
                        }
                    }
                    //List<EdlWPF.dgMenu> oEntCollection = new List<EdlWPF.dgMenu>();
                    //oEntCollection.AddRange(obj.Detail.OrderBy(x => x.PadOrdNum).ThenBy(x => x.OrdNum));
                    dtgParent.SelectedIndex = index;
                }
            }
        }
        #endregion

        #region  dtgParent_RowDelete
        private void dtgParent_DataGridRowDelete(object sender, RoutedEventArgs e)
        {
            EdlWPF.rgMenu obj = (EdlWPF.rgMenu)_oEntContext;
            obj.Detail.RemoveAt(dtgParent.SelectedIndex);
        }
        #endregion
    }
}
