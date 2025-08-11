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
        Edl256.rgMenuUser objReg;
        public List<Edl256.dgMenuUser> _oEntCollection = new List<Edl256.dgMenuUser>();
        private ListCollectionView _collectionView;

        public cnRegsMenuUsers()
        {
            _oEntContext = new Edl256.rgMenuUser();
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (Edl256.rgMenuUser)_oEntContext;
            dtgShortCut.ItemsSource = objReg.Detail;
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
                Edl256.InpcHelper.ResetProperties(_oEntContext);
                objReg.UserID = Wpf256.bcApplication._oUserLog.UserID;
                btnBegin.IsEnabled = true;
                UserID.IsEnabled = true;
                dtgParent.IsEnabled = false;
                dtgParent.ItemsSource = "";
                dtgShortCut.IsEnabled = false;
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
                dtgParent.ItemsSource = "";
                _oEntCollection.Clear();
                Brl256.brRegsMenuUsers oBiz = new Brl256.brRegsMenuUsers();
                oBiz.GetData(_oEntCollection, objReg.UserID, Wpf256.bcApplication._UserLog);
                _collectionView = new ListCollectionView(_oEntCollection);
                _collectionView.GroupDescriptions.Add(new PropertyGroupDescription("PadName"));
                dtgParent.ItemsSource = _collectionView;
                objReg.Printers.Clear();
                foreach (Edl256.dgMenuUser item in _oEntCollection.Where(w => w.PrintTrayID > 0).ToList())
                {
                    objReg.Printers.Add(item);
                }
                objReg.Detail.Clear();
                foreach (Edl256.dgMenuUser item in _oEntCollection.Where(w => w.IsShortCut == true).ToList().OrderBy(x => x.OrdNum).ToList())
                {
                    objReg.Detail.Add(item);
                }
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
                    dtgShortCut.FormAction = Wpf256.Forms.Action.Insert;
                    dtgShortCut.IsReadOnlyChanged();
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
                objReg.Printers.Clear();
                foreach (Edl256.dgMenuUser item in _collectionView)
                {
                    if (item.PrintTrayID > 0)
                        objReg.Printers.Add(item);
                }
                Brl256.brRegsMenuUsers oBiz = new Brl256.brRegsMenuUsers();
                RetVal = oBiz.UpdData(objReg, Wpf256.bcApplication._UserLog);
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
                    _oEntCollection.ToList().OrderBy(x => x.PadOrdNum).ThenBy(x => x.MenuOrdNum).ToList().
                    ForEach(i =>
                    {
                        order++;
                        i.IsShortCut = Enabled;
                        i.OrdNum = Enabled ? order : 0;
                    });
                }
            }
            dtgParent.ItemsSource = "";
            dtgParent.ItemsSource = _collectionView;
            objReg.Detail.Clear();
            foreach (Edl256.dgMenuUser item in _oEntCollection.Where(w => w.IsShortCut == true).ToList().OrderBy(x => x.OrdNum).ToList())
            {
                objReg.Detail.Add(item);
            }
        }
        #endregion

        #region dtgParent_IsShortCutClick
        private void dtgParent_IsShortCutClick(object sender, RoutedEventArgs e)
        {
            int rowIndex = dtgParent.SelectedIndex;
            bool value = _oEntCollection[rowIndex].IsShortCut;
            int menuid = _oEntCollection[rowIndex].MenuID;
            int order = _oEntCollection[rowIndex].OrdNum;
            if (value)
            {
                var elementWithMax =
                    _oEntCollection
                    .OrderByDescending(x => x.OrdNum)
                    .FirstOrDefault();
                Edl256.dgMenuUser oEntity = (Edl256.dgMenuUser)elementWithMax;
                int ordermax = oEntity.OrdNum;
                _oEntCollection.Where(w => w.MenuID == menuid).ToList().ForEach(i => i.OrdNum = ordermax + 1);
            }
            else
            {
                _oEntCollection.Where(w => w.MenuID == menuid).ToList().ForEach(i => i.OrdNum = 0);
                _oEntCollection.Where(w => w.OrdNum > order).ToList().ForEach(i => i.OrdNum = i.OrdNum - 1);
            }
            objReg.Detail.Clear();
            foreach (Edl256.dgMenuUser item in _oEntCollection.Where(w => w.IsShortCut == true).ToList().OrderBy(x => x.OrdNum).ToList())
            {
                objReg.Detail.Add(item);
            }
        }
        #endregion

        public override void Debug()
        {
        }
    }
}
