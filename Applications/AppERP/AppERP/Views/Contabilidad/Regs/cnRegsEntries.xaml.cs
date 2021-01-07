using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
    public partial class cnRegsEntries : Wpf256.cnRegs
    {
        public cnRegsEntries()
        {
            _oEntContext = new EdlERP.cmRegEntries();
            EdlERP.cmRegEntries def = new EdlERP.cmRegEntries();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            //def.SubDiaID = 3;
            def.DateIni = DateTime.Now;
            //DateTime.ParseExact("20180101", "yyyyMMdd", null);
            def.DateEnd = DateTime.Now;
            Loaded += OnLoaded;
            InitializeComponent();
            EdlERP.cmRegEntries obj = (EdlERP.cmRegEntries)_oEntContext;
            dtgParent.ItemsSource = obj.Entries;
            ShowPass = true;
            OkMsg = true;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Init();
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(false, false);
                }
                DateIni.IsEnabled = true;
                DateEnd.IsEnabled = true;
                SubDiaID.IsEnabled = true;
                btnSearch.IsEnabled = true;
                dtgParent.IsEnabled = false;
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
            EdlERP.cmRegEntries obj = (EdlERP.cmRegEntries)_oEntContext;
            BrlERP.brRegEntries oBrl = new BrlERP.brRegEntries();
            try
            {
                pgbBegin(4);
                pgbUpdate(2);
                oBrl.SetEntries(obj, Wpf256.bcApplication._UserLog);
                pgbUpdate(3);
                if (obj.Entries.Count == 0)
                    Wpf256.CustomControls.TaskDialog.Show("NO EXISTEN COMPROBANTES REGISTRADOS EN ESTE PERIODO");
                else
                {
                    DateIni.IsEnabled = false;
                    DateEnd.IsEnabled = false;
                    SubDiaID.IsEnabled = false;
                    btnSearch.IsEnabled = false;
                    dtgParent.IsEnabled = true;
                    dtgParent.SelectedIndex = 0;
                    Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                    if (chw != null)
                    {
                        Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                        ucr.btnEnabled(true, true);
                    }
                }
                pgbEnd();
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                Init();
            }
            finally
            {
                pgbEnd();
            }
        }
        #endregion

        #region Process
        public override string Process()
        {
            string RetVal = "";
            EdlERP.cmRegEntries obj = (EdlERP.cmRegEntries)_oEntContext;
            BrlERP.brRegEntries oBrl = new BrlERP.brRegEntries();
            try
            {
                pgbBegin(4);
                pgbUpdate(2);
                oBrl.UpdEntries(obj, Wpf256.bcApplication._UserLog);
                pgbUpdate(3);
                pgbEnd();
            }
            catch (Exception exCmd)
            {
                Dispatcher.Invoke(() =>
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                });
                Init();
            }
            finally
            {
                pgbEnd();
            }
            return RetVal;
        }
        #endregion

        #region dtgParent_MouseDoubleClick
        private void dtgParent_MouseDoubleClick(object sender, MouseButtonEventArgs e)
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
                    row.Height = 100;
                    row.DetailsVisibility = Visibility.Visible;
                }
                else
                {
                    row.Height = 20;
                    row.DetailsVisibility = Visibility.Collapsed;
                }
            }
        }
        #endregion

        #region dtgParent_RowDetailsVisibilityChanged
        private void dtgParent_RowDetailsVisibilityChanged(object sender, DataGridRowDetailsEventArgs e)
        {
            EdlERP.cmRegEntries obj = (EdlERP.cmRegEntries)_oEntContext;
            obj.EntryDetail.Clear();
            int DocID = obj.Entries[dtgParent.SelectedIndex].DocID;
            var Query = obj.EntriesDetail.Where(x => x.DocID == DocID).OrderByDescending(x => x.IsDebit).ThenByDescending(x => x.Amount).ToList();
            foreach (EdlERP.dgRegEntriesDetail item in Query)
            {
                obj.EntryDetail.Add(item);
            }
            foreach (DataGrid dtg in Wpf256.ControlsHelper.FindVisualChildren<DataGrid>(e.DetailsElement))
            {
                dtg.ItemsSource = Query;
                    //obj.EntryDetail;
            }
        }
        #endregion

        #region ValidBeginProcess
        public override string ValidBeginProcess()
        {
            string RetVal = "";
            EdlERP.cmRegEntries obj = (EdlERP.cmRegEntries)_oEntContext;
            if (obj.SumDeb != obj.SumHab)
                RetVal = "NO SE CUMPLE LA PARTIDA DOBLE";
            else
            {
                if (obj.SumDeb != obj.SumAmount)
                    RetVal = "NO COINCIDEN ASIENTOS CON VALOR DE COMPROBANTES";
            }
            return RetVal;
        }
        #endregion

        public override void Debug()
        {
            EdlERP.cmRegEntries obj = (EdlERP.cmRegEntries)_oEntContext;
        }
    }
}
