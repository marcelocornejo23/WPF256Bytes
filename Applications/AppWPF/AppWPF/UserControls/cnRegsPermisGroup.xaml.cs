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
    public partial class cnRegsPermisGroup : Wpf256.cnRegs
    {
        public List<EdlWPF.dgPermissionGroup> _oEntCollection = new List<EdlWPF.dgPermissionGroup>();
        private ListCollectionView _collectionView;

        public cnRegsPermisGroup()
        {
            _oEntContext = new EdlWPF.rgPermissionGroup();
            Loaded += OnLoaded;
            InitializeComponent();
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            ToolTip = Environment.NewLine +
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
                Wpf256.InpcHelper.ResetProperties(_oEntContext);
                UserGroupID.IsEnabled = true;
                UserProfileID.IsEnabled = true;
                PadID.IsEnabled = true;
                SUserProfileID.IsEnabled = true;
                btnBegin.IsEnabled = true;
                dtgParent.IsEnabled = false;
                dtgParent.ItemsSource = "";
                _oEntCollection.Clear();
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
                EdlWPF.rgPermissionGroup obj = (EdlWPF.rgPermissionGroup)_oEntContext;
                if (obj.UserGroupID == 0 || obj.SUserProfileID == 0)
                {
                    Wpf256.CustomControls.TaskDialog.Show("DEBE SELECCIONAR UN GRUPO Y EL PERFIL DE USUARIO");
                    return;
                }
                dtgParent.ItemsSource = "";
                _oEntCollection.Clear();
                BrlWPF.brRegsPermissionGroups oBiz = new BrlWPF.brRegsPermissionGroups();
                oBiz.GetData(obj, Wpf256.bcApplication._UserLog);
                _oEntCollection.AddRange(obj.Permissions);
                _collectionView = new ListCollectionView(_oEntCollection);
                _collectionView.GroupDescriptions.Add(new PropertyGroupDescription("PadName"));
                dtgParent.ItemsSource = _collectionView;
                if (_oEntCollection.Count == 0)
                    Wpf256.CustomControls.TaskDialog.Show("NO SE OBTUVO NINGUN RESULTADO", "DEBE INGRESAR LOS PARAMETROS DE BUSQUEDA");
                else
                {
                    btnBegin.IsEnabled = false;
                    UserGroupID.IsEnabled = false;
                    UserProfileID.IsEnabled = false;
                    PadID.IsEnabled = false;
                    SUserProfileID.IsEnabled = false;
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
                BrlWPF.brRegsPermissionGroups oBiz = new BrlWPF.brRegsPermissionGroups();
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
                                    i.IsShortCut = !Enabled ? false : i.IsShortCut;
                                });
                            _oEntCollection.Where(i => i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs" || i.ParentControl == "ucRegs").ToList().ForEach(i => i.IsEnabledQ = Enabled);
                            _oEntCollection.Where(i => i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs" & i.ParentControl != "ucRegs").ToList().ForEach(i => i.IsEnabledQ = null);
                            _oEntCollection.Where(i => i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs").ToList().ForEach(i => i.IsEnabledR = Enabled);
                            _oEntCollection.Where(i => i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs").ToList().ForEach(i => i.IsEnabledR = null);
                            _oEntCollection.Where(i => i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs" || i.ParentControl == "ucRegs").ToList().ForEach(i => i.IsEnabledI = Enabled);
                            _oEntCollection.Where(i => i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs" & i.ParentControl != "ucRegs").ToList().ForEach(i => i.IsEnabledI = null);
                            _oEntCollection.Where(i => i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs" || i.ParentControl == "ucRegs").ToList().ForEach(i => i.IsEnabledU = Enabled);
                            _oEntCollection.Where(i => i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs" & i.ParentControl != "ucRegs").ToList().ForEach(i => i.IsEnabledU = null);
                            _oEntCollection.Where(i => i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs").ToList().ForEach(i => i.IsEnabledS = Enabled);
                            _oEntCollection.Where(i => i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs").ToList().ForEach(i => i.IsEnabledS = null);
                            _oEntCollection.Where(i => i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs" || i.ParentControl == "ucRegs").ToList().ForEach(i => i.IsEnabledD = Enabled);
                            _oEntCollection.Where(i => i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs" & i.ParentControl != "ucRegs").ToList().ForEach(i => i.IsEnabledD = null);
                            break;
                        case 1:
                            _oEntCollection.ToList().
                                ForEach(i =>
                                {
                                    i.IsVisible = Enabled; i.IsEnabled = Enabled;
                                });
                            _oEntCollection.Where(i => i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs" || i.ParentControl == "ucRegs").ToList().ForEach(i => i.IsEnabledQ = Enabled);
                            _oEntCollection.Where(i => i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs" & i.ParentControl != "ucRegs").ToList().ForEach(i => i.IsEnabledQ = null);
                            _oEntCollection.Where(i => i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs").ToList().ForEach(i => i.IsEnabledR = Enabled);
                            _oEntCollection.Where(i => i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs").ToList().ForEach(i => i.IsEnabledR = null);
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
                            _oEntCollection.Where(i => i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs" || i.ParentControl == "ucRegs").ToList().ForEach(i => i.IsEnabledQ = Enabled);
                            _oEntCollection.Where(i => i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs" & i.ParentControl != "ucRegs").ToList().ForEach(i => i.IsEnabledQ = null);
                            break;
                        case 9:
                            _oEntCollection.Where(i => i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs").ToList().ForEach(i => i.IsEnabledR = Enabled);
                            _oEntCollection.Where(i => i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs").ToList().ForEach(i => i.IsEnabledR = null);
                            break;
                        case 10:
                            _oEntCollection.Where(i => i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs" || i.ParentControl == "ucRegs").ToList().ForEach(i => i.IsEnabledI = Enabled);
                            _oEntCollection.Where(i => i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs" & i.ParentControl != "ucRegs").ToList().ForEach(i => i.IsEnabledI = null);
                            break;
                        case 11:
                            _oEntCollection.Where(i => i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs" || i.ParentControl == "ucRegs").ToList().ForEach(i => i.IsEnabledU = Enabled);
                            _oEntCollection.Where(i => i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs" & i.ParentControl != "ucRegs").ToList().ForEach(i => i.IsEnabledU = null);
                            break;
                        case 12:
                            _oEntCollection.Where(i => i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs").ToList().ForEach(i => i.IsEnabledS = Enabled);
                            _oEntCollection.Where(i => i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs").ToList().ForEach(i => i.IsEnabledS = null);
                            break;
                        case 13:
                            _oEntCollection.Where(i => i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs" || i.ParentControl == "ucRegs").ToList().ForEach(i => i.IsEnabledD = Enabled);
                            _oEntCollection.Where(i => i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs" & i.ParentControl != "ucRegs").ToList().ForEach(i => i.IsEnabledD = null);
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
                            _oEntCollection.Where(i => i.PadID == PadID & (i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs" || i.ParentControl == "ucRegs")).ToList().ForEach(i => i.IsEnabledQ = Enabled);
                            _oEntCollection.Where(i => i.PadID == PadID & (i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs" & i.ParentControl != "ucRegs")).ToList().ForEach(i => i.IsEnabledQ = null);
                            break;
                        case 9:
                            _oEntCollection.Where(i => i.PadID == PadID & (i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs")).ToList().ForEach(i => i.IsEnabledR = Enabled);
                            _oEntCollection.Where(i => i.PadID == PadID & (i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs")).ToList().ForEach(i => i.IsEnabledR = null);
                            break;
                        case 10:
                            _oEntCollection.Where(i => i.PadID == PadID & (i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs" || i.ParentControl == "ucRegs")).ToList().ForEach(i => i.IsEnabledI = Enabled);
                            _oEntCollection.Where(i => i.PadID == PadID & (i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs" & i.ParentControl != "ucRegs")).ToList().ForEach(i => i.IsEnabledI = null);
                            break;
                        case 11:
                            _oEntCollection.Where(i => i.PadID == PadID & (i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs" || i.ParentControl == "ucRegs")).ToList().ForEach(i => i.IsEnabledU = Enabled);
                            _oEntCollection.Where(i => i.PadID == PadID & (i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs" & i.ParentControl != "ucRegs")).ToList().ForEach(i => i.IsEnabledU = null);
                            break;
                        case 12:
                            _oEntCollection.Where(i => i.PadID == PadID & (i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs")).ToList().ForEach(i => i.IsEnabledS = Enabled);
                            _oEntCollection.Where(i => i.PadID == PadID & (i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs")).ToList().ForEach(i => i.IsEnabledS = null);
                            break;
                        case 13:
                            _oEntCollection.Where(i => i.PadID == PadID & (i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs" || i.ParentControl == "ucRegs")).ToList().ForEach(i => i.IsEnabledD = Enabled);
                            _oEntCollection.Where(i => i.PadID == PadID & (i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs" & i.ParentControl != "ucRegs")).ToList().ForEach(i => i.IsEnabledD = null);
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
                                    i.IsShortCut = !Enabled ? false : i.IsShortCut;
                                });
                                _oEntCollection.Where(i => i.PadID == PadID & (i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs" || i.ParentControl == "ucRegs")).ToList().ForEach(i => i.IsEnabledQ = Enabled);
                                _oEntCollection.Where(i => i.PadID == PadID & (i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs" & i.ParentControl != "ucRegs")).ToList().ForEach(i => i.IsEnabledQ = null);
                                _oEntCollection.Where(i => i.PadID == PadID & (i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs")).ToList().ForEach(i => i.IsEnabledR = Enabled);
                                _oEntCollection.Where(i => i.PadID == PadID & (i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs")).ToList().ForEach(i => i.IsEnabledR = null);
                                _oEntCollection.Where(i => i.PadID == PadID & (i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs" || i.ParentControl == "ucRegs")).ToList().ForEach(i => i.IsEnabledI = Enabled);
                                _oEntCollection.Where(i => i.PadID == PadID & (i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs" & i.ParentControl != "ucRegs")).ToList().ForEach(i => i.IsEnabledI = null);
                                _oEntCollection.Where(i => i.PadID == PadID & (i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs" || i.ParentControl == "ucRegs")).ToList().ForEach(i => i.IsEnabledU = Enabled);
                                _oEntCollection.Where(i => i.PadID == PadID & (i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs" & i.ParentControl != "ucRegs")).ToList().ForEach(i => i.IsEnabledU = null);
                                _oEntCollection.Where(i => i.PadID == PadID & (i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs")).ToList().ForEach(i => i.IsEnabledS = Enabled);
                                _oEntCollection.Where(i => i.PadID == PadID & (i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs")).ToList().ForEach(i => i.IsEnabledS = null);
                                _oEntCollection.Where(i => i.PadID == PadID & (i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs" || i.ParentControl == "ucRegs")).ToList().ForEach(i => i.IsEnabledD = Enabled);
                                _oEntCollection.Where(i => i.PadID == PadID & (i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs" & i.ParentControl != "ucRegs")).ToList().ForEach(i => i.IsEnabledD = null);
                            }
                            else
                            {
                                _oEntCollection.Where(w => w.MenuID == MenuID).ToList().
                                ForEach(i =>
                                {
                                    i.IsVisible = Enabled; i.IsEnabled = Enabled;
                                    i.IsShortCut = !Enabled ? false : i.IsShortCut;
                                });
                                _oEntCollection.Where(i => i.MenuID == MenuID & (i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs" || i.ParentControl == "ucRegs")).ToList().ForEach(i => i.IsEnabledQ = Enabled);
                                _oEntCollection.Where(i => i.MenuID == MenuID & (i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs" & i.ParentControl != "ucRegs")).ToList().ForEach(i => i.IsEnabledQ = null);
                                _oEntCollection.Where(i => i.MenuID == MenuID & (i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs")).ToList().ForEach(i => i.IsEnabledR = Enabled);
                                _oEntCollection.Where(i => i.MenuID == MenuID & (i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs")).ToList().ForEach(i => i.IsEnabledR = null);
                                _oEntCollection.Where(i => i.MenuID == MenuID & (i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs" || i.ParentControl == "ucRegs")).ToList().ForEach(i => i.IsEnabledI = Enabled);
                                _oEntCollection.Where(i => i.MenuID == MenuID & (i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs" & i.ParentControl != "ucRegs")).ToList().ForEach(i => i.IsEnabledI = null);
                                _oEntCollection.Where(i => i.MenuID == MenuID & (i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs" || i.ParentControl == "ucRegs")).ToList().ForEach(i => i.IsEnabledU = Enabled);
                                _oEntCollection.Where(i => i.MenuID == MenuID & (i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs" & i.ParentControl != "ucRegs")).ToList().ForEach(i => i.IsEnabledU = null);
                                _oEntCollection.Where(i => i.MenuID == MenuID & (i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs")).ToList().ForEach(i => i.IsEnabledS = Enabled);
                                _oEntCollection.Where(i => i.MenuID == MenuID & (i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs")).ToList().ForEach(i => i.IsEnabledS = null);
                                _oEntCollection.Where(i => i.MenuID == MenuID & (i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs" || i.ParentControl == "ucRegs")).ToList().ForEach(i => i.IsEnabledD = Enabled);
                                _oEntCollection.Where(i => i.MenuID == MenuID & (i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs" & i.ParentControl != "ucRegs")).ToList().ForEach(i => i.IsEnabledD = null);
                            }
                            break;
                        case 1:
                            if (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl))
                            {
                                _oEntCollection.Where(w => w.PadID == PadID).ToList().
                                ForEach(i =>
                                {
                                    i.IsVisible = Enabled; i.IsEnabled = Enabled;
                                });
                                _oEntCollection.Where(i => i.PadID == PadID & (i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs" || i.ParentControl == "ucRegs")).ToList().ForEach(i => i.IsEnabledQ = Enabled);
                                _oEntCollection.Where(i => i.PadID == PadID & (i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs" & i.ParentControl != "ucRegs")).ToList().ForEach(i => i.IsEnabledQ = null);
                                _oEntCollection.Where(i => i.PadID == PadID & (i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs")).ToList().ForEach(i => i.IsEnabledR = Enabled);
                                _oEntCollection.Where(i => i.PadID == PadID & (i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs")).ToList().ForEach(i => i.IsEnabledR = null);
                            }
                            else
                            {
                                _oEntCollection.Where(w => w.MenuID == MenuID).ToList().
                                ForEach(i =>
                                {
                                    i.IsVisible = Enabled; i.IsEnabled = Enabled;
                                });
                                _oEntCollection.Where(i => i.MenuID == MenuID & (i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs" || i.ParentControl == "ucRegs")).ToList().ForEach(i => i.IsEnabledQ = Enabled);
                                _oEntCollection.Where(i => i.MenuID == MenuID & (i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs" & i.ParentControl != "ucRegs")).ToList().ForEach(i => i.IsEnabledQ = null);
                                _oEntCollection.Where(i => i.MenuID == MenuID & (i.ParentControl == "ucCrud" || i.ParentControl == "ucDocs")).ToList().ForEach(i => i.IsEnabledR = Enabled);
                                _oEntCollection.Where(i => i.MenuID == MenuID & (i.ParentControl != "ucCrud" & i.ParentControl != "ucDocs")).ToList().ForEach(i => i.IsEnabledR = null);
                            }
                            break;
                    }
                }
            }
        }
        #endregion

        public override void Debug()
        {
            EdlWPF.rgPermissionGroup obj = (EdlWPF.rgPermissionGroup)_oEntContext;
        }
    }
}
