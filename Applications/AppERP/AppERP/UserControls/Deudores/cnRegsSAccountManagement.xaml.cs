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

namespace AppERP
{
    public partial class cnRegsSAccountManagement : Wpf256.cnRegs
    {
        public cnRegsSAccountManagement()
        {
            _oEntContext = new EdlERP.Deudores.cmAccountManagement();
            Loaded += OnLoaded;
            InitializeComponent();
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            DataContext = _oEntContext;
            EdlERP.Deudores.cmAccountManagement obj = (EdlERP.Deudores.cmAccountManagement)_oEntContext;
            dtgParent.ItemsSource = obj.Docs;
            Init();
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                Wpf256.InpcHelper.ResetProperties(_oEntContext);
                EdlERP.Deudores.cmAccountManagement obj = (EdlERP.Deudores.cmAccountManagement)_oEntContext;
                obj.DateIni = new DateTime(2001, 01, 01);
                obj.DateEnd = DateTime.Now;
                obj.StateSearch = " ";
                obj.Note = null;
                obj.State = null;
                CustomerID.IsEnabled = true;
                DateIni.IsEnabled = true;
                DateEnd.IsEnabled = true;
                StateSearch.IsEnabled = true;
                Note.IsEnabled = false;
                State.IsEnabled = false;
                dtgParent.IsEnabled = false;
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
                EdlERP.Deudores.cmAccountManagement obj = (EdlERP.Deudores.cmAccountManagement)_oEntContext;
                BrlERP.Deudores.brAccountManagement oBiz = new BrlERP.Deudores.brAccountManagement();
                oBiz.GetData(obj);
                if (obj.Docs.Count == 0)
                {
                    Wpf256.CustomControls.TaskDialog.Show("NO SE OBTUVO NINGUN REGISTRO QUE COINCIDA CON LOS PARAMETROS DE BUSQUEDA INGRESADOS");
                }
                else
                {
                    CustomerID.IsEnabled = false;
                    DateIni.IsEnabled = false;
                    DateEnd.IsEnabled = false;
                    StateSearch.IsEnabled = false;
                    Note.IsEnabled = true;
                    State.IsEnabled = true;
                    dtgParent.IsEnabled = true;
                    Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                    if (chw != null)
                    {
                        Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                        ucr.btnEnabled(true, true);
                    }
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                Init();
            }
        }
        #endregion

        #region ValidBeginProcess
        public override string ValidBeginProcess()
        {
            string RetVal = "";
            EdlERP.Deudores.cmAccountManagement obj = (EdlERP.Deudores.cmAccountManagement)_oEntContext;
            if (obj.State == null || obj.Note == null)
                RetVal = "DEBE SELECCIONAR EL ESTADO QUE DESEA APLICAR E INCLUIR EN OBSERVACIONES UN COMENTARIO SOBRE ESTE REGISTRO";
            else
            {
                if (obj.StateSearch == obj.State)
                    RetVal = "EL ESTADO A APLICAR DEBE SER DIFERENTE AL ESTADO SELECCIONADO PARA LA BUSQUEDA DE LOS COMPROBANTES";
                else
                {
                    RetVal = "NO SE HA INGRESADO NINGUN RENGLON VALIDO EN LA GRILLA";
                    for (int i = 0; i < obj.Docs.Count; i++)
                    {
                        if (obj.Docs[i].DocID != 0)
                        {
                            RetVal = "";
                            break;
                        }
                    }
                }
            }
            return RetVal;
        }
        #endregion

        #region Process
        public override string Process()
        {
            string RetVal = "";
            try
            {
                pgbBegin(10);
                pgbUpdate(5);
                BrlERP.Deudores.brAccountManagement oBiz = new BrlERP.Deudores.brAccountManagement();
                int Flag = oBiz.UpdData(_oEntContext, Wpf256.bcApplication._UserLog);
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
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) && !(dep is DataGridRow))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep != null && dep is DataGridRow)
            {
                DataGridRow row = dep as DataGridRow;
                if (row.DetailsVisibility == Visibility.Collapsed)
                {
                    row.Height = 80;
                    row.DetailsVisibility = Visibility.Visible;
                }
                else
                {
                    row.Height = 20;
                    row.DetailsVisibility = Visibility.Collapsed;
                }
            }
            dtgParent_MouseClick(e, false);
        }

        private void dtgParent_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            dtgParent_MouseClick(e, true);
        }

        private void dtgParent_MouseClick(MouseButtonEventArgs e, bool Enabled)
        {
            EdlERP.Deudores.cmAccountManagement obj = (EdlERP.Deudores.cmAccountManagement)_oEntContext;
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
                if (columnHeader.DisplayIndex == dtgParent.Columns.Count - 1)
                {
                    obj.Docs.ToList().ForEach(i => i.Selected = Enabled);
                }
            }
        }
        #endregion

        #region dtgParent_RowDetailsVisibilityChanged
        private void dtgParent_RowDetailsVisibilityChanged(object sender, DataGridRowDetailsEventArgs e)
        {
            //EdlERP.Deudores.cmAccountManagement obj = (EdlERP.Deudores.cmAccountManagement)_oEntContext;
            //obj.EntryDetail.Clear();
            //int DocID = obj.Docs[dtgParent.SelectedIndex].DocID;
            //var Query = obj.EntriesDetail.Where(x => x.DocID == DocID).OrderByDescending(x => x.IsDebit).ThenByDescending(x => x.Amount).ToList();
            //foreach (EdlERP.dgRegEntriesDetail item in Query)
            //{
            //    obj.EntryDetail.Add(item);
            //}
            //foreach (DataGrid dtg in Wpf256.ControlsHelper.FindVisualChildren<DataGrid>(e.DetailsElement))
            //{
            //    dtg.ItemsSource = Query;
            //}
        }
        #endregion
    }
}
