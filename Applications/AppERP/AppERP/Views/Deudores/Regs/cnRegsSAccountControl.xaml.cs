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
    public partial class cnRegsSAccountControl : Wpf256.cnRegs
    {
        private double winWidth = 1415;
        private double scvWidth = 0;
        private double pgbWidth = 0;
        private double notWidth = 0;

        #region ColFormat
        private Wpf256.ecDataGridColumn ColDecFormat = new Wpf256.ecDataGridColumn()
        {
            classname = "DataGridTextColumn",
            alignment = TextAlignment.Right,
            stringformat = "###,###,###.00;;#",
            width = 99
        };
        private Wpf256.ecDataGridColumn ColIntFormat = new Wpf256.ecDataGridColumn()
        {
            classname = "DataGridTextColumn",
            alignment = TextAlignment.Right,
            stringformat = "0;;#",
            width = 99
        };
        private Wpf256.ecDataGridColumn ColFlaFormat = new Wpf256.ecDataGridColumn()
        {
            classname = "DataGridTextColumn",
            width = 99
        };
        #endregion
        public cnRegsSAccountControl()
        {
            _oEntContext = new EdlERP.Deudores.cmAccountControl();
            Loaded += OnLoaded;
            InitializeComponent();
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            DataContext = _oEntContext;
            EdlERP.Deudores.cmAccountControl obj = (EdlERP.Deudores.cmAccountControl)_oEntContext;
            dtgFacturas.ItemsSource = obj.Facturas;
            dtgPagos.ItemsSource = obj.Pagos;
            dtgPlazos.ItemsSource = obj.Plazos;
            dtgPendientes.ItemsSource = obj.Pendientes;
            dtgCheques.ItemsSource = obj.Cheques;
            dtgComparativa.ItemsSource = obj.Comparativa;
            pgbWidth = pgbGetWidth();
            scvWidth = scrViewer.ActualWidth;
            notWidth = Note.ActualWidth;
            SetResolution();
            Init();
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                btnBegin.IsEnabled = false;
                Edl256.InpcHelper.ResetProperties(_oEntContext);
                EdlERP.Deudores.cmAccountControl obj = (EdlERP.Deudores.cmAccountControl)_oEntContext;
                obj.DateEnd = DateTime.Now;
                obj.DateIni = Edl256.Helper.FirstDayOfMonth(obj.DateEnd.AddMonths(-11));
                dtgHeader.SetMonth(obj.DateIni, ColDecFormat);
                dtgFacturas.SetMonth(obj.DateIni, ColDecFormat);
                dtgPagos.SetMonth(obj.DateIni, ColDecFormat);
                dtgPlazos.SetMonth(obj.DateIni, ColIntFormat);
                dtgComparativa.SetMonth(obj.DateIni, ColFlaFormat, true);
                CustomerID.IsEnabled = true;
                DateIni.IsEnabled = true;
                DateEnd.IsEnabled = true;
                SPersonID.IsEnabled = false;
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    if (chw._oPermission.IsEnabledI)
                    {
                        DaysDue.IsEnabled = true;
                        LimCredDay.IsEnabled = true;
                        LimCredInv.IsEnabled = true;
                        Note.IsEnabled = true;
                    }
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region GetEntity
        public override void GetEntity(Edl256.cmBaseINPC oEntity)
        {
            EdlERP.cmCustomer oCustomer = (EdlERP.cmCustomer)oEntity;
            EdlERP.Deudores.cmAccountControl obj = (EdlERP.Deudores.cmAccountControl)_oEntContext;
            obj.Entity = oCustomer;
            obj.DaysDue = oCustomer.DaysDue;
            obj.LimCredDay = oCustomer.LimCredDay;
            obj.LimCredInv = oCustomer.LimCredInv;
            obj.LimCredVal = oCustomer.LimCredVal;
            obj.GenDaysTol = oCustomer.GenDaysTol;
            obj.SPersonID = oCustomer.SPersonID;
            obj.DatAdic = oCustomer.DatAdic;
            obj.Note = oCustomer.Note;
            btnBegin.IsEnabled = obj.CustomerID == 0 ? false : true;
            SPersonID.UpdList(obj.SPersonID, true);
        }
        #endregion

        #region btnBegin
        private void btnBegin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                btnBegin.IsEnabled = false;
                EdlERP.Deudores.cmAccountControl obj = (EdlERP.Deudores.cmAccountControl)_oEntContext;
                dtgHeader.SetMonth(obj.DateIni, ColDecFormat);
                dtgFacturas.SetMonth(obj.DateIni, ColDecFormat);
                dtgPagos.SetMonth(obj.DateIni, ColDecFormat);
                dtgPlazos.SetMonth(obj.DateIni, ColIntFormat);
                BrlERP.Deudores.brAccountControl oBiz = new BrlERP.Deudores.brAccountControl();
                oBiz.GetData(obj, Wpf256.bcApplication._UserLog);
                CustomerID.IsEnabled = false;
                DateIni.IsEnabled = false;
                DateEnd.IsEnabled = false;
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(true, true);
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
                BrlERP.Deudores.brAccountControl oBiz = new BrlERP.Deudores.brAccountControl();
                //int Flag = oBiz.UpdData(_oEntContext, Wpf256.bcApplication._UserLog);
                pgbEnd();
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            return RetVal;
        }
        #endregion

        #region ImputacionMensual
        private void dtgPlazos_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) & !(dep is DataGridCell) & !(dep is DataGridColumnHeader))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep == null)
                return;
            if (dep is DataGridCell)
            {
                DataGridCell cell = dep as DataGridCell;
                int IndexCol = Wpf256.DataGridHelper.GetColumnDisplayIndex(cell);
                foreach (Wpf256.CustomControls.ccPopupExpander ctrl in Wpf256.ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccPopupExpander>(this))
                {
                    if (ctrl.Name == "PopImputaciones")
                    {
                        EdlERP.Deudores.cmAccountControl obj = (EdlERP.Deudores.cmAccountControl)_oEntContext;
                        obj.SelMonth = Edl256.Helper.GetMonthNumber(dtgHeader.Columns[IndexCol].Header.ToString());
                        if (obj.SelMonth != 0 & obj.ImputacionMensual.Count() > 0)
                        {
                            ctrl.Visibility = Visibility.Visible;
                            foreach (Wpf256.ucPopTit pop in Wpf256.ControlsHelper.FindVisualChildren<Wpf256.ucPopTit>(ctrl))
                            {
                                pop.Expand();
                            }
                        }
                    }
                }
            }
        }
        #endregion

        #region Resolucion
        public override void SetResolution()
        {
            double scrWidth = Wpf256.bcApplication.ScreenResolutions[Wpf256.bcApplication.ScreenResolutionIndex].WinWidth;
            if (scrWidth < winWidth)
            {
                double adjWin = 25;
                Note.Width = notWidth - (winWidth - scrWidth + adjWin);
                scrViewer.Width = scvWidth - (winWidth - scrWidth + adjWin);
                pgbSetWidth(pgbWidth - (winWidth - scrWidth + adjWin));
            }
            else
            {
                Note.Width = notWidth;
                scrViewer.Width = scvWidth;
                pgbSetWidth(pgbWidth);
            }
        }
        #endregion

        public override void Debug()
        {
        }
    }
}
