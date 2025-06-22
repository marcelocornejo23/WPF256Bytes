using EdlWPF;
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

namespace AppWPF
{
    public partial class cnRegsPermissions : Wpf256.cnRegs
    {
        EdlWPF.rgPermission objReg;
        public List<EdlWPF.dgPermission> _oEntCollection = new List<EdlWPF.dgPermission>();
        private ListCollectionView _collectionView;

        public cnRegsPermissions()
        {
            _oEntContext = new EdlWPF.rgPermission();
            Loaded += OnLoaded;
            InitializeComponent();
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            objReg = (EdlWPF.rgPermission)_oEntContext;
            btnBegin.ToolTip = Environment.NewLine +
                "Seleccion Grupal, Ctrl + Doble Click Boton Izquierdo, Marca." + Environment.NewLine +
                "Seleccion Grupal, Ctrl + Click Boton Derecho, Desmarca." + Environment.NewLine +
                "Seleccion Sobre los Titulos de la Grilla, Se Aplica a Todo el Menu." + Environment.NewLine +
                "Seleccion Posicionado en un Grupo se Aplica Solamente al mismo." + Environment.NewLine +
                "Seleccion Sobre la Columna PAD, Aplica Sobre Todos los Permisos." + Environment.NewLine +
                "Seleccion Sobre la Columna MENU, Aplica Sobre Permisos de Consultas." + Environment.NewLine;
            DataContext = _oEntContext;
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
                UserGroupID.IsEnabled = false;
                UserProfileID.IsEnabled = false;
                PadID.IsEnabled = true;
                SUserID.IsEnabled = true;
                IsCustom.IsEnabled = false;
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
                if (objReg.UserID == 0 || objReg.SUserID == 0)
                {
                    Wpf256.CustomControls.TaskDialog.Show("DEBE SELECCIONAR UN USUARIO");
                    return;
                }
                pgbBegin(10);
                dtgParent.ItemsSource = "";
                _oEntCollection.Clear();
                BrlWPF.brRegsPermissions oBiz = new BrlWPF.brRegsPermissions();
                oBiz.GetAdmp(objReg.PermisAdmin, Wpf256.bcApplication._UserLog);
                oBiz.GetData(objReg, Wpf256.bcApplication._UserLog);
                _oEntCollection.AddRange(objReg.Permissions);
                pgbUpdate(5);
                _collectionView = new ListCollectionView(_oEntCollection);
                _collectionView.GroupDescriptions.Add(new PropertyGroupDescription("PadName"));
                dtgParent.ItemsSource = _collectionView;
                if (_oEntCollection.Count == 0)
                    Wpf256.CustomControls.TaskDialog.Show("NO SE OBTUVO NINGUN RESULTADO", "DEBE INGRESAR LOS PARAMETROS DE BUSQUEDA");
                else
                {
                    btnBegin.IsEnabled = false;
                    PadID.IsEnabled = false;
                    UserID.IsEnabled = false;
                    SUserID.IsEnabled = false;
                    IsCustom.IsEnabled = true;
                    Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                    if (chw != null)
                    {
                        Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                        ucr.btnEnabled(true, true);
                    }
                    dtgParent.IsEnabled = true;
                    dtgParent.SelectedIndex = 0;
                }
                pgbEnd();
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
                BrlWPF.brRegsPermissions oBiz = new BrlWPF.brRegsPermissions();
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
                if (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl))
                {
                    switch (IndexCol)
                    {
                        case 0:
                            _oEntCollection.ToList().
                                ForEach(i =>
                                {
                                    i.IsVisible = Enabled; i.IsEnabled = Enabled;
                                    i.IsEnabledQ = Enabled; i.IsEnabledR = Enabled;
                                    i.IsEnabledI = Enabled; i.IsEnabledU = Enabled;
                                    i.IsEnabledD = Enabled ? i.IsEnabledD : Enabled;
                                    i.IsEnabledS = Enabled;
                                    i.IsShortCut = !Enabled ? false : i.IsShortCut;
                                });
                            break;
                        case 1:
                            _oEntCollection.ToList().
                                ForEach(i =>
                                {
                                    i.IsVisible = Enabled; i.IsEnabled = Enabled;
                                    i.IsEnabledQ = Enabled; i.IsEnabledR = Enabled;
                                });
                            break;
                        case 3:
                            _oEntCollection.ToList().ForEach(i => i.IsVisible = Enabled);
                            break;
                        case 4:
                            _oEntCollection.ToList().ForEach(i => i.IsEnabled = Enabled);
                            break;
                        case 5:
                            _oEntCollection.ToList().ForEach(i => i.IsShortCut = Enabled);
                            break;
                        case 6:
                            _oEntCollection.ToList().ForEach(i => i.UserLevelID = Enabled ? 1 : 3);
                            _oEntCollection.ToList().ForEach(i => i.UserLevelName = Enabled ? "ALTO" : "BASICO");
                            break;
                        case 8:
                            _oEntCollection.ToList().ForEach(i => i.IsEnabledQ = Enabled);
                            break;
                        case 9:
                            _oEntCollection.ToList().ForEach(i => i.IsEnabledR = Enabled);
                            break;
                        case 10:
                            _oEntCollection.ToList().ForEach(i => i.IsEnabledI = Enabled);
                            break;
                        case 11:
                            _oEntCollection.ToList().ForEach(i => i.IsEnabledU = Enabled);
                            break;
                        case 12:
                            _oEntCollection.ToList().ForEach(i => i.IsEnabledS = Enabled);
                            break;
                        case 13:
                            _oEntCollection.ToList().ForEach(i => i.IsEnabledD = Enabled);
                            break;
                    }
                }
                else
                {
                    int PadID = _oEntCollection[dtgParent.SelectedIndex].PadID;
                    switch (IndexCol)
                    {
                        case 3:
                            _oEntCollection.Where(w => w.PadID == PadID).ToList().
                                ForEach(i => i.IsVisible = Enabled);
                            break;
                        case 4:
                            _oEntCollection.Where(w => w.PadID == PadID).ToList().
                                ForEach(i => i.IsEnabled = Enabled);
                            break;
                        case 5:
                            _oEntCollection.Where(w => w.PadID == PadID).ToList().
                                ForEach(i => i.IsShortCut = Enabled);
                            break;
                        case 6:
                            _oEntCollection.Where(w => w.PadID == PadID).ToList().
                                ForEach(i => i.UserLevelID = Enabled ? 1 : 3);
                            _oEntCollection.Where(w => w.PadID == PadID).ToList().
                                ForEach(i => i.UserLevelName = Enabled ? "ALTO" : "BASICO");
                            break;
                        case 8:
                            _oEntCollection.ToList().Where(w => w.PadID == PadID).ToList().
                                ForEach(i => i.IsEnabledQ = Enabled);
                            break;
                        case 9:
                            _oEntCollection.ToList().Where(w => w.PadID == PadID).ToList().
                                ForEach(i => i.IsEnabledR = Enabled);
                            break;
                        case 10:
                            _oEntCollection.ToList().Where(w => w.PadID == PadID).ToList().
                                ForEach(i => i.IsEnabledI = Enabled);
                            break;
                        case 11:
                            _oEntCollection.ToList().Where(w => w.PadID == PadID).ToList().
                                ForEach(i => i.IsEnabledU = Enabled);
                            break;
                        case 12:
                            _oEntCollection.ToList().Where(w => w.PadID == PadID).ToList().
                                ForEach(i => i.IsEnabledS = Enabled);
                            break;
                        case 13:
                            _oEntCollection.ToList().Where(w => w.PadID == PadID).ToList().
                                ForEach(i => i.IsEnabledD = Enabled);
                            break;
                    }
                }
            }
            else
            {
                if (dep is DataGridCell)
                {
                    DataGridCell cell = dep as DataGridCell;
                    int IndexRow = Wpf256.DataGridHelper.GetRowIndex(cell);
                    int IndexCol = Wpf256.DataGridHelper.GetColumnDisplayIndex(cell);
                    int PadID = _oEntCollection[IndexRow].PadID;
                    int MenuID = _oEntCollection[IndexRow].MenuID;
                    switch (IndexCol)
                    {
                        case 0:
                            if (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl))
                            {
                                _oEntCollection.Where(w => w.PadID == PadID).ToList().
                                ForEach(i =>
                                {
                                    i.IsVisible = Enabled; i.IsEnabled = Enabled;
                                    i.IsEnabledQ = Enabled; i.IsEnabledR = Enabled;
                                    i.IsEnabledI = Enabled; i.IsEnabledU = Enabled;
                                    i.IsEnabledD = Enabled ? i.IsEnabledD : Enabled;
                                    i.IsEnabledS = Enabled;
                                    i.IsShortCut = !Enabled ? false : i.IsShortCut;
                                });
                            }
                            else
                            {
                                _oEntCollection.Where(w => w.MenuID == MenuID).ToList().
                                ForEach(i =>
                                {
                                    i.IsVisible = Enabled; i.IsEnabled = Enabled;
                                    i.IsEnabledQ = Enabled; i.IsEnabledR = Enabled;
                                    i.IsEnabledI = Enabled; i.IsEnabledU = Enabled;
                                    i.IsEnabledD = Enabled ? i.IsEnabledD : Enabled;
                                    i.IsEnabledS = Enabled;
                                    i.IsShortCut = !Enabled ? false : i.IsShortCut;
                                });
                            }
                            break;
                        case 1:
                            if (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl))
                            {
                                _oEntCollection.Where(w => w.PadID == PadID).ToList().
                                ForEach(i =>
                                {
                                    i.IsVisible = Enabled; i.IsEnabled = Enabled;
                                    i.IsEnabledQ = Enabled; i.IsEnabledR = Enabled;
                                });
                            }
                            else
                            {
                                _oEntCollection.Where(w => w.MenuID == MenuID).ToList().
                                ForEach(i =>
                                {
                                    i.IsVisible = Enabled; i.IsEnabled = Enabled;
                                    i.IsEnabledQ = Enabled; i.IsEnabledR = Enabled;
                                });
                            }
                            break;
                    }
                }
            }
            //controla los permisos asignados con los del administador y los anula si no pueden otorgarse
            if (Enabled)
            {
                _oEntCollection.ToList().
                ForEach(i =>
                {
                    EdlWPF.enPermission oPerAdm = objReg.PermisAdmin.Where(x => x.MenuID == i.MenuID).FirstOrDefault();
                    if (oPerAdm == null)
                    {
                        oPerAdm = new EdlWPF.enPermission()
                        {
                            IsVisible = false,
                            IsEnabled = false,
                            IsEnabledQ = false,
                            IsEnabledR = false,
                            IsEnabledI = false,
                            IsEnabledU = false,
                            IsEnabledS = false,
                            IsEnabledD = false,
                        };
                    }
                    if (Edl256.Helper.ConvertToBool(i.IsVisible) & !oPerAdm.IsVisible)
                        i.IsVisible = false;
                    if (Edl256.Helper.ConvertToBool(i.IsEnabled) & !oPerAdm.IsEnabled)
                        i.IsEnabled = false;
                    if (Edl256.Helper.ConvertToBool(i.IsEnabledQ) & !oPerAdm.IsEnabledQ)
                        i.IsEnabledQ = false;
                    if (Edl256.Helper.ConvertToBool(i.IsEnabledR) & !oPerAdm.IsEnabledR)
                        i.IsEnabledR = false;
                    if (Edl256.Helper.ConvertToBool(i.IsEnabledI) & !oPerAdm.IsEnabledI)
                        i.IsEnabledI = false;
                    if (Edl256.Helper.ConvertToBool(i.IsEnabledU) & !oPerAdm.IsEnabledU)
                        i.IsEnabledU = false;
                    if (Edl256.Helper.ConvertToBool(i.IsEnabledS) & !oPerAdm.IsEnabledS)
                        i.IsEnabledS = false;
                    if (Edl256.Helper.ConvertToBool(i.IsEnabledD) & !oPerAdm.IsEnabledD)
                        i.IsEnabledD = false;
                });
            }
            EdlWPF.rgPermission obj = (EdlWPF.rgPermission)_oEntContext;
            obj.CheckIsCustom();
        }
        #endregion

        #region dtgParent_DataGridCellValue
        private void dtgParent_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            //controla los permisos asignados con los del administador y los anula si no pueden otorgarse
            int Index = dtgParent.SelectedIndex;
            if (Index > -1)
            {
                string ValidErrorMsg = "";
                int MenuID = _oEntCollection[Index].MenuID;
                EdlWPF.enPermission oPerAdm = objReg.PermisAdmin.Where(x => x.MenuID == MenuID).FirstOrDefault();
                if (oPerAdm == null)
                {
                    ValidErrorMsg = "USTED NO PUEDE ASIGNAR ESTE PERMISO";
                }
                else
                {
                    if ((Edl256.Helper.ConvertToBool(_oEntCollection[Index].IsVisible) & !oPerAdm.IsVisible) ||
                        (Edl256.Helper.ConvertToBool(_oEntCollection[Index].IsEnabled) & !oPerAdm.IsEnabled) ||
                        (Edl256.Helper.ConvertToBool(_oEntCollection[Index].IsEnabledQ) & !oPerAdm.IsEnabledQ) ||
                        (Edl256.Helper.ConvertToBool(_oEntCollection[Index].IsEnabledR) & !oPerAdm.IsEnabledR) ||
                        (Edl256.Helper.ConvertToBool(_oEntCollection[Index].IsEnabledI) & !oPerAdm.IsEnabledI) ||
                        (Edl256.Helper.ConvertToBool(_oEntCollection[Index].IsEnabledU) & !oPerAdm.IsEnabledU) ||
                        (Edl256.Helper.ConvertToBool(_oEntCollection[Index].IsEnabledS) & !oPerAdm.IsEnabledS) ||
                        (Edl256.Helper.ConvertToBool(_oEntCollection[Index].IsEnabledD) & !oPerAdm.IsEnabledD))
                    {
                        if (Edl256.Helper.ConvertToBool(_oEntCollection[Index].IsVisible) & !oPerAdm.IsVisible)
                            _oEntCollection[Index].IsVisible = false;
                        if (Edl256.Helper.ConvertToBool(_oEntCollection[Index].IsEnabled) & !oPerAdm.IsEnabled)
                            _oEntCollection[Index].IsEnabled = false;
                        if (Edl256.Helper.ConvertToBool(_oEntCollection[Index].IsEnabledQ) & !oPerAdm.IsEnabledQ)
                            _oEntCollection[Index].IsEnabledQ = false;
                        if (Edl256.Helper.ConvertToBool(_oEntCollection[Index].IsEnabledR) & !oPerAdm.IsEnabledR)
                            _oEntCollection[Index].IsEnabledR = false;
                        if (Edl256.Helper.ConvertToBool(_oEntCollection[Index].IsEnabledI) & !oPerAdm.IsEnabledI)
                            _oEntCollection[Index].IsEnabledI = false;
                        if (Edl256.Helper.ConvertToBool(_oEntCollection[Index].IsEnabledU) & !oPerAdm.IsEnabledU)
                            _oEntCollection[Index].IsEnabledU = false;
                        if (Edl256.Helper.ConvertToBool(_oEntCollection[Index].IsEnabledS) & !oPerAdm.IsEnabledS)
                            _oEntCollection[Index].IsEnabledS = false;
                        if (Edl256.Helper.ConvertToBool(_oEntCollection[Index].IsEnabledD) & !oPerAdm.IsEnabledD)
                            _oEntCollection[Index].IsEnabledD = false;

                        ValidErrorMsg = "USTED NO PUEDE ASIGNAR ESTE PERMISO";
                    }
                }
                dtgParent.ValidErrorMsg = ValidErrorMsg;
            }
        }
        #endregion

        #region SetDefaultPermissions
        private void IsCustom_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (!objReg.IsCustom)
            {
                if (Wpf256.CustomControls.TaskDialog.ShowNoYes("DESEA APLICAR LOS PERMISOS POR DEFECTO") == MessageBoxResult.Yes)
                {
                    objReg.Permissions.Clear();
                    objReg.Permissions.AddRange(objReg.PermissionGroups);
                    objReg.Permissions.Update(x => x.UserID = objReg.UserID);
                    dtgParent.ItemsSource = "";
                    _oEntCollection.Clear();
                    _oEntCollection.AddRange(objReg.Permissions.OrderBy(x => x.PadOrdNum).ThenBy(x => x.OrdNum));
                    _collectionView = new ListCollectionView(_oEntCollection);
                    _collectionView.GroupDescriptions.Add(new PropertyGroupDescription("PadName"));
                    dtgParent.ItemsSource = _collectionView;
                }
            }
        }
        #endregion

        #region CheckIsCustom
        private void CheckBox_Events(object sender, RoutedEventArgs e)
        {
            CheckIsCustom();
        }
        private void dgCboUserLevels_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            CheckIsCustom();
        }
        private void dgCboTemplates_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            CheckIsCustom();
        }
        private void CheckIsCustom()
        {
            int i = dtgParent.SelectedIndex;
            if (i > -1)
            {
                EdlWPF.dgPermission item = (EdlWPF.dgPermission)objReg.PermissionGroups[i];
                if (_oEntCollection[i].IsVisible != item.IsVisible ||
                    _oEntCollection[i].IsEnabled != item.IsEnabled ||
                    _oEntCollection[i].IsEnabledQ != item.IsEnabledQ ||
                    _oEntCollection[i].IsEnabledR != item.IsEnabledR ||
                    _oEntCollection[i].IsEnabledI != item.IsEnabledI ||
                    _oEntCollection[i].IsEnabledU != item.IsEnabledU ||
                    _oEntCollection[i].IsEnabledS != item.IsEnabledS ||
                    _oEntCollection[i].IsEnabledD != item.IsEnabledD ||
                    _oEntCollection[i].UserLevelID != item.UserLevelID ||
                    _oEntCollection[i].TemplateID != item.TemplateID)
                    _oEntCollection[i].IsCustom = true;
                else
                    _oEntCollection[i].IsCustom = false;
                objReg.CheckIsCustom();
            }
        }
        #endregion

        #region dtgParent_RowDetailsVisibilityChanged
        private void dtgParent_RowDetailsVisibilityChanged(object sender, DataGridRowDetailsEventArgs e)
        {
            DataGrid dgp = (DataGrid)sender;
            foreach (Wpf256.CustomControls.bcDataGrid dtg in Wpf256.ControlsHelper.FindVisualChildren<DataGrid>(e.DetailsElement))
            {
                try
                {
                    int itemMenuID= _oEntCollection[dtgParent.SelectedIndex].MenuID;
                    EdlWPF.dgPermission item = (EdlWPF.dgPermission)objReg.PermissionGroups.Where(x => x.MenuID == itemMenuID).First();
                    List<EdlWPF.dgPermission> oCol=new List<EdlWPF.dgPermission> { item };  
                    dtg.ItemsSource = oCol;
                }
                catch { }
            }
        }
        #endregion
        public override void Debug()
        {

        }
    }
}
