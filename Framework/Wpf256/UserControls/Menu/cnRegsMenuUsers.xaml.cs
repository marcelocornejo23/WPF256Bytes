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

namespace Wpf256
{
    public partial class cnRegsMenuUsers : Wpf256.cnRegs
    {
        public List<Edl256.dgMenuUser> _oEntCollection = new List<Edl256.dgMenuUser>();
        private ListCollectionView _collectionView;

        public cnRegsMenuUsers()
        {
            _oEntContext = new Edl256.cmMenuUser();
            Loaded += OnLoaded;
            InitializeComponent();
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            DataContext = _oEntContext;
            Init();
            Search();
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                Wpf256.InpcHelper.ResetProperties(_oEntContext);
                Edl256.cmMenuUser obj = (Edl256.cmMenuUser)_oEntContext;
                obj.UserID = Wpf256.bcApplication._oUserLog.UserID;
                btnBegin.IsEnabled = true;
                UserID.IsEnabled = true;
                dtgParent.IsEnabled = false;
                dtgParent.ItemsSource = "";
                dtgShortCut.IsEnabled = false;
                dtgShortCut.ItemsSource = "";
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region btnBegin
        private void Search()
        {
            try
            {
                Edl256.cmMenuUser obj = (Edl256.cmMenuUser)_oEntContext;
                dtgParent.ItemsSource = "";
                dtgShortCut.ItemsSource = "";
                _oEntCollection.Clear();
                Brl256.brRegsMenuUsers oBiz = new Brl256.brRegsMenuUsers();
                oBiz.GetData(_oEntCollection, obj.UserID, Wpf256.bcApplication._UserLog);
                _collectionView = new ListCollectionView(_oEntCollection);
                _collectionView.GroupDescriptions.Add(new PropertyGroupDescription("PadName"));
                dtgParent.ItemsSource = _collectionView;
                var SortedList = _oEntCollection.Where(w => w.IsShortCut == true).ToList().OrderBy(x => x.OrderUs).ToList();
                dtgShortCut.ItemsSource = SortedList;
                if (_oEntCollection.Count == 0)
                    Wpf256.CustomControls.TaskDialog.Show("NO SE OBTUVO NINGUN RESULTADO", "VERIFIQUE LOS PARAMETROS DE BUSQUEDA");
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
                    dtgShortCut.IsEnabled = true;
                    dtgShortCut.SelectedIndex = 0;
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                Init();
            }
        }
        private void btnBegin_Click(object sender, RoutedEventArgs e)
        {
            Search();
        }
        #endregion

        #region Process
        public override string Process()
        {
            string RetVal = "";
            try
            {
                pgbBegin(10);
                Brl256.brRegsMenuUsers oBiz = new Brl256.brRegsMenuUsers();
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
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                int IndexCol = columnHeader.DisplayIndex;
                if (IndexCol == 2)
                {
                    int order = 0;
                    _oEntCollection.ToList().OrderBy(x => x.PadOrdNum).ThenBy(x => x.OrdNum).ToList().
                    ForEach(i =>
                    {
                        order++;
                        i.IsShortCut = Enabled;
                        i.OrderUs = Enabled ? order : 0;
                    });
                }
            }
            dtgParent.ItemsSource = "";
            dtgShortCut.ItemsSource = "";
            dtgParent.ItemsSource = _collectionView;
            var SortedList = _oEntCollection.Where(w => w.IsShortCut == true).ToList().OrderBy(x => x.OrderUs).ToList();
            dtgShortCut.ItemsSource = SortedList;
        }
        #endregion

        #region dtgParent_IsShortCutClick
        private void dtgParent_IsShortCutClick(object sender, RoutedEventArgs e)
        {
            int rowIndex = dtgParent.SelectedIndex;
            bool value = _oEntCollection[rowIndex].IsShortCut;
            dtgShortCut.ItemsSource = "";
            int menuid = _oEntCollection[rowIndex].MenuID;
            int order = _oEntCollection[rowIndex].OrderUs;
            if (value)
            {
                var elementWithMax =
                    _oEntCollection
                    .OrderByDescending(x => x.OrderUs)
                    .FirstOrDefault();
                Edl256.dgMenuUser oEntity = (Edl256.dgMenuUser)elementWithMax;
                int ordermax = oEntity.OrderUs;
                _oEntCollection.Where(w => w.MenuID == menuid).ToList().ForEach(i => i.OrderUs = ordermax + 1);
            }
            else
            {
                _oEntCollection.Where(w => w.MenuID == menuid).ToList().ForEach(i => i.OrderUs = 0);
                _oEntCollection.Where(w => w.OrderUs > order).ToList().ForEach(i => i.OrderUs = i.OrderUs - 1);
            }
            var SortedList = _oEntCollection.Where(w => w.IsShortCut == true).ToList().OrderBy(x => x.OrderUs).ToList();
            dtgShortCut.ItemsSource = SortedList;
        }
        #endregion

        #region dtgShotCut_MouseClick
        private void dtgShortCut_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            dtgShortCut_MouseClick(e, false);
        }

        private void dtgShortCut_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            dtgShortCut_MouseClick(e, true);
        }

        private void dtgShortCut_MouseClick(MouseButtonEventArgs e, bool Down)
        {
            int index = dtgShortCut.SelectedIndex;
            DataGridRow row = Wpf256.DataGridHelper.GetSelectedRow(dtgShortCut);
            DataGridCell cell = Wpf256.DataGridHelper.GetCell(dtgShortCut, index, 2);
            object value = Wpf256.DataGridHelper.GetBoundValue(row, cell);
            int order = Wpf256.BaseHelper.ConvertToInt32(value.ToString());
            dtgShortCut.ItemsSource = "";
            if (Down)
            {
                if (index + 1 < _oEntCollection.Where(w => w.IsShortCut == true).ToList().Count)
                {
                    _oEntCollection.Where(w => w.OrderUs == order).ToList().ForEach(i => i.OrderUs = 999);
                    _oEntCollection.Where(w => w.OrderUs == order + 1).ToList().ForEach(i => i.OrderUs = order);
                    _oEntCollection.Where(w => w.OrderUs == 999).ToList().ForEach(i => i.OrderUs = order + 1);
                    index++;
                }
            }
            else
            {
                if (index > 0)
                {
                    _oEntCollection.Where(w => w.OrderUs == order).ToList().ForEach(i => i.OrderUs = 999);
                    _oEntCollection.Where(w => w.OrderUs == order - 1).ToList().ForEach(i => i.OrderUs = order);
                    _oEntCollection.Where(w => w.OrderUs == 999).ToList().ForEach(i => i.OrderUs = order - 1);
                    index--;
                }
            }
            //var SortedList = _oEntCollection.Where(w => w.IsShortCut == true).ToList().OrderBy(x => x.OrderUs).ToList();
            //dtgShortCut.ItemsSource = SortedList;
            //dtgShortCut.SelectedIndex = index;
        }
        #endregion
    }
}
